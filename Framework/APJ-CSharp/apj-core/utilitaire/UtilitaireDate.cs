using System;
using JavaCompat;

namespace utilitaire
{
    public class UtilitaireDate
    {
        public static int differenceEntreDeuxDate(JDate debut, JDate fin)
        {
            long MILLISECONDS_PER_DAY = 86400000L;
            long delta = 0L;
            if (debut.before(fin))
            {
                delta = fin.getTime() - debut.getTime();
            }
            else
            {
                delta = debut.getTime() - fin.getTime();
            }
            return (int)(delta / 86400000L);
        }

        public static Date stringToDate(string format, string daty)
        {
            Date retour = null;
            try
            {
                // Java : daty == "" compare les references (vrai seulement pour le litteral "")
                if (daty == null || object.ReferenceEquals(daty, ""))
                {
                    return null;
                }
                SimpleDateFormat sdf = new SimpleDateFormat(format);
                JDate convertedCurrentDate = sdf.parse(daty);
                retour = new Date(convertedCurrentDate.getTime());
                string date = sdf.format(convertedCurrentDate);
                Console.WriteLine(date);
            }
            catch (Exception e)
            {
                e.printStackTrace();
                Console.WriteLine("Error parsing date");
            }
            return retour;
        }
    }
}
