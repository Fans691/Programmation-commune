using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using Personne = personne.Personne;
using Mouvement = mouvement.Mouvement;

namespace acte
{
    // Detail d'un acte issu d'une decision de justice (table ACTE_JUGEMENT) : divorce (adoption, tutelle : types inactifs).
    // Divorce : acte lie = mariage en cours du titulaire (trouve automatiquement).
    // Validation du divorce : mention en marge du mariage et des actes de naissance, mouvement DIVORCE pour les deux epoux.
    public class ActeJugement : ActeDetail
    {
        private Date date_decision;
        private string juridiction;
        private string reference_decision;

        public ActeJugement() {
            this.setNomTable("ACTE_JUGEMENT");
        }

        public virtual Date getDate_decision() { return date_decision; }
        public virtual void setDate_decision(Date date_decision) { this.date_decision = date_decision; }

        public virtual string getJuridiction() { return juridiction; }
        public virtual void setJuridiction(string juridiction) { this.juridiction = juridiction; }

        public virtual string getReference_decision() { return reference_decision; }
        public virtual void setReference_decision(string reference_decision) { this.reference_decision = reference_decision; }

        private static bool estDivorce(ActeCivil acte, Connection c) {
            return "DIVORCE".Equals(acte.getTypeActe(c).getCode());
        }

        public override void preparer(ActeCivil acte, Connection c) {
            if (estDivorce(acte, c) && vide(acte.getId_acte_lie())) {
                ActeCivil mariage = ActeMariage.mariageEnCours(acte.getId_titulaire(), c);
                if (mariage != null) acte.setId_acte_lie(mariage.getId());
            }
        }

        public override void controlerDetail(ActeCivil acte, Connection c) {
            if (date_decision == null) throw new Exception("La date de la decision est obligatoire");
            controlerPasFutur(date_decision, "de la decision");
            if (date_decision.toLocalDate().isAfter(acte.getDate_acte().toLocalDate())) throw new Exception("La decision est apres la date de l acte");
            if (!estDivorce(acte, c)) return;
            if (vide(acte.getId_acte_lie())) throw new Exception("Aucun mariage en cours pour ce titulaire : divorce impossible");
            ActeCivil mariage = ActeCivil.charger(acte.getId_acte_lie(), c);
            if (!"MARIAGE".Equals(mariage.getTypeActe(c).getCode()) || !mariage.estValide()) throw new Exception("L acte lie doit etre un acte de mariage valide");
            string autreEpoux = ActeMariage.conjointDe(mariage, mariage.getId_titulaire(), c);
            if (!mariage.getId_titulaire().Equals(acte.getId_titulaire()) && !autreEpoux.Equals(acte.getId_titulaire())) {
                throw new Exception("Le titulaire n est pas un des epoux du mariage " + mariage.getId());
            }
            ActeCivil[] autres = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c,
                    " and etat > 0 and " + TypeActe.conditionCode("DIVORCE") + " and id_acte_lie = '" + mariage.getId() + "'"
                    + (vide(acte.getId()) ? "" : " and id <> '" + acte.getId() + "'"));
            if (autres.Length > 0) throw new Exception("Ce mariage a deja un acte de divorce (" + autres[0].getId() + ")");
            if (date_decision.toLocalDate().isBefore(mariage.getDate_acte().toLocalDate())) throw new Exception("Le divorce est avant le mariage");
        }

        public override void appliquer(ActeCivil acte, string u, Connection c) {
            if (!estDivorce(acte, c)) return;
            ActeCivil mariage = ActeCivil.charger(acte.getId_acte_lie(), c);
            string[] epoux = { mariage.getId_titulaire(), ActeMariage.conjointDe(mariage, mariage.getId_titulaire(), c) };
            string texte = "Divorce prononce le " + date(date_decision) + (vide(juridiction) ? "" : " par " + juridiction)
                    + (vide(reference_decision) ? "" : " (" + reference_decision + ")") + ". Acte de divorce n. " + acte.getNumeroRegistre();
            MentionMarginale.ajouter(mariage.getId(), acte.getId(), acte.getDate_acte(), texte, u, c);
            for (int i = 0; i < 2; i++) {
                Personne autre = Personne.charger(epoux[1 - i], c);
                Mouvement.enregistrer(epoux[i], "DIVORCE", date_decision, null, null, acte.getId(),
                        "Divorce de " + autre.getNom() + " " + autre.getPrenom(), u, c);
                mentionSurNaissance(epoux[i], acte, texte, u, c);
            }
        }

        // transcription du dispositif du jugement (divorce, adoption, tutelle)
        public override string[] redaction(ActeCivil acte, Connection c) {
            string code = acte.getTypeActe(c).getCode();
            string objet;
            if ("DIVORCE".Equals(code) && !vide(acte.getId_acte_lie())) {
                ActeCivil mariage = ActeCivil.charger(acte.getId_acte_lie(), c);
                string autre = ActeMariage.conjointDe(mariage, acte.getId_titulaire(), c);
                objet = "prononçant le divorce entre " + identite(acte.getId_titulaire(), c) + ", et " + identite(autre, c)
                        + ", unis par l\u2019acte de mariage n\u00b0 " + mariage.getNumeroRegistre();
            } else if ("ADOPTION".Equals(code)) {
                objet = "pronon\u00e7ant l\u2019adoption de " + identite(acte.getId_titulaire(), c) + participants(acte, "ADOPTANT", "par", c);
            } else if ("TUTELLE".Equals(code)) {
                objet = "organisant la tutelle de " + identite(acte.getId_titulaire(), c) + participants(acte, "TUTEUR", "confi\u00e9e \u00e0", c);
            } else {
                objet = "concernant " + identite(acte.getId_titulaire(), c);
            }
            return new string[] {
                "Le " + dateEnLettres(acte.getDate_acte()) + ", " + nous(acte, c) + ", avons transcrit sur le registre de l\u2019\u00e9tat civil le dispositif du jugement"
                    + (vide(reference_decision) ? "" : " n\u00b0 " + reference_decision) + " rendu le " + dateEnLettres(date_decision)
                    + (vide(juridiction) ? "" : " par " + juridiction) + ", " + objet + ".",
                "Transcription faite \u00e0 la requ\u00eate de " + identite(acte.getId_demandeur(), false, c) + ".",
            };
        }

        private static string participants(ActeCivil acte, string role, string lien, Connection c) {
            if (vide(acte.getId())) return "";
            string s = "";
            foreach (ActePersonne p in ActePersonne.duRole(acte.getId(), role, c)) s += (s.Length == 0 ? ", " + lien + " " : " et ") + identite(p.getId_personne(), c);
            return s;
        }

        public override string[][] getLignes(Connection c) {
            return new string[][] {
                new string[] { "Date de la decision", date(date_decision) },
                new string[] { "Juridiction", juridiction },
                new string[] { "Reference", reference_decision },
            };
        }
    }
}
