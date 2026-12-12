using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using Commune = commune.Commune;
using Logement = logement.Logement;

namespace fokotany
{
    // Fokontany (table FOKONTANY) : appartient a une commune, contient plusieurs logements.
    // Champs = colonnes (regle du framework) : ID_COMMUNE -> id_commune -> getId_commune()
    public class Fokotany : ClassMAPTable
    {
        private string id;
        private string nom;
        private string id_commune;

        public Fokotany() {
            this.setNomTable("FOKONTANY");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getNom() { return nom; }
        public virtual void setNom(string nom) { this.nom = nom; }

        public virtual string getId_commune() { return id_commune; }
        public virtual void setId_commune(string id_commune) { this.id_commune = id_commune; }

        public override void controler(Connection c) {
            controlerFokontany(c);
        }

        public override int updateObject(string u, Connection c) {
            controlerFokontany(c);
            return base.updateObject(u, c);
        }

        public virtual void controlerFokontany(Connection c) {
            if (nom == null || nom.trim().isEmpty()) throw new Exception("Le nom du fokontany est obligatoire");
            if (id_commune == null || id_commune.isEmpty()) throw new Exception("La commune est obligatoire");
            nom = nom.trim();
            Commune[] communes = (Commune[]) CGenUtil.rechercher(new Commune(), null, null, c, " and id = '" + id_commune + "'");
            if (communes.Length == 0) throw new Exception("Commune introuvable : " + id_commune);
            // meme nom interdit dans la meme commune (contrainte UQ_FOK_COMMUNE)
            Fokotany[] doublons = (Fokotany[]) CGenUtil.rechercher(new Fokotany(), null, null, c,
                    " and id_commune = '" + id_commune + "' and upper(nom) = upper('" + nom.Replace("'", "''") + "')"
                    + (id != null && !id.isEmpty() ? " and id <> '" + id + "'" : ""));
            if (doublons.Length > 0) {
                throw new Exception("Le fokontany " + nom + " existe deja dans la commune " + communes[0].getNom());
            }
        }

        // suppression refusee tant que le fokontany a des logements
        public override void controlerDelete(Connection c) {
            Logement[] logements = (Logement[]) CGenUtil.rechercher(new Logement(), null, null, c, " and id_fokontany = '" + id + "'");
            if (logements.Length > 0) {
                throw new Exception("Le fokontany a " + logements.Length + " logement(s) : supprimez-les avant le fokontany");
            }
        }

        public override void construirePK(Connection c) {
            this.preparePk("FKT", "getseq_fokontany");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }

        public override string getValColLibelle() { return nom; }
    }
}
