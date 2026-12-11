using bean;
using JavaCompat;

namespace personne
{
    public class Personne : ClassMAPTable
    {
        public string id;
        public string nom;
        public string adresse;
        public string telephone;
        public string prenom;

        public Date dateNaissance;
        public string sexe;
        public string id_logement;

        public Personne()
        {
            base.setNomTable("personne");
        }

        public Personne(string id, string nom, string adresse, string telephone) : this()
        {
            setId(id);
            setNom(nom);
            setAdresse(adresse);
            setTelephone(telephone);
        }

        public override string getAttributIDName() { return "id"; }
        public override string getTuppleID() { return JString.valueOf(id); }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getNom() { return nom; }
        public virtual void setNom(string nom) { this.nom = nom; }

        public virtual string getAdresse() { return adresse; }
        public virtual void setAdresse(string adresse) { this.adresse = adresse; }

        public virtual string getTelephone() { return telephone; }
        public virtual void setTelephone(string telephone) { this.telephone = telephone; }

        public virtual string getPrenom() { return prenom; }
        public virtual void setPrenom(string prenom) { this.prenom = prenom;}

        public virtual Date getDateNaissance() { return dateNaissance; }
        public virtual void setDateNaissance(Date dateNaissance) { this.dateNaissance = dateNaissance; }

        public virtual string getSexe() { return sexe; }
        public virtual void setSexe(string sexe) { this.sexe = sexe; }
    }
}