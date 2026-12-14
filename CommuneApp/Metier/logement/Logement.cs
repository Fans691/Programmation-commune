using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using Fokotany = fokotany.Fokotany;
using Personne = personne.Personne;
using Habitation = personne.Habitation;

namespace logement
{
    // Logement (table LOGEMENT) : appartient a un fokontany, heberge plusieurs personnes (PERSONNE.ID_LOGEMENT).
    public class Logement : ClassMAPTable
    {
        private string id;
        private string adresse;
        private double latitude;
        private double longitude;
        private string id_fokontany;

        public Logement() {
            this.setNomTable("LOGEMENT");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getAdresse() { return adresse; }
        public virtual void setAdresse(string adresse) { this.adresse = adresse; }

        public virtual double getLatitude() { return latitude; }
        public virtual void setLatitude(double latitude) { this.latitude = latitude; }

        public virtual double getLongitude() { return longitude; }
        public virtual void setLongitude(double longitude) { this.longitude = longitude; }

        public virtual string getId_fokontany() { return id_fokontany; }
        public virtual void setId_fokontany(string id_fokontany) { this.id_fokontany = id_fokontany; }

        public override void controler(Connection c) {
            controlerLogement(c);
        }

        public override int updateObject(string u, Connection c) {
            controlerLogement(c);
            return base.updateObject(u, c);
        }

        public virtual void controlerLogement(Connection c) {
            if (adresse == null || adresse.trim().isEmpty()) throw new Exception("Adresse du logement obligatoire");
            if (id_fokontany == null || id_fokontany.isEmpty()) throw new Exception("Le fokontany est obligatoire");
            adresse = adresse.trim();
            if (latitude < -90 || latitude > 90) throw new Exception("La latitude doit etre entre -90 et 90");
            if (longitude < -180 || longitude > 180) throw new Exception("La longitude doit etre entre -180 et 180");
            Fokotany[] fokontany = (Fokotany[]) CGenUtil.rechercher(new Fokotany(), null, null, c, " and id = '" + id_fokontany + "'");
            if (fokontany.Length == 0) throw new Exception("Fokontany introuvable : " + id_fokontany);
        }

        // suppression refusee tant que des personnes habitent le logement
        public override void controlerDelete(Connection c) {
            Personne[] habitants = (Personne[]) CGenUtil.rechercher(new Personne(), null, null, c, " and id_logement = '" + id + "'");
            if (habitants.Length > 0) {
                throw new Exception("Le logement a " + habitants.Length + " habitant(s) : changez-les de logement avant de le supprimer");
            }
            Habitation[] historique = (Habitation[]) CGenUtil.rechercher(new Habitation(), null, null, c, " and id_logement = '" + id + "'");
            if (historique.Length > 0) {
                throw new Exception("Le logement a un historique de " + historique.Length + " periode(s) d habitation : il ne peut pas etre supprime");
            }
        }

        public override void construirePK(Connection c) {
            this.preparePk("LOG", "getseq_logement");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }

        public override string getValColLibelle() { return adresse; }
    }
}
