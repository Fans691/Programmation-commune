using System;
using System.Text.RegularExpressions;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using static commerce.Outils;

namespace achat
{
    // Fournisseur de la commune (table ACHAT_FOURNISSEUR). NIF et STAT : identification fiscale et statistique.
    // actif = 0 : plus propose dans les nouveaux achats, les anciens restent.
    public class Fournisseur : ClassMAPTable
    {
        private string id;
        private string nom;
        private string nif;
        private string stat;
        private string adresse;
        private string telephone;
        private string email;
        private string contact;
        private string compte_bancaire;
        private int actif = 1;

        public Fournisseur() {
            this.setNomTable("ACHAT_FOURNISSEUR");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }
        public virtual string getNom() { return nom; }
        public virtual void setNom(string nom) { this.nom = nom; }
        public virtual string getNif() { return nif; }
        public virtual void setNif(string nif) { this.nif = nif; }
        public virtual string getStat() { return stat; }
        public virtual void setStat(string stat) { this.stat = stat; }
        public virtual string getAdresse() { return adresse; }
        public virtual void setAdresse(string adresse) { this.adresse = adresse; }
        public virtual string getTelephone() { return telephone; }
        public virtual void setTelephone(string telephone) { this.telephone = telephone; }
        public virtual string getEmail() { return email; }
        public virtual void setEmail(string email) { this.email = email; }
        public virtual string getContact() { return contact; }
        public virtual void setContact(string contact) { this.contact = contact; }
        public virtual string getCompte_bancaire() { return compte_bancaire; }
        public virtual void setCompte_bancaire(string compte_bancaire) { this.compte_bancaire = compte_bancaire; }
        public virtual int getActif() { return actif; }
        public virtual void setActif(int actif) { this.actif = actif; }

        // fournisseur d'un nouveau document : il doit exister et etre actif
        public static Fournisseur charger(string id, Connection c) {
            if (vide(id)) throw new Exception("Choisissez le fournisseur");
            Fournisseur[] r = (Fournisseur[]) CGenUtil.rechercher(new Fournisseur(), null, null, c, " and id = '" + sql(id) + "'");
            if (r.Length == 0) throw new Exception("Fournisseur introuvable : " + id);
            if (r[0].getActif() != 1) throw new Exception("Le fournisseur " + r[0].getNom() + " est inactif");
            return r[0];
        }

        public override void controler(Connection c) { controlerFournisseur(c); }

        public override int updateObject(string u, Connection c) {
            controlerFournisseur(c);
            return base.updateObject(u, c);
        }

        private void controlerFournisseur(Connection c) {
            if (vide(nom)) throw new Exception("Le nom est obligatoire");
            nom = nom.Trim();
            if (!vide(email) && !Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) throw new Exception("Adresse électronique invalide : " + email);
            if (actif != 1) actif = 0;
            Fournisseur[] doublons = (Fournisseur[]) CGenUtil.rechercher(new Fournisseur(), null, null, c,
                    " and upper(nom) = upper('" + sql(nom) + "')" + (vide(id) ? "" : " and id <> '" + sql(id) + "'"));
            if (doublons.Length > 0) throw new Exception("Le fournisseur " + nom + " existe déjà");
        }

        public override void controlerDelete(Connection c) {
            string filtre = " and id_fournisseur = '" + sql(id) + "' and rownum = 1";
            if (CGenUtil.rechercher(new Commande(), null, null, c, filtre).Length > 0 || CGenUtil.rechercher(new Facture(), null, null, c, filtre).Length > 0) {
                throw new Exception("Le fournisseur " + nom + " a des documents : rendez-le inactif au lieu de le supprimer");
            }
        }

        public override void construirePK(Connection c) {
            this.preparePk("FRN", "getseq_achat_fournisseur");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }
        public override string getValColLibelle() { return nom; }
    }
}
