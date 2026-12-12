using System;
using JavaCompat;
using bean;

namespace acte
{
    // Role d'un participant a un acte (table ROLE_PARTICIPANT) : personne qui intervient dans l'acte en plus du
    // titulaire (a qui appartient l'acte) et du demandeur (qui le prend et paie).
    //   TEMOIN       : atteste l'acte (mariage, naissance, deces)
    //   INTERPRETE   : traduit pour un epoux qui ne parle pas la langue (mariage)
    //   ACCOMPAGNANT : demenage avec le titulaire a la validation d'un demenagement (meme logement de depart)
    //   ADOPTANT / TUTEUR : designes par le jugement transcrit (adoption / tutelle)
    // (ADOPTE, PUPILLE = le titulaire ; DECLARANT = le demandeur : jamais proposes comme participants)
    public class RoleParticipant : ClassMAPTable
    {
        private string id;
        private string nom;

        public RoleParticipant() {
            this.setNomTable("ROLE_PARTICIPANT");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getNom() { return nom; }
        public virtual void setNom(string nom) { this.nom = nom; }

        // roles possibles selon le CODE du type d'acte (vide = pas d'autre participant pour ce type)
        public static string[] rolesPour(string codeType) {
            switch (codeType) {
                case "MARIAGE": return new string[] { "TEMOIN", "INTERPRETE" };
                case "NAISSANCE":
                case "DECES": return new string[] { "TEMOIN" };
                case "DEMENAGEMENT_INTERNE":
                case "DEMENAGEMENT_EXTERNE": return new string[] { "ACCOMPAGNANT" };
                case "ADOPTION": return new string[] { "ADOPTANT" };
                case "TUTELLE": return new string[] { "TUTEUR" };
                default: return new string[0];
            }
        }

        public static bool autorise(string codeType, string nomRole) {
            return Array.IndexOf(rolesPour(codeType), nomRole) >= 0;
        }

        // libelle lisible (HTML, accents en entites)
        public static string libelle(string nomRole) {
            switch (nomRole) {
                case "TEMOIN": return "T&eacute;moin";
                case "INTERPRETE": return "Interpr&egrave;te";
                case "ACCOMPAGNANT": return "Accompagnant";
                case "ADOPTANT": return "Adoptant";
                case "TUTEUR": return "Tuteur";
                case "ADOPTE": return "Adopt&eacute;";
                case "PUPILLE": return "Pupille";
                case "DECLARANT": return "D&eacute;clarant";
                default: return nomRole;
            }
        }

        // explication du role (HTML)
        public static string explication(string nomRole) {
            switch (nomRole) {
                case "TEMOIN": return "personne majeure qui atteste l'acte (pour un mariage : les t&eacute;moins des &eacute;poux)";
                case "INTERPRETE": return "traduit pour un &eacute;poux qui ne comprend pas la langue de l'acte";
                case "ACCOMPAGNANT": return "membre du m&ecirc;me logement qui d&eacute;m&eacute;nage avec le titulaire (il change de logement avec lui &agrave; la validation)";
                case "ADOPTANT": return "personne qui adopte, d&eacute;sign&eacute;e par le jugement";
                case "TUTEUR": return "personne &agrave; qui la tutelle est confi&eacute;e par le jugement";
                default: return "";
            }
        }

        public override void construirePK(Connection c) {
            this.preparePk("ROL", "getseq_role_participant");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }

        public override string getValColLibelle() { return nom; }
    }
}
