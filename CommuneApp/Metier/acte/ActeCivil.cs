using System;
using JavaCompat;
using bean;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using ClassEtat = bean.ClassEtat;
using ConstanteEtat = constante.ConstanteEtat;
using Commune = commune.Commune;
using Personne = personne.Personne;
using PersonneLib = personne.PersonneLib;
using Mouvement = mouvement.Mouvement;

namespace acte
{
    // Acte d'etat civil (table ACTE_CIVIL). Source des recettes de la commune.
    //   id_titulaire : personne a qui l'acte appartient ; id_demandeur : personne qui le prend (et paie)
    //   montant      : prix du type d'acte au jour de la creation
    //   etat         : 1 = cree (non paye), 11 = valide (paye : effets appliques), 0 = annule
    //   numero_acte  : numero dans le registre (commune, type, annee)
    //   id_acte_principal : acte RATTACHE a un autre (ex. demenagement de l'epoux qui rejoint l'autre, rattache au
    //                  mariage) : paye, valide, annule et supprime avec son acte principal, jamais seul
    // Creation : ActeCivil.creer(acte, detail) ; validation : bouton Valider (apresTarif acte=valider -> validerObject).
    public class ActeCivil : ClassEtat
    {
        private string id;
        private int numero_acte;
        private int annee_registre;
        private string id_type_acte;
        private string id_commune;
        private string id_fokontany;   // fokontany ou l'acte est enregistre (fige a la creation) : budget par fokontany
        private string id_titulaire;
        private string id_demandeur;
        private string id_acte_lie;
        private string id_acte_principal;
        private Date date_acte;
        private double montant;
        private string observation;
        // iduser : herite de ClassUser (via ClassEtat)

        public ActeCivil() {
            this.setNomTable("ACTE_CIVIL");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual int getNumero_acte() { return numero_acte; }
        public virtual void setNumero_acte(int numero_acte) { this.numero_acte = numero_acte; }

        public virtual int getAnnee_registre() { return annee_registre; }
        public virtual void setAnnee_registre(int annee_registre) { this.annee_registre = annee_registre; }

        public virtual string getId_type_acte() { return id_type_acte; }
        public virtual void setId_type_acte(string id_type_acte) { this.id_type_acte = id_type_acte; }

        public virtual string getId_commune() { return id_commune; }
        public virtual void setId_commune(string id_commune) { this.id_commune = id_commune; }

        public virtual string getId_fokontany() { return id_fokontany; }
        public virtual void setId_fokontany(string id_fokontany) { this.id_fokontany = id_fokontany; }

        public virtual string getId_titulaire() { return id_titulaire; }
        public virtual void setId_titulaire(string id_titulaire) { this.id_titulaire = id_titulaire; }

        public virtual string getId_demandeur() { return id_demandeur; }
        public virtual void setId_demandeur(string id_demandeur) { this.id_demandeur = id_demandeur; }

        public virtual string getId_acte_lie() { return id_acte_lie; }
        public virtual void setId_acte_lie(string id_acte_lie) { this.id_acte_lie = id_acte_lie; }

        public virtual string getId_acte_principal() { return id_acte_principal; }
        public virtual void setId_acte_principal(string id_acte_principal) { this.id_acte_principal = id_acte_principal; }

        public virtual Date getDate_acte() { return date_acte; }
        public virtual void setDate_acte(Date date_acte) { this.date_acte = date_acte; }

        public virtual double getMontant() { return montant; }
        public virtual void setMontant(double montant) { this.montant = montant; }

        public virtual string getObservation() { return observation; }
        public virtual void setObservation(string observation) { this.observation = observation; }

        public virtual string getNumeroRegistre() { return numero_acte + "/" + annee_registre; }

        public virtual bool estValide() { return getEtat() >= ConstanteEtat.getEtatValider(); }

        private static bool vide(string s) { return s == null || s.trim().isEmpty(); }

        public virtual TypeActe getTypeActe(Connection c) { return TypeActe.charger(id_type_acte, c); }

        // detail enregistre de l'acte (null pour un acte simple ou si absent)
        public virtual ActeDetail chargerDetail(Connection c) {
            ActeDetail modele = getTypeActe(c).creerDetail();
            if (modele == null || vide(id)) return null;
            object[] r = CGenUtil.rechercher(modele, null, null, c, " and id_acte = '" + id + "'");
            return r.Length > 0 ? (ActeDetail) r[0] : null;
        }

        // Corps du document officiel (page acte/inc/acte-document) : redaction du detail ;
        // acte sans detail lie a un autre (bulletin de naissance) : extrait de l'acte lie ; null = pas de redaction.
        public virtual string[] redaction(Connection c) {
            ActeDetail d = chargerDetail(c);
            if (d != null) return d.redaction(this, c);
            if (vide(id_acte_lie)) return null;
            ActeCivil lie = charger(id_acte_lie, c);
            ActeDetail dl = lie.chargerDetail(c);
            string[] r = dl == null ? null : dl.redaction(lie, c);
            if (r == null || r.Length == 0) return null;
            Commune com = ((Commune[]) CGenUtil.rechercher(new Commune(), null, null, c, " and id = '" + lie.getId_commune() + "'"))[0];
            return new string[] {
                "Il r\u00e9sulte de l\u2019" + lie.getTypeActe(c).getNom().ToLower() + " n\u00b0 " + lie.getNumeroRegistre() + ", dress\u00e9 le "
                    + ActeDetail.dateCourte(lie.getDate_acte()) + " au registre de l\u2019\u00e9tat civil de la Commune " + com.getNom() + ", que :",
                r[0],
            };
        }

        public static ActeCivil charger(string id, Connection c) {
            if (vide(id)) throw new Exception("Acte non renseigne");
            ActeCivil[] a = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c, " and id = '" + id.Replace("'", "''") + "'");
            if (a.Length == 0) throw new Exception("Acte introuvable : " + id);
            return a[0];
        }

        // ================= CREATION =================

        // Cree l'acte et son detail en une seule transaction (c = null : ouvre et valide sa connexion).
        public static ActeCivil creer(ActeCivil acte, ActeDetail detail, string u, Connection c) {
            return creer(acte, detail, null, u, c);
        }

        // nouvellePersonne : titulaire a creer, pour les actes qui creent leur titulaire (naissance, arrivee)
        public static ActeCivil creer(ActeCivil acte, ActeDetail detail, Personne nouvellePersonne, string u, Connection c) {
            bool estOuvert = false;
            try {
                if (c == null) {
                    c = new UtilDB().GetConn();
                    c.setAutoCommit(false);
                    estOuvert = true;
                }
                acte.setId(null);
                acte.setNumero_acte(0);
                acte.setEtat(ConstanteEtat.getEtatCreer());
                acte.setIduser(u);
                acte.setId_commune(null);   // jamais saisie : deduite par le type d'acte
                if (acte.date_acte == null) acte.date_acte = Utilitaire.dateDuJourSql();
                TypeActe type = acte.getTypeActe(c);
                ActeDetail modele = type.creerDetail();
                if (modele != null) {
                    if (detail == null || detail.GetType() != modele.GetType()) {
                        throw new Exception("Details manquants pour un acte de type " + type.getNom());
                    }
                    // type determine par les donnees (demenagement interne / externe) : prix et commune suivent
                    string code = detail.codeTypeAdapte(acte, c);
                    if (!vide(code) && !code.Equals(type.getCode())) {
                        TypeActe adapte = TypeActe.chargerParCode(code, c);
                        ActeDetail modeleAdapte = adapte.creerDetail();
                        if (modeleAdapte == null || modeleAdapte.GetType() != detail.GetType()) throw new Exception("Type d acte " + code + " incompatible");
                        acte.setId_type_acte(adapte.getId());
                        type = adapte;
                    }
                    if (detail.creeTitulaire()) {
                        if (nouvellePersonne == null) throw new Exception("Saisissez la personne creee par cet acte");
                        nouvellePersonne.setId(null);
                        nouvellePersonne.setId_logement(null);   // installee a la validation
                        nouvellePersonne.setDate_deces(null);
                        detail.preparerNouvellePersonne(nouvellePersonne, acte, c);
                        nouvellePersonne.createObject(u, c);
                        acte.setId_titulaire(nouvellePersonne.getId());
                    }
                    detail.preparer(acte, c);
                } else {
                    detail = null;
                }
                acte.preparer(detail, c);
                acte.controlerActe(c);   // regles generales d'abord (messages les plus parlants)
                if (detail != null) detail.controlerDetail(acte, c);
                acte.createObject(u, c);   // controler : regles generales + numero du registre
                if (detail != null) {
                    detail.setId_acte(acte.getId());
                    detail.createObject(u, c);
                    detail.apresCreation(acte, u, c);   // actes rattaches (ex. demenagement du mariage)
                }
                if (estOuvert) c.commit();
                return acte;
            } catch (Exception) {
                if (estOuvert && c != null) c.rollback();
                throw;
            } finally {
                if (estOuvert && c != null) c.close();
            }
        }

        // age minimum du demandeur (personne qui prend et paie l'acte)
        public static int MAJORITE_DEMANDEUR = 18;

        // filtre SQL des demandeurs proposes a la saisie : vivants et majeurs (date de naissance inconnue : propose)
        public static string filtreDemandeur() {
            return " and date_deces is null and (date_naissance is null or date_naissance <= add_months(trunc(sysdate), -" + (12 * MAJORITE_DEMANDEUR) + "))";
        }

        // valeurs par defaut et calculees (apres detail.preparer)
        public virtual void preparer(ActeDetail detail, Connection c) {
            TypeActe type = getTypeActe(c);
            if (date_acte == null) date_acte = Utilitaire.dateDuJourSql();
            if (vide(id_demandeur)) id_demandeur = id_titulaire;
            lierActeRequis(type, c);
            id_commune = determinerCommune(detail, c);
            id_fokontany = determinerFokontany(detail, c);
            annee_registre = date_acte.toLocalDate().getYear();
            if (vide(id)) montant = type.getPrix();
        }

        // Commune qui delivre l'acte (jamais saisie) :
        //   1. regle du type (detail.communeDelivrance : naissance -> mere, mariage -> epoux residant, demenagement -> depart...)
        //   2. commune de l'acte lie (bulletin -> commune de l'acte de naissance)
        //   3. commune de residence du titulaire, sinon du demandeur
        public virtual string determinerCommune(ActeDetail detail, Connection c) {
            string commune = detail == null ? null : detail.communeDelivrance(this, c);
            if (vide(commune) && !vide(id_acte_lie)) commune = charger(id_acte_lie, c).getId_commune();
            if (vide(commune)) commune = ActeDetail.communeDe(id_titulaire, c);
            if (vide(commune)) commune = ActeDetail.communeDe(id_demandeur, c);
            if (vide(commune)) throw new Exception("Commune introuvable : ni le titulaire ni le demandeur n habitent un logement enregistre");
            return commune;
        }

        // Fokontany de l'acte (jamais saisi) : celui du logement concerne par l'acte (detail.logementConcerne :
        // naissance -> logement de la mere, mariage -> foyer, demenagement -> depart...), sinon du logement du titulaire
        // puis du demandeur ; seulement s'il est dans la commune de l'acte (null = hors fokontany).
        public virtual string determinerFokontany(ActeDetail detail, Connection c) {
            string[] logements = {
                detail == null ? null : detail.logementConcerne(this, c),
                Personne.charger(id_titulaire, c).getId_logement(),
                vide(id_demandeur) ? null : Personne.charger(id_demandeur, c).getId_logement(),
            };
            foreach (string l in logements) {
                if (vide(l)) continue;
                logement.LogementLib lib = logement.LogementLib.charger(l, c);
                if (lib.getId_commune().Equals(id_commune)) return lib.getId_fokontany();
            }
            return null;
        }

        // createObject -> controler (creation uniquement ; la preparation est faite par creer)
        public override void controler(Connection c) {
            controlerActe(c);
            if (numero_acte <= 0) numeroter(c);
        }

        // Filtre SQL des titulaires possibles d'un type (liste de la saisie) :
        // regle du detail (vivants...) + acte requis valide (bulletin : personnes avec un acte de naissance)
        public static string filtreTitulaire(TypeActe type) {
            ActeDetail modele = type.creerDetail();
            string filtre = modele == null ? "" : modele.filtreTitulaire();
            if (!vide(type.getId_type_requis())) {
                filtre += " and id in (select i.id_personne from acte_implication i, acte_civil r where r.id = i.id_acte and r.etat = 11"
                        + " and r.id_type_acte = '" + type.getId_type_requis() + "' and i.role in ('TITULAIRE', 'CONJOINT'))";
            }
            return filtre;
        }

        // acte requis : lie automatiquement au plus recent acte valide de ce type concernant le titulaire
        public virtual void lierActeRequis(TypeActe type, Connection c) {
            if (vide(type.getId_type_requis()) || !vide(id_acte_lie) || vide(id_titulaire)) return;
            ActeCivil[] trouves = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c, conditionRequis(type.getId_type_requis()) + " order by date_acte desc, id desc");
            if (trouves.Length > 0) id_acte_lie = trouves[0].getId();
        }

        private string conditionRequis(string idTypeRequis) {
            return " and etat = 11 and id_type_acte = '" + idTypeRequis + "'"
                    + " and id in (select id_acte from acte_implication where id_personne = '" + id_titulaire + "' and role in ('TITULAIRE', 'CONJOINT'))";
        }

        // regles communes a tous les actes (creation et validation)
        public virtual void controlerActe(Connection c) {
            TypeActe type = getTypeActe(c);
            if (vide(id) && type.getActif() != 1) throw new Exception("Le type " + type.getNom() + " n est plus delivre");
            if (vide(id_titulaire)) throw new Exception("Le titulaire (personne a qui appartient l acte) est obligatoire");
            if (vide(id_demandeur)) throw new Exception("Le demandeur (personne qui prend l acte) est obligatoire");
            if (vide(id_commune)) throw new Exception("La commune qui delivre l acte est obligatoire");
            Commune[] communes = (Commune[]) CGenUtil.rechercher(new Commune(), null, null, c, " and id = '" + id_commune + "'");
            if (communes.Length == 0) throw new Exception("Commune introuvable : " + id_commune);
            if (date_acte.toLocalDate().isAfter(LocalDate.now())) throw new Exception("La date de l acte ne peut pas etre dans le futur");

            Personne titulaire = Personne.charger(id_titulaire, c);
            Personne demandeur = Personne.charger(id_demandeur, c);
            if (demandeur.estDecede()) throw new Exception("Le demandeur " + demandeur.getNom() + " est decede");
            ActeDetail modele = type.creerDetail();
            // le demandeur (qui prend et paie l'acte) est majeur ; un mineur passe par un parent ou un tuteur
            int ageDemandeur = demandeur.getAge(date_acte);
            if (ageDemandeur >= 0 && ageDemandeur < MAJORITE_DEMANDEUR && (modele == null || !modele.accepteDemandeurMineur())) {
                throw new Exception(demandeur.getNom() + " " + demandeur.getPrenom() + " a " + ageDemandeur + " ans : un mineur ne peut pas demander un acte"
                        + (id_demandeur.Equals(id_titulaire) ? ", choisissez le demandeur (parent ou tuteur)" : ""));
            }
            if (titulaire.estDecede() && modele != null && !modele.accepteTitulaireDecede()) {
                throw new Exception(titulaire.getNom() + " " + titulaire.getPrenom() + " est decede(e) : un acte " + type.getNom() + " est impossible");
            }
            controlerActeRequis(type, c);
        }

        // type d'acte prerequis : un acte valide de ce type doit concerner le titulaire (lie automatiquement)
        public virtual void controlerActeRequis(TypeActe type, Connection c) {
            if (vide(type.getId_type_requis())) {
                if (!vide(id_acte_lie)) charger(id_acte_lie, c);
                return;
            }
            TypeActe requis = TypeActe.charger(type.getId_type_requis(), c);
            if (vide(id_acte_lie)) throw new Exception("Un " + type.getNom() + " exige un " + requis.getNom() + " valide concernant le titulaire");
            ActeCivil[] lie = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c, conditionRequis(requis.getId()) + " and id = '" + id_acte_lie + "'");
            if (lie.Length == 0) throw new Exception("L acte lie " + id_acte_lie + " n est pas un " + requis.getNom() + " valide du titulaire");
        }

        // numero suivant dans le registre (commune, type, annee)
        public virtual void numeroter(Connection c) {
            string registre = " and id_commune = '" + id_commune + "' and id_type_acte = '" + id_type_acte + "' and annee_registre = " + annee_registre;
            ActeCivil[] dernier = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c,
                    registre + " and numero_acte = (select max(numero_acte) from acte_civil where 1 = 1" + registre + ")");
            numero_acte = dernier.Length == 0 ? 1 : dernier[0].getNumero_acte() + 1;
        }

        // ================= ACTES RATTACHES =================

        // actes rattaches a celui-ci (non annules), payes et valides avec lui
        public virtual ActeCivil[] actesRattaches(Connection c) { return actesRattaches(false, c); }

        // tous = y compris les annules (suppression)
        public virtual ActeCivil[] actesRattaches(bool tous, Connection c) {
            if (vide(id)) return new ActeCivil[0];
            return (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c, (tous ? "" : " and etat > 0") + " and id_acte_principal = '" + id + "'");
        }

        // total a payer : l'acte + ses actes rattaches non annules
        public virtual double montantTotal(Connection c) {
            double total = montant;
            foreach (ActeCivil r in actesRattaches(c)) total += r.getMontant();
            return total;
        }

        // acte principal en cours de traitement (validation, annulation, suppression) dans ce thread :
        // ses actes rattaches suivent ; un acte rattache ne se traite jamais seul
        [ThreadStatic] private static string principalEnCours;

        private void controlerRattache(string action) {
            if (vide(id_acte_principal) || id_acte_principal.Equals(principalEnCours)) return;
            throw new Exception("Cet acte est rattache a l acte " + id_acte_principal + " : il est " + action + " avec lui");
        }

        private void traiterRattaches(Connection c, Action<ActeCivil> action) { traiterRattaches(false, c, action); }

        private void traiterRattaches(bool tous, Connection c, Action<ActeCivil> action) {
            string avant = principalEnCours;
            principalEnCours = id;
            try {
                foreach (ActeCivil r in actesRattaches(tous, c)) action(r);
            } finally {
                principalEnCours = avant;
            }
        }

        // ================= VALIDATION (paiement) =================

        // appele par le framework sur l'acte relu en base (apresTarif acte=valider).
        // Les actes rattaches (non encore valides) sont payes et valides avec lui, avant ses propres effets.
        public override object validerObject(string u, Connection c) {
            if (getEtat() == ConstanteEtat.getEtatAnnuler()) throw new Exception("Acte annule : il ne peut plus etre valide");
            if (estValide()) throw new Exception("Acte deja valide");
            controlerRattache("paye et valide");
            controlerActe(c);
            ActeDetail detail = chargerDetail(c);
            if (getTypeActe(c).creerDetail() != null && detail == null) throw new Exception("Details de l acte introuvables");
            if (detail != null) detail.controlerDetail(this, c);
            traiterRattaches(c, r => { if (!r.estValide()) r.validerObject(u, c); });
            if (detail != null) detail.appliquer(this, u, c);
            historiser(u, c);
            return base.validerObject(u, c);
        }

        // Tout acte valide figure dans les mouvements de son titulaire (certificat de residence, legalisation, CIN...),
        // a la date de l acte. Rien de plus si le detail a deja historise le titulaire (naissance, mariage, demenagement...).
        protected virtual void historiser(string u, Connection c) {
            object[] deja = CGenUtil.rechercher(new Mouvement(), null, null, c,
                    " and id_acte = '" + id + "' and id_personne = '" + id_titulaire + "'");
            if (deja != null && deja.Length > 0) return;
            TypeActe type = getTypeActe(c);
            Mouvement.enregistrer(id_titulaire, type.getCode(), date_acte, null, null, id, type.getNom(), u, c);
        }

        // ================= ANNULATION / SUPPRESSION =================

        // un acte valide (paye, inscrit au registre) ne s'annule pas : on porte une mention
        public override void controleAnnuler(Connection c) {
            if (estValide()) throw new Exception("Un acte valide ne peut pas etre annule");
            if (getEtat() == ConstanteEtat.getEtatAnnuler()) throw new Exception("Acte deja annule");
            ActeDetail modele = getTypeActe(c).creerDetail();
            if (modele != null && modele.creeTitulaire()) {
                throw new Exception("Cet acte a cree la personne : supprimez-le plutot (la personne sera supprimee avec lui)");
            }
        }

        // autre chemin d'annulation du framework (ClassEtat.annulerObject)
        public override void controleAnnule(Connection c) {
            controleAnnuler(c);
        }

        // annulation (UserEJBBean.annulerObject -> annuler) : les actes rattaches sont annules avec lui
        public override int annuler(string user, Connection c) {
            controlerRattache("annule");
            traiterRattaches(c, r => r.annuler(user, c));
            return base.annuler(user, c);
        }

        public override object annulerObject(string u, Connection c) {
            controlerRattache("annule");
            traiterRattaches(c, r => r.annulerObject(u, c));
            return base.annulerObject(u, c);
        }

        public override void controlerDelete(Connection c) {
            if (estValide()) throw new Exception("Un acte valide ne peut pas etre supprime");
            controlerRattache("supprime");
            ActeCivil[] dependants = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c, " and id_acte_lie = '" + id + "'");
            if (dependants.Length > 0) throw new Exception("D autres actes font reference a cet acte (" + dependants[0].getId() + ")");
        }

        // suppression d'un acte non valide : detail et participants d'abord, dans la meme transaction
        public override int deleteToTableWithHisto(string refUser, Connection con) {
            controlerDelete(con);
            traiterRattaches(true, con, r => r.deleteToTableWithHisto(refUser, con));   // supprimes avec lui
            ActeDetail detail = chargerDetail(con);
            string[] tables = detail == null ? new string[] { "ACTE_PERSONNE", "MENTION_MARGINALE" }
                    : new string[] { "ACTE_PERSONNE", "MENTION_MARGINALE", detail.getNomTable() };
            foreach (string table in tables) {
                using (PreparedStatement ps = con.prepareStatement("DELETE FROM " + table + " WHERE ID_ACTE = ?")) {
                    ps.setString(1, id);
                    ps.executeUpdate();
                }
            }
            int r = base.deleteToTableWithHisto(refUser, con);
            // acte qui avait cree son titulaire (naissance, arrivee non validees) : la personne disparait avec lui
            if (detail != null && detail.creeTitulaire()) {
                ActeCivil[] autres = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, con,
                        " and id in (select id_acte from acte_implication where id_personne = '" + id_titulaire + "')");
                if (autres.Length == 0) {
                    using (PreparedStatement ps = con.prepareStatement("DELETE FROM PERSONNE WHERE ID = ?")) {
                        ps.setString(1, id_titulaire);
                        ps.executeUpdate();
                    }
                }
            }
            return r;
        }

        public override void construirePK(Connection c) {
            this.preparePk("ACT", "getseq_acte_civil");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }

        public override string getValColLibelle() { return id + " - " + getNumeroRegistre(); }
    }
}
