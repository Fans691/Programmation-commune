using System.Reflection;
using bean;
using JavaCompat;
using user;
using utilitaire;
using Champ = affichage.Champ;
using BeanChamp = bean.Champ;

namespace affichage
{
    public class PageUpdateTableau : PageInsert
    {
        private ClassMAPTable critere;

        public PageUpdateTableau(ClassMAPTable o, HttpServletRequest req, UserEJB u, ClassMAPTable[] id)
        {
            setCritere(o);
            setReq(req);
            setUtilisateur(u);
            makeCritere();
            getData(id);
            makeFormulaire();
            if (getFormu().getChamp("id") != null)
            {
                getFormu().getChamp("id").setAutre("readonly");
            }
        }

        public virtual void getData(ClassMAPTable[] id)
        {
            if (id == null || id.Length == 0)
            {
                throw new System.Exception("Pas de resultat pour votre consultation");
            }
            setNombreLigne(id.Length);
            setBase(id[0]);
            setBaseTableau(id);
        }

        public override void makeHtml() { }

        public override void makeCritere()
        {
            string valeur = getReq().getParameter(getCritere().getAttributIDName());
            FieldInfo f = CGenUtil.getField(getCritere(), getCritere().getAttributIDName());
            CGenUtil.setValChamp(getCritere(), f, valeur);
        }

        public override void makeFormulaire()
        {
            this.formu = new Formulaire();
            Champ[][] t = (Champ[][])null;
            BeanChamp[] f = ListeColonneTable.getFromListe(getBase(), null);
            t = new Champ[(getBaseTableau()).Length][];
            for (int k = 0; k < t.Length; k++) t[k] = new Champ[f.Length];
            for (int j = 0; j < (getBaseTableau()).Length; j++)
            {
                ClassMAPTable liste = getBaseTableau()[j];
                for (int i = 0; i < f.Length; i++)
                {
                    t[j][i] = new Champ(f[i].getNomColonne());
                    t[j][i].setLibelle(f[i].getNomColonne());
                    if (f[i].getNomColonne().compareToIgnoreCase(getBase().getAttributIDName()) == 0)
                    {
                        t[j][i].setType("hidden");
                    }
                    if (f[i].getNomColonne().compareToIgnoreCase(getBase().getAttributIDName()) == 0) t[j][i].setType("hidden");
                    if (f[i].getTypeJava().compareToIgnoreCase("java.sql.Date") == 0)
                    {
                        object ret = CGenUtil.getValeurFieldByMethod(getBaseTableau()[j], f[i].getNomColonne());
                        string valDate = null; if (ret != null) valDate = JString.valueOf(ret);
                        t[j][i] = new ChampDate(f[i].getNomColonne(), "UPDATE");
                        t[j][i].setLibelle(f[i].getNomColonne());
                        t[j][i].setValeur(valDate);
                    }
                    if (f[i].getTypeJava().compareToIgnoreCase("double") == 0)
                    {
                        double val = (double)CGenUtil.getValeurFieldByMethod(getBaseTableau()[j], f[i].getNomColonne());
                        t[j][i].setValeur(Utilitaire.doubleWithoutExponential(val));
                    }
                    else
                    {
                        t[j][i].setValeur(JString.valueOf(CGenUtil.getValeurFieldByMethod(getBaseTableau()[j], f[i].getNomColonne())));
                    }
                    this.formu.setListeChamp(t[j]);
                }
            }
            this.formu.setListeChampTableau(t);
            this.formu.setObjet(this.critere);
            this.formu.setNbLigne(getNombreLigne());
        }

        public override ClassMAPTable getCritere()
        {
            return this.critere;
        }

        public override void setCritere(ClassMAPTable critere)
        {
            this.critere = critere;
        }
    }
}
