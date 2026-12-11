using System.Reflection;
using bean;
using JavaCompat;
using user;
using utilitaire;
using Champ = affichage.Champ;
using BeanChamp = bean.Champ;

namespace affichage
{
    public class PageUpdate : PageInsert
    {
        private ClassMAPTable critere;

        public PageUpdate(ClassMAPTable o, HttpServletRequest req, UserEJB u)
        {
            if (req.getParameter("acte") != null && req.getParameter("acte").equalsIgnoreCase("dupliquer"))
            {
                setCritere(o);
                setReq(req);
                setUtilisateur(u);
                makeCritere();
                getData();
                getBase().setTuppleId(null);
                makeFormulaire();
                if (getFormu().getChamp(getBase().getAttributIDName()) != null)
                {
                    getFormu().getChamp(getBase().getAttributIDName()).setDefaut(null);
                    getFormu().getChamp(getBase().getAttributIDName()).setValeur(null);
                }
            }
            else
            {
                setCritere(o);
                setReq(req);
                setUtilisateur(u);
                makeCritere();
                getData();
                makeFormulaire();
                if (getFormu().getChamp("id") != null)
                {
                    getFormu().getChamp("id").setAutre("readonly");
                }
            }
        }

        public override void getData()
        {
            ClassMAPTable[] result = (ClassMAPTable[])getUtilisateur().getData(getCritere(), null, null, null, "");
            if (result == null || result.Length == 0)
            {
                throw new System.Exception("Pas de resultat pour votre consultation");
            }
            setBase(result[0]);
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
            Champ[] t = null;
            BeanChamp[] f = ListeColonneTable.getFromListe(getBase(), null);
            t = new Champ[f.Length];
            for (int i = 0; i < t.Length; i++)
            {
                t[i] = new Champ(f[i].getNomColonne());
                t[i].setLibelle(f[i].getNomColonne());
                if (f[i].getNomColonne().compareToIgnoreCase(getBase().getAttributIDName()) == 0)
                {
                    t[i].setAutre("readonly");
                }
                if (f[i].getTypeJava().compareToIgnoreCase("java.sql.Date") == 0)
                {
                    object ret = CGenUtil.getValeurFieldByMethod(getBase(), f[i].getNomColonne());
                    string valDate = null; if (ret != null) valDate = JString.valueOf(ret);
                    t[i] = new ChampDate(f[i].getNomColonne(), "UPDATE");
                    t[i].setLibelle(f[i].getNomColonne());
                    t[i].setValeur(valDate);
                }
                if (f[i].getTypeJava().compareToIgnoreCase("double") == 0)
                {
                    double val = (double)CGenUtil.getValeurFieldByMethod(getBase(), f[i].getNomColonne());
                    t[i].setValeur(Utilitaire.doubleWithoutExponential(val));
                }
                else
                {
                    t[i].setValeur(JString.valueOf(CGenUtil.getValeurFieldByMethod(getBase(), f[i].getNomColonne())));
                }
                t[i].setUserEJB(getUtilisateur());
            }
            this.formu.setListeChamp(t);
            this.formu.setObjet(this.critere);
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
