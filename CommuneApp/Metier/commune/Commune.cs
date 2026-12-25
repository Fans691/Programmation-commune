using System;
using JavaCompat;
using bean;
using commerce;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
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

        // la commune recoit sa caisse, a son nom : « Caisse Commune Antananarivo » (actes payes, ventes, achats)
        public override ClassMAPTable createObject(string u, Connection c) {
            base.createObject(u, c);
            caisse.Caisse.deLaCommune(id, u, c);
            return this;
        }

        // Ventes, achats, stock et caisses : une seule operation a la fois par commune. La ligne de la commune est verrouillee
        // jusqu'a la fin de la transaction ; une operation simultanee attend, puis relit des quantites et des soldes a jour.
        public static void verrouiller(string id, Connection c) {
            using (PreparedStatement ps = c.prepareStatement("SELECT ID FROM COMMUNE WHERE ID = ? FOR UPDATE")) {
                ps.setString(1, id);
                ResultSet rs = ps.executeQuery();
                bool trouvee = rs.next();
                rs.close();
                if (!trouvee) throw new Exception("Commune introuvable : " + id);
            }
        }

        // modification ; la caisse de la commune suit son nom
        public override int updateObject(string u, Connection c) {
            controlerCommune(c);
            int r = base.updateObject(u, c);
            caisse.Caisse.renommer(this, u, c);
            return r;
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
            // ventes, achats et stock (la base les supprimerait avec la commune)
            Document[] documents = { new vente.Facture(), new vente.Commande(), new achat.Demande(), new achat.Commande(), new achat.Facture(), new stock.Bon() };
            foreach (Document d in documents) {
                if (CGenUtil.rechercher(d, null, null, c, " and id_commune = '" + id + "' and rownum = 1").Length > 0) {
                    throw new Exception("La commune a des ventes, des achats ou du stock : elle ne peut pas etre supprimee");
                }
            }
            if (CGenUtil.rechercher(new caisse.Journal(), null, null, c, " and id_commune = '" + id + "' and rownum = 1").Length > 0) {
                throw new Exception("La commune a des mouvements de caisse : elle ne peut pas etre supprimee");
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
