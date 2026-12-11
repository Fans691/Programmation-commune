using bean;
using JavaCompat;

namespace affichage
{
    public class CalendrierElement : PageRecherche
    {
        private string colDate;
        private string colTitre;
        private string colHeure;
        private string lienClick;
        private string nomTable;
        private string nomClasse;
        private string couleur;
        private string colHeureFin;
        private string colStatut;
        private string[] valStatut;
        private string[] affStatut;
        private string[] couleurStatut;

        public virtual string[] getCouleurStatut()
        {
            return this.couleurStatut;
        }

        public virtual void setCouleurStatut(string[] couleurStatut)
        {
            this.couleurStatut = couleurStatut;
        }

        public virtual string getColStatut()
        {
            return this.colStatut;
        }

        public virtual void setColStatut(string colStatut)
        {
            this.colStatut = colStatut;
        }

        public virtual string[] getValStatut()
        {
            return this.valStatut;
        }

        public virtual void setValStatut(string[] valStatut)
        {
            this.valStatut = valStatut;
        }

        public virtual string[] getAffStatut()
        {
            return this.affStatut;
        }

        public virtual void setAffStatut(string[] affStatut)
        {
            this.affStatut = affStatut;
        }

        public virtual void setStatut(string colStatut, string[] valStatut, string[] affStatut, string[] couleurStatut)
        {
            this.colStatut = colStatut;
            this.valStatut = valStatut;
            this.affStatut = affStatut;
            this.couleurStatut = couleurStatut;
        }

        public virtual string getColHeureFin()
        {
            return this.colHeureFin;
        }

        public virtual void setColHeureFin(string colHeureFin)
        {
            this.colHeureFin = colHeureFin;
        }

        public virtual string getCouleur()
        {
            return this.couleur;
        }

        public virtual void setCouleur(string couleur)
        {
            this.couleur = couleur;
        }

        public virtual string getLienClick()
        {
            return this.lienClick;
        }

        public virtual void setLienClick(string lienClick)
        {
            this.lienClick = lienClick;
        }

        public virtual string getNomClasse()
        {
            return this.nomClasse;
        }

        public virtual void setNomClasse(string nomClasse)
        {
            this.nomClasse = nomClasse;
        }

        public virtual string getNomTable()
        {
            return this.nomTable;
        }

        public virtual void setNomTable(string nomTable)
        {
            this.nomTable = nomTable;
        }

        public virtual string getColHeure()
        {
            return this.colHeure;
        }

        public virtual void setColHeure(string colHeure)
        {
            this.colHeure = colHeure;
        }

        public virtual string getColDate()
        {
            return this.colDate;
        }

        public virtual void setColDate(string colDate)
        {
            this.colDate = colDate;
        }

        public virtual string getColTitre()
        {
            return this.colTitre;
        }

        public virtual void setColTitre(string colTitre)
        {
            this.colTitre = colTitre;
        }

        public CalendrierElement(ClassMAPTable o, HttpServletRequest req, string[] vrt, string[] listInterval)
            : base(o, req, vrt, listInterval, 4, new string[0], 0)
        {
        }

        public CalendrierElement(ClassMAPTable o, HttpServletRequest req)
            : base(o, req, new string[0], new string[0], 4, new string[0], 0)
        {
        }

        public CalendrierElement(ClassMAPTable o, HttpServletRequest req, string colDate, string nomTable, string nomClasse, string colTitre)
            : base(o, req, new string[0], new string[0], 4, new string[0], 0)
        {
            this.colDate = colDate;
            this.nomClasse = nomClasse;
            this.colTitre = colTitre;
            this.nomTable = nomTable;
        }
    }
}
