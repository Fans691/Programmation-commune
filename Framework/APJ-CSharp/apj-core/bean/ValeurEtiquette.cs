using System;
using utilitaire;

namespace bean
{
    public class ValeurEtiquette
    {
        internal string valeur;
        internal string lien;
        internal string type = "valeur";
        internal string align = "right";

        public virtual string getAlign()
        {
            return this.align;
        }

        public virtual void setAlign(string align)
        {
            this.align = align;
        }

        public virtual string getType()
        {
            return this.type;
        }

        public virtual void setType(string type)
        {
            this.type = type;
        }

        public virtual string getValeur()
        {
            return this.valeur;
        }

        public virtual void setValeur(string valeur)
        {
            this.valeur = valeur;
        }

        public virtual string getLien()
        {
            return this.lien;
        }

        public virtual void setLien(string lien)
        {
            this.lien = lien;
        }

        public ValeurEtiquette(string val, string lie)
        {
            setValeur(formatter(val));
            setLien(lie);
            setType("entete");
            setAlign("left");
        }

        public ValeurEtiquette(double val, string lie)
        {
            setValeur(Utilitaire.formaterAr(val));
            setLien(lie);
        }

        public ValeurEtiquette(ValeurCroises v)
        {
            if (v != null)
            {
                if (v.getListeVal() != null && (v.getListeVal()).Length > 0)
                {
                    string retour = "";
                    for (int i = 0; i < (v.getListeVal()).Length; i++)
                    {
                        retour = retour + Utilitaire.formaterAr(v.getListeVal()[i]);
                        if (i < (v.getListeVal()).Length - 1) retour = retour + "<BR>";
                    }
                    setValeur(retour);
                }
                else
                {
                    setValeur(Utilitaire.formaterAr(v.getValeur()));
                }
                setLien(v.getLien());
            }
        }

        public static string formatter(string val)
        {
            try
            {
                bool dat = Utilitaire.isValidDate(val, "yyyy-mm-dd");
                bool dat2 = Utilitaire.isValidDate(val, "yy-mm-dd");
                if (dat || dat2) return Utilitaire.formatterDaty(val);
                return val;
            }
            catch (Exception)
            {
                return val;
            }
        }
    }
}
