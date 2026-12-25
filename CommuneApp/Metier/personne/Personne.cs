using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using Logement = logement.Logement;

namespace personne
{
    // Personne (table PERSONNE) : habitant d'un logement (id_logement = logement ACTUEL, vide si inconnu).
    // Champs = colonnes (regle du framework) : DATE_NAISSANCE -> date_naissance -> getDate_naissance()
    public class Personne : ClassMAPTable
    {
        private string id;
        private string nom;
        private string prenom;
        private Date date_naissance;
        private string lieu_naissance;
        private string sexe;
        private string numero_cin;
        private string nationalite;
        private string profession;
        private string telephone;
        private string adresse;
        private string id_logement;
        private Date date_deces;   // renseignee par la validation d'un acte de deces

        public Personne() {
            this.setNomTable("PERSONNE");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getNom() { return nom; }
        public virtual void setNom(string nom) { this.nom = nom; }

        public virtual string getPrenom() { return prenom; }
        public virtual void setPrenom(string prenom) { this.prenom = prenom; }

        public virtual Date getDate_naissance() { return date_naissance; }
        public virtual void setDate_naissance(Date date_naissance) { this.date_naissance = date_naissance; }

        public virtual string getLieu_naissance() { return lieu_naissance; }
        public virtual void setLieu_naissance(string lieu_naissance) { this.lieu_naissance = lieu_naissance; }

        public virtual string getSexe() { return sexe; }
        public virtual void setSexe(string sexe) { this.sexe = sexe; }

        public virtual string getNumero_cin() { return numero_cin; }
        public virtual void setNumero_cin(string numero_cin) { this.numero_cin = numero_cin; }

        public virtual string getNationalite() { return nationalite; }
        public virtual void setNationalite(string nationalite) { this.nationalite = nationalite; }

        public virtual string getProfession() { return profession; }
        public virtual void setProfession(string profession) { this.profession = profession; }

        public virtual string getTelephone() { return telephone; }
        public virtual void setTelephone(string telephone) { this.telephone = telephone; }

        public virtual string getAdresse() { return adresse; }
        public virtual void setAdresse(string adresse) { this.adresse = adresse; }

        public virtual string getId_logement() { return id_logement; }
        public virtual void setId_logement(string id_logement) { this.id_logement = id_logement; }

        public virtual Date getDate_deces() { return date_deces; }
        public virtual void setDate_deces(Date date_deces) { this.date_deces = date_deces; }

        public virtual bool estDecede() { return date_deces != null; }

        // age en annees revolues a une date (-1 si date de naissance inconnue)
        public virtual int getAge(Date aLaDate) {
            if (date_naissance == null) return -1;
            LocalDate n = date_naissance.toLocalDate();
            LocalDate d = aLaDate == null ? LocalDate.now() : aLaDate.toLocalDate();
            int age = d.getYear() - n.getYear();
            if (d.getMonthValue() < n.getMonthValue() || (d.getMonthValue() == n.getMonthValue() && d.getDayOfMonth() < n.getDayOfMonth())) age--;
            return age;
        }

        // personne existante, sinon erreur
        public static Personne charger(string id, Connection c) {
            if (id == null || id.isEmpty()) throw new Exception("Personne non renseignee");
            Personne[] p = (Personne[]) CGenUtil.rechercher(new Personne(), null, null, c, " and id = '" + id.Replace("'", "''") + "'");
            if (p.Length == 0) throw new Exception("Personne introuvable : " + id);
            return p[0];
        }

        public override void controler(Connection c) {
            controlerPersonne(c);
        }

        public override int updateObject(string u, Connection c) {
            controlerPersonne(c);
            return base.updateObject(u, c);
        }

        public virtual void controlerPersonne(Connection c) {
            if (nom == null || nom.trim().isEmpty()) throw new Exception("Le nom est obligatoire");
            nom = nom.trim();
            if (sexe != null && !sexe.trim().isEmpty()) {
                sexe = sexe.trim().ToUpper();
                if (!sexe.Equals("M") && !sexe.Equals("F") && !sexe.Equals("AUTRE")) {
                    throw new Exception("Sexe invalide : M, F ou AUTRE");
                }
            }
            if (date_deces != null && date_naissance != null && date_deces.toLocalDate().isBefore(date_naissance.toLocalDate())) {
                throw new Exception("La date de deces est avant la date de naissance");
            }
            if (numero_cin != null && !numero_cin.trim().isEmpty()) {
                numero_cin = numero_cin.trim().Replace(" ", "");
                if (!numero_cin.matches("[0-9]{12}")) throw new Exception("Le numero CIN doit contenir 12 chiffres");
                // deux personnes ne peuvent pas avoir le meme CIN (contrainte UQ_PERS_CIN)
                Personne[] memeCin = (Personne[]) CGenUtil.rechercher(new Personne(), null, null, c,
                        " and numero_cin = '" + numero_cin + "'" + (id != null && !id.isEmpty() ? " and id <> '" + id + "'" : ""));
                if (memeCin.Length > 0) {
                    throw new Exception("Le CIN " + numero_cin + " appartient deja a " + memeCin[0].getNom() + " (" + memeCin[0].getId() + ")");
                }
            }
            if (id_logement != null && !id_logement.isEmpty()) {
                Logement[] logements = (Logement[]) CGenUtil.rechercher(new Logement(), null, null, c, " and id = '" + id_logement + "'");
                if (logements.Length == 0) throw new Exception("Logement introuvable : " + id_logement);
            }
        }

        // une personne qui a des factures ou des devis (elle est le client des ventes) reste dans le registre
        public override void controlerDelete(Connection c) {
            string filtre = " and id_client = '" + id.Replace("'", "''") + "' and rownum = 1";
            if (CGenUtil.rechercher(new vente.Facture(), null, null, c, filtre).Length > 0
                    || CGenUtil.rechercher(new vente.Commande(), null, null, c, filtre).Length > 0) {
                throw new Exception(getValColLibelle() + " a des factures ou des devis : cette personne ne se supprime pas");
            }
        }

        public override void construirePK(Connection c) {
            this.preparePk("PRS", "getseq_personne");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }

        public override string getValColLibelle() {
            return prenom == null || prenom.isEmpty() ? nom : nom + " " + prenom;
        }
    }
}
