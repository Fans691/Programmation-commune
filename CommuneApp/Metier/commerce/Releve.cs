using JavaCompat;
using bean;
using ClassMAPTable = bean.ClassMAPTable;

namespace commerce
{
    // Releve d'un client ou d'un fournisseur (vue TIERS_RELEVE) : factures, avoirs, paiements et remboursements par date.
    // Lecture seule. solde = total facture - total regle.
    public class Releve : ClassMAPTable
    {
        private string id;
        private string type_tiers;
        private string id_tiers;
        private Date date_piece;
        private int rang;
        private string piece;
        private string id_facture;
        private string libelle;
        private double facture;
        private double regle;

        public Releve() {
            this.setNomTable("TIERS_RELEVE");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }
        public virtual string getType_tiers() { return type_tiers; }
        public virtual void setType_tiers(string type_tiers) { this.type_tiers = type_tiers; }
        public virtual string getId_tiers() { return id_tiers; }
        public virtual void setId_tiers(string id_tiers) { this.id_tiers = id_tiers; }
        public virtual Date getDate_piece() { return date_piece; }
        public virtual void setDate_piece(Date date_piece) { this.date_piece = date_piece; }
        public virtual int getRang() { return rang; }
        public virtual void setRang(int rang) { this.rang = rang; }
        public virtual string getPiece() { return piece; }
        public virtual void setPiece(string piece) { this.piece = piece; }
        public virtual string getId_facture() { return id_facture; }
        public virtual void setId_facture(string id_facture) { this.id_facture = id_facture; }
        public virtual string getLibelle() { return libelle; }
        public virtual void setLibelle(string libelle) { this.libelle = libelle; }
        public virtual double getFacture() { return facture; }
        public virtual void setFacture(double facture) { this.facture = facture; }
        public virtual double getRegle() { return regle; }
        public virtual void setRegle(double regle) { this.regle = regle; }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }
    }
}
