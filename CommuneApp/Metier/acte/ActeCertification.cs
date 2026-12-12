using System;
using JavaCompat;
using bean;

namespace acte
{
    // Detail d'une certification de copie conforme ou d'une legalisation de signature (table ACTE_CERTIFICATION).
    // Aucun effet ; possible aussi pour un document d'une personne decedee.
    public class ActeCertification : ActeDetail
    {
        private string objet_certification;
        private string reference_document;
        private int nombre_pages = 1;

        public ActeCertification() {
            this.setNomTable("ACTE_CERTIFICATION");
        }

        public virtual string getObjet_certification() { return objet_certification; }
        public virtual void setObjet_certification(string objet_certification) { this.objet_certification = objet_certification; }

        public virtual string getReference_document() { return reference_document; }
        public virtual void setReference_document(string reference_document) { this.reference_document = reference_document; }

        public virtual int getNombre_pages() { return nombre_pages; }
        public virtual void setNombre_pages(int nombre_pages) { this.nombre_pages = nombre_pages; }

        public override bool accepteTitulaireDecede() { return true; }

        public override string filtreTitulaire() { return ""; }

        public override void controlerDetail(ActeCivil acte, Connection c) {
            if (vide(objet_certification)) throw new Exception("L objet (document certifie ou signature legalisee) est obligatoire");
            if (nombre_pages < 0) throw new Exception("Le nombre de pages ne peut pas etre negatif");
        }

        // « Vu pour certification conforme ... » / « Vu pour legalisation de la signature de ... »
        public override string[] redaction(ActeCivil acte, Connection c) {
            string piece = objet_certification + (vide(reference_document) ? "" : ", r\u00e9f\u00e9rence " + reference_document)
                    + ", comportant " + pagesEnLettres(nombre_pages);
            string texte = "LEGALISATION".Equals(acte.getTypeActe(c).getCode())
                    ? "Vu pour l\u00e9galisation de la signature de " + identite(acte.getId_titulaire(), false, c) + ", appos\u00e9e sur : " + piece + "."
                    : "Vu pour certification de la copie conforme \u00e0 l\u2019original pr\u00e9sent\u00e9 de : " + piece + ", concernant "
                        + identite(acte.getId_titulaire(), false, c) + ".";
            return new string[] { texte, "Pi\u00e8ce pr\u00e9sent\u00e9e par " + identite(acte.getId_demandeur(), false, c) + "." };
        }

        private static string pagesEnLettres(int n) {
            if (n <= 1) return "une (1) page";
            return enLettres(n) + " (" + n + ") pages";
        }

        public override string[][] getLignes(Connection c) {
            return new string[][] {
                new string[] { "Objet", objet_certification },
                new string[] { "Reference du document", reference_document },
                new string[] { "Nombre de pages", "" + nombre_pages },
            };
        }
    }
}
