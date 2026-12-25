using System;
using JavaCompat;
using bean;
using utilitaire;
using CommuneApp.Web.Api;
using CGenUtil = bean.CGenUtil;
using ClassEtat = bean.ClassEtat;
using ClassMAPTable = bean.ClassMAPTable;
using ConstanteEtat = constante.ConstanteEtat;
using Commune = commune.Commune;
using static commerce.Outils;

namespace caisse
{
    // Entree ou sortie d'argent d'une caisse (table CAISSE_MOUVEMENT). Prend effet des son enregistrement (ETAT 11) ;
    // annule (ETAT 0), il reste dans le journal sans effet. Une caisse ne devient jamais negative.
    //   nature : AUTRE    operation diverse (subvention, don, depense sans facture) : cette classe
    //            VENTE    paiement d'une facture client (vente.Paiement)
    //            ACHAT    paiement d'une facture fournisseur (achat.Paiement)
    //            VIREMENT passage d'une caisse a une autre : deux mouvements lies (virer)
    public class MouvementCaisse : ClassEtat
    {
        private string id;
        private string id_caisse;
        private Date date_mouvement;
        private string sens;
        private string nature;
        private double montant;
        private string mode_paiement;
        private string reference;
        private string libelle;
        private string id_facture_client;
        private string id_facture_achat;
        private string id_mouvement_lie;
        // iduser et etat : herites (ClassUser, ClassEtat)

        public MouvementCaisse() {
            this.setNomTable("CAISSE_MOUVEMENT");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }
        public virtual string getId_caisse() { return id_caisse; }
        public virtual void setId_caisse(string id_caisse) { this.id_caisse = id_caisse; }
        public virtual Date getDate_mouvement() { return date_mouvement; }
        public virtual void setDate_mouvement(Date date_mouvement) { this.date_mouvement = date_mouvement; }
        public virtual string getSens() { return sens; }
        public virtual void setSens(string sens) { this.sens = sens; }
        public virtual string getNature() { return nature; }
        public virtual void setNature(string nature) { this.nature = nature; }
        public virtual double getMontant() { return montant; }
        public virtual void setMontant(double montant) { this.montant = montant; }
        public virtual string getMode_paiement() { return mode_paiement; }
        public virtual void setMode_paiement(string mode_paiement) { this.mode_paiement = mode_paiement; }
        public virtual string getReference() { return reference; }
        public virtual void setReference(string reference) { this.reference = reference; }
        public virtual string getLibelle() { return libelle; }
        public virtual void setLibelle(string libelle) { this.libelle = libelle; }
        public virtual string getId_facture_client() { return id_facture_client; }
        public virtual void setId_facture_client(string id_facture_client) { this.id_facture_client = id_facture_client; }
        public virtual string getId_facture_achat() { return id_facture_achat; }
        public virtual void setId_facture_achat(string id_facture_achat) { this.id_facture_achat = id_facture_achat; }
        public virtual string getId_mouvement_lie() { return id_mouvement_lie; }
        public virtual void setId_mouvement_lie(string id_mouvement_lie) { this.id_mouvement_lie = id_mouvement_lie; }

        // ================= ENREGISTREMENT =================

        // operation diverse ; les paiements (vente.Paiement, achat.Paiement) remplacent cette preparation
        protected virtual void preparer(Connection c) {
            if (!virementEnCours) {
                nature = "AUTRE";
                id_mouvement_lie = null;
            }
            id_facture_client = null;
            id_facture_achat = null;
            if (vide(libelle)) throw new Exception("Indiquez l'objet de l'opération (subvention, don, dépense...)");
        }

        public override void controler(Connection c) {
            Caisse caisse = Caisse.charger(id_caisse, c);
            Commune.verrouiller(caisse.getId_commune(), c);
            if (caisse.getActif() != 1) throw new Exception(caisse.getNom() + " est fermée");
            if (date_mouvement == null) date_mouvement = Utilitaire.dateDuJourSql();
            montant = arrondir((decimal) montant);
            if (montant <= 0) throw new Exception("Le montant doit être supérieur à 0");
            preparer(c);
            if (!"ENTREE".Equals(sens) && !"SORTIE".Equals(sens)) throw new Exception("Indiquez s'il s'agit d'une entrée ou d'une sortie d'argent");
            if (vide(mode_paiement)) mode_paiement = "ESPECES";
            if (vide(reference) && ("CHEQUE".Equals(mode_paiement) || "MOBILE_MONEY".Equals(mode_paiement) || ("VIREMENT".Equals(mode_paiement) && !"VIREMENT".Equals(nature)))) {
                throw new Exception("Indiquez la référence du paiement (numéro du chèque, du virement ou de la transaction)");
            }
            if (libelle.Length > 255) libelle = libelle.Substring(0, 255);
            setEtat(ConstanteEtat.getEtatValider());
        }

        public override ClassMAPTable createObject(string u, Connection c) {
            id = null;
            if (vide(getIduser())) setIduser(u);
            base.createObject(u, c);
            verifierSolde(id_caisse, c);
            return this;
        }

        // le solde est relu apres l'operation : negatif, tout est annule
        private static void verifierSolde(string idCaisse, Connection c) {
            CaisseLib caisse = CaisseLib.charger(idCaisse, c);
            if (caisse.getSolde() < 0) throw new Exception("Solde insuffisant, " + caisse.getNom() + " : il manque " + ariary(-caisse.getSolde()));
        }

        // un mouvement enregistre ne se modifie pas : on l'annule et on le ressaisit (le journal garde la trace)
        public override int updateObject(string u, Connection c) {
            throw new Exception("Un mouvement de caisse ne se modifie pas : annulez-le, puis enregistrez-le de nouveau");
        }

        public override void controlerDelete(Connection c) {
            throw new Exception("Un mouvement de caisse ne se supprime pas : annulez-le");
        }

        // ================= ANNULATION =================

        public override void controleAnnuler(Connection c) {
            if (getEtat() == ConstanteEtat.getEtatAnnuler()) throw new Exception("Ce mouvement est déjà annulé");
        }

        public override void controleAnnule(Connection c) { controleAnnuler(c); }

        // les deux mouvements d'un virement, ou d'un avoir utilise, sont annules ensemble
        public override int annuler(string user, Connection c) {
            Commune.verrouiller(Caisse.charger(id_caisse, c).getId_commune(), c);
            setEtat(charger(id, c).getEtat());
            int r = base.annuler(user, c);
            MouvementCaisse[] lies = (MouvementCaisse[]) CGenUtil.rechercher(new MouvementCaisse(), null, null, c,
                    " and etat > 0 and (id_mouvement_lie = '" + sql(id) + "'" + (vide(id_mouvement_lie) ? "" : " or id = '" + sql(id_mouvement_lie) + "'") + ")");
            foreach (MouvementCaisse lie in lies) lie.annuler(user, c);
            verifierSolde(id_caisse, c);
            return r;
        }

        public override object annulerObject(string u, Connection c) {
            annuler(u, c);
            return this;
        }

        public static MouvementCaisse charger(string id, Connection c) {
            MouvementCaisse[] r = (MouvementCaisse[]) CGenUtil.rechercher(new MouvementCaisse(), null, null, c, " and id = '" + sql(id) + "'");
            if (r.Length == 0) throw new Exception("Mouvement de caisse introuvable : " + id);
            return r[0];
        }

        // ================= VIREMENT ENTRE CAISSES =================

        // vrai seulement pendant virer(...) : un virement ne se cree pas par une simple operation diverse
        private bool virementEnCours;

        // Page tresorerie/virement-saisie : id_depart, id_arrivee, montant, date_mouvement, reference.
        // Deux mouvements lies, dans la meme transaction : l'argent ne se perd ni ne se cree.
        [ApiMethode]
        public static object virer(Parametres p, string u, Connection c) {
            Caisse depart = Caisse.charger(p.texte("id_depart"), c), arrivee = Caisse.charger(p.texte("id_arrivee"), c);
            if (depart.getId().Equals(arrivee.getId())) throw new Exception("Choisissez deux caisses différentes");
            if (!depart.getId_commune().Equals(arrivee.getId_commune())) throw new Exception("Un virement se fait entre deux caisses de la même commune");
            MouvementCaisse sortie = virement(depart, "SORTIE", "Virement vers " + arrivee.getNom(), null, p);
            sortie.createObject(u, c);
            MouvementCaisse entree = virement(arrivee, "ENTREE", "Virement de " + depart.getNom(), sortie.getId(), p);
            entree.createObject(u, c);
            return sortie.getId();
        }

        private static MouvementCaisse virement(Caisse caisse, string sens, string libelle, string idLie, Parametres p) {
            MouvementCaisse m = new MouvementCaisse();
            m.virementEnCours = true;
            m.nature = "VIREMENT";
            m.id_caisse = caisse.getId();
            m.sens = sens;
            m.libelle = libelle;
            m.montant = p.nombre("montant", 0);
            m.date_mouvement = p.date("date_mouvement");
            m.reference = p.texte("reference");
            m.mode_paiement = "VIREMENT";
            m.id_mouvement_lie = idLie;
            return m;
        }

        public override void construirePK(Connection c) {
            this.preparePk("MCS", "getseq_caisse_mouvement");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }
    }
}
