using JavaCompat;
using bean;

namespace personne
{
    // Adresse d'une personne = periode dans un logement (table ADRESSE, completee par la migration 14122026004 ;
    // colonnes Cinema IDPERSONNE / ADRESSE / ETAT conservees).
    //   date_debut : entree (sans mouvement d'entree : date de naissance) ; date_fin : sortie (vide = y habite toujours)
    //   Tenue a jour par l'application : chaque mouvement qui change le logement d'une personne
    //   (naissance, arrivee, demenagement, deces, nouvelle adresse...) reconstruit ses adresses (reconstruire), triees par date.
    public class Adresse : ClassMAPTable
    {
        private string id;
        private string idpersonne;
        private string id_logement;
        private string adresse;
        private Date date_debut;
        private Date date_fin;
        private string motif_entree;
        private string id_acte;
        private int etat;

        public Adresse() {
            this.setNomTable("ADRESSE");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getIdpersonne() { return idpersonne; }
        public virtual void setIdpersonne(string idpersonne) { this.idpersonne = idpersonne; }

        public virtual string getId_logement() { return id_logement; }
        public virtual void setId_logement(string id_logement) { this.id_logement = id_logement; }

        public virtual string getAdresse() { return adresse; }
        public virtual void setAdresse(string adresse) { this.adresse = adresse; }

        public virtual Date getDate_debut() { return date_debut; }
        public virtual void setDate_debut(Date date_debut) { this.date_debut = date_debut; }

        public virtual Date getDate_fin() { return date_fin; }
        public virtual void setDate_fin(Date date_fin) { this.date_fin = date_fin; }

        public virtual string getMotif_entree() { return motif_entree; }
        public virtual void setMotif_entree(string motif_entree) { this.motif_entree = motif_entree; }

        public virtual string getId_acte() { return id_acte; }
        public virtual void setId_acte(string id_acte) { this.id_acte = id_acte; }

        public virtual int getEtat() { return etat; }
        public virtual void setEtat(int etat) { this.etat = etat; }

        // Remplace les adresses de la personne par celles deduites de ses mouvements (vue ADRESSE_CALCUL),
        // dans la transaction courante. Les dates peuvent etre passees ou futures, saisies dans n'importe quel ordre.
        public static void reconstruire(string idPersonne, string u, Connection c) {
            Adresse[] periodes = (Adresse[]) CGenUtil.rechercher(new AdresseCalcul(), null, null, c,
                    " and idpersonne = '" + idPersonne + "'");
            using (PreparedStatement ps = c.prepareStatement("DELETE FROM ADRESSE WHERE IDPERSONNE = ? AND ID_LOGEMENT IS NOT NULL")) {
                ps.setString(1, idPersonne);
                ps.executeUpdate();
            }
            foreach (Adresse p in periodes) {
                Adresse a = new Adresse();
                a.setIdpersonne(p.getIdpersonne());
                a.setId_logement(p.getId_logement());
                a.setAdresse(p.getAdresse());
                a.setDate_debut(p.getDate_debut());
                a.setDate_fin(p.getDate_fin());
                a.setMotif_entree(p.getMotif_entree());
                a.setId_acte(p.getId_acte());
                a.setEtat(1);
                a.createObject(u, c);
            }
        }

        public override void construirePK(Connection c) {
            this.preparePk("ADR", "getseq_adresse");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }
    }
}
