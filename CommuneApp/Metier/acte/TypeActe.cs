using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;

namespace acte
{
    // Type d'acte (table TYPE_ACTE) : tarif modifiable + comportement.
    //   prix           : tarif courant (fige dans ACTE_CIVIL.MONTANT a la creation d'un acte)
    //   classe_detail  : classe C# des details (acte.ActeNaissance...) ; vide = acte simple sans detail
    //   id_type_requis : type d'acte valide exige pour le titulaire (bulletin -> naissance, divorce -> mariage)
    //   actif          : 0 = plus delivre (les anciens actes restent)
    // Un nouveau type d'acte = une ligne (aucun code) s'il reutilise une classe de detail existante.
    public class TypeActe : ClassMAPTable
    {
        private string id;
        private string code;
        private string nom;
        private string description;
        private double prix;
        private string classe_detail;
        private string id_type_requis;
        private int actif = 1;
        private int rang;
        private string titre_document;   // titre imprime (ex. COPIE D'ACTE DE NAISSANCE) ; vide = nom du type
        private string titre_malagasy;   // titre en malagasy imprime au-dessus (vide = aucun)
        private int est_registre;        // 1 = acte du registre (copie certifiee conforme), 0 = certificat

        public virtual string getTitre_document() { return titre_document; }
        public virtual void setTitre_document(string titre_document) { this.titre_document = titre_document; }

        public virtual string getTitre_malagasy() { return titre_malagasy; }
        public virtual void setTitre_malagasy(string titre_malagasy) { this.titre_malagasy = titre_malagasy; }

        public virtual int getEst_registre() { return est_registre; }
        public virtual void setEst_registre(int est_registre) { this.est_registre = est_registre; }

        public TypeActe() {
            this.setNomTable("TYPE_ACTE");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getCode() { return code; }
        public virtual void setCode(string code) { this.code = code; }

        public virtual string getNom() { return nom; }
        public virtual void setNom(string nom) { this.nom = nom; }

        public virtual string getDescription() { return description; }
        public virtual void setDescription(string description) { this.description = description; }

        public virtual double getPrix() { return prix; }
        public virtual void setPrix(double prix) { this.prix = prix; }

        public virtual string getClasse_detail() { return classe_detail; }
        public virtual void setClasse_detail(string classe_detail) { this.classe_detail = classe_detail; }

        public virtual string getId_type_requis() { return id_type_requis; }
        public virtual void setId_type_requis(string id_type_requis) { this.id_type_requis = id_type_requis; }

        public virtual int getActif() { return actif; }
        public virtual void setActif(int actif) { this.actif = actif; }

        public virtual int getRang() { return rang; }
        public virtual void setRang(int rang) { this.rang = rang; }

        // classes de detail disponibles (liste deroulante de la saisie d'un type d'acte)
        public static string[] CLASSES_DETAIL = {
            "", "acte.ActeNaissance", "acte.ActeDeces", "acte.ActeMariage", "acte.ActeJugement", "acte.ActeResidence",
            "acte.ActeCertification", "acte.ActeDemenagement", "acte.ActeCin", "acte.ActeArrivee" };
        public static string[] LIBELLES_DETAIL = {
            "Aucun (acte simple)", "Naissance", "Deces", "Mariage", "Jugement (divorce...)", "Residence",
            "Certification / legalisation", "Demenagement", "CIN", "Arrivee (cree la personne)" };

        // nouvelle instance de la classe de detail, null pour un acte simple
        public virtual ActeDetail creerDetail() {
            if (classe_detail == null || classe_detail.trim().isEmpty()) return null;
            object o = JClass.forName(classe_detail.trim()).newInstance();
            if (!(o is ActeDetail)) throw new Exception("La classe " + classe_detail + " n est pas un detail d acte");
            return (ActeDetail) o;
        }

        public override void controler(Connection c) {
            controlerType(c);
        }

        public override int updateObject(string u, Connection c) {
            controlerType(c);
            return base.updateObject(u, c);
        }

        public virtual void controlerType(Connection c) {
            if (code == null || code.trim().isEmpty()) throw new Exception("Le code est obligatoire");
            if (nom == null || nom.trim().isEmpty()) throw new Exception("Le nom est obligatoire");
            code = code.trim().ToUpper().Replace(' ', '_');
            nom = nom.trim();
            if (prix < 0) throw new Exception("Le prix ne peut pas etre negatif");
            if (actif != 0 && actif != 1) throw new Exception("Actif : 0 ou 1");
            creerDetail();   // la classe de detail doit exister
            string autre = id != null && !id.isEmpty() ? " and id <> '" + id + "'" : "";
            TypeActe[] doublons = (TypeActe[]) CGenUtil.rechercher(new TypeActe(), null, null, c,
                    " and (upper(code) = '" + code.Replace("'", "''") + "' or upper(nom) = upper('" + nom.Replace("'", "''") + "'))" + autre);
            if (doublons.Length > 0) throw new Exception("Un type d acte a deja ce code ou ce nom : " + doublons[0].getNom());
            if (id_type_requis != null && !id_type_requis.isEmpty()) {
                if (id_type_requis.Equals(id)) throw new Exception("Un type d acte ne peut pas se requerir lui-meme");
                charger(id_type_requis, c);
            }
        }

        // un type deja utilise ne se supprime pas (le desactiver : actif = 0)
        public override void controlerDelete(Connection c) {
            ActeCivil[] actes = (ActeCivil[]) CGenUtil.rechercher(new ActeCivil(), null, null, c, " and id_type_acte = '" + id + "'");
            if (actes.Length > 0) throw new Exception("Ce type a deja " + actes.Length + " acte(s) : desactivez-le au lieu de le supprimer");
        }

        public static TypeActe charger(string id, Connection c) {
            if (id == null || id.isEmpty()) throw new Exception("Type d acte non renseigne");
            TypeActe[] t = (TypeActe[]) CGenUtil.rechercher(new TypeActe(), null, null, c, " and id = '" + id.Replace("'", "''") + "'");
            if (t.Length == 0) throw new Exception("Type d acte introuvable : " + id);
            return t[0];
        }

        public static TypeActe chargerParCode(string code, Connection c) {
            TypeActe[] t = (TypeActe[]) CGenUtil.rechercher(new TypeActe(), null, null, c, " and code = '" + (code ?? "").Replace("'", "''") + "'");
            if (t.Length == 0) throw new Exception("Type d acte introuvable : " + code);
            return t[0];
        }

        // condition SQL : id_type_acte d'un code donne (les regles se basent sur CODE, jamais sur ID)
        public static string conditionCode(string code) {
            return " id_type_acte in (select id from type_acte where code = '" + code + "') ";
        }

        public override void construirePK(Connection c) {
            this.preparePk("TAC", "getseq_type_acte");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }

        public override string getValColLibelle() { return nom; }
    }
}
