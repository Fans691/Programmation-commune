using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using Personne = personne.Personne;
using LogementLib = logement.LogementLib;
using Mouvement = mouvement.Mouvement;

namespace acte
{
    // Detail d'un acte de naissance (table ACTE_NAISSANCE).
    // L'acte CREE l'enfant (nom, prenom, sexe saisis avec l'acte ; date et lieu de naissance repris du detail).
    // Regles : pere et mere FACULTATIFS (parent inconnu, absent ou decede) ; un parent declare est de bon sexe,
    //          ne avant l'enfant ; mere decedee : au plus tot le jour de la naissance ; pere decede : au plus
    //          300 jours avant (enfant posthume). Les deux parents declares : MARIES ensemble (acte de mariage
    //          valide celebre au plus tard le jour de la naissance). Enfant de sexe connu.
    // Declarant (demandeur) : par defaut le pere, sinon la mere ; obligatoire si aucun parent n'est declare.
    // Logement de l'enfant (et commune qui delivre) : celui de la mere, sinon du pere, sinon du declarant.
    // Validation : l'enfant entre dans ce logement, mouvement NAISSANCE.
    public class ActeNaissance : ActeDetail
    {
        // regle « parents maries » ; false pour accepter les enfants de parents non maries
        public static bool PARENTS_MARIES_OBLIGATOIRE = true;

        private Date date_naissance;
        private string heure_naissance;
        private string lieu_naissance;
        private string id_pere;
        private string id_mere;

        public ActeNaissance() {
            this.setNomTable("ACTE_NAISSANCE");
        }

        public virtual Date getDate_naissance() { return date_naissance; }
        public virtual void setDate_naissance(Date date_naissance) { this.date_naissance = date_naissance; }

        public virtual string getHeure_naissance() { return heure_naissance; }
        public virtual void setHeure_naissance(string heure_naissance) { this.heure_naissance = heure_naissance; }

        public virtual string getLieu_naissance() { return lieu_naissance; }
        public virtual void setLieu_naissance(string lieu_naissance) { this.lieu_naissance = lieu_naissance; }

        public virtual string getId_pere() { return id_pere; }
        public virtual void setId_pere(string id_pere) { this.id_pere = id_pere; }

        public virtual string getId_mere() { return id_mere; }
        public virtual void setId_mere(string id_mere) { this.id_mere = id_mere; }

        // l'enfant est cree par l'acte
        public override string[] champsNouvellePersonne() { return new string[] { "nom", "prenom", "sexe" }; }

        public override void preparerNouvellePersonne(Personne enfant, ActeCivil acte, Connection c) {
            if (vide(enfant.getNom())) throw new Exception("Le nom de l enfant est obligatoire");
            if (vide(enfant.getSexe())) throw new Exception("Le sexe de l enfant est obligatoire");
            if (date_naissance == null) throw new Exception("La date de naissance est obligatoire");
            enfant.setDate_naissance(date_naissance);
            enfant.setLieu_naissance(lieu_naissance);
            enfant.setNumero_cin(null);
            string parent = vide(id_pere) ? id_mere : id_pere;
            if (vide(enfant.getNationalite()) && !vide(parent)) enfant.setNationalite(Personne.charger(parent, c).getNationalite());
        }

        public override void preparer(ActeCivil acte, Connection c) {
            if (vide(id_pere)) id_pere = null;
            if (vide(id_mere)) id_mere = null;
            if (vide(acte.getId_demandeur())) acte.setId_demandeur(vide(id_pere) ? id_mere : id_pere);   // declarant
        }

        // declarant saisi (le demandeur vaut l'enfant lui-meme quand rien n'est choisi : ce n'est pas un declarant)
        private static bool aUnDeclarant(ActeCivil acte) {
            return !vide(acte.getId_demandeur()) && !acte.getId_demandeur().Equals(acte.getId_titulaire());
        }

        // un parent mineur peut declarer son enfant ; un autre declarant doit etre majeur (controlerDetail)
        public override bool accepteDemandeurMineur() { return true; }

        // logement de l'enfant : celui de la mere, sinon du pere, sinon du declarant
        public string logementEnfant(ActeCivil acte, Connection c) {
            foreach (string id in new string[] { id_mere, id_pere, acte.getId_demandeur() }) {
                if (vide(id)) continue;
                string l = Personne.charger(id, c).getId_logement();
                if (!vide(l)) return l;
            }
            return null;
        }

        // commune du logement de l'enfant
        public override string communeDelivrance(ActeCivil acte, Connection c) {
            if (vide(id_pere) && vide(id_mere) && !aUnDeclarant(acte)) throw new Exception("Aucun parent declare : le declarant est obligatoire");
            string l = logementEnfant(acte, c);
            if (vide(l)) throw new Exception("Aucun logement pour l enfant : ni les parents declares ni le declarant n habitent un logement enregistre");
            return LogementLib.charger(l, c).getId_commune();
        }

        public override void controlerDetail(ActeCivil acte, Connection c) {
            if (date_naissance == null) throw new Exception("La date de naissance est obligatoire");
            controlerPasFutur(date_naissance, "de naissance");
            if (date_naissance.toLocalDate().isAfter(acte.getDate_acte().toLocalDate())) throw new Exception("La naissance est apres la date de l acte");
            controlerHeure(heure_naissance, "de naissance");
            if (!aUnDeclarant(acte)) throw new Exception("Aucun parent declare : le declarant est obligatoire");
            if (!acte.getId_demandeur().Equals(id_pere) && !acte.getId_demandeur().Equals(id_mere)) {
                Personne declarant = Personne.charger(acte.getId_demandeur(), c);
                int age = declarant.getAge(acte.getDate_acte());
                if (age >= 0 && age < ActeCivil.MAJORITE_DEMANDEUR) {
                    throw new Exception("Le declarant " + declarant.getNom() + " " + declarant.getPrenom() + " a " + age + " ans : seul un parent mineur peut declarer, un autre declarant doit etre majeur");
                }
            }
            if (!vide(id_pere) && id_pere.Equals(id_mere)) throw new Exception("Le pere et la mere sont la meme personne");
            Personne enfant = Personne.charger(acte.getId_titulaire(), c);
            if (vide(enfant.getSexe())) throw new Exception("Le sexe de l enfant est obligatoire");
            Personne pere = vide(id_pere) ? null : controlerParent(enfant, id_pere, "M", "Le pere", c);
            Personne mere = vide(id_mere) ? null : controlerParent(enfant, id_mere, "F", "La mere", c);
            // parent decede : la mere au plus tot le jour de la naissance, le pere au plus 300 jours avant (enfant posthume)
            if (mere != null && mere.estDecede() && mere.getDate_deces().toLocalDate().isBefore(date_naissance.toLocalDate())) {
                throw new Exception("La mere " + mere.getNom() + " " + mere.getPrenom() + " est decedee le " + date(mere.getDate_deces()) + ", avant la naissance");
            }
            if (pere != null && pere.estDecede() && pere.getDate_deces().toLocalDate().plusDays(300).isBefore(date_naissance.toLocalDate())) {
                throw new Exception("Le pere " + pere.getNom() + " " + pere.getPrenom() + " est decede le " + date(pere.getDate_deces()) + ", plus de 300 jours avant la naissance");
            }
            if (vide(logementEnfant(acte, c))) {
                throw new Exception("Aucun logement pour l enfant : ni les parents declares ni le declarant n habitent un logement enregistre");
            }
            if (PARENTS_MARIES_OBLIGATOIRE && pere != null && mere != null && !sontMaries(pere.getId(), mere.getId(), date_naissance, c)) {
                throw new Exception(pere.getNom() + " " + pere.getPrenom() + " et " + mere.getNom() + " " + mere.getPrenom()
                        + " ne sont pas maries (acte de mariage valide avant la naissance)");
            }
            ActeCivil[] doublons = autresActes(acte, "NAISSANCE", enfant.getId(), c);
            if (doublons.Length > 0) throw new Exception(enfant.getNom() + " a deja un acte de naissance (" + doublons[0].getId() + ")");
        }

        private Personne controlerParent(Personne enfant, string idParent, string sexe, string quoi, Connection c) {
            if (idParent.Equals(enfant.getId())) throw new Exception(quoi + " ne peut pas etre l enfant lui-meme");
            Personne parent = Personne.charger(idParent, c);
            if (!sexe.Equals(parent.getSexe())) throw new Exception(quoi + " (" + parent.getNom() + " " + parent.getPrenom() + ") n est pas de sexe " + sexe);
            if (parent.getDate_naissance() != null && !parent.getDate_naissance().toLocalDate().isBefore(date_naissance.toLocalDate())) {
                throw new Exception(quoi + " (" + parent.getNom() + ") est ne(e) apres l enfant");
            }
            return parent;
        }

        // acte de mariage valide entre les deux personnes, celebre au plus tard a une date
        public static bool sontMaries(string idPersonne1, string idPersonne2, Date aLaDate, Connection c) {
            ActeCivil[] m = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c,
                    " and etat = 11 and " + TypeActe.conditionCode("MARIAGE")
                    + " and id in (select am.id_acte from acte_mariage am, acte_civil ac where ac.id = am.id_acte"
                    + " and ((ac.id_titulaire = '" + idPersonne1 + "' and am.id_conjoint = '" + idPersonne2 + "')"
                    + " or (ac.id_titulaire = '" + idPersonne2 + "' and am.id_conjoint = '" + idPersonne1 + "'))"
                    + (aLaDate == null ? "" : " and am.date_celebration <= TO_DATE('" + date(aLaDate) + "', 'DD/MM/YYYY')") + ")");
            return m.Length > 0;
        }

        public override void appliquer(ActeCivil acte, string u, Connection c) {
            Personne enfant = Personne.charger(acte.getId_titulaire(), c);
            enfant.setDate_naissance(date_naissance);
            if (!vide(lieu_naissance)) enfant.setLieu_naissance(lieu_naissance);
            string logement = logementEnfant(acte, c);
            enfant.setId_logement(logement);
            enfant.updateObject(u, c);
            Mouvement.enregistrer(enfant.getId(), "NAISSANCE", date_naissance, null, logement, acte.getId(),
                    "Naissance" + (vide(lieu_naissance) ? "" : " a " + lieu_naissance), u, c);
        }

        // « Le ..., a ..., est ne a ..., X, de sexe ..., fils de ... et de ... » puis « Dresse le ..., sur la declaration du pere... »
        public override string[] redaction(ActeCivil acte, Connection c) {
            Personne enfant = Personne.charger(acte.getId_titulaire(), c);
            string heure = heureEnLettres(heure_naissance);
            string declarant = acte.getId_demandeur().Equals(id_pere) ? "sur la d\u00e9claration du p\u00e8re"
                    : acte.getId_demandeur().Equals(id_mere) ? "sur la d\u00e9claration de la m\u00e8re"
                    : "sur la d\u00e9claration de " + identite(acte.getId_demandeur(), c) + ", d\u00e9clarant";
            return new string[] {
                "Le " + dateEnLettres(date_naissance) + (heure.Length == 0 ? "" : ", \u00e0 " + heure) + ", est " + accord(enfant, "n\u00e9", "n\u00e9e")
                    + (vide(lieu_naissance) ? "" : " \u00e0 " + lieu_naissance) + ", " + nomActe(enfant) + ", de sexe " + accord(enfant, "masculin", "f\u00e9minin")
                    + ", " + texteFiliation(enfant, id_pere, id_mere, true, c) + ".",
                clotureRegistre(acte, declarant + ", qui", c),
            };
        }

        public override string logementConcerne(ActeCivil acte, Connection c) { return logementEnfant(acte, c); }

        // « fils de X, et de Y » ; parent non declare : « de pere non denomme » / « de mere non denommee » (formule de l'etat civil)
        public static string texteFiliation(Personne enfant, string idPere, string idMere, bool avecIdentite, Connection c) {
            string pere = vide(idPere) ? null : (avecIdentite ? identite(idPere, c) : nomActe(Personne.charger(idPere, c)));
            string mere = vide(idMere) ? null : (avecIdentite ? identite(idMere, c) : nomActe(Personne.charger(idMere, c)));
            string lien = accord(enfant, "fils", "fille");
            if (pere != null && mere != null) return lien + " de " + pere + ", et de " + mere;
            if (pere != null) return lien + " de " + pere + ", et de m\u00e8re non d\u00e9nomm\u00e9e";
            if (mere != null) return lien + " de p\u00e8re non d\u00e9nomm\u00e9, et de " + mere;
            return lien + " de p\u00e8re et de m\u00e8re non d\u00e9nomm\u00e9s";
        }

        public override string[][] getLignes(Connection c) {
            return new string[][] {
                new string[] { "Date de naissance", date(date_naissance) + (vide(heure_naissance) ? "" : " a " + heure_naissance) },
                new string[] { "Lieu de naissance", lieu_naissance },
                new string[] { "Pere", vide(id_pere) ? "Non declare" : nomPersonne(id_pere, c) },
                new string[] { "Mere", vide(id_mere) ? "Non declaree" : nomPersonne(id_mere, c) },
            };
        }
    }
}
