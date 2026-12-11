namespace affichage
{
    public class ChampCompteRecherchePrecis : Champ
    {
        public ChampCompteRecherchePrecis()
        {
            setRecherchePrecis(true);
        }

        public ChampCompteRecherchePrecis(string nomChamp, Formulaire f) : base(nomChamp)
        {
            setFormulaire(f);
            if (f != null)
            {
                Champ c = f.getChamp(nomChamp);
                if (c != null)
                    c.setRecherchePrecis(true);
            }
        }
    }
}
