using System.Collections.Generic;
using JavaCompat;

namespace affichage
{
    public class ListeChamp
    {
        internal Champ[] listeChamp;
        internal Formulaire formu;

        public virtual Formulaire getFormu()
        {
            return this.formu;
        }

        public virtual void setFormu(Formulaire formu)
        {
            this.formu = formu;
        }

        public ListeChamp(Champ[] ls)
        {
            setListeChamp(ls);
        }

        public ListeChamp(List<Champ> ls)
        {
            setListeChamp(ls);
        }

        public ListeChamp(Formulaire f, List<Champ> ls)
        {
            setListeChamp(ls);
            setFormu(f);
        }

        public virtual Champ[] getListeChamp()
        {
            return this.listeChamp;
        }

        public virtual void setListeChamp(Champ[] listeChamp)
        {
            this.listeChamp = listeChamp;
        }

        public virtual void setListeChamp(List<Champ> listeCham)
        {
            int i = 0;
            this.listeChamp = new Champ[listeCham.size()];
            foreach (Champ c in listeCham)
            {
                this.listeChamp[i] = c;
                i++;
            }
        }

        public virtual void setVisible(bool sv)
        {
            foreach (Champ e in getListeChamp())
            {
                e.setVisible(sv);
            }
        }

        public virtual void setValeur(object val)
        {
            foreach (Champ e in getListeChamp())
            {
                e.setValeur(JString.valueOf(val ?? throw new System.NullReferenceException()));
            }
        }

        public virtual void setAutre(string autre)
        {
            foreach (Champ e in getListeChamp())
            {
                e.setAutre(autre);
            }
        }

        public virtual void setAutocomplete(string aff, string val, string nomT, string aW)
        {
            foreach (Champ e in getListeChamp())
            {
                e.setAutocomplete(aff, val, nomT, aW);
            }
        }

        public virtual void setDeroulanteDependante(string autre, string nomColonneFiltreAutre, string @event)
        {
            int i = 0;
            foreach (Champ e in getListeChamp())
            {
                Liste mere = (Liste)e;
                mere.setDeroulanteDependante(getFormu(), autre + "_" + i, nomColonneFiltreAutre, @event);
                i++;
            }
        }
    }
}
