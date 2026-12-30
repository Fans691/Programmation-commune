using System;
using JavaCompat;
using bean;
using CGenUtil = bean.CGenUtil;
using ClassMAPTable = bean.ClassMAPTable;
using Commune = commune.Commune;
using static commerce.Outils;

namespace caisse
{
    // Caisse d'une commune (table CAISSE_COMMUNE) : especes, compte bancaire ou mobile money.
    // La premiere caisse d'une commune est la sienne, creee avec elle et a son nom : « Caisse Commune Antananarivo ».
    // Elle recoit aussi les actes payes (vue TRESORERIE_JOURNAL). Les autres s'ajoutent par la page « Nouvelle caisse ».
    //   solde_initial : argent present a l'ouverture ; le solde actuel est calcule (vue CAISSE_COMMUNE_LIB)
    public class Caisse : ClassMAPTable
    {
        private const string PREFIXE = "Caisse Commune ";

        private string id;
        private string nom;
        private string id_commune;
        private string type_caisse;
        private double solde_initial;
        private int actif = 1;

        public Caisse() {
            this.setNomTable("CAISSE_COMMUNE");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }
        public virtual string getNom() { return nom; }
        public virtual void setNom(string nom) { this.nom = nom; }
        public virtual string getId_commune() { return id_commune; }
        public virtual void setId_commune(string id_commune) { this.id_commune = id_commune; }
        public virtual string getType_caisse() { return type_caisse; }
        public virtual void setType_caisse(string type_caisse) { this.type_caisse = type_caisse; }
        public virtual double getSolde_initial() { return solde_initial; }
        public virtual void setSolde_initial(double solde_initial) { this.solde_initial = solde_initial; }
        public virtual int getActif() { return actif; }
        public virtual void setActif(int actif) { this.actif = actif; }

        public static Caisse charger(string id, Connection c) {
            if (vide(id)) throw new Exception("Choisissez la caisse");
            Caisse[] r = (Caisse[]) CGenUtil.rechercher(new Caisse(), null, null, c, " and id = '" + sql(id) + "'");
            if (r.Length == 0) throw new Exception("Caisse introuvable : " + id);
            return r[0];
        }

        // mode de paiement d'une operation qui ne le precise pas : celui de la caisse
        public virtual string modePaiement() {
            if ("BANQUE".Equals(type_caisse)) return "VIREMENT";
            return "MOBILE_MONEY".Equals(type_caisse) ? "MOBILE_MONEY" : "ESPECES";
        }

        // ================= LA CAISSE DE LA COMMUNE =================

        // Caisse de la commune : la premiere, creee avec elle (Commune.createObject), ou ici pour une commune ajoutee directement en base.
        public static Caisse deLaCommune(string idCommune, string u, Connection c) {
            Caisse caisse = premiere(idCommune, c);
            if (caisse != null) return caisse;
            Commune commune = ((Commune[]) CGenUtil.rechercher(new Commune(), null, null, c, " and id = '" + sql(idCommune) + "'"))[0];
            caisse = new Caisse();
            caisse.nom = PREFIXE + commune.getNom();
            caisse.id_commune = idCommune;
            caisse.type_caisse = "ESPECES";
            caisse.createObject(u, c);
            return caisse;
        }

        // la commune a change de nom : sa caisse aussi (Commune.updateObject) ; un autre nom, choisi a la main, est garde
        public static void renommer(Commune commune, string u, Connection c) {
            Caisse caisse = deLaCommune(commune.getId(), u, c);
            string nom = PREFIXE + commune.getNom();
            if (!caisse.nom.StartsWith(PREFIXE) || caisse.nom.Equals(nom)) return;
            caisse.nom = nom;
            caisse.updateObject(u, c);
        }

        private static Caisse premiere(string idCommune, Connection c) {
            Caisse[] r = (Caisse[]) CGenUtil.rechercher(new Caisse(), null, null, c, " and id_commune = '" + sql(idCommune) + "' order by id");
            return r.Length == 0 ? null : r[0];
        }

        private bool estCaisseCommune(Connection c) { return premiere(id_commune, c).id.Equals(id); }

        // ================= ENREGISTREMENT =================

        public override void controler(Connection c) {
            controlerCaisse(c);
        }

        public override int updateObject(string u, Connection c) {
            if (!charger(id, c).id_commune.Equals(id_commune)) throw new Exception("Une caisse reste dans sa commune");
            controlerCaisse(c);
            if (actif == 0 && estCaisseCommune(c)) throw new Exception("La caisse de la commune reste ouverte : elle reçoit les actes payés");
            int r = base.updateObject(u, c);
            CaisseLib apres = CaisseLib.charger(id, c);
            if (apres.getSolde() < 0) throw new Exception("Avec ce solde à l'ouverture, il manquerait " + ariary(-apres.getSolde()) + " dans " + nom);
            if (actif == 0 && apres.getSolde() != 0) throw new Exception(nom + " contient " + ariary(apres.getSolde()) + " : virez cet argent vers une autre caisse avant de la fermer");
            return r;
        }

        private void controlerCaisse(Connection c) {
            if (vide(nom)) throw new Exception("Le nom de la caisse est obligatoire");
            if (vide(id_commune)) throw new Exception("Choisissez la commune");
            Commune.verrouiller(id_commune, c);
            nom = nom.Trim();
            if (!"ESPECES".Equals(type_caisse) && !"BANQUE".Equals(type_caisse) && !"MOBILE_MONEY".Equals(type_caisse)) throw new Exception("Choisissez le type de caisse");
            solde_initial = arrondir((decimal) solde_initial);
            if (solde_initial < 0) throw new Exception("Le solde à l'ouverture ne peut pas être négatif");
            if (actif != 1) actif = 0;
            object[] doublons = CGenUtil.rechercher(new Caisse(), null, null, c,
                    " and id_commune = '" + sql(id_commune) + "' and upper(nom) = upper('" + sql(nom) + "')" + (vide(id) ? "" : " and id <> '" + sql(id) + "'"));
            if (doublons.Length > 0) throw new Exception("La commune a déjà une caisse nommée " + nom);
        }

        public override void controlerDelete(Connection c) {
            if (estCaisseCommune(c)) throw new Exception("La caisse de la commune ne se supprime pas");
            object[] mouvements = CGenUtil.rechercher(new MouvementCaisse(), null, null, c, " and id_caisse = '" + sql(id) + "' and rownum = 1");
            if (mouvements.Length > 0) throw new Exception(nom + " a des mouvements : fermez-la au lieu de la supprimer");
        }

        public override void construirePK(Connection c) {
            this.preparePk("CSE", "getseq_caisse_commune");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }
        public override string getAttributIDName() { return "id"; }
        public override string getValColLibelle() { return nom; }
    }
}
