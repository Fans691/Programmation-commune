using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using historique;
using JavaCompat;
using utilitaire;
using web.servlet;

namespace bean
{
    public class CGenUtil
    {
        public static string getListeChampPage(ClassMAPTable e, Connection c)
        {
            string retour = "";
            Champ[] liste = ListeColonneTable.getFromListe(e, c);
            if (liste.Length == 0)
            {
                throw new Exception("Table non existante");
            }
            retour = liste[0].getNomColonne();
            for (int i = 1; i < liste.Length; i++)
            {
                retour = retour + "," + liste[i].getNomColonne();
            }
            return retour;
        }

        public static object[] getValFromEntete(ClassMAPTable e, string[] entete)
        {
            object[] results = new object[entete.Length];
            for (int i = 0; i < entete.Length; i++)
            {
                Console.WriteLine("Test entete" + entete[i]);
                results[i] = getValeurFieldByMethod(e, entete[i]);
            }
            return results;
        }

        public static string getListeChampGroupeSomme(string[] groupe, string[] somme)
        {
            if (groupe == null || groupe.Length == 0)
            {
                return "*";
            }
            string retour = groupe[0];
            for (int i = 1; i < groupe.Length; i++)
            {
                if (groupe[i] != null && groupe[i].compareToIgnoreCase("") != 0 && groupe[i].compareToIgnoreCase("-") != 0)
                {
                    retour = retour + "," + groupe[i];
                }
            }
            if (somme == null)
            {
                return retour;
            }
            for (int j = 0; j < somme.Length; j++)
            {
                if (somme[j] != null && somme[j].compareToIgnoreCase("") != 0 && somme[j].compareToIgnoreCase("-") != 0)
                {
                    retour = retour + ", sum(" + somme[j] + ") as " + somme[j];
                }
            }
            return retour;
        }

        public static string getListeChampGroupeSimple(string[] groupe, string[] somme)
        {
            if (groupe == null)
            {
                return "*";
            }
            string retour = groupe[0];
            for (int i = 1; i < groupe.Length; i++)
            {
                if (groupe[i] != null && groupe[i].compareToIgnoreCase("") != 0 && groupe[i].compareToIgnoreCase("-") != 0)
                {
                    retour = retour + "," + groupe[i];
                }
            }
            if (somme == null)
            {
                return retour;
            }
            for (int j = 0; j < somme.Length; j++)
            {
                if (somme[j] != null && somme[j].compareToIgnoreCase("") != 0 && somme[j].compareToIgnoreCase("-") != 0)
                {
                    retour = retour + ", " + somme[j];
                }
            }
            return retour;
        }

        public static double[] calculSommeNombreGroupe(string selectInterne, string[] nomColSomme, Connection c)
        {
            ResultSet dr = null;
            try
            {
                string param = null;
                if (nomColSomme == null || nomColSomme.Length == 0)
                {
                    param = "SELECT COUNT(*) FROM (" + selectInterne + ")";
                }
                else
                {
                    param = "SELECT " + getColonneSomme(nomColSomme) + ",COUNT(*) FROM (" + selectInterne + ")";
                }
                Statement st = c.createStatement(1004, 1007);
                dr = st.executeQuery(param);
                double[] retour = null;
                if (nomColSomme == null)
                {
                    retour = new double[1];
                }
                else
                {
                    retour = new double[nomColSomme.Length + 1];
                }
                dr.next();
                int i = 0;
                for (i = 0; i < retour.Length - 1; i++)
                {
                    retour[i] = dr.getDouble(i + 1);
                }
                retour[i] = dr.getDouble(i + 1);
                return retour;
            }
            catch (Exception s)
            {
                s.printStackTrace();
                throw new Exception(s.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
            }
        }

        public static double[] calculSommeNombre(ClassMAPTable e, string apresWhere, string[] numChampDaty, string[] daty, string[] nomColSomme, Connection c)
        {
            ResultSet dr = null;
            Statement st = null;
            try
            {
                string param = null;
                if (nomColSomme == null)
                {
                    param = "SELECT COUNT(*) FROM " + e.getNomTableSelect() + " WHERE " + makeWhere(e, c) + " " + makeWhereIntervalle(e, numChampDaty, daty) + " " + apresWhere;
                }
                else
                {
                    param = "SELECT " + getColonneSomme(nomColSomme) + ",COUNT(*) FROM " + e.getNomTableSelect() + " WHERE " + makeWhere(e, c) + " " + makeWhereIntervalle(e, numChampDaty, daty) + " " + apresWhere;
                }
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(param);
                double[] retour = null;
                if (nomColSomme == null)
                {
                    retour = new double[1];
                }
                else
                {
                    retour = new double[nomColSomme.Length + 1];
                }
                dr.next();
                int i = 0;
                for (i = 0; i < retour.Length - 1; i++)
                {
                    retour[i] = dr.getDouble(i + 1);
                }
                retour[i] = dr.getDouble(i + 1);
                return retour;
            }
            catch (Exception s)
            {
                s.printStackTrace();
                throw new Exception(s.getMessage());
            }
            finally
            {
                if (st != null)
                {
                    st.close();
                }
                if (dr != null)
                {
                    dr.close();
                }
            }
        }

        public static double[] calculSommeNombre(ClassMAPTable e, string req, string apresWhere, string[] numChampDaty, string[] daty, string[] nomColSomme, Connection c)
        {
            ResultSet dr = null;
            Statement st = null;
            try
            {
                string param = null;
                if (nomColSomme == null)
                {
                    param = "SELECT COUNT(*) FROM (" + req + ") WHERE " + makeWhere(e, c) + " " + makeWhereIntervalle(numChampDaty, daty) + " " + apresWhere;
                }
                else
                {
                    param = "SELECT " + getColonneSomme(nomColSomme) + ",COUNT(*) FROM (" + req + ") WHERE " + makeWhere(e, c) + " " + makeWhereIntervalle(numChampDaty, daty) + " " + apresWhere;
                }
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(param);
                double[] retour = null;
                if (nomColSomme == null)
                {
                    retour = new double[1];
                }
                else
                {
                    retour = new double[nomColSomme.Length + 1];
                }
                dr.next();
                int i = 0;
                for (i = 0; i < retour.Length - 1; i++)
                {
                    retour[i] = dr.getDouble(i + 1);
                }
                retour[i] = dr.getDouble(i + 1);
                return retour;
            }
            catch (Exception s)
            {
                s.printStackTrace();
                throw new Exception(s.getMessage());
            }
            finally
            {
                if (st != null)
                {
                    st.close();
                }
                if (dr != null)
                {
                    dr.close();
                }
            }
        }

        public static string getColonneSomme(string[] listeCol)
        {
            if (listeCol == null || listeCol.Length == 0)
            {
                return "0";
            }
            string retour = "sum(" + listeCol[0] + ")";
            for (int i = 1; i < listeCol.Length; i++)
            {
                retour = retour + ",sum(" + listeCol[i] + ")";
            }
            return retour;
        }

        public static string makePK(ClassMAPTable e, Connection c)
        {
            int maxSeq = Utilitaire.getMaxSeq(e.getNomProcedureSequence());
            string nombre = Utilitaire.completerInt(e.getLonguerClePrimaire(), maxSeq);
            return JString.valueOf(e.getINDICE_PK()) + nombre;
        }

        public static ClassMAPTable saveWithPKSeq(ClassMAPTable e, Connection c)
        {
            makePK(e, c);
            return save(e, c);
        }

        public static ClassMAPTable save(ClassMAPTable e)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return save(e, c);
            }
            catch (Exception ex)
            {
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

        public static int insertBatch(ClassMAPTable[] liste, Connection c)
        {
            Statement cmd = null;
            try
            {
                cmd = c.createStatement();
                foreach (ClassMAPTable obj in liste)
                {
                    obj.construirePK(c);
                    string req = obj.getComandeInsert(c);
                    cmd.addBatch(req);
                }
                return (cmd.executeBatch()).Length;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (cmd != null) cmd.close();
            }
        }

        public static int updateBatch(ClassMAPTable[] liste, Connection c)
        {
            Statement cmd = null;
            try
            {
                cmd = c.createStatement();
                foreach (ClassMAPTable obj in liste)
                {
                    string req = obj.getComandeUpdate(c);
                    cmd.addBatch(req);
                }
                return (cmd.executeBatch()).Length;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (cmd != null) cmd.close();
            }
        }

        public static ClassMAPTable save(ClassMAPTable e, Connection c)
        {
            try
            {
                Statement cmd = null;
                Champ[] listeC = ListeColonneTable.getFromListe(e, c);
                string comande = "insert into " + e.getNomTable() + " values (";
                comande = comande + "'" + JString.valueOf(getValeurFieldByMethod(e, listeC[0].getNomColonne())) + "'";
                for (int i = 1; i < listeC.Length; i++)
                {
                    comande = comande + ",";
                    if (getValeurFieldByMethod(e, listeC[i].getNomColonne()) == null)
                    {
                        comande = comande + " null ";
                    }
                    else
                    {
                        comande = comande + "'" + JString.valueOf(getValeurFieldByMethod(e, listeC[i].getNomColonne())) + "'";
                    }
                }
                comande = comande + ")";
                cmd = c.createStatement();
                cmd.executeUpdate(comande);
                return e;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
        }

        public static object[] rechercher(ClassMAPTable e, string[] colInt, string[] valInt, string apresWhere)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return rechercher(e, colInt, valInt, c, apresWhere);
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

        public static object[] rechercher(ClassMAPTable e, string requete)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return rechercher(e, requete, c);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
            finally
            {
                if (c != null)
                    c.close();
            }
        }

        public static ClassMere getMereAvecFille(ClassMere crt, Connection c, string nTableFille)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                ClassMere ret = (ClassMere)crt.getById(crt.getTuppleID(), null, c);
                ClassMAPTable cfille = (ClassFille)JClass.forName(ret.getNomClasseFille()).newInstance();
                string nt = cfille.getNomTable();
                if (nTableFille != null && nTableFille.compareToIgnoreCase("") != 0) nt = nTableFille;
                ClassFille[] cf = ret.getFille(nt, c, "");
                ret.setFille(cf);
                return ret;
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
            finally
            {
                if (estOuvert == true && c != null) c.close();
            }
        }

        public static ClassFille getFilleAvecMere(ClassFille crt, Connection c, string nTableMere)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                ClassFille fi = (ClassFille)crt.getById(crt.getTuppleID(), null, c);
                ClassMere mama = fi.findMere(nTableMere, c);
                mama.ajouterFille(fi);
                return fi;
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
            finally
            {
                if (estOuvert == true && c != null) c.close();
            }
        }

        public static object[] rechercher(ClassMAPTable e, string requete, Connection c)
        {
            ResultSet dr = null;
            Statement cmd = null;
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ifconnnull = true;
                }
                cmd = c.createStatement();
                string req = "select * from (" + requete + ") where " + makeWhere(e, c);
                dr = cmd.executeQuery(req);
                return transformeDataReader(dr, e, c);
            }
            catch (Exception x)
            {
                x.printStackTrace();
                throw new Exception("Erreur durant la recherche " + x.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (cmd != null)
                {
                    cmd.close();
                }
                if (ifconnnull && c != null)
                {
                    c.close();
                }
            }
        }

        public static object[] rechercherReq(ClassMAPTable e, string requete, Connection c, string aWHere)
        {
            ResultSet dr = null;
            Statement cmd = null;
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ifconnnull = true;
                }
                cmd = c.createStatement();
                string apres = "";
                if (aWHere != null) apres = aWHere;
                string req = "select * from (" + requete + ") where " + makeWhere(e, c) + " " + apres;
                if (UtilDB.properties.getProperty("apj.debug") != null && UtilDB.properties.getProperty("apj.debug").equalsIgnoreCase("true"))
                    Console.WriteLine("Requete select rechercherReq : " + req);
                dr = cmd.executeQuery(req);
                return transformeDataReader(dr, e, c);
            }
            catch (Exception x)
            {
                x.printStackTrace();
                throw new Exception("Erreur durant la recherche " + x.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (cmd != null)
                {
                    cmd.close();
                }
                if (ifconnnull && c != null)
                {
                    c.close();
                }
            }
        }

        public static ResultatEtSomme rechercher(ClassMAPTable e, string requete, string[] nomColSomme)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return rechercher(e, requete, c, nomColSomme);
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

        public static ResultatEtSomme rechercher(ClassMAPTable e, string requete, Connection c, string[] nomColSomme)
        {
            ResultSet dr = null;
            Statement cmd = null;
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ifconnnull = true;
                }
                cmd = c.createStatement();
                dr = cmd.executeQuery(requete);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = calculSommeNombreGroupe(requete, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception x)
            {
                x.printStackTrace();
                throw new Exception("Erreur durant la recherche " + x.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (cmd != null)
                {
                    cmd.close();
                }
                if (ifconnnull && c != null)
                {
                    c.close();
                }
            }
        }

        public static Dictionary<string, List<object>> rechercher2D(ClassMAPTable e, string[] colInt, string[] valInt, string attr2D, Connection c, string apresWhere)
        {
            ResultSet dr = null;
            Statement cmd = null;
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ifconnnull = true;
                }
                string comandeInterne = "select * from " + e.getNomTableSelect();
                if (apresWhere == null || apresWhere.compareToIgnoreCase("") == 0) apresWhere = " order by " + attr2D + " asc";
                comandeInterne = comandeInterne + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere;
                cmd = c.createStatement();
                dr = cmd.executeQuery(comandeInterne);
                Dictionary<string, List<object>> ret = transformeDataReader2D(dr, e, attr2D, c);
                return ret;
            }
            catch (Exception x)
            {
                x.printStackTrace();
                throw new Exception("Erreur durant la recherche " + x.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (cmd != null)
                {
                    cmd.close();
                }
                if (ifconnnull && c != null)
                {
                    c.close();
                }
            }
        }

        public static object[] rechercher(ClassMAPTable e, string[] colInt, string[] valInt, Connection c, string apresWhere)
        {
            ResultSet dr = null;
            Statement cmd = null;
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ifconnnull = true;
                }
                string comandeInterne = "select * from " + e.getNomTableSelect();
                comandeInterne = comandeInterne + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere;
                if (UtilDB.properties.getProperty("apj.debug") != null && UtilDB.properties.getProperty("apj.debug").equalsIgnoreCase("true"))
                    Console.WriteLine("Requete select rechercher : " + comandeInterne);
                cmd = c.createStatement();
                if (e.getNomTable().compareToIgnoreCase("CLIENT_actif") == 0) Console.WriteLine("AVANT execute query client " + Utilitaire.heureCouranteHMS() + " select " + comandeInterne);
                dr = cmd.executeQuery(comandeInterne);
                if (e.getNomTable().compareToIgnoreCase("CLIENT_actif") == 0) Console.WriteLine("APRESSSS execute query client " + Utilitaire.heureCouranteHMS());
                object[] ret = transformeDataReader(dr, e, c);
                return ret;
            }
            catch (Exception x)
            {
                x.printStackTrace();
                throw new Exception("Erreur durant la recherche " + x.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (cmd != null)
                {
                    cmd.close();
                }
                if (ifconnnull && c != null)
                {
                    c.close();
                }
            }
        }

        public static object rechercherSimple(string requete, Connection c)
        {
            ResultSet dr = null;
            Statement cmd = null;
            bool ifconnnull = false;
            object val = null;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ifconnnull = true;
                }
                cmd = c.createStatement(1004, 1008);
                dr = cmd.executeQuery(requete);
                if (dr.next())
                {
                    val = dr.getObject(1);
                }
            }
            catch (Exception x)
            {
                x.printStackTrace();
                throw new Exception("Erreur durant la recherche " + x.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (cmd != null)
                {
                    cmd.close();
                }
                if (ifconnnull && c != null)
                {
                    c.close();
                }
            }
            return val;
        }

        public static object[] rechercherPrecis(ClassMAPTable e, string[] colInt, string[] valInt, Connection c, string apresWhere)
        {
            ResultSet dr = null;
            Statement cmd = null;
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ifconnnull = true;
                }
                string comandeInterne = "select * from " + e.getNomTableSelect();
                comandeInterne = comandeInterne + " where " + makeWherePrecis(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere;
                cmd = c.createStatement();
                dr = cmd.executeQuery(comandeInterne);
                object[] ret = transformeDataReader(dr, e, c);
                return ret;
            }
            catch (Exception x)
            {
                x.printStackTrace();
                throw new Exception("Erreur durant la recherche " + x.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (cmd != null)
                {
                    cmd.close();
                }
                if (ifconnnull && c != null)
                {
                    c.close();
                }
            }
        }

        public static object[] rechercherANDOR(ClassMAPTable e, string[] colInt, string[] valInt, Connection c, string[] colOr, string[][] valOr, string apresWhere)
        {
            ResultSet dr = null;
            Statement cmd = null;
            try
            {
                string comandeInterne = "select * from " + e.getNomTableSelect();
                comandeInterne = comandeInterne + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " and (" + makeOr(colOr, valOr) + ") " + apresWhere;
                cmd = c.createStatement();
                dr = cmd.executeQuery(comandeInterne);
                return transformeDataReader(dr, e, c);
            }
            catch (Exception x)
            {
                x.printStackTrace();
                throw new Exception("Erreur durant la recherche " + x.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (cmd != null)
                {
                    cmd.close();
                }
            }
        }

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string colOrdre, string ordre)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                if (colOrdre == null || colOrdre.compareToIgnoreCase("") == 0)
                {
                    colOrdre = e.getAttributIDName();
                    ordre = "DESC";
                }
                apresWhere = apresWhere + " order by " + colOrdre + " " + ordre;
                return rechercherPage(e, colInt, valInt, numPage, apresWhere, nomColSomme, c);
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

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return rechercherPage(e, colInt, valInt, numPage, apresWhere, nomColSomme, c);
            }
            catch (Exception ex)
            {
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

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string requete, int numPage, string[] nomColSomme, int nbPage)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return rechercherPage(e, requete, numPage, nomColSomme, c, nbPage);
            }
            catch (Exception ex)
            {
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

        public static ResultatEtSomme rechercherParCritere(ClassMAPTable e, string apresWhere)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return rechercherPCritere(e, apresWhere, c);
            }
            catch (Exception ex)
            {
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

        public static object[] copierPartiel(object[] o, int iInf, int iSup)
        {
            object[] retour = new object[iSup - iInf + 1];
            for (int i = iInf; i < iSup || i < o.Length; i++)
            {
                retour[i] = o[i];
            }
            return retour;
        }

        public static string[] separerOrderBy(string apresWhere)
        {
            string[] retour = new string[2];
            retour[0] = "";
            retour[1] = apresWhere;
            char[] cv = apresWhere.toCharArray();
            if (apresWhere == null || apresWhere.compareTo("") == 0) { }
            for (int i = 0; i < cv.Length; i++)
            {
                if (UtilitaireString.testMotDansUnePhrase(apresWhere, i, "order") == true)
                {
                    retour[0] = apresWhere.substring(0, i);
                    retour[1] = apresWhere.substring(i, apresWhere.length());
                    return retour;
                }
            }
            return retour;
        }

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string requete, int numPage, string[] nomColSomme, string apresWhere, Connection c, int nbPage)
        {
            bool estOuvert = false;
            ResultSet dr = null;
            Statement st = null;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                int npp = 0;
                if (nbPage <= 1)
                {
                    npp = Parametre.getNbParPage();
                }
                else
                {
                    npp = nbPage;
                }
                if (numPage == 0) numPage = 1;
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string commande = "select * from (select dt.*,rowNum as r from (" + requete + ") dt where " + makeWhere(e, c) + " " + apresWhere + ")  where r between " + indiceInf + " and " + indiceSup;
                st = c.createStatement(1004, 1007);
                if (UtilDB.properties.getProperty("apj.debug") != null && UtilDB.properties.getProperty("apj.debug").equalsIgnoreCase("true"))
                    Console.WriteLine("Requete rechercherPage : " + commande);
                dr = st.executeQuery(commande);
                e.setRequete(commande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = calculSommeNombre(e, requete, apresWhere, null, null, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche pagine de la table " + e.getNomTableSelect() + ex.getMessage());
            }
            finally
            {
                if (c != null && estOuvert == true) c.close();
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string requete, int numPage, string[] nomColSomme, Connection c, int nbPage)
        {
            ResultSet dr = null;
            Statement st = null;
            try
            {
                int npp = 0;
                if (nbPage <= 0)
                {
                    npp = Parametre.getNbParPage();
                }
                else
                {
                    npp = nbPage;
                }
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string commande = "select * from (" + requete + ") where r between " + indiceInf + " and " + indiceSup + "";
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(commande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = calculSommeNombre(e, "", null, null, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche pagine de la table " + e.getNomTableSelect() + ex.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static ResultatEtSomme rechercherPageMax(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c, int nbPage)
        {
            ResultSet dr = null;
            Statement st = null;
            try
            {
                int npp = 0;
                if (nbPage <= 0)
                {
                    npp = 50;
                }
                else
                {
                    npp = nbPage;
                }
                if (apresWhere == null || apresWhere.compareToIgnoreCase("") == 0)
                {
                    string colOrdre = e.getAttributIDName();
                    string ordre = "DESC";
                    apresWhere = " order by " + colOrdre + " " + ordre;
                }
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string comande = "select * from (select " + getListeChampPage(e, c) + " from (select * from " + e.getNomTableSelect() + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere + ")) where rownum <=" + indiceSup;
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = calculSommeNombre(e, apresWhere, colInt, valInt, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche pagine de la table " + e.getNomTableSelect() + ex.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static ResultatEtSomme rechercherPageMaxSansRecap(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c, int nbPage)
        {
            ResultSet dr = null;
            Statement st = null;
            try
            {
                int npp = 0;
                if (nbPage <= 0)
                {
                    npp = 50;
                }
                else
                {
                    npp = nbPage;
                }
                if (apresWhere == null || apresWhere.compareToIgnoreCase("") == 0)
                {
                    string colOrdre = e.getAttributIDName();
                    string ordre = "DESC";
                    apresWhere = " order by " + colOrdre + " " + ordre;
                }
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string comande = "select * from (select " + getListeChampPage(e, c) + " from (select * from " + e.getNomTableSelect() + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere + ")) where rownum <=" + indiceSup;
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = null;
                if (nomColSomme == null)
                {
                    somme = new double[1];
                }
                else
                {
                    somme = new double[nomColSomme.Length + 1];
                }
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche pagine de la table " + e.getNomTableSelect() + ex.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c, int nbPage)
        {
            ResultSet dr = null;
            Statement st = null;
            try
            {
                int npp = 0;
                if (nbPage <= 0)
                {
                    if (nbPage == -2)
                    {
                        double[] sommeNeg = { 0.0D };
                        object[] valiny = rechercher(e, colInt, valInt, c, apresWhere);
                        return new ResultatEtSomme(valiny, sommeNeg);
                    }
                    npp = Parametre.getNbParPage();
                }
                else
                {
                    npp = nbPage;
                }
                if (apresWhere == null || apresWhere.compareToIgnoreCase("") == 0)
                {
                    Champ[] liste = ListeColonneTable.getFromListe(e, c);
                    string colOrdre = liste[0].getNomColonne();
                    string ordre = "DESC";
                    apresWhere = " order by " + colOrdre + " " + ordre;
                }
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string comande = "select * from (select " + getListeChampPage(e, c) + ",rowNum as r from (select * from " + e.getNomTableSelect() + " where " + makeWhere(e, c) + makeWhereIntervalle(e, colInt, valInt) + makeWhereSelectMultiple(e) + " " + apresWhere + ")) where r between " + indiceInf + " and " + indiceSup;
                if (UtilDB.properties.getProperty("apj.debug") != null && UtilDB.properties.getProperty("apj.debug").equalsIgnoreCase("true"))
                    Console.WriteLine("Requete select rechercher Page : " + comande);
                st = c.createStatement(1003, 1007);
                st.setFetchSize(500);
                if (e.getNomTable().compareToIgnoreCase("CLIENT_actif") == 0 || e.getNomTable().startsWith("VENTE") || e.getNomTable().startsWith("FACTUREFOURN")) Console.WriteLine("AVANT EXCUTION REQUETE " + Utilitaire.heureCouranteHMS() + " req = " + comande);
                dr = st.executeQuery(comande);
                if (e.getNomTable().compareToIgnoreCase("CLIENT_actif") == 0 || e.getNomTable().startsWith("VENTE") || e.getNomTable().startsWith("FACTUREFOURN")) Console.WriteLine("APRES EXCUTION REQUETE " + Utilitaire.heureCouranteHMS() + " req = " + comande);
                e.setRequete(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                if (e.getNomTable().compareToIgnoreCase("CLIENT_actif") == 0 || e.getNomTable().startsWith("VENTE") || e.getNomTable().startsWith("FACTUREFOURN")) Console.WriteLine("AVANT GROUPE REQUETE " + Utilitaire.heureCouranteHMS() + " req = " + comande);
                double[] somme = calculSommeNombre(e, apresWhere, colInt, valInt, nomColSomme, c);
                if (e.getNomTable().compareToIgnoreCase("CLIENT_actif") == 0 || e.getNomTable().startsWith("VENTE") || e.getNomTable().startsWith("FACTUREFOURN")) Console.WriteLine("APRES GROUPE REQUETE " + Utilitaire.heureCouranteHMS() + " req = " + comande);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche pagine de la table " + e.getNomTableSelect() + ex.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static object[] rechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, Connection c, int nbPage)
        {
            ResultSet dr = null;
            Statement st = null;
            try
            {
                int npp = 0;
                if (nbPage <= 0)
                {
                    if (nbPage == -2)
                    {
                        double[] sommeNeg = { 0.0D };
                        return rechercher(e, colInt, valInt, c, apresWhere);
                    }
                    npp = Parametre.getNbParPage();
                }
                else
                {
                    npp = nbPage;
                }
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string comande = "select * from (select " + getListeChampPage(e, c) + ",rowNum as r from (select * from " + e.getNomTableSelect() + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere + ")) where r between " + indiceInf + " and " + indiceSup;
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                return transformeDataReader(dr, e, c);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche pagine de la table " + e.getNomTableSelect() + ex.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static object[] rechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, int nbPage)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return rechercherPage(e, colInt, valInt, numPage, apresWhere, c, nbPage);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
            return null;
        }

        public static ResultatEtSomme rechercherCritere(ClassMAPTable e, string apresWhere, Connection c)
        {
            ResultSet dr = null;
            Statement st = null;
            try
            {
                string comande = "select * from " + e.getNomTableSelect() + " where " + apresWhere;
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche pagine de la table " + e.getNomTableSelect() + ex.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c)
        {
            return rechercherPage(e, colInt, valInt, numPage, apresWhere, nomColSomme, c, 0);
        }

        public static ResultatEtSomme rechercherPCritere(ClassMAPTable e, string apresWhere, Connection c)
        {
            return rechercherCritere(e, apresWhere, c);
        }

        public static ResultatEtSomme rechercherPageGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c)
        {
            return rechercherPageGroupe(e, groupe, sommeGroupe, colInt, valInt, numPage, apresWhere, nomColSomme, ordre, c, 0);
        }

        public static ResultatEtSomme rechercherPageGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c, int nppa)
        {
            ResultSet dr = null;
            Statement st = null;
            bool ouvertInterne = false;
            try
            {
                int npp;
                e.setMode("groupe");
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ouvertInterne = true;
                }
                if (nppa <= 0)
                {
                    npp = Parametre.getNbParPage();
                }
                else
                {
                    npp = nppa;
                }
                if ((apresWhere == null || apresWhere.compareToIgnoreCase("") == 0) && (ordre == null || ordre.compareToIgnoreCase("") == 0))
                {
                    bool test = false;
                    string groupeInit = "";
                    foreach (string objet in groupe)
                    {
                        if (objet.equalsIgnoreCase(e.getAttributIDName())) test = true;
                        groupeInit = objet;
                    }
                    string colOrdre = test ? e.getAttributIDName() : groupeInit;
                    string ordre2 = "DESC";
                    ordre = " order by " + colOrdre + " " + ordre2;
                }
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string selectInterne = "select " + getListeChampGroupeSomme(groupe, sommeGroupe) + ", COUNT(*) as nombrepargroupe from " + e.getNomTableSelect() + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere + " group by " + getListeChampGroupeSomme(groupe, null) + " " + ordre;
                string comande = "select * from (select " + getListeChampGroupeSimple(groupe, sommeGroupe) + ",nombrepargroupe,rowNum as r from (" + selectInterne + ")) where r between " + indiceInf + " and " + indiceSup;
                if (UtilDB.properties.getProperty("apj.debug") != null && UtilDB.properties.getProperty("apj.debug").equalsIgnoreCase("true"))
                    Console.WriteLine("Requete select rechercher Page Groupe : " + comande);
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = calculSommeNombreGroupe(selectInterne, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche groupee " + ex.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
                if (ouvertInterne == true && c != null)
                {
                    c.close();
                }
            }
        }

        public static ResultatEtSomme rechercherPageGroupe(ClassMAPTable e, string req, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c, int nppa)
        {
            ResultSet dr = null;
            Statement st = null;
            bool ouvertInterne = false;
            try
            {
                int npp;
                e.setMode("groupe");
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ouvertInterne = true;
                }
                if (nppa <= 0)
                {
                    npp = Parametre.getNbParPage();
                }
                else
                {
                    npp = nppa;
                }
                if ((apresWhere == null || apresWhere.compareToIgnoreCase("") == 0) && (ordre == null || ordre.compareToIgnoreCase("") == 0))
                {
                    bool test = false;
                    string groupeInit = "";
                    foreach (string objet in groupe)
                    {
                        if (objet.equalsIgnoreCase(e.getAttributIDName())) test = true;
                        groupeInit = objet;
                    }
                    string colOrdre = test ? e.getAttributIDName() : groupeInit;
                    string ordre2 = "DESC";
                    ordre = " order by " + colOrdre + " " + ordre2;
                }
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string selectInterne = "select " + getListeChampGroupeSomme(groupe, sommeGroupe) + ", COUNT(*) as nombrepargroupe from " + e.getNomTableSelect() + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere + " group by " + getListeChampGroupeSomme(groupe, null) + " " + ordre;
                string comande = "select * from (select " + getListeChampGroupeSimple(groupe, sommeGroupe) + ",nombrepargroupe,rowNum as r from (" + selectInterne + ")) where r between " + indiceInf + " and " + indiceSup;
                if (req != null && !req.equalsIgnoreCase("")) comande = req;
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = calculSommeNombreGroupe(selectInterne, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche groupee " + ex.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
                if (ouvertInterne == true && c != null)
                {
                    c.close();
                }
            }
        }

        [Obsolete]
        public static ResultatEtSomme rechercherPageGroupeMoyenneCompte(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] moygroupe, string[] cptgroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c, int nppa)
        {
            ResultSet dr = null;
            Statement st = null;
            bool ouvertInterne = false;
            try
            {
                int npp;
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ouvertInterne = true;
                }
                if (nppa <= 0)
                {
                    npp = Parametre.getNbParPage();
                }
                else
                {
                    npp = nppa;
                }
                if ((apresWhere == null || apresWhere.compareToIgnoreCase("") == 0) && (ordre == null || ordre.compareToIgnoreCase("") == 0))
                {
                    string colOrdre = e.getAttributIDName();
                    string ordre2 = "DESC";
                    apresWhere = " order by " + colOrdre + " " + ordre2;
                }
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string selectInterne = "select " + getListeChampGroupeSomme(groupe, sommeGroupe) + " from " + e.getNomTableSelect() + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere + " group by " + getListeChampGroupeSomme(groupe, null) + " " + ordre;
                string comande = "select * from (select " + getListeChampGroupeSimple(groupe, sommeGroupe) + ",rowNum as r from (" + selectInterne + ")) where r between " + indiceInf + " and " + indiceSup;
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = calculSommeNombreGroupe(selectInterne, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche groupee " + ex.getMessage());
            }
            finally
            {
                if (ouvertInterne == true && c != null)
                {
                    c.close();
                }
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static void setValChamp(ClassMAPTable e, FieldInfo nomChamp, object valeur)
        {
            string nomMethode = "set" + Utilitaire.convertDebutMajuscule(nomChamp.getName());
            Type[] paramT = { nomChamp.getType() };
            object[] args = { valeur };
            try
            {
                if (nomChamp.getType().getName().equalsIgnoreCase("int"))
                {
                    args[0] = JCast.toInt(Utilitaire.stringToDouble(JString.valueOf(valeur ?? throw new NullReferenceException())));
                }
                if (valeur != null)
                {
                    object @object = JClass.getMethod(e.GetType(), nomMethode, paramT).invoke(e, args);
                }
            }
            catch (NoSuchMethodException)
            {
                MethodInfo[] list = e.GetType().getMethods();
                for (int i = 0; i < list.Length; i++)
                {
                    if (list[i].getName().compareToIgnoreCase(nomMethode) == 0)
                    {
                        list[i].invoke(e, args);
                        return;
                    }
                }
            }
            catch (InvocationTargetException x)
            {
                throw new Exception(x.getTargetException().getMessage());
            }
        }

        public static string getValeurInsert(ClassMAPTable e, string nomChamp)
        {
            object o = getMethod(e, nomChamp).invoke(e, new object[0]);
            string retour = null;
            object oret = null;
            if (o != null) oret = getMethod(e, nomChamp).invoke(e, new object[0]);
            if (oret != null) retour = JString.valueOf(oret);
            if (retour != null && retour.isEmpty()) retour = null;
            return retour;
        }

        public static MethodInfo getMethod(ClassMAPTable e, string nomChamp)
        {
            string nomMethode = "get" + Utilitaire.convertDebutMajuscule(nomChamp);
            MethodInfo ret = null;
            try
            {
                ret = JClass.getDeclaredMethod(e.GetType(), nomMethode);
                return ret;
            }
            catch (NoSuchMethodException)
            {
                MethodInfo[] list = ListeColonneTable.getMethodListeHeritage(e);
                for (int i = 0; i < list.Length; i++)
                {
                    if (list[i].getName().compareToIgnoreCase(nomMethode) == 0)
                    {
                        ret = list[i];
                        return ret;
                    }
                }
                return null;
            }
        }

        public static object getValeurFieldByMethod(ClassMAPTable e, string nomChamp)
        {
            string nomMethode = "get" + Utilitaire.convertDebutMajuscule(nomChamp);
            object ret = null;
            try
            {
                ret = JClass.getMethod(e.GetType(), nomMethode).invoke(e);
                return ret;
            }
            catch (NoSuchMethodException)
            {
                MethodInfo[] list = e.GetType().getMethods();
                for (int i = 0; i < list.Length; i++)
                {
                    if (list[i].getName().compareToIgnoreCase(nomMethode) == 0)
                    {
                        ret = list[i].invoke(e);
                        return ret;
                    }
                }
                return ret;
            }
        }

        public static object getMethodDynamiqueAvecConn(ClassMAPTable e, string user, string nomMethode, Connection c)
        {
            object ret = null;
            Type[] typ = { typeof(string), typeof(Connection) };
            object[] args = { user, c };
            MethodInfo m = null;
            try
            {
                m = JClass.getMethod(e.GetType(), nomMethode, typ);
                ret = m.invoke(e, args);
                return ret;
            }
            catch (NoSuchMethodException)
            {
                MethodInfo[] list = e.GetType().getMethods();
                for (int i = 0; i < list.Length; i++)
                {
                    if (list[i].getName().compareToIgnoreCase(nomMethode) == 0)
                    {
                        m = list[i];
                        break;
                    }
                }
                ret = m.invoke(e, args);
                if (ret == null) throw new Exception("Methode non trouve " + nomMethode);
                return ret;
            }
        }

        public static object getValeurFieldByMethod(ClassMAPTable e, FieldInfo g)
        {
            return getValeurFieldByMethod(e, g.getName());
        }

        public static string makeWhereIntervalle(string[] numChamp, string[] val)
        {
            string retour = "";
            if (numChamp == null) return "";
            for (int i = 0; i < numChamp.Length; i++)
            {
                string champ = numChamp[i];
                string vMin = (val != null && val.Length > 2 * i) ? val[2 * i] : null;
                string vMax = (val != null && val.Length > 2 * i + 1) ? val[2 * i + 1] : null;
                bool hasMin = (vMin != null && !vMin.trim().isEmpty());
                bool hasMax = (vMax != null && !vMax.trim().isEmpty());
                string champUpper = (champ == null) ? "" : champ.toUpperCase();
                bool isChampDate = (champUpper.contains("DATE") || champUpper.contains("DATY"));
                bool isChampHeure = (champUpper.contains("HEURE") || champUpper.contains("TIME") || champUpper.contains("HORA") || (hasMin && vMin.contains(":")) || (hasMax && vMax.contains(":")));
                bool isChampNombre = (champUpper.contains("NOMBRE") || champUpper.contains("MONTANT") || champUpper.contains("CHIFFRE") || champUpper.contains("NOTE") || (hasMin && isStrictSqlNumber(normalizeNombreSql(vMin))) || (hasMax && isStrictSqlNumber(normalizeNombreSql(vMax))));
                string vMinSql = vMin;
                string vMaxSql = vMax;
                bool isValidMin = true;
                bool isValidMax = true;
                if (hasMin)
                {
                    if (isChampHeure)
                    {
                        try
                        {
                            vMinSql = Utilitaire.checkHeureFormat(vMin.trim());
                            isValidMin = true;
                        }
                        catch (Exception)
                        {
                            isValidMin = false;
                        }
                    }
                    else if (isChampDate)
                    {
                        isValidMin = Utilitaire.isValidDate(vMin.trim(), "dd/MM/yyyy");
                    }
                    else if (isChampNombre)
                    {
                        vMinSql = normalizeNombreSql(vMin);
                        isValidMin = isStrictSqlNumber(vMinSql);
                    }
                    else
                    {
                        isValidMin = Utilitaire.isStringNumeric(vMin.trim());
                    }
                }
                if (hasMax)
                {
                    if (isChampHeure)
                    {
                        try
                        {
                            vMaxSql = Utilitaire.checkHeureFormat(vMax.trim());
                            isValidMax = true;
                        }
                        catch (Exception)
                        {
                            isValidMax = false;
                        }
                    }
                    else if (isChampDate)
                    {
                        isValidMax = Utilitaire.isValidDate(vMax.trim(), "dd/MM/yyyy");
                    }
                    else if (isChampNombre)
                    {
                        vMaxSql = normalizeNombreSql(vMax);
                        isValidMax = isStrictSqlNumber(vMaxSql);
                    }
                    else
                    {
                        isValidMax = Utilitaire.isStringNumeric(vMax.trim());
                    }
                }
                if ((hasMin && !isValidMin) || (hasMax && !isValidMax))
                {
                    return " AND 1>2";
                }
                string champSql = champ;
                if (isChampHeure && (isChampDate || champUpper.contains("TIMESTAMP")))
                {
                    champSql = "to_char(" + champ + ",'HH24:MI:SS')";
                }
                if (hasMin)
                {
                    if (isChampNombre)
                    {
                        retour = retour + " AND " + champSql + " >= " + vMinSql;
                    }
                    else
                    {
                        retour = retour + " AND " + champSql + " >= '" + vMinSql + "'";
                    }
                }
                if (hasMax)
                {
                    if (isChampNombre)
                    {
                        retour = retour + " AND " + champSql + " <= " + vMaxSql;
                    }
                    else
                    {
                        retour = retour + " AND " + champSql + " <= '" + vMaxSql + "'";
                    }
                }
            }
            return retour;
        }

        public static string makeWhereIntervalle(ClassMAPTable e, string[] numChamp, string[] val)
        {
            string retour = "";
            if (numChamp == null)
            {
                return "";
            }
            for (int i = 0; i < numChamp.Length; i++)
            {
                string valSup, valInf;
                Champ c = ListeColonneTable.getChamp(e, numChamp[i]);
                // Java : comparaison de reference avec le litteral "" (val[2*i] != "")
                bool estInfValide = !object.ReferenceEquals(val[2 * i], "");
                bool estSupValide = !object.ReferenceEquals(val[2 * i + 1], "");
                if (c.getTypeColonne().compareToIgnoreCase("DATE") == 0 || c.getTypeColonne().compareToIgnoreCase("DATETIME") == 0)
                {
                    valInf = "TO_DATE('" + val[2 * i] + "','DD-MM-YYYY')";
                    valSup = "TO_DATE('" + val[2 * i + 1] + "','DD-MM-YYYY')";
                }
                else
                {
                    valInf = "'" + val[2 * i] + "'";
                    valSup = "'" + val[2 * i + 1] + "'";
                }
                if (estInfValide == true && !estSupValide)
                {
                    retour = retour + " AND " + numChamp[i] + " >= " + valInf;
                }
                if (!estInfValide && estSupValide == true)
                {
                    retour = retour + " AND " + numChamp[i] + " <= " + valSup;
                }
                if (estInfValide == true && estSupValide == true)
                {
                    retour = retour + " AND " + numChamp[i] + " >= " + valInf + " AND " + numChamp[i] + " <= " + valSup;
                }
            }
            return retour;
        }

        private static string normalizeNombreSql(string nombre)
        {
            if (nombre == null) return null;
            string t = nombre.trim();
            t = t.replace(' ', ' ');
            t = t.replace(" ", "");
            if (t.indexOf(',') >= 0 && t.indexOf('.') >= 0)
            {
                t = t.replace(".", "");
                t = t.replace(',', '.');
            }
            else
            {
                t = t.replace(',', '.');
            }
            return t;
        }

        private static bool isStrictSqlNumber(string s)
        {
            if (s == null) return false;
            string t = s.trim();
            if (t.isEmpty()) return false;
            // \d Java = [0-9]
            return t.matches("[-+]?[0-9]+(\\.[0-9]+)?");
        }

        public static FieldInfo getField(ClassMAPTable ec, string nomChamp)
        {
            try
            {
                FieldInfo[] fieldlist = ListeColonneTable.getFieldListeHeritage(ec);
                for (int i = 0; i < fieldlist.Length; i++)
                {
                    if (fieldlist[i].getName().compareToIgnoreCase(nomChamp) == 0)
                    {
                        return fieldlist[i];
                    }
                }
                return null;
            }
            catch (Exception e)
            {
                throw new ClassMAPTableException(e.getMessage());
            }
        }

        public static FieldInfo[] getFieldList(ClassMAPTable ec)
        {
            try
            {
                Type cls = ec.GetType();
                FieldInfo[] retour = new FieldInfo[ec.getNombreChamp()];
                FieldInfo[] fieldlist = cls.getDeclaredFields();
                for (int i = 0; i < fieldlist.Length; i++)
                {
                    retour[i] = fieldlist[i];
                }
                return retour;
            }
            catch (Exception e)
            {
                throw new ClassMAPTableException(e.getMessage());
            }
        }

        public static string makeOr(string[] ch, string[][] valOr)
        {
            string retour = " ";
            if (ch == null || ch.Length == 0 || valOr == null || valOr.Length == 0)
            {
                return " 1<2";
            }
            string or = "";
            for (int k = 0; k < ch.Length; k++)
            {
                for (int j = 0; j < (valOr[k]).Length; j++)
                {
                    if (j > 0)
                    {
                        or = " or ";
                    }
                    retour = retour + or + " upper(" + ch[k] + ") like upper('" + Utilitaire.replaceChar(valOr[k][j]) + "')";
                }
            }
            return retour;
        }

        private static string makeConditionRechercheExacte(string nomAttribut, object valeur)
        {
            string valeurSql = JString.valueOf(valeur ?? throw new NullReferenceException()).replace("'", "''");
            return " and upper(" + nomAttribut + ") like upper('" + valeurSql + "')";
        }

        /// <summary>Java : getType().toString() == "System.DateTime" (comparaison de reference, toujours fausse).</summary>
        private static bool TestDaty(Champ ch)
        {
            return object.ReferenceEquals(("class " + ch.getNomClasse().getType().getName()), "System.DateTime");
        }

        public static string makeWhere(ClassMAPTable e)
        {
            string retour = "1<2";
            Champ[] ch = ListeColonneTable.getFromListe(e, null);
            for (int k = 0; k < ch.Length; k++)
            {
                object valeurk = getValeurFieldByMethod(e, ch[k].getNomClasse().getName());
                bool testDaty = TestDaty(ch[k]);
                bool testNombre = (ch[k].getNomClasse().getType().getName().compareToIgnoreCase("double") == 0 || ch[k].getNomClasse().getType().getName().compareToIgnoreCase("int") == 0 || ch[k].getNomClasse().getType().getName().compareToIgnoreCase("short") == 0);
                if (!testNombre && !testDaty && valeurk != null && JString.valueOf(valeurk).compareToIgnoreCase("") != 0 && JString.valueOf(valeurk).compareToIgnoreCase("%") != 0)
                {
                    if (e.isRecherchePrecis(ch[k].getNomClasse().getName()))
                    {
                        retour = retour + makeConditionRechercheExacte(ch[k].getNomClasse().getName(), valeurk);
                    }
                    else if (ch[k].getNomColonne().compareToIgnoreCase("id") == 0)
                    {
                        retour = retour + " and " + ch[k].getNomClasse().getName() + " like '%" + Utilitaire.replaceChar(JString.valueOf(valeurk)) + "%'";
                    }
                    else
                    {
                        retour = retour + " and upper(" + ch[k].getNomClasse().getName() + ") like upper('%" + Utilitaire.replaceChar(JString.valueOf(valeurk)) + "%')";
                    }
                }
            }
            return retour;
        }

        public static string makeWhereSelectMultiple(ClassMAPTable e)
        {
            StringBuilder where = new StringBuilder(" and 1 < 2");
            IDictionary<string, string[]> @params = e.getParamsMultiple();
            if (@params == null || @params.isEmpty())
            {
                return where.toString();
            }
            foreach (KeyValuePair<string, string[]> entry in @params.entrySet())
            {
                string colonne = entry.getKey();
                string[] valeurs = entry.getValue();
                if (colonne == null || colonne.trim().isEmpty())
                {
                    continue;
                }
                if (valeurs == null || valeurs.Length == 0)
                {
                    continue;
                }
                StringBuilder inClause = new StringBuilder();
                foreach (string val in valeurs)
                {
                    if (val != null && !val.trim().isEmpty())
                    {
                        inClause.append("UPPER('")
                          .append(val.replace("'", "''"))
                          .append("'), ");
                    }
                }
                if (inClause.length() > 0)
                {
                    inClause.setLength(inClause.length() - 2);
                    where.append(" AND UPPER(")
                      .append(colonne)
                      .append(") IN (")
                      .append(inClause)
                      .append(")");
                }
            }
            return where.toString();
        }

        public static string makeWhereUpper(ClassMAPTable e)
        {
            string retour = "1<2";
            Champ[] ch = ListeColonneTable.getFromListe(e, null);
            for (int k = 0; k < ch.Length; k++)
            {
                object valeurk = getValeurFieldByMethod(e, ch[k].getNomClasse().getName());
                bool testDaty = TestDaty(ch[k]);
                bool testNombre = (ch[k].getNomClasse().getType().getName().compareToIgnoreCase("double") == 0 || ch[k].getNomClasse().getType().getName().compareToIgnoreCase("int") == 0 || ch[k].getNomClasse().getType().getName().compareToIgnoreCase("short") == 0);
                if (!testNombre && !testDaty && valeurk != null && JString.valueOf(valeurk).compareToIgnoreCase("") != 0 && JString.valueOf(valeurk).compareToIgnoreCase("%") != 0)
                {
                    if (e.isRecherchePrecis(ch[k].getNomClasse().getName()))
                    {
                        retour = retour + makeConditionRechercheExacte(ch[k].getNomClasse().getName(), valeurk);
                    }
                    else if (ch[k].getNomColonne().compareToIgnoreCase("id") == 0)
                    {
                        retour = retour + " and " + ch[k].getNomClasse().getName() + " like '%" + Utilitaire.replaceChar(JString.valueOf(valeurk)) + "%'";
                    }
                    else
                    {
                        retour = retour + " and " + ch[k].getNomClasse().getName() + " like '%" + Utilitaire.replaceChar(JString.valueOf(valeurk)) + "%'";
                    }
                }
            }
            return retour;
        }

        public static string makeWhere(ClassMAPTable e, Connection con)
        {
            try
            {
                string retour = "1<2";
                Champ[] ch = ListeColonneTable.getFromListe(e, con);
                for (int k = 0; k < ch.Length; k++)
                {
                    object valeurk = getValeurFieldByMethod(e, ch[k].getNomClasse().getName());
                    bool testDaty = TestDaty(ch[k]);
                    bool testNombre = (ch[k].getNomClasse().getType().getName().compareToIgnoreCase("double") == 0 || ch[k].getNomClasse().getType().getName().compareToIgnoreCase("int") == 0 || ch[k].getNomClasse().getType().getName().compareToIgnoreCase("short") == 0);
                    if (!testNombre && !testDaty && valeurk != null && JString.valueOf(valeurk).compareToIgnoreCase("") != 0 && JString.valueOf(valeurk).compareToIgnoreCase("%") != 0)
                    {
                        if (e.isRecherchePrecis(ch[k].getNomClasse().getName()))
                        {
                            retour = retour + makeConditionRechercheExacte(ch[k].getNomClasse().getName(), valeurk);
                        }
                        else if (e.getAttributIDName() != null && e.getAttributIDName().compareToIgnoreCase("") != 0 && ch[k].getNomColonne().compareToIgnoreCase(e.getAttributIDName()) == 0)
                        {
                            retour = retour + " and " + ch[k].getNomClasse().getName() + " like '" + Utilitaire.replaceChar(JString.valueOf(valeurk)) + "'";
                        }
                        else
                        {
                            string val = Utilitaire.replaceChar(JString.valueOf(valeurk)).replace("'", "''");
                            retour = retour + " and upper(" + ch[k].getNomClasse().getName() + ") like upper('%" + val + "%')";
                        }
                    }
                }
                return retour;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur makewhere : " + ex.getMessage());
            }
        }

        public static string makeWherePrecis(ClassMAPTable e, Connection con)
        {
            try
            {
                string retour = "1<2";
                Champ[] ch = ListeColonneTable.getFromListe(e, con);
                for (int k = 0; k < ch.Length; k++)
                {
                    object valeurk = getValeurFieldByMethod(e, ch[k].getNomClasse().getName());
                    bool testDaty = TestDaty(ch[k]);
                    bool testNombre = (ch[k].getNomClasse().getType().getName().compareToIgnoreCase("double") == 0 || ch[k].getNomClasse().getType().getName().compareToIgnoreCase("int") == 0 || ch[k].getNomClasse().getType().getName().compareToIgnoreCase("short") == 0);
                    if (!testNombre && !testDaty && valeurk != null && JString.valueOf(valeurk).compareToIgnoreCase("") != 0 && JString.valueOf(valeurk).compareToIgnoreCase("%") != 0)
                    {
                        if (ch[k].getNomColonne().compareToIgnoreCase("id") == 0)
                        {
                            retour = retour + " and " + ch[k].getNomClasse().getName() + " like '" + Utilitaire.replaceChar(JString.valueOf(valeurk)) + "'";
                        }
                        else
                        {
                            retour = retour + " and " + ch[k].getNomClasse().getName() + " like '" + Utilitaire.replaceChar(JString.valueOf(valeurk)) + "'";
                        }
                    }
                }
                return retour;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur makewhere : " + ex.getMessage());
            }
        }

        public static object[] transformeDataReader(ResultSet dr, ClassMAPTable e, Connection c, int iInf, int iSup)
        {
            List<ClassMAPTable> retour = new List<ClassMAPTable>();
            string nomTable = e.getNomTableSelect();
            Champ[] listeChamp = ListeColonneTable.getFromListe(e, c);
            int ii = 0;
            while (dr.next())
            {
                if (ii >= iInf && ii <= iSup)
                {
                    object o = JClass.forName(e.getClassName()).newInstance();
                    ClassMAPTable ex = (ClassMAPTable)o;
                    ex.setMode("select");
                    for (int i = 0; i < listeChamp.Length; i++)
                    {
                        try
                        {
                            int j = dr.findColumn(listeChamp[i].getNomColonne());
                        }
                        catch (SQLException) { }
                        if (listeChamp[i].getTypeColonne().compareToIgnoreCase("NUMBER") == 0 && listeChamp[i].getPrecision() == 0)
                        {
                            try
                            {
                                setValChamp(ex, listeChamp[i].getNomClasse(), (object)dr.getInt(listeChamp[i].getNomColonne()));
                            }
                            catch (Exception)
                            {
                                setValChamp(ex, listeChamp[i].getNomClasse(), (object)dr.getDouble(listeChamp[i].getNomColonne()));
                            }
                        }
                        if ((listeChamp[i].getTypeColonne().compareToIgnoreCase("NUMBER") == 0 && listeChamp[i].getPrecision() > 0) || listeChamp[i].getTypeColonne().compareToIgnoreCase("FLOAT") == 0)
                        {
                            setValChamp(ex, listeChamp[i].getNomClasse(), (object)dr.getDouble(listeChamp[i].getNomColonne()));
                        }
                        if (listeChamp[i].getTypeColonne().compareToIgnoreCase("VARCHAR2") == 0 || listeChamp[i].getTypeColonne().compareToIgnoreCase("CHAR") == 0)
                        {
                            setValChamp(ex, listeChamp[i].getNomClasse(), dr.getString(listeChamp[i].getNomColonne()));
                        }
                        if (listeChamp[i].getTypeColonne().compareToIgnoreCase("DATE") == 0)
                        {
                            setValChamp(ex, listeChamp[i].getNomClasse(), dr.getDate(listeChamp[i].getNomColonne()));
                        }
                    }
                    ex.setNomTable(e.getNomTableSelect());
                    retour.add(ex);
                }
                ii++;
            }
            object[] temp = (object[])Array.CreateInstance(((ClassMAPTable)e.GetType().newInstance()).GetType(), retour.size());
            retour.copyInto(temp);
            return temp;
        }

        public static Dictionary<string, List<object>> transformeDataReader2D(ResultSet dr, ClassMAPTable e, string attr2D, Connection c)
        {
            List<object> retour = new List<object>();
            List<object> retour2D = new List<object>();
            string nomTable = e.getNomTableSelect();
            Champ[] listeChamp = ListeColonneTable.getFromListe(e, c);
            int compteur = 0;
            Dictionary<string, List<object>> map = new Dictionary<string, List<object>>();
            while (dr.next())
            {
                object o = JClass.forName(e.getClassName()).newInstance();
                ClassMAPTable ex = (ClassMAPTable)o;
                ex.setMode("select");
                for (int i = 0; i < listeChamp.Length; i++)
                {
                    try
                    {
                        int j = dr.findColumn(listeChamp[i].getNomColonne());
                    }
                    catch (SQLException) { }
                    if (listeChamp[i].getTypeColonne().compareToIgnoreCase("NUMBER") == 0 && listeChamp[i].getPrecision() == 0 && listeChamp[i].getTypeJava().compareToIgnoreCase("java.lang.String") != 0)
                    {
                        try
                        {
                            setValChamp(ex, listeChamp[i].getNomClasse(), (object)dr.getInt(listeChamp[i].getNomColonne()));
                        }
                        catch (Exception)
                        {
                            setValChamp(ex, listeChamp[i].getNomClasse(), (object)dr.getDouble(listeChamp[i].getNomColonne()));
                        }
                    }
                    if (((listeChamp[i].getTypeColonne().compareToIgnoreCase("NUMBER") == 0 && listeChamp[i].getPrecision() > 0) || listeChamp[i].getTypeColonne().compareToIgnoreCase("FLOAT") == 0) && listeChamp[i].getTypeJava().compareToIgnoreCase("java.lang.String") != 0)
                    {
                        setValChamp(ex, listeChamp[i].getNomClasse(), (object)dr.getDouble(listeChamp[i].getNomColonne()));
                    }
                    if (listeChamp[i].getTypeColonne().compareToIgnoreCase("VARCHAR2") == 0 || listeChamp[i].getTypeColonne().compareToIgnoreCase("CHAR") == 0)
                    {
                        setValChamp(ex, listeChamp[i].getNomClasse(), dr.getString(listeChamp[i].getNomColonne()));
                    }
                    if (listeChamp[i].getTypeColonne().compareToIgnoreCase("DATE") == 0)
                    {
                        setValChamp(ex, listeChamp[i].getNomClasse(), dr.getDate(listeChamp[i].getNomColonne()));
                    }
                    if (listeChamp[i].getTypeColonne().contains("Timestamp"))
                    {
                        setValChamp(ex, listeChamp[i].getNomClasse(), dr.getTimestamp(listeChamp[i].getNomColonne()));
                    }
                }
                ex.setNomTable(e.getNomTableSelect());
                string valeur = JString.valueOf(dr.getObject(attr2D) ?? throw new NullReferenceException());
                if (e.getFieldByName(attr2D).getType().getName().contains("Date"))
                {
                    valeur = Utilitaire.formatterDatySql(dr.getDate(attr2D));
                }
                if (map.containsKey(valeur))
                {
                    ((List<object>)map.get(valeur)).add(ex); continue;
                }
                List<object> v = new List<object>();
                v.add(ex);
                map.put(valeur, v);
            }
            return map;
        }

        public static object[] transformeDataReader(ResultSet dr, ClassMAPTable e, Connection c)
        {
            List<ClassMAPTable> retour = new List<ClassMAPTable>();
            string nomTable = e.getNomTableSelect();
            Champ[] listeChamp = ListeColonneTable.getFromListe(e, c);
            while (dr.next())
            {
                object o = JClass.forName(e.getClassName()).newInstance();
                ClassMAPTable ex = (ClassMAPTable)o;
                ex.setMode("select");
                for (int i = 0; i < listeChamp.Length; i++)
                {
                    try
                    {
                        int j = dr.findColumn(listeChamp[i].getNomColonne());
                    }
                    catch (SQLException) { }
                    if (listeChamp[i].getTypeColonne().compareToIgnoreCase("NUMBER") == 0 && listeChamp[i].getPrecision() == 0 && listeChamp[i].getTypeJava().compareToIgnoreCase("java.lang.String") != 0)
                    {
                        try
                        {
                            setValChamp(ex, listeChamp[i].getNomClasse(), (object)dr.getInt(listeChamp[i].getNomColonne()));
                        }
                        catch (Exception)
                        {
                            setValChamp(ex, listeChamp[i].getNomClasse(), (object)dr.getDouble(listeChamp[i].getNomColonne()));
                        }
                    }
                    if (((listeChamp[i].getTypeColonne().compareToIgnoreCase("NUMBER") == 0 && listeChamp[i].getPrecision() > 0) || listeChamp[i].getTypeColonne().compareToIgnoreCase("FLOAT") == 0 || listeChamp[i].getTypeColonne().compareToIgnoreCase("DECIMAL") == 0 || listeChamp[i].getTypeColonne().compareToIgnoreCase("NUMERIC") == 0) && listeChamp[i].getTypeJava().compareToIgnoreCase("java.lang.String") != 0)
                    {
                        setValChamp(ex, listeChamp[i].getNomClasse(), (object)dr.getDouble(listeChamp[i].getNomColonne()));
                    }
                    if (listeChamp[i].getTypeColonne().compareToIgnoreCase("VARCHAR2") == 0 || listeChamp[i].getTypeColonne().compareToIgnoreCase("CHAR") == 0)
                    {
                        setValChamp(ex, listeChamp[i].getNomClasse(), dr.getString(listeChamp[i].getNomColonne()));
                    }
                    if (listeChamp[i].getTypeColonne().compareToIgnoreCase("DATE") == 0)
                    {
                        setValChamp(ex, listeChamp[i].getNomClasse(), dr.getDate(listeChamp[i].getNomColonne()));
                    }
                    if (listeChamp[i].getTypeColonne().contains("Timestamp"))
                    {
                        setValChamp(ex, listeChamp[i].getNomClasse(), dr.getTimestamp(listeChamp[i].getNomColonne()));
                    }
                }
                if (e.nomTableSelect != null && e.nomTableSelect.compareToIgnoreCase("") != 0) { ex.setNomTableSelect(e.getNomTableSelect()); }
                else { ex.setNomTable(e.getNomTable()); }
                retour.add(ex);
            }
            object[] temp = (object[])Array.CreateInstance(((ClassMAPTable)e.GetType().newInstance()).GetType(), retour.size());
            retour.copyInto(temp);
            return temp;
        }

        public static ClassMAPTable[] saveWithoutPkRangHisto(ClassMAPTable e, ClassMAPTable histo, Connection c)
        {
            Connection cnx = null;
            ClassMAPTable[] retour = new ClassMAPTable[2];
            int estOuvert = 0;
            try
            {
                if (c == null)
                {
                    cnx = (new UtilDB()).GetConn();
                    cnx.setAutoCommit(false);
                    c = cnx;
                    estOuvert = 1;
                }
                retour[0] = saveWithoutPkRang(e, c);
                retour[1] = saveWithoutPkRang(histo, c);
                if (cnx != null && estOuvert == 1)
                {
                    cnx.commit();
                }
                return retour;
            }
            catch (Exception ex)
            {
                if (cnx != null && estOuvert == 1)
                {
                    cnx.rollback();
                }
                throw new Exception("ERREUR INSERT_TABLEtttttttttttttttttt " + ex.getMessage());
            }
            finally
            {
                if (cnx != null && estOuvert == 1)
                {
                    cnx.close();
                }
            }
        }

        public static ClassMAPTable[] saveWithoutPkRangHisto(ClassMAPTable e, string refUser, Connection c)
        {
            MapHistorique histo = new MapHistorique(e.getNomTable(), "insert", refUser, e.getTuppleID());
            return saveWithoutPkRangHisto(e, (ClassMAPTable)histo, c);
        }

        public static ClassMAPTable saveWithoutPkRang(ClassMAPTable e, Connection c)
        {
            Connection cnx = null;
            int estOuvert = 0;
            try
            {
                if (c == null)
                {
                    cnx = (new UtilDB()).GetConn();
                    c = cnx;
                    estOuvert = 1;
                }
                Champ[] listeC = ListeColonneTable.getFromListe(e, c);
                string comande = "insert into " + e.getNomTable() + " values (";
                comande = comande + "'" + JString.valueOf(getValeurInsert(e, listeC[0].getNomClasse().getName())) + "'";
                for (int i = 1; i < listeC.Length; i++)
                {
                    comande = comande + ",";
                    if (getValeurInsert(e, listeC[i].getNomClasse().getName()) == null)
                    {
                        comande = comande + " null ";
                    }
                    else
                    {
                        comande = comande + "'" + getValeurInsert(e, listeC[i].getNomClasse().getName()) + "'";
                    }
                }
                comande = comande + ")";
                Statement st = c.createStatement();
                st.executeUpdate(comande);
                return e;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (cnx != null && estOuvert == 1)
                {
                    cnx.close();
                }
            }
        }

        public static ResultatEtSomme rechercherGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, string apresWhere, string[] nomColSomme, string ordre, Connection c)
        {
            e.setMode("select");
            ResultSet dr = null;
            Statement st = null;
            bool ouvertInterne = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ouvertInterne = true;
                }
                string selectInterne = "select " + getListeChampGroupeSomme(groupe, sommeGroupe) + " from " + e.getNomTableSelect() + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere + " group by " + getListeChampGroupeSomme(groupe, null) + " " + ordre;
                string comande = "select * from (select " + getListeChampGroupeSimple(groupe, sommeGroupe) + ",rowNum as r from (" + selectInterne + "))";
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = calculSommeNombreGroupe(selectInterne, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche groupee " + ex.getMessage());
            }
            finally
            {
                if (ouvertInterne == true && c != null)
                {
                    c.close();
                }
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static ResultatEtSomme rechercherPageGroupeM(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c, int nppa, string count)
        {
            ResultSet dr = null;
            Statement st = null;
            bool ouvertInterne = false;
            try
            {
                int npp;
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ouvertInterne = true;
                }
                if (nppa <= 0)
                {
                    npp = Parametre.getNbParPage();
                }
                else
                {
                    npp = nppa;
                }
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string apresWR = "";
                string orderby = "";
                char[] ch = { ' ' };
                string[] tabstr = Utilitaire.split(apresWhere, ch);
                int tmp = 0;
                for (int i = 0; i < tabstr.Length; i++)
                {
                    if (tabstr[i].trim().compareToIgnoreCase("order") != 0 && tmp == 0)
                    {
                        apresWR = apresWR + " " + tabstr[i].trim();
                    }
                    else
                    {
                        tmp = 1;
                        orderby = orderby + " " + tabstr[i].trim();
                    }
                }
                string selectInterne = "select " + getListeChampGroupeSomme(groupe, sommeGroupe) + ", " + getSelectNombreGroupe(e, groupe, count) + " as nombrepargroupe from " + e.getNomTableSelect() + " p where " + makeWhereOr(e) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere + " group by " + getListeChampGroupeSomme(groupe, null) + " " + orderby;
                string comande = "select * from (select " + getListeChampGroupeSimple(groupe, sommeGroupe) + ",nombrepargroupe,rowNum as r from (" + selectInterne + ")) where r between " + indiceInf + " and " + indiceSup;
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = calculSommeNombreGroupe(selectInterne, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche groupee " + ex.getMessage());
            }
            finally
            {
                if (ouvertInterne == true && c != null)
                {
                    c.close();
                }
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static string getSelectNombreGroupe(ClassMAPTable e, string[] groupe, string groupby)
        {
            string ret = "(select count(count(*)) from " + e.getNomTableSelect() + " where 1< 2";
            foreach (string gr in groupe)
            {
                ret = ret + " and upper(" + gr + ") like (p." + gr + ")";
            }
            ret = ret + " group by " + groupby + ")";
            return ret;
        }

        public static ResultatEtSomme rechercherPageGroupeM(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c)
        {
            ResultSet dr = null;
            Statement st = null;
            bool ouvertInterne = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ouvertInterne = true;
                }
                int npp = 1;
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string pagination = "";
                if (numPage >= 0)
                {
                    pagination = "where r between " + indiceInf + " and " + indiceSup;
                }
                string apresWR = "";
                string orderby = "";
                char[] ch = { ' ' };
                string[] tabstr = Utilitaire.split(apresWhere, ch);
                int tmp = 0;
                for (int i = 0; i < tabstr.Length; i++)
                {
                    if (tabstr[i].trim().compareToIgnoreCase("order") != 0 && tmp == 0)
                    {
                        apresWR = apresWR + " " + tabstr[i].trim();
                    }
                    else
                    {
                        tmp = 1;
                        orderby = orderby + " " + tabstr[i].trim();
                    }
                }
                string selectInterne = "select " + getListeChampGroupeSomme(groupe, sommeGroupe) + ", COUNT(*) as nombrepargroupe from " + e.getNomTableSelect() + " where " + makeWhereOr(e) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere + " group by " + getListeChampGroupeSomme(groupe, null) + " " + ordre;
                string comande = "select * from (select " + getListeChampGroupeSimple(groupe, sommeGroupe) + ",nombrepargroupe,rowNum as r from (" + selectInterne + ")) where r between " + indiceInf + " and " + indiceSup;
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = calculSommeNombreGroupe(selectInterne, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche groupee " + ex.getMessage());
            }
            finally
            {
                if (ouvertInterne == true && c != null)
                {
                    c.close();
                }
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static ResultatEtSomme rechercherPageGroupeM(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c, int nppa)
        {
            ResultSet dr = null;
            Statement st = null;
            bool ouvertInterne = false;
            string compteLigne = "count(*)";
            if (e.getNomTable().contains("PAIE_EDITION"))
            {
                compteLigne = "count(distinct idPersonnel)";
            }
            try
            {
                int npp;
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ouvertInterne = true;
                }
                if (nppa <= 0)
                {
                    npp = Parametre.getNbParPage();
                }
                else
                {
                    npp = nppa;
                }
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string apresWR = "";
                string orderby = "";
                char[] ch = { ' ' };
                string[] tabstr = Utilitaire.split(apresWhere, ch);
                int tmp = 0;
                for (int i = 0; i < tabstr.Length; i++)
                {
                    if (tabstr[i].trim().compareToIgnoreCase("order") != 0 && tmp == 0)
                    {
                        apresWR = apresWR + " " + tabstr[i].trim();
                    }
                    else
                    {
                        tmp = 1;
                        orderby = orderby + " " + tabstr[i].trim();
                    }
                }
                string selectInterne = "select " + getListeChampGroupeSomme(groupe, sommeGroupe) + ", " + compteLigne + "as nombrepargroupe from " + e.getNomTableSelect() + " where " + makeWhereOr(e) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere + " group by " + getListeChampGroupeSomme(groupe, null) + " " + orderby;
                string comande = "select * from (select " + getListeChampGroupeSimple(groupe, sommeGroupe) + ",nombrepargroupe,rowNum as r from (" + selectInterne + ")) where r between " + indiceInf + " and " + indiceSup;
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = calculSommeNombreGroupe(selectInterne, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche groupee " + ex.getMessage());
            }
            finally
            {
                if (ouvertInterne == true && c != null)
                {
                    c.close();
                }
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static string makeWhereOr(ClassMAPTable e)
        {
            string retour = "1<2";
            Champ[] ch = ListeColonneTable.getFromListe(e, null);
            for (int k = 0; k < ch.Length; k++)
            {
                object valeurk = getValeurFieldByMethod(e, ch[k].getNomClasse().getName());
                bool testDaty = TestDaty(ch[k]);
                bool testNombre = (ch[k].getNomClasse().getType().getName().compareToIgnoreCase("double") == 0 || ch[k].getNomClasse().getType().getName().compareToIgnoreCase("int") == 0 || ch[k].getNomClasse().getType().getName().compareToIgnoreCase("short") == 0);
                if (!testNombre && !testDaty && valeurk != null && JString.valueOf(valeurk).compareToIgnoreCase("") != 0 && JString.valueOf(valeurk).compareToIgnoreCase("%") != 0)
                {
                    string temp = JString.valueOf(valeurk);
                    if (e.isRecherchePrecis(ch[k].getNomClasse().getName()))
                    {
                        retour = retour + makeConditionRechercheExacte(ch[k].getNomClasse().getName(), valeurk);
                    }
                    else
                    {
                        string concat = "like ('";
                        string after = "')";
                        if (temp.lastIndexOf(",") != -1)
                        {
                            concat = "in ('";
                            after = "')";
                        }
                        retour = retour + " and upper(" + ch[k].getNomClasse().getName() + ") " + concat + "" + JString.valueOf(valeurk).toUpperCase() + "" + after;
                    }
                }
            }
            return retour;
        }

        public static string[] filtrerMotsCles(ClassMAPTable e, string mc)
        {
            string[] motCles = e.getMotCles();
            Champ[] listeChamp = ListeColonneTable.getFromListe(e, null);
            string[] listeChampString = new string[listeChamp.Length];
            for (int i = 0; i < listeChamp.Length; i++)
            {
                listeChampString[i] = listeChamp[i].getNomColonne();
            }
            return Utilitaire.intersectionIgnoreCasse(motCles, listeChampString);
        }

        public static string makeWhereMotsCles(ClassMAPTable e, string motCleValeur)
        {
            string[] motCles = filtrerMotsCles(e, motCleValeur);
            string whereClause = "";
            DateAutoComplete dateAutoComplete = (new DateAutoComplete()).parse(motCleValeur);
            if (dateAutoComplete.isDate())
            {
                for (int i = 0; i < motCles.Length; i++)
                {
                    if (DateAutoComplete.isDateColumn(motCles[i]))
                    {
                        if (dateAutoComplete.isRange())
                        {
                            whereClause = whereClause + motCles[i] + " BETWEEN TO_DATE('" + JString.valueOf(dateAutoComplete.getStartDate()) + "', 'YYYY-MM-DD') AND TO_DATE('" + JString.valueOf(dateAutoComplete.getEndDate()) + "', 'YYYY-MM-DD')";
                        }
                        else
                        {
                            whereClause = whereClause + motCles[i] + " = TO_DATE('" + JString.valueOf(dateAutoComplete.getStartDate()) + "', 'YYYY-MM-DD')";
                        }
                    }
                    else
                    {
                        string motCleModifie = motCleValeur.replace(" ", "%").toUpperCase();
                        whereClause = whereClause + "UPPER(" + motCles[i] + ") LIKE '%" + motCleModifie + "%'";
                    }
                    if (i < motCles.Length - 1)
                    {
                        whereClause = whereClause + " OR ";
                    }
                }
            }
            else
            {
                string motCleModifie = motCleValeur.replace(" ", "%").toUpperCase();
                for (int i = 0; i < motCles.Length; i++)
                {
                    whereClause = whereClause + "UPPER(" + motCles[i] + ") LIKE '%" + motCleModifie + "%'";
                    if (i < motCles.Length - 1)
                    {
                        whereClause = whereClause + " OR ";
                    }
                }
            }
            return whereClause;
        }

        public static string makeWhereMotsClesPropre(ClassMAPTable e, string motCleValeur)
        {
            string[] motCles = filtrerMotsCles(e, motCleValeur);
            string whereClause = "";
            DateAutoComplete dateAutoComplete = (new DateAutoComplete()).parse(motCleValeur);
            if (dateAutoComplete.isDate())
            {
                for (int i = 0; i < motCles.Length; i++)
                {
                    if (DateAutoComplete.isDateColumn(motCles[i]))
                    {
                        if (dateAutoComplete.isRange())
                        {
                            whereClause = whereClause + motCles[i] + " BETWEEN TO_DATE('" + JString.valueOf(dateAutoComplete.getStartDate()) + "', 'YYYY-MM-DD') AND TO_DATE('" + JString.valueOf(dateAutoComplete.getEndDate()) + "', 'YYYY-MM-DD')";
                        }
                        else
                        {
                            whereClause = whereClause + motCles[i] + " = TO_DATE('" + JString.valueOf(dateAutoComplete.getStartDate()) + "', 'YYYY-MM-DD')";
                        }
                    }
                    else
                    {
                        string motCleModifie = motCleValeur.replace(" ", "%").toUpperCase();
                        whereClause = whereClause + "UPPER(" + motCles[i] + ") LIKE '" + motCleModifie + "%'";
                    }
                    if (i < motCles.Length - 1)
                    {
                        whereClause = whereClause + " OR ";
                    }
                }
            }
            else
            {
                string motCleModifie = motCleValeur.replace(" ", "%").toUpperCase();
                for (int i = 0; i < motCles.Length; i++)
                {
                    whereClause = whereClause + "UPPER(" + motCles[i] + ") LIKE '" + motCleModifie + "%'";
                    if (i < motCles.Length - 1)
                    {
                        whereClause = whereClause + " OR ";
                    }
                }
            }
            return whereClause;
        }

        public static string makeWhereMotsClesPrecis(ClassMAPTable e, string motCleValeur)
        {
            string[] motCles = filtrerMotsCles(e, motCleValeur);
            string whereClause = "";
            DateAutoComplete dateAutoComplete = (new DateAutoComplete()).parse(motCleValeur);
            if (dateAutoComplete.isDate())
            {
                for (int i = 0; i < motCles.Length; i++)
                {
                    if (DateAutoComplete.isDateColumn(motCles[i]))
                    {
                        if (dateAutoComplete.isRange())
                        {
                            whereClause = whereClause + motCles[i] + " BETWEEN TO_DATE('" + JString.valueOf(dateAutoComplete.getStartDate()) + "', 'YYYY-MM-DD') AND TO_DATE('" + JString.valueOf(dateAutoComplete.getEndDate()) + "', 'YYYY-MM-DD')";
                        }
                        else
                        {
                            whereClause = whereClause + motCles[i] + " = TO_DATE('" + JString.valueOf(dateAutoComplete.getStartDate()) + "', 'YYYY-MM-DD')";
                        }
                    }
                    else
                    {
                        string motCleModifie = motCleValeur.replace(" ", "%").toUpperCase();
                        whereClause = whereClause + "UPPER(" + motCles[i] + ") LIKE '" + motCleModifie + "'";
                    }
                    if (i < motCles.Length - 1)
                    {
                        whereClause = whereClause + " OR ";
                    }
                }
            }
            else
            {
                string motCleModifie = motCleValeur.replace(" ", "%").toUpperCase();
                for (int i = 0; i < motCles.Length; i++)
                {
                    whereClause = whereClause + "UPPER(" + motCles[i] + ") LIKE '" + motCleModifie + "'";
                    if (i < motCles.Length - 1)
                    {
                        whereClause = whereClause + " OR ";
                    }
                }
            }
            return whereClause;
        }

        public static string getValeurFieldByMotCle(ClassMAPTable e)
        {
            return getValeurFieldByMotCle(e, e.getValMotCles(), " - ");
        }

        public static string getValeurFieldByMotCle(ClassMAPTable e, string[] mts, string separator)
        {
            string valeurAffiche = "";
            if (mts.Length > 0)
            {
                for (int j = 0; j < mts.Length; j++)
                {
                    object val = getValeurFieldByMethod(e, mts[j]);
                    if (val == null)
                    {
                        valeurAffiche = valeurAffiche + "N/A";
                    }
                    else if (JNumbers.isNumber(val))
                    {
                        valeurAffiche = valeurAffiche + Utilitaire.formaterAr(JString.valueOf(val)).replace("\n", " ").replace(" ", "").replace(" ", "").replace(" ", "");
                    }
                    else
                    {
                        valeurAffiche = valeurAffiche + JString.valueOf(val).replace("\n", " ");
                    }
                    if (j < mts.Length - 1)
                    {
                        valeurAffiche = valeurAffiche + separator;
                    }
                }
            }
            return valeurAffiche;
        }

        public static double[] initialiserColSomme(string[] nomColSomme)
        {
            double[] retour = null;
            if (nomColSomme != null) { retour = new double[nomColSomme.Length + 1]; }
            else
            {
                retour = new double[1];
                retour[0] = 0.0D;
                return retour;
            }
            for (int i = 0; i < retour.Length;) { retour[i] = 0.0D; i++; }
            return retour;
        }

        public static ResultatEtSomme rechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c, int nbPage, bool avoirRecap)
        {
            ResultSet dr = null;
            Statement st = null;
            try
            {
                int npp = 0;
                if (nbPage <= 0)
                {
                    if (nbPage == -2)
                    {
                        double[] sommeNeg = { 0.0D };
                        object[] valiny = rechercher(e, colInt, valInt, c, apresWhere);
                        return new ResultatEtSomme(valiny, sommeNeg);
                    }
                    npp = Parametre.getNbParPage();
                }
                else
                {
                    npp = nbPage;
                }
                if (apresWhere == null || apresWhere.compareToIgnoreCase("") == 0)
                {
                    string colOrdre = e.getAttributIDName();
                    string ordre = "DESC";
                    apresWhere = " order by " + colOrdre + " " + ordre;
                }
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string comande = "select * from (select " + getListeChampPage(e, c) + ",rowNum as r from (select * from " + e.getNomTableSelect() + " where " + makeWhere(e) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere + ")) where r between " + indiceInf + " and " + indiceSup;
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = initialiserColSomme(nomColSomme);
                somme = calculSommeNombre(e, apresWhere, colInt, valInt, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche pagine de la table " + e.getNomTableSelect() + ex.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static string miseajourDifferentTable(string nomTable, string valcritere, string cc, string colonneamodifier, string critere)
        {
            Connection c = null;
            PreparedStatement pst = null;
            try
            {
                c = (new UtilDB()).GetConn();
                c.setAutoCommit(false);
                string sql = "UPDATE " + nomTable + " SET " + colonneamodifier + "=? WHERE " + critere + "=?";
                pst = c.prepareStatement(sql);
                pst.setString(1, cc);
                pst.setString(2, valcritere);
                pst.executeUpdate();
                c.commit();
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                pst.close();
                if (c != null)
                {
                    c.close();
                }
            }
            return null;
        }

        public static string miseajourDifferentTable(Connection c, string nomTable, string valcritere, string cc, string colonneamodifier, string critere)
        {
            PreparedStatement pst = null;
            try
            {
                string sql = "UPDATE " + nomTable + " SET " + colonneamodifier + "=? WHERE " + critere + "=?";
                pst = c.prepareStatement(sql);
                pst.setString(1, cc);
                pst.setString(2, valcritere);
                pst.executeUpdate();
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw;
            }
            finally
            {
                if (pst != null)
                {
                    pst.close();
                }
            }
            return null;
        }

        public static string modifClient(Connection c, string nomTable, string nom, string regime, string adr, string tel, string fax, string numstat, string nif, string rc, string tp, string quittance, string cc)
        {
            PreparedStatement pst = null;
            try
            {
                string sql = "UPDATE " + nomTable + " SET nom=?, idregime=?, adresse=?, telephone=?,fax=?,numstat=?,nif=?,rc=?,tp=?,quittance=? WHERE idclient='" + cc + "'";
                pst = c.prepareStatement(sql);
                pst.setString(1, nom);
                pst.setString(2, regime);
                pst.setString(3, adr);
                pst.setString(4, tel);
                pst.setString(5, fax);
                pst.setString(6, numstat);
                pst.setString(7, nif);
                pst.setString(8, rc);
                pst.setString(9, tp);
                pst.setString(10, quittance);
                pst.executeUpdate();
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw;
            }
            return null;
        }

        public static string modifClient(string nomTable, string nom, string regime, string adr, string tel, string fax, string numstat, string nif, string rc, string tp, string quittance, string cc)
        {
            Connection c = null;
            PreparedStatement pst = null;
            try
            {
                c = (new UtilDB()).GetConn();
                c.setAutoCommit(false);
                string sql = "UPDATE " + nomTable + " SET nom=?, idregime=?, adresse=?, telephone=?,fax=?,numstat=?,nif=?,rc=?,tp=?,quittance=? WHERE idclient='" + cc + "'";
                pst = c.prepareStatement(sql);
                pst.setString(1, nom);
                pst.setString(2, regime);
                pst.setString(3, adr);
                pst.setString(4, tel);
                pst.setString(5, fax);
                pst.setString(6, numstat);
                pst.setString(7, nif);
                pst.setString(8, rc);
                pst.setString(9, tp);
                pst.setString(10, quittance);
                pst.executeUpdate();
                c.commit();
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
            finally
            {
                pst.close();
                if (c != null)
                {
                    c.close();
                }
            }
            return null;
        }

        public static string getListeChampGroupeSommeMoyenne(string[] groupe, string[] somme, string[] moyenne)
        {
            if (groupe == null || groupe.Length == 0)
            {
                return "*";
            }
            string retour = groupe[0];
            for (int i = 1; i < groupe.Length; i++)
            {
                if (groupe[i] != null && groupe[i].compareToIgnoreCase("") != 0 && groupe[i].compareToIgnoreCase("-") != 0)
                {
                    retour = retour + "," + groupe[i];
                }
            }
            if (somme == null)
                return retour;
            int j;
            for (j = 0; j < somme.Length; j++)
            {
                if (somme[j] != null && somme[j].compareToIgnoreCase("") != 0 && somme[j].compareToIgnoreCase("-") != 0)
                {
                    retour = retour + ", sum(" + somme[j] + ") as " + somme[j];
                }
            }
            if (moyenne == null)
            {
                return retour;
            }
            for (j = 0; j < moyenne.Length; j++)
            {
                if (moyenne[j] != null && moyenne[j].compareToIgnoreCase("") != 0 && moyenne[j].compareToIgnoreCase("-") != 0)
                {
                    retour = retour + ", avg(" + moyenne[j] + ") as " + moyenne[j];
                }
            }
            return retour;
        }

        public static string getListeChampGroupeSimple(string[] groupe, string[] somme, string[] moyenne)
        {
            if (groupe == null)
            {
                return "*";
            }
            string retour = groupe[0];
            for (int i = 1; i < groupe.Length; i++)
            {
                if (groupe[i] != null && groupe[i].compareToIgnoreCase("") != 0 && groupe[i].compareToIgnoreCase("-") != 0)
                {
                    retour = retour + "," + groupe[i];
                }
            }
            if (somme == null)
                return retour;
            int j;
            for (j = 0; j < somme.Length; j++)
            {
                if (somme[j] != null && somme[j].compareToIgnoreCase("") != 0 && somme[j].compareToIgnoreCase("-") != 0)
                {
                    retour = retour + ", " + somme[j];
                }
            }
            if (moyenne == null)
            {
                return retour;
            }
            for (j = 0; j < moyenne.Length; j++)
            {
                if (moyenne[j] != null && moyenne[j].compareToIgnoreCase("") != 0 && moyenne[j].compareToIgnoreCase("-") != 0)
                {
                    retour = retour + ", " + moyenne[j];
                }
            }
            return retour;
        }

        public static ResultatEtSomme rechercherPageGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] moyenneGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c, int nppa)
        {
            ResultSet dr = null;
            Statement st = null;
            bool ouvertInterne = false;
            try
            {
                int npp;
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ouvertInterne = true;
                }
                if (nppa <= 0)
                {
                    npp = Parametre.getNbParPage();
                }
                else
                {
                    npp = nppa;
                }
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string selectInterne = "select " + getListeChampGroupeSommeMoyenne(groupe, sommeGroupe, moyenneGroupe) + " from " + e.getNomTableSelect() + " where " + makeWhere(e, c) + makeWhereIntervalle(colInt, valInt) + apresWhere + " group by " + getListeChampGroupeSomme(groupe, null) + "  " + ordre;
                string comande = "select * from (select " + getListeChampGroupeSimple(groupe, sommeGroupe, moyenneGroupe) + ",rowNum as r from (" + selectInterne + ")) where r between " + indiceInf + " and " + indiceSup;
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = calculSommeNombreGroupe(selectInterne, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche groupee " + ex.getMessage());
            }
            finally
            {
                if (ouvertInterne == true && c != null)
                {
                    c.close();
                }
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static double[] calculSommeNombreMultiple(ClassMAPTable e, string apresWhere, string[] numChampDaty, string[] daty, string[] nomColSomme, Connection c)
        {
            ResultSet dr = null;
            Statement st = null;
            try
            {
                string param = null;
                if (nomColSomme == null)
                {
                    param = "SELECT COUNT(*) FROM " + e.getNomTableSelect() + " WHERE " + makeWhereOr(e) + " " + makeWhereIntervalle(numChampDaty, daty) + " " + apresWhere;
                }
                else
                {
                    param = "SELECT " + getColonneSomme(nomColSomme) + ",COUNT(*) FROM " + e.getNomTableSelect() + " WHERE " + makeWhereOr(e) + " " + makeWhereIntervalle(numChampDaty, daty) + " " + apresWhere;
                }
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(param);
                double[] retour = null;
                if (nomColSomme == null)
                {
                    retour = new double[1];
                }
                else
                {
                    retour = new double[nomColSomme.Length + 1];
                }
                dr.next();
                int i = 0;
                for (i = 0; i < retour.Length - 1; i++)
                {
                    retour[i] = dr.getDouble(i + 1);
                }
                retour[i] = dr.getDouble(i + 1);
                return retour;
            }
            catch (Exception s)
            {
                s.printStackTrace();
                throw new Exception(s.getMessage());
            }
            finally
            {
                if (st != null)
                {
                    st.close();
                }
                if (dr != null)
                {
                    dr.close();
                }
            }
        }

        public static ResultatEtSomme rechercherPageMultiple(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c, int nbPage)
        {
            ResultSet dr = null;
            Statement st = null;
            try
            {
                int npp = 0;
                if (nbPage <= 0)
                {
                    npp = Parametre.getNbParPage();
                }
                else
                {
                    npp = nbPage;
                }
                int indiceInf = npp * (numPage - 1) + 1;
                int indiceSup = npp * numPage;
                string comande = "select * from (select " + getListeChampPage(e, c) + ",rowNum as r from (select * from " + e.getNomTableSelect() + " where " + makeWhereOr(e) + makeWhereIntervalle(colInt, valInt) + " " + apresWhere + ")) where r between " + indiceInf + " and " + indiceSup;
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                double[] somme = calculSommeNombreMultiple(e, apresWhere, colInt, valInt, nomColSomme, c);
                ResultatEtSomme rs = new ResultatEtSomme(resultat, somme);
                return rs;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche pagine de la table " + e.getNomTableSelect() + ex.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static object[] getAllDataNoPagination(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c)
        {
            ResultSet dr = null;
            Statement st = null;
            bool ouvertInterne = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ouvertInterne = true;
                }
                string apresWR = "";
                string orderby = "";
                char[] ch = { ' ' };
                string[] tabstr = Utilitaire.split(apresWhere, ch);
                int tmp = 0;
                for (int i = 0; i < tabstr.Length; i++)
                {
                    if (tabstr[i].trim().compareToIgnoreCase("order") != 0 && tmp == 0)
                    {
                        apresWR = apresWR + " " + tabstr[i].trim();
                    }
                    else
                    {
                        tmp = 1;
                        orderby = orderby + " " + tabstr[i].trim();
                    }
                }
                string selectInterne = "select " + getListeChampGroupeSomme(groupe, sommeGroupe) + " from " + e.getNomTableSelect() + " where " + makeWhereOr(e) + makeWhereIntervalle(colInt, valInt) + " " + apresWR + " group by " + getListeChampGroupeSomme(groupe, null) + " " + orderby + " " + ordre;
                string comande = "select * from (select " + getListeChampGroupeSimple(groupe, sommeGroupe) + ",rowNum as r from (" + selectInterne + "))";
                st = c.createStatement(1004, 1007);
                dr = st.executeQuery(comande);
                object[] resultat = transformeDataReader(dr, e, c);
                return resultat;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Erreur durant la recherche groupee " + ex.getMessage());
            }
            finally
            {
                if (ouvertInterne == true && c != null)
                {
                    c.close();
                }
                if (dr != null)
                {
                    dr.close();
                }
                if (st != null)
                {
                    st.close();
                }
            }
        }

        public static string formatterDaty(string daty)
        {
            string retour = null;
            // Java : daty == "" compare les references
            if (daty == null || object.ReferenceEquals(daty, ""))
            {
                return "";
            }
            return daty.substring(8, 10) + "/" + daty.substring(5, 7) + "/" + daty.substring(0, 4);
        }

        public static object[] findreq(ClassMAPTable e, string req, Connection c)
        {
            ResultSet dr = null;
            Statement cmd = null;
            bool ifconnnull = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    ifconnnull = true;
                }
                string comandeInterne = req;
                cmd = c.createStatement(1004, 1008);
                dr = cmd.executeQuery(comandeInterne);
                object[] ret = transformeDataReader(dr, e, c);
                return ret;
            }
            catch (Exception x)
            {
                x.printStackTrace();
                throw new Exception("Erreur durant la findreq " + x.getMessage());
            }
            finally
            {
                if (dr != null)
                {
                    dr.close();
                }
                if (cmd != null)
                {
                    cmd.close();
                }
                if (ifconnnull && c != null)
                {
                    c.close();
                }
            }
        }

        public static void executeReq(string req, Connection c)
        {
            try
            {
                Statement st = c.createStatement();
                st.execute(req);
            }
            catch (Exception s)
            {
                s.printStackTrace();
                throw new Exception(s.getMessage());
            }
            finally { }
        }
    }
}
