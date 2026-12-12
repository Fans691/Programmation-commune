using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using Personne = personne.Personne;

namespace acte
{
    // Detail d'un certificat pour la carte d'identite nationale (table ACTE_CIN).
    //   PREMIERE : personne majeure sans CIN ; DUPLICATA / RENOUVELLEMENT : personne qui a deja une CIN
    // Validation : le numero de CIN attribue (s'il est saisi) est enregistre sur la personne.
    public class ActeCin : ActeDetail
    {
        public static string[] NATURES = { "PREMIERE", "DUPLICATA", "RENOUVELLEMENT" };
        public static int AGE_MINIMUM = 18;

        private string nature;
        private string numero_cin;

        public ActeCin() {
            this.setNomTable("ACTE_CIN");
        }

        public virtual string getNature() { return nature; }
        public virtual void setNature(string nature) { this.nature = nature; }

        public virtual string getNumero_cin() { return numero_cin; }
        public virtual void setNumero_cin(string numero_cin) { this.numero_cin = numero_cin; }

        public override void controlerDetail(ActeCivil acte, Connection c) {
            if (vide(nature) || Array.IndexOf(NATURES, nature.trim().ToUpper()) < 0) throw new Exception("Nature : PREMIERE, DUPLICATA ou RENOUVELLEMENT");
            nature = nature.trim().ToUpper();
            Personne p = Personne.charger(acte.getId_titulaire(), c);
            if (nature.Equals("PREMIERE")) {
                if (!vide(p.getNumero_cin())) throw new Exception(p.getNom() + " a deja la CIN " + p.getNumero_cin() + " : demandez un duplicata ou un renouvellement");
                int age = p.getAge(acte.getDate_acte());
                if (age >= 0 && age < AGE_MINIMUM) throw new Exception(p.getNom() + " a " + age + " ans : la CIN se demande a partir de " + AGE_MINIMUM + " ans");
            } else if (vide(p.getNumero_cin())) {
                throw new Exception(p.getNom() + " n a pas encore de CIN : faites une premiere demande");
            }
            if (!vide(numero_cin)) {
                numero_cin = numero_cin.trim().Replace(" ", "");
                if (!numero_cin.matches("[0-9]{12}")) throw new Exception("Le numero de CIN doit contenir 12 chiffres");
                Personne[] autres = (Personne[]) CGenUtil.rechercher(new Personne(), null, null, c,
                        " and numero_cin = '" + numero_cin + "' and id <> '" + p.getId() + "'");
                if (autres.Length > 0) throw new Exception("La CIN " + numero_cin + " appartient deja a " + autres[0].getNom());
            }
        }

        public override void appliquer(ActeCivil acte, string u, Connection c) {
            if (vide(numero_cin)) return;
            Personne p = Personne.charger(acte.getId_titulaire(), c);
            if (numero_cin.Equals(p.getNumero_cin())) return;
            p.setNumero_cin(numero_cin);
            p.updateObject(u, c);
        }

        // certificat joint a la demande de carte d'identite nationale
        public override string[] redaction(ActeCivil acte, Connection c) {
            return new string[] {
                nous(acte, c) + ", certifions que " + identite(acte.getId_titulaire(), c) + ", a pr\u00e9sent\u00e9 une demande de carte d\u2019identit\u00e9 nationale"
                    + (vide(nature) ? "" : " (" + nature.ToLower() + ")") + (vide(numero_cin) ? "" : ", enregistr\u00e9e sous le num\u00e9ro " + numero_cin) + ".",
                "En foi de quoi, le pr\u00e9sent certificat est d\u00e9livr\u00e9 pour servir et valoir ce que de droit.",
            };
        }

        public override string[][] getLignes(Connection c) {
            return new string[][] {
                new string[] { "Nature de la demande", nature },
                new string[] { "Numero de CIN", numero_cin },
            };
        }
    }
}
