using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using Fokotany = fokotany.Fokotany;

namespace commune
{
    // Commune (table COMMUNE, Migrations/migration10122026001.sql) : elle contient plusieurs fokontany.
    public class Commune : ClassMAPTable
    {
        private string id;
        private string nom;
        private string adresse;
        private string telephone;
        private string region;                // Faritra (en-tete des actes)
        private string district;              // Distrika
        private string officier_etat_civil;   // signataire des actes (vide = ligne de signature seule)

        public Commune() {
            this.setNomTable("COMMUNE");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getNom() { return nom; }
        public virtual void setNom(string nom) { this.nom = nom; }

        public virtual string getAdresse() { return adresse; }
        public virtual void setAdresse(string adresse) { this.adresse = adresse; }

        public virtual string getTelephone() { return telephone; }
        public virtual void setTelephone(string telephone) { this.telephone = telephone; }

        public virtual string getRegion() { return region; }
        public virtual void setRegion(string region) { this.region = region; }

        public virtual string getDistrict() { return district; }
        public virtual void setDistrict(string district) { this.district = district; }

        public virtual string getOfficier_etat_civil() { return officier_etat_civil; }
        public virtual void setOfficier_etat_civil(string officier_etat_civil) { this.officier_etat_civil = officier_etat_civil; }

        // creation (createObject appelle controler)
        public override void controler(Connection c) {
            controlerCommune(c);
        }

        // modification
        public override int updateObject(string u, Connection c) {
            controlerCommune(c);
            return base.updateObject(u, c);
        }

        public virtual void controlerCommune(Connection c) {
            if (nom == null || nom.trim().isEmpty()) throw new Exception("Le nom de la commune est obligatoire");
            nom = nom.trim();
            Commune[] doublons = (Commune[]) CGenUtil.rechercher(new Commune(), null, null, c,
                    " and upper(nom) = upper('" + nom.Replace("'", "''") + "')"
                    + (id != null && !id.isEmpty() ? " and id <> '" + id + "'" : ""));
            if (doublons.Length > 0) throw new Exception("La commune " + nom + " existe deja (" + doublons[0].getId() + ")");
        }

        // suppression refusee tant que la commune a des fokontany
        public override void controlerDelete(Connection c) {
            Fokotany[] fokontany = (Fokotany[]) CGenUtil.rechercher(new Fokotany(), null, null, c, " and id_commune = '" + id + "'");
            if (fokontany.Length > 0) {
                throw new Exception("La commune a " + fokontany.Length + " fokontany : supprimez-les avant la commune");
            }
        }

        public override void construirePK(Connection c) {
            this.preparePk("COM", "getseq_commune");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }

        public override string getValColLibelle() { return nom; }
    }
}
