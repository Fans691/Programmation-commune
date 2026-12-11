namespace affichage
{
    public class ChampCompte : Champ
    {
        public ChampCompte()
        {
            setPageAppelComplete(getAc_classeMapping(), getAc_valeur(), getAc_nomTable());
        }

        public ChampCompte(string nomChamp, Formulaire f) : base(nomChamp)
        {
            setFormulaire(f);
            if (f.isEstFille() == true)
            {
                Champ.setPageAppelCompletePropre(f.getChampFille(nomChamp), "mg.cnaps.compta.ComptaCompte", nomChamp, "compta_compte", "", "", "");
            }
            else
            {
                setPageAppelCompletePropre("mg.cnaps.compta.ComptaCompte", nomChamp, "compta_compte", "", "", "");
            }
        }

        public ChampCompte(string nomChamp, Formulaire f, string aWhere) : base(nomChamp)
        {
            setFormulaire(f);
            if (f.isEstFille() == true)
            {
                Champ.setPageAppelCompletePropre(f.getChampFille(nomChamp), "mg.cnaps.compta.ComptaCompte", nomChamp, "compta_compte", "", "", aWhere);
            }
            else
            {
                setPageAppelCompletePropre("mg.cnaps.compta.ComptaCompte", nomChamp, "compta_compte", "", "", aWhere);
            }
        }

        public ChampCompte(string nomChamp, string ac_classeMapping, string ac_valeur, string ac_nomTable) : base(nomChamp)
        {
            setAc_classeMapping(ac_classeMapping);
            setAc_valeur(ac_valeur);
            setAc_nomTable(ac_nomTable);
            setPageAppelCompletePropre(getAc_classeMapping(), getAc_valeur(), getAc_nomTable(), "", "", "");
        }

        public ChampCompte(string nomChamp, string ac_classeMapping, string ac_valeur, string ac_nomTable, string aWhere) : base(nomChamp)
        {
            setAc_classeMapping(ac_classeMapping);
            setAc_valeur(ac_valeur);
            setAc_nomTable(ac_nomTable);
            setPageAppelCompletePropre(getAc_classeMapping(), getAc_valeur(), getAc_nomTable(), "", "", aWhere);
        }
    }
}
