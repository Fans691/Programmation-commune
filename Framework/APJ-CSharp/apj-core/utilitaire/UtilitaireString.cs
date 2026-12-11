using JavaCompat;

namespace utilitaire
{
    public class UtilitaireString
    {
        public static bool testMotDansUnePhrase(string phrase, int indice, string mot)
        {
            char[] ph = phrase.toCharArray();
            char[] mo = mot.toCharArray();
            for (int i = 0; i < mo.Length; i++)
            {
                if (i + indice > ph.Length - 1 || Character.toLowerCase(mo[i]) != Character.toLowerCase(ph[indice + i]))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
