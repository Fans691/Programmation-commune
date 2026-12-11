using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using JavaCompat;
using utilitaire;

namespace bean
{
    public class ListeColonneTable
    {
        // java.util.Hashtable (synchronisee)
        internal static Hashtable listeColPTable = Hashtable.Synchronized(new Hashtable());
        internal static Hashtable listeFieldHeritage = Hashtable.Synchronized(new Hashtable());
        internal static Hashtable listeFieldHeritageClassMAPTable = Hashtable.Synchronized(new Hashtable());
        internal static Hashtable listeMethodHeritage = Hashtable.Synchronized(new Hashtable());
        internal static Hashtable classeEtPackage = Hashtable.Synchronized(new Hashtable());

        public static Hashtable getClasseEtPackage()
        {
            return classeEtPackage;
        }

        public static void setClasseEtPackage(Hashtable classeEtPackage)
        {
            ListeColonneTable.classeEtPackage = classeEtPackage;
        }

        public static MethodInfo[] getMethodListeHeritage(ClassMAPTable e)
        {
            bool testDedans = listeMethodHeritage.containsKey(e.getNomTable() + e.getNomTableSelect() + e.getClassName());
            if (testDedans == true)
            {
                return (MethodInfo[])listeMethodHeritage.get(e.getNomTable() + e.getNomTableSelect() + e.getClassName());
            }
            MethodInfo[] prim = e.GetType().getDeclaredMethods();
            if (e.GetType().getSuperclass().getName().endsWith("ClassMAPTable") == true)
            {
                return prim;
            }
            List<MethodInfo> listeF = new List<MethodInfo>();
            List<MethodInfo> temp = JCollections.asList(prim);
            listeF.addAll(temp);
            Type p = e.GetType().getSuperclass();
            while (true)
            {
                if (p.getName().endsWith("ClassMAPTable") == true)
                {
                    if (e.getMode().compareToIgnoreCase("groupe") == 0) { }
                    break;
                }
                MethodInfo[] second = p.getDeclaredMethods();
                listeF.addAll(JCollections.asList(second));
                p = p.getSuperclass();
            }
            MethodInfo[] retour = new MethodInfo[listeF.size()];
            listeF.copyInto(retour);
            listeMethodHeritage.put(e.getNomTable() + e.getNomTableSelect() + e.getClassName(), retour);
            return retour;
        }

        public static MethodInfo[] getMethodListeHeritageWithClassMAPTable(ClassMAPTable e)
        {
            MethodInfo[] prim = e.GetType().getDeclaredMethods();
            if (e.GetType().getSuperclass().getName().endsWith("ClassMAPTable") == true)
            {
                return prim;
            }
            List<MethodInfo> listeF = new List<MethodInfo>();
            List<MethodInfo> temp = JCollections.asList(prim);
            listeF.addAll(temp);
            Type p = e.GetType().getSuperclass();
            while (true)
            {
                if (p.getName().endsWith("ClassMAPTable") == true)
                {
                    if (e.getMode().compareToIgnoreCase("groupe") == 0) { }
                    MethodInfo[] arrayOfMethod = p.getDeclaredMethods();
                    listeF.addAll(JCollections.asList(arrayOfMethod));
                    break;
                }
                MethodInfo[] second = p.getDeclaredMethods();
                listeF.addAll(JCollections.asList(second));
                p = p.getSuperclass();
            }
            MethodInfo[] retour = new MethodInfo[listeF.size()];
            listeF.copyInto(retour);
            return retour;
        }

        public static FieldInfo[] getFieldListeHeritage(ClassMAPTable e)
        {
            bool testDedans = listeFieldHeritage.containsKey(e.getNomTable() + e.getNomTableSelect() + e.getClassName());
            if (testDedans == true)
            {
                return (FieldInfo[])listeFieldHeritage.get(e.getNomTable() + e.getNomTableSelect() + e.getClassName());
            }
            FieldInfo[] prim = e.GetType().getDeclaredFields();
            if (e.GetType().getSuperclass().getName().endsWith("ClassMAPTable") == true) { }
            List<FieldInfo> listeF = new List<FieldInfo>();
            List<FieldInfo> temp = JCollections.asList(prim);
            listeF.addAll(temp);
            Type p = e.GetType().getSuperclass();
            while (true)
            {
                if (p.getName().endsWith("ClassMAPTable") == true)
                {
                    if (e.getMode().compareToIgnoreCase("groupe") == 0) { }
                    break;
                }
                FieldInfo[] second = p.getDeclaredFields();
                listeF.addAll(JCollections.asList(second));
                p = p.getSuperclass();
            }
            FieldInfo[] retour = new FieldInfo[listeF.size()];
            listeF.copyInto(retour);
            if (e.GetType().Namespace != null) classeEtPackage.put(e.getClassName(), e.GetType().Namespace);
            listeFieldHeritage.put(e.getNomTable() + e.getNomTableSelect() + e.getClassName(), retour);
            return retour;
        }

        public static FieldInfo[] getFieldListeHeritageWithClassMAPTAble(ClassMAPTable e)
        {
            bool testDedans = listeFieldHeritageClassMAPTable.containsKey(e.getNomTable() + e.getNomTableSelect() + e.getClassName());
            if (testDedans == true)
            {
                return (FieldInfo[])listeFieldHeritageClassMAPTable.get(e.getNomTable() + e.getNomTableSelect() + e.getClassName());
            }
            FieldInfo[] prim = e.GetType().getDeclaredFields();
            if (e.GetType().getSuperclass().getName().endsWith("ClassMAPTable") == true) { }
            List<FieldInfo> listeF = new List<FieldInfo>();
            List<FieldInfo> temp = JCollections.asList(prim);
            listeF.addAll(temp);
            Type p = e.GetType().getSuperclass();
            while (true)
            {
                if (p.getName().endsWith("ClassMAPTable") == true)
                {
                    if (e.getMode().compareToIgnoreCase("groupe") == 0) { }
                    FieldInfo[] arrayOfField = p.getDeclaredFields();
                    listeF.addAll(JCollections.asList(arrayOfField));
                    break;
                }
                FieldInfo[] second = p.getDeclaredFields();
                listeF.addAll(JCollections.asList(second));
                p = p.getSuperclass();
            }
            FieldInfo[] retour = new FieldInfo[listeF.size()];
            listeF.copyInto(retour);
            listeFieldHeritageClassMAPTable.put(e.getNomTable() + e.getNomTableSelect() + e.getClassName(), retour);
            return retour;
        }

        public static void ajouterAlaListe(ClassMAPTable e, Connection c)
        {
            bool estOuvert = false;
            try
            {
                string nomTable = e.getNomTableSelect();
                bool testDedans = listeColPTable.containsKey(e.getNomTable() + e.getNomTableSelect() + e.getClassName());
                if (!testDedans)
                {
                    if (c == null)
                    {
                        c = (new UtilDB()).GetConn();
                        estOuvert = true;
                    }
                    List<object> r = getChampFromTable(nomTable, c);
                    FieldInfo[] fieldlist = getFieldListeHeritageWithClassMAPTAble(e);
                    Champ[] retour = new Champ[r.size()];
                    List<Champ> intersect = new List<Champ>();
                    for (int i = 0; i < r.size(); i++)
                    {
                        retour[i] = (Champ)r.get(i);
                        for (int k = 0; k < fieldlist.Length; k++)
                        {
                            if (retour[i].getNomColonne().compareToIgnoreCase(fieldlist[k].getName()) == 0 && retour[i].getNomColonne().compareToIgnoreCase("NOMBREPARGROUPE") != 0)
                            {
                                intersect.add(new Champ(fieldlist[k], retour[i].getPrecision()));
                                break;
                            }
                        }
                    }
                    Champ[] valiny = new Champ[intersect.size()];
                    intersect.copyInto(valiny);
                    if (valiny.Length > 0)
                    {
                        listeColPTable.put(e.getNomTable() + e.getNomTableSelect() + e.getClassName(), valiny);
                    }
                }
            }
            catch (Exception)
            {
                if (c != null) c.rollback();
                throw;
            }
            finally
            {
                if (estOuvert == true && c != null) c.close();
            }
        }

        public static FieldInfo[] getChampBase(ClassMAPTable e, Connection c)
        {
            string nomTable = e.getNomTable();
            bool testDedans = listeColPTable.containsKey(e.getNomTable() + e.getNomTableSelect() + e.getClassName());
            Champ[] retour = null;
            if (!testDedans)
            {
                List<object> r = getChampFromTable(nomTable, c);
                retour = new Champ[r.size()];
                r.copyInto(retour);
            }
            else
            {
                retour = (Champ[])listeColPTable.get(e.getNomTable() + e.getNomTableSelect() + e.getClassName());
            }
            FieldInfo[] fieldlist = getFieldListeHeritage(e);
            List<FieldInfo> intersect = new List<FieldInfo>();
            for (int i = 0; i < retour.Length; i++)
            {
                for (int k = 0; k < fieldlist.Length; k++)
                {
                    if (retour[i].getNomColonne().compareToIgnoreCase(fieldlist[k].getName()) == 0)
                    {
                        intersect.add(fieldlist[k]);
                        break;
                    }
                }
            }
            FieldInfo[] valiny = new FieldInfo[intersect.size()];
            intersect.copyInto(valiny);
            return valiny;
        }

        public static Champ[] getFromListe(ClassMAPTable e, Connection c)
        {
            ajouterAlaListe(e, c);
            return (Champ[])listeColPTable.get(e.getNomTable() + e.getNomTableSelect() + e.getClassName());
        }

        public static Champ getChamp(ClassMAPTable e, string col, Connection cnx)
        {
            try
            {
                Champ[] liste = null;
                if (!listeColPTable.containsKey(e.getNomTable() + e.getNomTableSelect() + e.getClassName()))
                {
                    liste = getFromListe(e, cnx);
                }
                else
                {
                    liste = (Champ[])listeColPTable.get(e.getNomTable() + e.getNomTableSelect() + e.getClassName());
                }
                if (liste == null) return null;
                for (int i = 0; i < liste.Length; i++)
                {
                    if (liste[i].getNomColonne().compareToIgnoreCase(col) == 0)
                    {
                        return liste[i];
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                return null;
            }
        }

        public static Champ getChamp(ClassMAPTable e, string col)
        {
            Connection cnx = null;
            try
            {
                Champ[] liste = null;
                if (!listeColPTable.containsKey(e.getNomTable() + e.getNomTableSelect() + e.getClassName()))
                {
                    cnx = (new UtilDB()).GetConn();
                    liste = getFromListe(e, cnx);
                }
                else
                {
                    liste = (Champ[])listeColPTable.get(e.getNomTable() + e.getNomTableSelect() + e.getClassName());
                }
                for (int i = 0; i < liste.Length; i++)
                {
                    if (liste[i].getNomColonne().compareToIgnoreCase(col) == 0)
                    {
                        return liste[i];
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception("Table '" + e.getNomTable() + "' ou champ inexistante. " + ex.getMessage());
            }
            finally
            {
                if (cnx != null) cnx.close();
            }
        }

        public static List<object> getChampFromTable(string nomT, Connection c)
        {
            Statement st = null;
            ResultSet dr = null;
            try
            {
                string comande = "SELECT * FROM listeColonneTable where table_Name = upper('" + nomT + "') order by column_id asc";
                st = c.createStatement();
                dr = st.executeQuery(comande);
                List<object> retour = new List<object>();
                int i = 0;
                while (dr.next())
                {
                    Champ champ = new Champ(dr.getString(3), dr.getString(4), dr.getInt(8), dr.getInt(9));
                    retour.add(champ);
                    i++;
                }
                Champ temp = new Champ("nombrepargroupe", "NUMBER", 10, 0);
                return retour;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (st != null)
                {
                    st.close();
                }
                if (dr != null) dr.close();
            }
        }
    }
}
