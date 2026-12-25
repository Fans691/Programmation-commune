using System;
using JavaCompat;
using bean;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using ClassFille = bean.ClassFille;
using ClassMAPTable = bean.ClassMAPTable;
using ClassMere = bean.ClassMere;
using ConstanteEtat = constante.ConstanteEtat;
using Article = article.Article;
using Commune = commune.Commune;
using static commerce.Outils;

namespace commerce
{
    // Document d'une commune compose de lignes d'articles (ClassMere / ClassFille du framework) : devis, facture, demande
    // d'achat, bon de commande, bon de stock. Tout ce qui leur est commun est ici ; chaque document n'ecrit que ses regles.
    //
    // ETAT, comme pour les actes :
    //   1  = cree   : modifiable et supprimable ;
    //   11 = valide : definitif, ses effets sont appliques (apresValidation) ;
    //   0  = annule : garde pour memoire, sans effet.
    // Un document a effet immediat (livraison, reception, avoir, ajustement de stock) est valide des son enregistrement.
    //
    // Chaque operation verrouille d'abord la commune (Commune.verrouiller) : deux utilisateurs ne peuvent pas livrer le meme
    // stock, payer deux fois une facture ou prendre le meme numero.
    public abstract class Document : ClassMere
    {
        private string id;
        private string numero;
        private string id_commune;
        private string remarque;
        // lu seulement dans les vues _LIB (le framework ignore un champ sans colonne)
        private string nom_commune;

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }
        public virtual string getNumero() { return numero; }
        public virtual void setNumero(string numero) { this.numero = numero; }
        public virtual string getId_commune() { return id_commune; }
        public virtual void setId_commune(string id_commune) { this.id_commune = id_commune; }
        public virtual string getRemarque() { return remarque; }
        public virtual void setRemarque(string remarque) { this.remarque = remarque; }
        public virtual string getNom_commune() { return nom_commune; }
        public virtual void setNom_commune(string nom_commune) { this.nom_commune = nom_commune; }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }

        // ================= A DEFINIR PAR CHAQUE DOCUMENT =================

        // nom du document dans les messages : Facture, Bon de commande...
        public abstract string libelleDocument();

        // debut du numero : FC -> FC-2026-0001 (une suite par commune et par annee)
        protected abstract string prefixeNumero();

        // date du document (vide = aujourd'hui)
        public abstract Date dateDocument();
        public abstract void fixerDate(Date date);

        // vrai : le document prend effet des son enregistrement
        protected virtual bool effetImmediat() { return false; }

        // faux : numero attribue seulement a la validation (facture client : suite continue, sans trou)
        protected virtual bool numeroALaCreation() { return true; }

        // valeurs deduites d'un autre document (commune, client...), avant les controles
        protected virtual void completer(Connection c) { }

        // regles de l'en-tete (creation, modification et validation)
        protected virtual void controlerDocument(Connection c) { }

        // regles d'une ligne (creation, modification et validation) ; quantite, prix et taux sont deja controles
        public virtual void controlerLigne(LigneDocument ligne, Article article, Connection c) { }

        // vrai : une quantite 0 est acceptee (inventaire)
        public virtual bool accepteQuantiteZero() { return false; }

        // effets du document, une fois valide et ses lignes enregistrees
        protected virtual void apresValidation(string u, Connection c) { }

        // un document valide peut-il etre annule ? (exception sinon)
        protected virtual void controlerAnnulationValide(Connection c) {
            throw new Exception(titre() + " : document validé, il ne s'annule plus");
        }

        // controles une fois le document annule (stock, quantites facturees...)
        protected virtual void apresAnnulation(string u, Connection c) { }

        // ================= OUTILS =================

        public virtual bool estValide() { return getEtat() >= ConstanteEtat.getEtatValider(); }

        // « Facture FC-2026-0001 », « Facture (brouillon) »
        public virtual string titre() { return libelleDocument() + " " + (vide(numero) ? "(brouillon)" : numero); }

        // Le document tel qu'il est en base : l'etat recu du navigateur ne compte pas. Toujours relu APRES avoir verrouille la
        // commune : un autre utilisateur a pu le valider, le modifier ou le supprimer entre-temps.
        private Document relireVerrouille(Connection c) {
            Document lu = relire(c);
            Commune.verrouiller(lu.id_commune, c);
            return relire(c);
        }

        private Document relire(Connection c) {
            object[] r = CGenUtil.rechercher((ClassMAPTable) Activator.CreateInstance(GetType()), null, null, c, " and id = '" + sql(id) + "'");
            if (r.Length == 0) throw new Exception(libelleDocument() + " introuvable : " + id);
            return (Document) r[0];
        }

        // lignes du document : celles recues avec lui (saisie, validation), sinon celles de la base
        public virtual LigneDocument[] lignes(Connection c) {
            if (getFille() == null && !vide(id)) {
                ClassMAPTable modele = (ClassMAPTable) JClass.forName(getNomClasseFille()).newInstance();
                setFille((ClassFille[]) CGenUtil.rechercher(modele, null, null, c, " and " + getLiaisonFille() + " = '" + sql(id) + "' order by id"));
            }
            return getFille() == null ? new LigneDocument[0] : Array.ConvertAll(getFille(), f => (LigneDocument) f);
        }

        // Ligne reprise d'un autre document (commande facturee, demande commandee...) : la quantite ne depasse pas le reste.
        // reste = quantite encore libre donnee par la vue ; elle compte deja cette ligne si elle est enregistree (modification, validation).
        protected static void controlerReste(LigneDocument ligne, string article, double reste, string action, Connection c) {
            LigneDocument avant = ligne.relire(c);
            double libre = reste + (avant != null && ligne.origine().Equals(avant.origine()) ? avant.getQuantite() : 0);
            if (ligne.getQuantite() > libre) {
                throw new Exception(article + " : il reste " + nombre(libre) + " à " + action + ", la quantité " + nombre(ligne.getQuantite()) + " est trop élevée");
            }
        }

        // numero suivant de la commune et de l'annee : FC-2026-0001, FC-2026-0002...
        private void numeroter(Connection c) {
            string debut = prefixeNumero() + "-" + dateDocument().toLocalDate().getYear() + "-";
            string serie = " and id_commune = '" + sql(id_commune) + "' and numero like '" + debut + "%'";
            string rang = "to_number(substr(numero, " + (debut.Length + 1) + "))";
            object[] dernier = CGenUtil.rechercher((ClassMAPTable) Activator.CreateInstance(GetType()), null, null, c,
                    serie + " and " + rang + " = (select max(" + rang + ") from " + getNomTable() + " where 1 = 1" + serie + ")");
            int n = dernier.Length == 0 ? 0 : int.Parse(((Document) dernier[0]).numero.Substring(debut.Length));
            numero = debut + (n + 1).ToString("0000");
        }

        // ================= CREATION ET MODIFICATION =================

        // createObject du framework -> controler, en-tete, puis chaque ligne (LigneDocument.controler) ; tout ou rien
        public override ClassMAPTable createObject(string u, Connection c) {
            id = null;
            numero = null;
            if (vide(getIduser())) setIduser(u);
            createObjectMultiple(u, c);
            if (effetImmediat()) apresValidation(u, c);
            return this;
        }

        public override void controler(Connection c) {
            completer(c);
            if (vide(id_commune)) throw new Exception("Choisissez la commune");
            Commune.verrouiller(id_commune, c);
            if (dateDocument() == null) fixerDate(Utilitaire.dateDuJourSql());
            controlerDocument(c);
            if (getFille() == null) throw new Exception(titre() + " : ajoutez au moins un article");
            if (vide(numero) && (numeroALaCreation() || effetImmediat())) numeroter(c);
            if (effetImmediat()) setEtat(ConstanteEtat.getEtatValider());
        }

        // modification de l'en-tete ; les lignes sont enregistrees ensuite par le framework (/api/multiple)
        public override int updateObject(string u, Connection c) {
            Document avant = relireVerrouille(c);
            if (effetImmediat()) throw new Exception(avant.titre() + " : document définitif dès son enregistrement, il ne se modifie pas");
            if (avant.getEtat() != ConstanteEtat.getEtatCreer()) throw new Exception(avant.titre() + " : document validé ou annulé, il n'est plus modifiable");
            setEtat(avant.getEtat());
            if (dateDocument() == null) fixerDate(avant.dateDocument());
            // le numero suit la commune et l'annee : garde si elles ne changent pas
            bool memeSerie = avant.id_commune.Equals(id_commune) && avant.dateDocument().toLocalDate().getYear() == dateDocument().toLocalDate().getYear();
            numero = memeSerie ? avant.numero : null;
            controler(c);
            return base.updateObject(u, c);
        }

        // ================= VALIDATION =================

        // /api/crud acte=valider : la validation porte sur le document et les lignes relus une fois la commune verrouillee
        public override object validerObject(string u, Connection c) {
            if (effetImmediat()) throw new Exception(titre() + " : document déjà validé");
            return relireVerrouille(c).valider(u, c);
        }

        private object valider(string u, Connection c) {
            if (getEtat() == ConstanteEtat.getEtatAnnuler()) throw new Exception(titre() + " : document annulé, il ne peut plus être validé");
            if (getEtat() != ConstanteEtat.getEtatCreer()) throw new Exception(titre() + " : document déjà validé");
            controlerDocument(c);
            if (lignes(c).Length == 0) throw new Exception(titre() + " : ajoutez au moins un article");
            foreach (LigneDocument l in lignes(c)) l.controlerLigne(c);
            if (vide(numero)) numeroter(c);
            base.validerObject(u, c);   // ETAT 11, historique
            apresValidation(u, c);
            return this;
        }

        // ================= ANNULATION ET SUPPRESSION =================

        public override void controleAnnuler(Connection c) {
            if (getEtat() == ConstanteEtat.getEtatAnnuler()) throw new Exception(titre() + " : document déjà annulé");
            if (estValide()) controlerAnnulationValide(c);
        }

        public override void controleAnnule(Connection c) { controleAnnuler(c); }

        public override int annuler(string user, Connection c) { return relireVerrouille(c).annulerVerrouille(user, c); }

        private int annulerVerrouille(string user, Connection c) {
            int r = base.annuler(user, c);   // controleAnnuler, ETAT 0, historique
            apresAnnulation(user, c);
            return r;
        }

        // autre chemin d'annulation du framework (ClassEtat.annulerObject)
        public override object annulerObject(string u, Connection c) {
            annuler(u, c);
            return this;
        }

        public override void controlerDelete(Connection c) {
            if (getEtat() != ConstanteEtat.getEtatCreer()) throw new Exception(titre() + " : seul un document non validé se supprime");
        }

        public override int deleteToTableWithHisto(string refUser, Connection con) {
            setEtat(relireVerrouille(con).getEtat());
            controlerDelete(con);
            foreach (LigneDocument l in lignes(con)) l.deleteToTableWithHisto(refUser, con);
            return base.deleteToTableWithHisto(refUser, con);
        }
    }
}
