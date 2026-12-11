using System.Collections.Generic;
using JavaCompat;
using utilitaire;

namespace affichage
{
    public class ObjectChart
    {
        internal string x;
        internal double y;
        internal string key;

        public ObjectChart(string x, string y, string key)
        {
            setX(x);
            setY(y);
            setKey(key);
        }

        public virtual string getDataToString()
        {
            return JString.format("%s;%s;%s;", new object[] { Utilitaire.champNull(this.x), this.y, Utilitaire.champNull(this.key) });
        }

        public ObjectChart(string x, string y)
        {
            setX(x);
            setY(y);
        }

        public ObjectChart(string x, double[] liste)
        {
            setX(x);
        }

        public ObjectChart() { }

        public virtual string getX()
        {
            return this.x;
        }

        public virtual void setY(string y)
        {
            if (y != null)
            {
                NumberFormat nf = NumberFormat.getInstance(Locale.FRENCH);
                this.y = JNumbers.doubleValue(nf.parse(y));
            }
        }

        public virtual void setY(double Y)
        {
            this.y = this.y;
        }

        public virtual double getY()
        {
            return this.y;
        }

        public virtual void setX(string x)
        {
            this.x = x;
        }

        public static List<ObjectChart> getListe(string[][] data, int x, int y)
        {
            int taille = 0;
            if (data != null)
            {
                taille = data.Length;
            }
            List<ObjectChart> liste = new List<ObjectChart>(taille);
            for (int i = 0; i < taille; i++)
            {
                liste.add(new ObjectChart(data[i][x], data[i][y]));
            }
            return liste;
        }

        public virtual string getKey()
        {
            return this.key;
        }

        public virtual void setKey(string key)
        {
            this.key = key;
        }
    }
}
