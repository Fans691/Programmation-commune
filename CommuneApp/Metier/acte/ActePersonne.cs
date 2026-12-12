using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using Personne = personne.Personne;

namespace acte
{
    // Autre participant d'un acte (table ACTE_PERSONNE) : temoin, accompagnant d'un demenagement...
    // nom / prenom : copies au jour de l'acte. Modifiable seulement tant que l'acte n'est pas valide.
    public class ActePersonne : ClassMAPTable
    {
        private string id;
        private string id_acte;
        private string id_personne;
        private string id_role;
        private string nom;
        private string prenom;

        public ActePersonne() {
            this.setNomTable("ACTE_PERSONNE");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getId_acte() { return id_acte; }
        public virtual void setId_acte(string id_acte) { this.id_acte = id_acte; }

        public virtual string getId_personne() { return id_personne; }
        public virtual void setId_personne(string id_personne) { this.id_personne = id_personne; }

        public virtual string getId_role() { return id_role; }
        public virtual void setId_role(string id_role) { this.id_role = id_role; }

        public virtual string getNom() { return nom; }
        public virtual void setNom(string nom) { this.nom = nom; }

        public virtual string getPrenom() { return prenom; }
        public virtual void setPrenom(string prenom) { this.prenom = prenom; }

        public override void controler(Connection c) {
            if (id_acte == null || id_acte.isEmpty()) throw new Exception("Acte non renseigne");
            if (id_role == null || id_role.isEmpty()) throw new Exception("Le role du participant est obligatoire");
            ActeCivil acte = ActeCivil.charger(id_acte, c);
            if (acte.getEtat() != 1) throw new Exception("Les participants se modifient seulement avant la validation de l acte");
            if (id_personne == null || id_personne.isEmpty()) throw new Exception("Choisissez la personne");
            Personne p = Personne.charger(id_personne, c);
            if (p.estDecede()) throw new Exception(p.getNom() + " est decede(e)");
            RoleParticipant[] roles = (RoleParticipant[]) CGenUtil.rechercher(new RoleParticipant(), null, null, c, " and id = '" + id_role + "'");
            if (roles.Length == 0) throw new Exception("Role introuvable : " + id_role);
            TypeActe type = acte.getTypeActe(c);
            if (!RoleParticipant.autorise(type.getCode(), roles[0].getNom())) {
                throw new Exception("Le role " + roles[0].getNom() + " n est pas prevu pour un acte de type " + type.getNom());
            }
            if (id_personne.Equals(acte.getId_titulaire())) throw new Exception(p.getNom() + " est deja le titulaire de cet acte");
            if ("TEMOIN".Equals(roles[0].getNom()) && p.getAge(acte.getDate_acte()) >= 0 && p.getAge(acte.getDate_acte()) < 18) {
                throw new Exception("Un temoin doit etre majeur (18 ans)");
            }
            if ("ACCOMPAGNANT".Equals(roles[0].getNom())) {
                Personne titulaire = Personne.charger(acte.getId_titulaire(), c);
                if (p.getId_logement() == null || !p.getId_logement().Equals(titulaire.getId_logement())) {
                    throw new Exception(p.getNom() + " " + p.getPrenom() + " n habite pas le meme logement que " + titulaire.getNom() + " " + titulaire.getPrenom() + " : il ne peut pas l accompagner");
                }
            }
            ActePersonne[] doublons = (ActePersonne[]) CGenUtil.rechercher(new ActePersonne(), null, null, c,
                    " and id_acte = '" + id_acte + "' and id_personne = '" + id_personne + "' and id_role = '" + id_role + "'");
            if (doublons.Length > 0) throw new Exception(p.getNom() + " est deja " + roles[0].getNom() + " de cet acte");
            nom = p.getNom();
            prenom = p.getPrenom();
        }

        public override void controlerDelete(Connection c) {
            ActeCivil acte = ActeCivil.charger(id_acte, c);
            if (acte.getEtat() != 1) throw new Exception("Les participants se modifient seulement avant la validation de l acte");
        }

        // participants d'un role (ex. ACCOMPAGNANT) d'un acte
        public static ActePersonne[] duRole(string idActe, string nomRole, Connection c) {
            return (ActePersonne[]) CGenUtil.rechercher(new ActePersonne(), null, null, c,
                    " and id_acte = '" + idActe + "' and id_role in (select id from role_participant where nom = '" + nomRole + "')");
        }

        public override void construirePK(Connection c) {
            this.preparePk("APE", "getseq_acte_personne");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }
    }
}
