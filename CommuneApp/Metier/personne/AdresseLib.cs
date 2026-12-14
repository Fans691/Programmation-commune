using JavaCompat;
using bean;

namespace personne
{
    // Adresses des personnes avec libelles (vue ADRESSE_LIB sur la table ADRESSE) : lecture seule.
    //   date_debut : entree dans le logement (sans mouvement d'entree : date de naissance) ; date_fin : vide = toujours ou jusqu'au mouvement suivant
    //   motif_entree : type du mouvement d'entree (NAISSANCE, ARRIVEE, DEMENAGEMENT_INTERNE...) ; situation : Actuel / Ancien
    public class AdresseLib : ClassMAPTable
    {
        private string id;
        private string id_personne;
        private string id_logement;
        private Date date_debut;
        private Date date_fin;
        private string motif_entree;
        private string id_acte;
        private string adresse_logement;
        private string nom_fokontany;
        private string nom_commune;
        private string situation;
        private string nom_personne;

        public AdresseLib() {
            this.setNomTable("ADRESSE_LIB");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getId_personne() { return id_personne; }
        public virtual void setId_personne(string id_personne) { this.id_personne = id_personne; }

        public virtual string getId_logement() { return id_logement; }
        public virtual void setId_logement(string id_logement) { this.id_logement = id_logement; }

        public virtual Date getDate_debut() { return date_debut; }
        public virtual void setDate_debut(Date date_debut) { this.date_debut = date_debut; }

        public virtual Date getDate_fin() { return date_fin; }
        public virtual void setDate_fin(Date date_fin) { this.date_fin = date_fin; }

        public virtual string getMotif_entree() { return motif_entree; }
        public virtual void setMotif_entree(string motif_entree) { this.motif_entree = motif_entree; }

        public virtual string getId_acte() { return id_acte; }
        public virtual void setId_acte(string id_acte) { this.id_acte = id_acte; }

        public virtual string getAdresse_logement() { return adresse_logement; }
        public virtual void setAdresse_logement(string adresse_logement) { this.adresse_logement = adresse_logement; }

        public virtual string getNom_fokontany() { return nom_fokontany; }
        public virtual void setNom_fokontany(string nom_fokontany) { this.nom_fokontany = nom_fokontany; }

        public virtual string getNom_commune() { return nom_commune; }
        public virtual void setNom_commune(string nom_commune) { this.nom_commune = nom_commune; }

        public virtual string getSituation() { return situation; }
        public virtual void setSituation(string situation) { this.situation = situation; }

        public virtual string getNom_personne() { return nom_personne; }
        public virtual void setNom_personne(string nom_personne) { this.nom_personne = nom_personne; }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }
    }
}
