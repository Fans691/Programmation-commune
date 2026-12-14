using JavaCompat;
using bean;

namespace personne
{
    // Periode d'une personne dans un logement (table HABITATION).
    //   date_debut : entree (vide = avant la tenue du registre) ; date_fin : sortie (vide = y habite toujours)
    //   Tenue a jour par l'application : chaque mouvement qui change le logement d'une personne
    //   (naissance, arrivee, demenagement, deces...) reconstruit ses periodes (reconstruire), triees par date.
    public class Habitation : ClassMAPTable
    {
        private string id;
        private string id_personne;
        private string id_logement;
        private Date date_debut;
        private Date date_fin;
        private string motif_entree;
        private string id_acte;

        public Habitation() {
            this.setNomTable("HABITATION");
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

        // Remplace les periodes de la personne par celles deduites de ses mouvements (vue HABITATION_CALCUL),
        // dans la transaction courante. Les dates peuvent etre passees ou futures, saisies dans n'importe quel ordre.
        public static void reconstruire(string idPersonne, string u, Connection c) {
            Habitation[] periodes = (Habitation[]) CGenUtil.rechercher(new HabitationCalcul(), null, null, c,
                    " and id_personne = '" + idPersonne + "'");
            using (PreparedStatement ps = c.prepareStatement("DELETE FROM HABITATION WHERE ID_PERSONNE = ?")) {
                ps.setString(1, idPersonne);
                ps.executeUpdate();
            }
            foreach (Habitation p in periodes) {
                Habitation h = new Habitation();
                h.setId_personne(p.getId_personne());
                h.setId_logement(p.getId_logement());
                h.setDate_debut(p.getDate_debut());
                h.setDate_fin(p.getDate_fin());
                h.setMotif_entree(p.getMotif_entree());
                h.setId_acte(p.getId_acte());
                h.createObject(u, c);
            }
        }

        public override void construirePK(Connection c) {
            this.preparePk("HAB", "getseq_habitation");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }
    }
}
