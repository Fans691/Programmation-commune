using JavaCompat;
using bean;

namespace acte
{
    // Mention en marge d'un acte valide (table MENTION_MARGINALE) : un acte inscrit ne se modifie pas,
    // les evenements posterieurs (mariage, divorce, deces) s'y ajoutent en mention. Creees automatiquement.
    public class MentionMarginale : ClassMAPTable
    {
        private string id;
        private string id_acte;
        private string id_acte_origine;
        private Date date_mention;
        private string texte;
        private string iduser;

        public MentionMarginale() {
            this.setNomTable("MENTION_MARGINALE");
        }

        public virtual string getId() { return id; }
        public virtual void setId(string id) { this.id = id; }

        public virtual string getId_acte() { return id_acte; }
        public virtual void setId_acte(string id_acte) { this.id_acte = id_acte; }

        public virtual string getId_acte_origine() { return id_acte_origine; }
        public virtual void setId_acte_origine(string id_acte_origine) { this.id_acte_origine = id_acte_origine; }

        public virtual Date getDate_mention() { return date_mention; }
        public virtual void setDate_mention(Date date_mention) { this.date_mention = date_mention; }

        public virtual string getTexte() { return texte; }
        public virtual void setTexte(string texte) { this.texte = texte; }

        public virtual string getIduser() { return iduser; }
        public virtual void setIduser(string iduser) { this.iduser = iduser; }

        public static MentionMarginale ajouter(string idActe, string idActeOrigine, Date date, string texte, string u, Connection c) {
            MentionMarginale m = new MentionMarginale();
            m.setId_acte(idActe);
            m.setId_acte_origine(idActeOrigine);
            m.setDate_mention(date ?? utilitaire.Utilitaire.dateDuJourSql());
            m.setTexte(texte);
            m.setIduser(u);
            m.createObject(u, c);
            return m;
        }

        public override void construirePK(Connection c) {
            this.preparePk("MEN", "getseq_mention_marginale");
            this.setId(makePK(c));
        }

        public override string getTuppleID() { return id; }

        public override string getAttributIDName() { return "id"; }
    }
}
