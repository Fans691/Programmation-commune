using System;
using System.Collections.Generic;
using bean;
using JavaCompat;

namespace historique
{
    [Serializable]
    public class HistoriqueUtil : GenUtil, ICloneable
    {
        public HistoriqueUtil() : base("Historique", "historique.MapHistorique")
        {
            Console.WriteLine("ca y ets");
        }

        public virtual object Clone()
        {
            return MemberwiseClone();
        }

        public virtual int testException()
        {
            try
            {
                throw new Exception("HistoriqueUtil");
            }
            catch (Exception ex)
            {
                throw new Exception("Exception aty @ " + ex.getMessage());
            }
        }

        public virtual MapHistorique[] rechercheById(string @ref)
        {
            MapHistorique[] retour = (MapHistorique[])rechercher(4, @ref);
            return retour;
        }

        public virtual MapHistorique[] rechercheActeur(string user)
        {
            MapHistorique[] retour = (MapHistorique[])rechercher(6, user);
            return retour;
        }

        public virtual MapHistorique[] rechercheHeureAction(string action, string @ref)
        {
            try
            {
                int[] a = { 4, 5 };
                string[] val = new string[a.Length];
                val[0] = new string(@ref.toCharArray());
                val[1] = new string(action.toCharArray());
                MapHistorique[] retour = (MapHistorique[])rechercher(a, (object[])val);
                return retour;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public virtual MapHistorique[] rechercheByRefDate(string refUser, string daty)
        {
            try
            {
                int[] a = { 2, 6 };
                string[] val = new string[a.Length];
                val[0] = daty;
                val[1] = refUser;
                MapHistorique[] retour = (MapHistorique[])rechercher(a, (object[])val);
                return retour;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public virtual MapHistorique[] rechercheHisto(string refUser, string objet, string action, string daty)
        {
            try
            {
                int[] a = { 2, 4, 5, 6 };
                string[] val = new string[a.Length];
                val[0] = new string(daty.toCharArray());
                val[1] = new string(objet.toCharArray());
                val[2] = new string(action.toCharArray());
                val[3] = new string(refUser.toCharArray());
                MapHistorique[] retour = (MapHistorique[])rechercher(a, (object[])val);
                return retour;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public virtual MapHistorique[] recherche(int[] numChamp, object[] valeur)
        {
            try
            {
                MapHistorique[] retour = (MapHistorique[])rechercher(numChamp, valeur);
                return retour;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public override object[] resultatGen(ResultSet rs)
        {
            try
            {
                int i = 0, k = 0;
                MapHistorique temp = null;
                List<MapHistorique> vect = new List<MapHistorique>();
                while (rs.next())
                {
                    temp = new MapHistorique(rs.getString(1), rs.getDate(2), rs.getString(3), rs.getString(4), rs.getString(5), rs.getString(6), rs.getString(7));
                    vect.add(i, temp);
                    i++;
                }
                MapHistorique[] retour = new MapHistorique[i];
                while (k < i)
                {
                    retour[k] = vect.elementAt(k);
                    k++;
                }
                return (object[])retour;
            }
            catch (Exception s)
            {
                Console.WriteLine("Resultat " + s.getMessage());
                return null;
            }
            finally
            {
                try
                {
                    if (rs != null) rs.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL HistoriqueOrdUtil " + e.getMessage());
                }
            }
        }

        public override object[] resultatLimit(int numBloc, ResultSet rs)
        {
            return null;
        }
    }
}
