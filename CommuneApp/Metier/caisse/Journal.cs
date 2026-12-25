using JavaCompat;
using bean;
using ClassMAPTable = bean.ClassMAPTable;

namespace caisse
{
    // Journal de la tresorerie (vue TRESORERIE_JOURNAL) : toutes les entrees et sorties d'argent de la commune, c'est-a-dire
    // les mouvements de caisse et les actes payes (nature ACTE, dans la caisse de leur commune). Lecture seule.
    // Un mouvement annule reste affiche, avec une entree et une sortie a 0.
    public class Journal : ClassMAPTable
    {
        private string id;
        private string id_caisse;
        private string nom_caisse;
        private string id_commune;
        private string nom_commune;
        private Date date_mouvement;
        private int annee;
        private int mois;
        private string sens;
        private string nature;
        private string nature_lib;
        private double montant;
        private double entree;
        private double sortie;
        private string mode_paiement;
        private string mode_lib;
        private string reference;
        private string libelle;
        private string id_facture_client;
        private string id_facture_achat;
        private string id_mouvement_lie;
        private string id_acte;
        private int etat;
        private string etat_lib;

        public Journal() {
            this.setNomTable("TRESORERIE_JOURNAL");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }
        public virtual string getId_caisse() { return id_caisse; }
        public virtual void setId_caisse(string id_caisse) { this.id_caisse = id_caisse; }
        public virtual string getNom_caisse() { return nom_caisse; }
        public virtual void setNom_caisse(string nom_caisse) { this.nom_caisse = nom_caisse; }
        public virtual string getId_commune() { return id_commune; }
        public virtual void setId_commune(string id_commune) { this.id_commune = id_commune; }
        public virtual string getNom_commune() { return nom_commune; }
        public virtual void setNom_commune(string nom_commune) { this.nom_commune = nom_commune; }
        public virtual Date getDate_mouvement() { return date_mouvement; }
        public virtual void setDate_mouvement(Date date_mouvement) { this.date_mouvement = date_mouvement; }
        public virtual int getAnnee() { return annee; }
        public virtual void setAnnee(int annee) { this.annee = annee; }
        public virtual int getMois() { return mois; }
        public virtual void setMois(int mois) { this.mois = mois; }
        public virtual string getSens() { return sens; }
        public virtual void setSens(string sens) { this.sens = sens; }
        public virtual string getNature() { return nature; }
        public virtual void setNature(string nature) { this.nature = nature; }
        public virtual string getNature_lib() { return nature_lib; }
        public virtual void setNature_lib(string nature_lib) { this.nature_lib = nature_lib; }
        public virtual double getMontant() { return montant; }
        public virtual void setMontant(double montant) { this.montant = montant; }
        public virtual double getEntree() { return entree; }
        public virtual void setEntree(double entree) { this.entree = entree; }
        public virtual double getSortie() { return sortie; }
        public virtual void setSortie(double sortie) { this.sortie = sortie; }
        public virtual string getMode_paiement() { return mode_paiement; }
        public virtual void setMode_paiement(string mode_paiement) { this.mode_paiement = mode_paiement; }
        public virtual string getMode_lib() { return mode_lib; }
        public virtual void setMode_lib(string mode_lib) { this.mode_lib = mode_lib; }
        public virtual string getReference() { return reference; }
        public virtual void setReference(string reference) { this.reference = reference; }
        public virtual string getLibelle() { return libelle; }
        public virtual void setLibelle(string libelle) { this.libelle = libelle; }
        public virtual string getId_facture_client() { return id_facture_client; }
        public virtual void setId_facture_client(string id_facture_client) { this.id_facture_client = id_facture_client; }
        public virtual string getId_facture_achat() { return id_facture_achat; }
        public virtual void setId_facture_achat(string id_facture_achat) { this.id_facture_achat = id_facture_achat; }
        public virtual string getId_mouvement_lie() { return id_mouvement_lie; }
        public virtual void setId_mouvement_lie(string id_mouvement_lie) { this.id_mouvement_lie = id_mouvement_lie; }
        public virtual string getId_acte() { return id_acte; }
        public virtual void setId_acte(string id_acte) { this.id_acte = id_acte; }
        public virtual int getEtat() { return etat; }
        public virtual void setEtat(int etat) { this.etat = etat; }
        public virtual string getEtat_lib() { return etat_lib; }
        public virtual void setEtat_lib(string etat_lib) { this.etat_lib = etat_lib; }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }
    }
}
