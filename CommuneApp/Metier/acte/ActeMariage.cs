using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using Personne = personne.Personne;
using LogementLib = logement.LogementLib;
using Mouvement = mouvement.Mouvement;

namespace acte
{
    // Detail d'un acte de mariage (table ACTE_MARIAGE). Titulaire = un epoux, id_conjoint = l'autre.
    // Commune : celle ou reside le titulaire (sinon le conjoint).
    // epoux_rejoint : 'TITULAIRE' (le titulaire rejoint le conjoint) ou 'CONJOINT' (le conjoint rejoint le titulaire) ;
    //   foyer (id_logement_foyer) = logement de l'epoux qui reste.
    // Regles : un homme et une femme, un des epoux au moins reside dans la commune, epoux vivants, majeurs,
    // aucun des deux deja marie (mariage valide non dissous par divorce ou deces).
    // Creation : si l'epoux qui rejoint habite un autre logement, un acte de DEMENAGEMENT_INTERNE (meme commune)
    //   ou DEMENAGEMENT_EXTERNE (autre commune) est cree, RATTACHE au mariage (id_acte_principal) :
    //   total a payer = prix du mariage + prix du demenagement.
    // Validation : le demenagement rattache est valide d'abord (l'epoux emmenage au foyer), l'epoux sans logement
    //   est installe au foyer ; mouvement MARIAGE pour chacun, mention en marge de leurs actes de naissance.
    public class ActeMariage : ActeDetail
    {
        public static int MAJORITE = 18;
        public const string TITULAIRE = "TITULAIRE";
        public const string CONJOINT = "CONJOINT";

        private string id_conjoint;
        private Date date_celebration;
        private string lieu_celebration;
        private string regime_matrimonial;
        private string id_logement_foyer;
        private string epoux_rejoint;

        public virtual string getEpoux_rejoint() { return epoux_rejoint; }
        public virtual void setEpoux_rejoint(string epoux_rejoint) { this.epoux_rejoint = epoux_rejoint; }

        // epoux qui rejoint l'autre (demenage) et epoux qui reste (son logement = foyer)
        public virtual string idQuiRejoint(ActeCivil acte) { return TITULAIRE.Equals(epoux_rejoint) ? acte.getId_titulaire() : id_conjoint; }
        public virtual string idQuiReste(ActeCivil acte) { return TITULAIRE.Equals(epoux_rejoint) ? id_conjoint : acte.getId_titulaire(); }

        public virtual string getId_logement_foyer() { return id_logement_foyer; }
        public virtual void setId_logement_foyer(string id_logement_foyer) { this.id_logement_foyer = id_logement_foyer; }

        // commune de residence du titulaire, sinon du conjoint
        public override string communeDelivrance(ActeCivil acte, Connection c) {
            string commune = communeDe(acte.getId_titulaire(), c);
            return vide(commune) ? communeDe(id_conjoint, c) : commune;
        }

        public ActeMariage() {
            this.setNomTable("ACTE_MARIAGE");
        }

        public virtual string getId_conjoint() { return id_conjoint; }
        public virtual void setId_conjoint(string id_conjoint) { this.id_conjoint = id_conjoint; }

        public virtual Date getDate_celebration() { return date_celebration; }
        public virtual void setDate_celebration(Date date_celebration) { this.date_celebration = date_celebration; }

        public virtual string getLieu_celebration() { return lieu_celebration; }
        public virtual void setLieu_celebration(string lieu_celebration) { this.lieu_celebration = lieu_celebration; }

        public virtual string getRegime_matrimonial() { return regime_matrimonial; }
        public virtual void setRegime_matrimonial(string regime_matrimonial) { this.regime_matrimonial = regime_matrimonial; }

        // acte de mariage valide, non dissous (divorce valide ou deces d'un epoux), d'une personne ; null si aucun
        public static ActeCivil mariageEnCours(string idPersonne, Connection c) {
            ActeCivil[] m = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c,
                    " and etat = 11 and " + TypeActe.conditionCode("MARIAGE")
                    + " and (id_titulaire = '" + idPersonne + "' or id in (select id_acte from acte_mariage where id_conjoint = '" + idPersonne + "'))"
                    + " and id not in (select d.id_acte_lie from acte_civil d where d.etat = 11 and d.id_acte_lie is not null and d."
                    + TypeActe.conditionCode("DIVORCE").trim() + ")"
                    + " and not exists (select 1 from acte_mariage am, personne x where am.id_acte = acte_civil.id"
                    + " and x.id in (acte_civil.id_titulaire, am.id_conjoint) and x.date_deces is not null)"
                    + " order by date_acte desc");
            return m.Length > 0 ? m[0] : null;
        }

        // Historique matrimonial d'une personne (mariages payes, du plus ancien au plus recent) :
        // lignes { id acte, n. registre, id conjoint, nom conjoint, date de celebration, fin du mariage, id acte de fin }
        //   fin : "En cours", "Divorce le JJ/MM/AAAA", "Deces de X le JJ/MM/AAAA"
        public static string[][] historique(string idPersonne, Connection c) {
            ActeCivil[] mariages = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c,
                    " and etat = 11 and " + TypeActe.conditionCode("MARIAGE")
                    + " and (id_titulaire = '" + idPersonne + "' or id in (select id_acte from acte_mariage where id_conjoint = '" + idPersonne + "'))"
                    + " order by date_acte, id");
            System.Collections.Generic.List<string[]> lignes = new System.Collections.Generic.List<string[]>();
            foreach (ActeCivil m in mariages) {
                ActeMariage d = (ActeMariage) m.chargerDetail(c);
                Personne conjoint = Personne.charger(conjointDe(m, idPersonne, c), c);
                Personne moi = Personne.charger(idPersonne, c);
                string fin = "En cours", idFin = "";
                ActeCivil[] divorces = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c,
                        " and etat = 11 and " + TypeActe.conditionCode("DIVORCE") + " and id_acte_lie = '" + m.getId() + "'");
                if (divorces.Length > 0) {
                    ActeJugement j = (ActeJugement) divorces[0].chargerDetail(c);
                    fin = "Divorce le " + date(j == null ? divorces[0].getDate_acte() : j.getDate_decision());
                    idFin = divorces[0].getId();
                } else if (conjoint.estDecede()) {
                    fin = "Deces de " + conjoint.getNom() + " " + conjoint.getPrenom() + " le " + date(conjoint.getDate_deces());
                } else if (moi.estDecede()) {
                    fin = "Deces le " + date(moi.getDate_deces());
                }
                lignes.Add(new string[] { m.getId(), m.getNumeroRegistre(), conjoint.getId(), conjoint.getNom() + " " + conjoint.getPrenom(),
                        date(d == null ? m.getDate_acte() : d.getDate_celebration()), fin, idFin });
            }
            return lignes.ToArray();
        }

        // situation matrimoniale d'apres le dernier mariage : Celibataire, Marie(e), Divorce(e), Veuf / Veuve
        public static string situation(string idPersonne, Connection c) {
            Personne p = Personne.charger(idPersonne, c);
            string[][] h = historique(idPersonne, c);
            bool f = "F".Equals(p.getSexe());
            if (h.Length == 0) return f ? "Celibataire" : "Celibataire";
            string fin = h[h.Length - 1][5];
            if (fin.StartsWith("En cours")) return f ? "Mariee" : "Marie";
            if (fin.StartsWith("Divorce")) return f ? "Divorcee" : "Divorce";
            if (fin.StartsWith("Deces de ")) return f ? "Veuve" : "Veuf";
            return f ? "Mariee" : "Marie";
        }

        // l'autre epoux d'un acte de mariage
        public static string conjointDe(ActeCivil mariage, string idPersonne, Connection c) {
            ActeMariage[] d = (ActeMariage[]) CGenUtil.rechercher(new ActeMariage(), null, null, c, " and id_acte = '" + mariage.getId() + "'");
            if (d.Length == 0) throw new Exception("Details du mariage " + mariage.getId() + " introuvables");
            return mariage.getId_titulaire().Equals(idPersonne) ? d[0].getId_conjoint() : mariage.getId_titulaire();
        }

        public override void preparer(ActeCivil acte, Connection c) {
            if (date_celebration == null) date_celebration = acte.getDate_acte();
            if (vide(acte.getId_demandeur())) acte.setId_demandeur(acte.getId_titulaire());   // demandeur : un des epoux
            if (vide(id_conjoint) || vide(acte.getId_titulaire())) return;
            // choix non fait : celui qui n'a pas de logement rejoint l'autre, sinon le conjoint rejoint le titulaire
            if (vide(epoux_rejoint)) {
                epoux_rejoint = vide(Personne.charger(acte.getId_titulaire(), c).getId_logement()) ? TITULAIRE : CONJOINT;
            }
            // foyer : logement actuel de l'epoux qui reste
            string l = Personne.charger(idQuiReste(acte), c).getId_logement();
            id_logement_foyer = vide(l) ? null : l;
        }

        public override void controlerDetail(ActeCivil acte, Connection c) {
            if (date_celebration == null) throw new Exception("La date de celebration est obligatoire");
            controlerPasFutur(date_celebration, "de celebration");
            // Madagascar (loi 2007-022) : le mariage civil est celebre a la mairie et l'acte dresse sur-le-champ
            // (date de celebration = date de l'acte, valeur par defaut) ; une date anterieure = enregistrement
            // d'un mariage traditionnel deja celebre. Jamais apres l'acte.
            if (date_celebration.toLocalDate().isAfter(acte.getDate_acte().toLocalDate())) {
                throw new Exception("La celebration ne peut pas etre apres la date de l acte : l acte est dresse le jour de la celebration");
            }
            if (vide(id_conjoint)) throw new Exception("Le conjoint est obligatoire");
            if (id_conjoint.Equals(acte.getId_titulaire())) throw new Exception("Les deux epoux doivent etre deux personnes differentes");
            // le demandeur est l'un des deux epoux (pas de tiers)
            if (!acte.getId_titulaire().Equals(acte.getId_demandeur()) && !id_conjoint.Equals(acte.getId_demandeur())) {
                throw new Exception("Le demandeur d un acte de mariage est l un des deux epoux (pas de tiers)");
            }
            Personne epoux1 = Personne.charger(acte.getId_titulaire(), c);
            Personne epoux2 = Personne.charger(id_conjoint, c);
            // un homme et une femme (Madagascar, loi 2007-022)
            string sexes = epoux1.getSexe() + "/" + epoux2.getSexe();
            if (!sexes.Equals("M/F") && !sexes.Equals("F/M")) {
                throw new Exception("Le mariage unit un homme et une femme : " + epoux1.getNom() + " " + epoux1.getPrenom() + " (" + (epoux1.getSexe() ?? "sexe inconnu")
                        + ") et " + epoux2.getNom() + " " + epoux2.getPrenom() + " (" + (epoux2.getSexe() ?? "sexe inconnu") + ")");
            }
            foreach (Personne p in new Personne[] { epoux1, epoux2 }) {
                if (p.estDecede()) throw new Exception(p.getNom() + " " + p.getPrenom() + " est decede(e)");
                int age = p.getAge(date_celebration);
                if (age >= 0 && age < MAJORITE) throw new Exception(p.getNom() + " " + p.getPrenom() + " a " + age + " ans : il faut " + MAJORITE + " ans pour se marier");
                ActeCivil enCours = mariageEnCours(p.getId(), c);
                if (enCours != null && !enCours.getId().Equals(acte.getId())) {
                    throw new Exception(p.getNom() + " " + p.getPrenom() + " est deja marie(e) (acte " + enCours.getId() + ")");
                }
            }
            // contrainte : un des epoux au moins reside dans la commune qui celebre le mariage
            if (!resideDans(epoux1, acte.getId_commune(), c) && !resideDans(epoux2, acte.getId_commune(), c)) {
                throw new Exception("Au moins un des epoux doit resider dans la commune qui celebre le mariage");
            }
            // qui rejoint qui : le foyer est le logement actuel de l'epoux qui reste
            if (!TITULAIRE.Equals(epoux_rejoint) && !CONJOINT.Equals(epoux_rejoint)) {
                throw new Exception("Choisissez l epoux qui rejoint l autre");
            }
            Personne reste = TITULAIRE.Equals(epoux_rejoint) ? epoux2 : epoux1;
            Personne rejoint = TITULAIRE.Equals(epoux_rejoint) ? epoux1 : epoux2;
            if (vide(reste.getId_logement())) {
                throw new Exception(reste.getNom() + " " + reste.getPrenom() + " n a pas de logement enregistre : c est a lui ou elle de rejoindre "
                        + rejoint.getNom() + " " + rejoint.getPrenom());
            }
            if (vide(id_logement_foyer) || !id_logement_foyer.Equals(reste.getId_logement())) {
                throw new Exception("Le foyer doit etre le logement actuel de " + reste.getNom() + " " + reste.getPrenom()
                        + " : supprimez cet acte et refaites-le");
            }
            // un seul mariage en attente pour le meme couple
            ActeCivil[] enAttente = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c,
                    " and etat = 1 and " + TypeActe.conditionCode("MARIAGE")
                    + " and id in (select id_acte from acte_mariage where id_conjoint in ('" + epoux1.getId() + "', '" + epoux2.getId() + "'))"
                    + " and id_titulaire in ('" + epoux1.getId() + "', '" + epoux2.getId() + "')"
                    + (vide(acte.getId()) ? "" : " and id <> '" + acte.getId() + "'"));
            if (enAttente.Length > 0) throw new Exception("Un acte de mariage de ce couple attend deja sa validation (" + enAttente[0].getId() + ")");
        }

        private static bool resideDans(Personne p, string idCommune, Connection c) {
            if (vide(p.getId_logement())) return false;
            return LogementLib.charger(p.getId_logement(), c).getId_commune().Equals(idCommune);
        }

        // Demenagement de l'epoux qui rejoint l'autre, rattache au mariage (paye et valide avec lui).
        // Aucun si les epoux habitent deja le meme logement, ou si l'epoux qui rejoint n'a pas de logement enregistre
        // (venu d'une commune hors registre : simplement installe au foyer a la validation).
        public override void apresCreation(ActeCivil acte, string u, Connection c) {
            Personne rejoint = Personne.charger(idQuiRejoint(acte), c);
            if (vide(rejoint.getId_logement()) || rejoint.getId_logement().Equals(id_logement_foyer)) return;
            bool interne = LogementLib.charger(rejoint.getId_logement(), c).getId_commune()
                    .Equals(LogementLib.charger(id_logement_foyer, c).getId_commune());
            Personne reste = Personne.charger(idQuiReste(acte), c);
            ActeCivil dem = new ActeCivil();
            dem.setId_type_acte(TypeActe.chargerParCode(interne ? "DEMENAGEMENT_INTERNE" : "DEMENAGEMENT_EXTERNE", c).getId());
            dem.setId_titulaire(rejoint.getId());
            dem.setId_demandeur(acte.getId_demandeur());
            dem.setDate_acte(acte.getDate_acte());
            dem.setId_acte_principal(acte.getId());
            dem.setObservation("Rejoint " + reste.getNom() + " " + reste.getPrenom() + " au foyer conjugal (mariage n. " + acte.getNumeroRegistre() + ")");
            ActeDemenagement detail = new ActeDemenagement();
            detail.setId_logement_arrivee(id_logement_foyer);
            detail.setDate_demenagement(date_celebration);
            ActeCivil.creer(dem, detail, u, c);
        }

        // montant du demenagement que le mariage entrainerait (0 si aucun) : information de saisie
        public static double prixDemenagement(Personne rejoint, Personne reste, Connection c) {
            if (vide(rejoint.getId_logement()) || vide(reste.getId_logement()) || rejoint.getId_logement().Equals(reste.getId_logement())) return 0;
            bool interne = LogementLib.charger(rejoint.getId_logement(), c).getId_commune().Equals(LogementLib.charger(reste.getId_logement(), c).getId_commune());
            return TypeActe.chargerParCode(interne ? "DEMENAGEMENT_INTERNE" : "DEMENAGEMENT_EXTERNE", c).getPrix();
        }

        public override void appliquer(ActeCivil acte, string u, Connection c) {
            // le demenagement rattache a deja ete valide (ActeCivil.validerObject) : l'epoux qui rejoint est au foyer
            Personne rejoint = Personne.charger(idQuiRejoint(acte), c);
            Personne reste = Personne.charger(idQuiReste(acte), c);
            if (!id_logement_foyer.Equals(rejoint.getId_logement())) {
                // epoux sans logement enregistre (ou mariage cree avant les demenagements rattaches) : installe au foyer
                string ancien = rejoint.getId_logement();
                rejoint.setId_logement(id_logement_foyer);
                rejoint.updateObject(u, c);
                Mouvement.enregistrer(rejoint.getId(), vide(ancien) ? "ARRIVEE" : "DEMENAGEMENT_EXTERNE", date_celebration, ancien,
                        id_logement_foyer, acte.getId(), "Installation au foyer conjugal (mariage avec " + reste.getNom() + " " + reste.getPrenom() + ")", u, c);
            }
            Personne epoux1 = Personne.charger(acte.getId_titulaire(), c);
            Personne epoux2 = Personne.charger(id_conjoint, c);
            foreach (Personne[] couple in new Personne[][] { new Personne[] { epoux1, epoux2 }, new Personne[] { epoux2, epoux1 } }) {
                string avec = couple[1].getNom() + " " + couple[1].getPrenom();
                Mouvement.enregistrer(couple[0].getId(), "MARIAGE", date_celebration, null, null, acte.getId(), "Mariage avec " + avec, u, c);
                mentionSurNaissance(couple[0].getId(), acte,
                        "Marie(e) le " + date(date_celebration) + " avec " + avec + ". Acte de mariage n. " + acte.getNumeroRegistre(), u, c);
            }
        }

        // comparution des epoux devant l'officier, consentement, prononce du mariage, foyer, temoins
        public override string[] redaction(ActeCivil acte, Connection c) {
            Personne t = Personne.charger(acte.getId_titulaire(), c), cj = Personne.charger(id_conjoint, c);
            Personne epoux = feminin(t) ? cj : t, epouse = feminin(t) ? t : cj;
            bool traditionnel = date_celebration != null && date_celebration.toLocalDate().isBefore(acte.getDate_acte().toLocalDate());
            System.Collections.Generic.List<string> p = new System.Collections.Generic.List<string>();
            if (traditionnel) {
                p.Add("Le " + dateEnLettres(acte.getDate_acte()) + ", devant " + nous(acte, c) + ", a \u00e9t\u00e9 enregistr\u00e9 le mariage c\u00e9l\u00e9br\u00e9 selon les coutumes le "
                        + dateEnLettres(date_celebration) + (vide(lieu_celebration) ? "" : " \u00e0 " + lieu_celebration) + ", entre :");
            } else {
                p.Add("Le " + dateEnLettres(date_celebration) + ", " + (vide(lieu_celebration) ? "en la maison commune" : "\u00e0 " + lieu_celebration)
                        + ", devant " + nous(acte, c) + ", ont comparu publiquement :");
            }
            string f1 = filiation(epoux.getId(), c), f2 = filiation(epouse.getId(), c);
            p.Add(identite(epoux.getId(), c) + (f1.Length == 0 ? "" : ", " + f1) + ",");
            p.Add("et " + identite(epouse.getId(), c) + (f2.Length == 0 ? "" : ", " + f2) + ".");
            p.Add(traditionnel
                    ? "Les \u00e9poux ont confirm\u00e9 devant Nous leur consentement mutuel et Nous avons d\u00e9clar\u00e9, au nom de la loi, que leur union produit les effets du mariage civil."
                    : "Lesquels ont d\u00e9clar\u00e9 l\u2019un apr\u00e8s l\u2019autre vouloir se prendre pour \u00e9poux, et Nous avons prononc\u00e9, au nom de la loi, qu\u2019ils sont unis par le mariage.");
            if (!vide(regime_matrimonial)) p.Add("R\u00e9gime matrimonial : " + regime_matrimonial + ".");
            if (!vide(id_logement_foyer) && !vide(epoux_rejoint)) {
                Personne rejoint = Personne.charger(idQuiRejoint(acte), c), reste = Personne.charger(idQuiReste(acte), c);
                p.Add("Les \u00e9poux fixent leur r\u00e9sidence conjugale " + domicile(id_logement_foyer, c) + ", o\u00f9 " + nomActe(rejoint)
                        + " rejoint " + nomActe(reste) + ".");
            }
            ActePersonne[] temoins = vide(acte.getId()) ? new ActePersonne[0] : ActePersonne.duRole(acte.getId(), "TEMOIN", c);
            if (temoins.Length > 0) {
                string liste = "";
                foreach (ActePersonne tm in temoins) liste += (liste.Length == 0 ? "" : " ; ") + identite(tm.getId_personne(), c);
                p.Add("En pr\u00e9sence de " + liste + ", t\u00e9moin" + (temoins.Length > 1 ? "s" : "") + ".");
            }
            p.Add("Dress\u00e9 le " + dateEnLettres(acte.getDate_acte()) + ", lecture faite, les \u00e9poux" + (temoins.Length > 0 ? " et les t\u00e9moins" : "")
                    + " ont sign\u00e9 avec Nous.");
            return p.ToArray();
        }

        public override string logementConcerne(ActeCivil acte, Connection c) { return id_logement_foyer; }

        public override string[][] getLignes(Connection c) {
            return new string[][] {
                new string[] { "Conjoint", nomPersonne(id_conjoint, c) },
                new string[] { "Date de celebration", date(date_celebration) },
                new string[] { "Lieu de celebration", lieu_celebration },
                new string[] { "Regime matrimonial", regime_matrimonial },
                new string[] { "Epoux qui rejoint l autre", vide(epoux_rejoint) ? "" : (CONJOINT.Equals(epoux_rejoint) ? "Le conjoint rejoint le titulaire" : "Le titulaire rejoint le conjoint") },
                new string[] { "Foyer conjugal", vide(id_logement_foyer) ? "" : LogementLib.charger(id_logement_foyer, c).getLibelle_complet() },
            };
        }
    }
}
