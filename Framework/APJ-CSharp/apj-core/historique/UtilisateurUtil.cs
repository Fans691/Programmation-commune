using System;
using System.Collections.Generic;
using bean;
using JavaCompat;
using utilitaire;

namespace historique
{
    [Serializable]
    public class UtilisateurUtil : GenUtil, ICloneable
    {
        public UtilisateurUtil() : base("Utilisateur")
        {
        }

        public UtilisateurUtil(Connection c) : base("Utilisateur", c)
        {
            Console.WriteLine("test");
        }

        public virtual object Clone()
        {
            return MemberwiseClone();
        }

        public virtual MapUtilisateurServiceDirection testeValide(string user, string passe, Connection c)
        {
            try
            {
                setNomTable("UtilisateurValide");
                MapUtilisateurServiceDirection[] temp = null;
                int[] a = { 1 };
                string[] valeur = new string[a.Length];
                if (user.compareToIgnoreCase("") == 0 || passe.compareToIgnoreCase("") == 0 || passe.compareToIgnoreCase("%") == 0) throw new Exception("Identifiants de connexion invalides ");
                valeur[0] = user;
                MapUtilisateurServiceDirection rech = new MapUtilisateurServiceDirection();
                rech.setNomTable("UtilisateurValide");
                temp = (MapUtilisateurServiceDirection[])CGenUtil.rechercher(rech, null, null, c, JString.format(" and loginuser like '%s'", new object[] { user }));
                if (temp.Length > 0)
                {
                    ParamCrypt[] pc = (ParamCrypt[])(new ParamCryptUtil(c)).rechercher(4, temp[0].getTuppleID(), c);
                    if (pc.Length == 0)
                    {
                        throw new Exception("Pas de cryptage associe");
                    }
                    string passCrypt = Utilitaire.cryptWord(passe, pc[0].getNiveau(), pc[0].getCroissante());
                    int u = temp[0].getPwduser().compareTo(passCrypt);
                    if (u == 0) return temp[0];
                    throw new Exception("Identifiant ou mot de passe invalide ");
                }
                throw new Exception("Identifiant ou mot de passe invalide ");
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
        }

        public virtual MapUtilisateurServiceDirection testeValide(string user, string passe)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return testeValide(user, passe, c);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public virtual MapUtilisateur testeValide(string nomTable, string user, string passe, Connection c)
        {
            try
            {
                setNomTable(nomTable);
                MapUtilisateur[] temp = null;
                int[] a = { 2 };
                string[] valeur = new string[a.Length];
                if (user.compareToIgnoreCase("") == 0 || passe.compareToIgnoreCase("") == 0 || passe.compareToIgnoreCase("%") == 0) throw new Exception("Identifiants de connexion invalides ");
                valeur[0] = user;
                MapUtilisateur crt = new MapUtilisateur();
                crt.setNomTable(nomTable);
                temp = (MapUtilisateur[])CGenUtil.rechercher(crt, null, null, c, " and upper(loginuser) =upper('" + user + "')");
                if (temp.Length > 0)
                {
                    ParamCrypt[] pc = (ParamCrypt[])(new ParamCryptUtil(c)).rechercher(4, temp[0].getTuppleID(), c);
                    if (pc.Length == 0) throw new Exception("Pas de cryptage associe");
                    string passCrypt = Utilitaire.cryptWord(passe, pc[0].getNiveau(), pc[0].getCroissante());
                    Console.WriteLine(JString.valueOf(temp[0].getLoginuser()) + " : " + JString.valueOf(passCrypt));
                    if (temp[0].getPwduser().compareTo(passCrypt) == 0)
                    {
                        return temp[0];
                    }
                    throw new Exception("Identifiant ou mot de passe invalide ");
                }
                throw new Exception("Identifiant ou mot de passe invalide ");
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
        }

        public virtual MapUtilisateur testeValide(string nomTable, string user, string passe)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return testeValide(nomTable, user, passe, c);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
            finally
            {
                if (c != null) c.close();
            }
        }

        public virtual MapUtilisateur rechercheByRef(string refUser)
        {
            MapUtilisateur retour = ((MapUtilisateur[])rechercher(1, refUser))[0];
            return retour;
        }

        public virtual MapUtilisateur[] recherche()
        {
            MapUtilisateur[] retour = (MapUtilisateur[])rechercher(1, "%");
            return retour;
        }

        public virtual MapUtilisateur[] rechercheByRole(int role)
        {
            try
            {
                MapUtilisateur[] retour = null;
                int[] a = { 7 };
                object[] valeur = new object[a.Length];
                if (role == 0)
                {
                    retour = (MapUtilisateur[])rechercher(1, "%");
                }
                else
                {
                    valeur[0] = JString.valueOf(role);
                    retour = (MapUtilisateur[])rechercher(a, valeur);
                }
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
                MapUtilisateur temp = null;
                List<MapUtilisateur> vect = new List<MapUtilisateur>();
                while (rs.next())
                {
                    temp = new MapUtilisateur(rs.getInt(1), rs.getString(2), rs.getString(3), rs.getString(4), rs.getString(5), rs.getString(6), rs.getString(7));
                    vect.add(i, temp);
                    i++;
                }
                MapUtilisateur[] retour = new MapUtilisateur[i];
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

        public virtual MapUtilisateur testeValideCemedi(string nomTable, string user, string passe)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                setNomTable(nomTable);
                MapUtilisateur[] temp = null;
                int[] a = { 2 };
                string[] valeur = new string[a.Length];
                if (user.compareToIgnoreCase("") == 0 || passe.compareToIgnoreCase("") == 0 || passe.compareToIgnoreCase("%") == 0) throw new Exception("Erreur de Login ");
                valeur[0] = user;
                temp = (MapUtilisateur[])rechercher(a, (object[])valeur);
                if (temp.Length > 0)
                {
                    ParamCrypt crt = new ParamCrypt();
                    crt.setIdUtilisateur(JString.valueOf(temp[0].getRefuser()));
                    ParamCrypt[] pc = (ParamCrypt[])CGenUtil.rechercher(crt, null, null, c, "");
                    if (pc.Length == 0) throw new Exception("Pas de cryptage associe");
                    string passCrypt = Utilitaire.cryptWord(passe, pc[0].getNiveau(), pc[0].getCroissante());
                    Console.WriteLine("user == " + user + " == passCrypt == " + JString.valueOf(passCrypt));
                    if (temp[0].getPwduser().compareTo(passCrypt) == 0)
                        return temp[0];
                    throw new Exception("Erreur de Login ");
                }
                throw new Exception("Erreur de Login ");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
            finally
            {
                if (c != null) c.close();
            }
        }
    }
}
