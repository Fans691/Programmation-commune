using System;
using System.Collections.Generic;
using System.Reflection;
using JavaCompat;
using utilitaire;

namespace bean
{
    [Serializable]
    public abstract class GenUtil
    {
        internal string nomTable = null;
        internal string nomCle = null;
        internal int nbTuple = 0;
        internal List<object> vect = null;
        internal string msgErreur = null;
        internal int nbChampaMapper = 0;
        internal Champ[] champ = null;
        private string nomClasse = "";

        public virtual void utiliserChampBase()
        {
            Table t = new Table(getNomTable());
            this.champ = t.getChamp();
        }

        public virtual void utiliserChampBase(Connection c)
        {
            Table t = new Table(getNomTable(), c);
            this.champ = t.getChamp();
        }

        public virtual object findByPk(ClassMAPTable c)
        {
            return null;
        }

        public virtual object[] findByPk(string[] pk, ClassMAPTable c)
        {
            return null;
        }

        public virtual void modifNomTable(string n)
        {
            this.nomTable = n;
        }

        public virtual void utiliserChampClasse()
        {
            getChampFromClass();
        }

        public GenUtil(string nomtable, string nomClasse)
        {
            setNomClasse(nomClasse);
            setNomTable(nomtable);
            utiliserChampBase();
        }

        public GenUtil(string nomtable, string nomClasse, Connection c)
        {
            setNomClasse(nomClasse);
            setNomTable(nomtable);
            utiliserChampBase(c);
        }

        public GenUtil(string nomtable, string nomClasse, int nbCM)
        {
            setNomClasse(nomClasse);
            setNomTable(nomtable);
            setNbChampaMapper(nbCM);
            utiliserChampBase();
        }

        public GenUtil(string table)
        {
            Table t = new Table(table);
            this.nomTable = t.getNomTable();
            this.champ = t.getChamp();
        }

        public GenUtil(string table, Connection c)
        {
            Table t = new Table(table, c);
            this.nomTable = t.getNomTable();
            this.champ = t.getChamp(c);
        }

        public virtual void getChampFromClass()
        {
            try
            {
                Type f = JClass.forName(getNomClasse());
                ClassMAPTable cmp = (ClassMAPTable)f.newInstance();
                this.champ = new Champ[cmp.getNombreChamp()];
                int nb = 0;
                if (getNbChampaMapper() == 0)
                {
                    nb = cmp.getNombreChamp();
                }
                else
                {
                    nb = getNbChampaMapper();
                }
                for (int j = 0; j < nb; j++)
                {
                    this.champ[j] = new Champ(cmp.getFieldList()[j]);
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
        }

        public virtual void setChamp(Champ[] cham)
        {
            this.champ = cham;
        }

        public virtual Champ[] getChamp()
        {
            return this.champ;
        }

        public GenUtil() { }

        public virtual void setNomTable(string obj)
        {
            Table t = new Table(obj);
            modifNomTable(t.getNomTable());
            if (this.champ == null)
            {
                if (getNomClasse().compareToIgnoreCase("") == 0 || getNomClasse() == null)
                {
                    this.champ = t.getChamp();
                }
                else
                {
                    getChampFromClass();
                }
            }
        }

        public virtual void setNomTable(string obj, Connection c)
        {
            Table t = new Table(obj, c);
            this.nomTable = t.getNomTable();
            if (this.champ == null)
            {
                if (getNomClasse().compareToIgnoreCase("") == 0 || getNomClasse() == null)
                {
                    this.champ = t.getChamp();
                }
                else
                {
                    getChampFromClass();
                }
            }
        }

        public virtual void setNomCle(string cle)
        {
            this.nomCle = cle;
        }

        public virtual string getNomTable()
        {
            return this.nomTable;
        }

        public virtual string getNomCle()
        {
            return this.nomCle;
        }

        public virtual object[] rechercher(string @ref)
        {
            return rechercher(1, @ref);
        }

        public virtual object[] rechercherAll()
        {
            return rechercher(1, "%");
        }

        public virtual object[] rechercher(string nomColonne, string type, object valeur)
        {
            UtilDB util = null;
            PreparedStatement st = null;
            ResultSet rs = null;
            Connection c = null;
            try
            {
                util = new UtilDB();
                c = util.GetConn();
                string param = "SELECT * FROM " + getNomTable() + " WHERE " + nomColonne + " like ?";
                st = c.prepareStatement(param, 1004, 1008);
                if (type.compareToIgnoreCase("Varchar2") == 0 || type.compareToIgnoreCase("char") == 0)
                {
                    string temp = (string)valeur;
                    if (temp.compareTo("") == 0)
                        valeur = "%";
                    st.setString(1, (string)valeur);
                }
                if (type.compareToIgnoreCase("Number") == 0 || type.compareToIgnoreCase("Counter") == 0)
                    st.setInt(1, Utilitaire.stringToInt((string)valeur));
                if (type.compareToIgnoreCase("Date") == 0)
                    st.setDate(1, (Date)valeur);
                rs = st.executeQuery();
                return resultatGen(rs);
            }
            catch (SQLException s)
            {
                Console.WriteLine("RechercheExecution11 par Reference " + s.getMessage());
                return null;
            }
            finally
            {
                try
                {
                    if (rs != null) rs.close();
                    if (st != null) st.close();
                    if (c != null) c.close();
                    util.close_connection();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution " + e.getMessage());
                }
            }
        }

        public virtual object[] rechercher(int numChamp, object valeur, Connection c)
        {
            UtilDB util = null;
            PreparedStatement st = null;
            ResultSet rs = null;
            string nomColonne = this.champ[numChamp - 1].getNomColonne();
            string type = this.champ[numChamp - 1].getTypeColonne();
            try
            {
                string param = "SELECT * FROM " + getNomTable() + " WHERE " + nomColonne + " like ?";
                st = c.prepareStatement(param, 1004, 1008);
                if (type.compareToIgnoreCase("Varchar2") == 0 || type.compareToIgnoreCase("char") == 0)
                {
                    string temp = (string)valeur;
                    if (temp.compareTo("") == 0)
                        valeur = "%";
                    st.setString(1, (string)valeur);
                }
                if (type.compareToIgnoreCase("character varying") == 0 || type.compareToIgnoreCase("char") == 0)
                {
                    string temp = (string)valeur;
                    if (temp.compareTo("") == 0)
                        valeur = "%";
                    st.setString(1, (string)valeur);
                }
                if (type.compareToIgnoreCase("Number") == 0 || type.compareToIgnoreCase("Counter") == 0)
                {
                    if (Utilitaire.stringToInt((string)valeur) != 0)
                    {
                        st.setInt(1, Utilitaire.stringToInt((string)valeur));
                    }
                    else
                    {
                        st.setString(1, "%");
                    }
                }
                if (type.compareToIgnoreCase("integer") == 0 || type.compareToIgnoreCase("Counter") == 0)
                {
                    if (Utilitaire.stringToInt((string)valeur) != 0)
                    {
                        st.setInt(1, Utilitaire.stringToInt((string)valeur));
                    }
                    else
                    {
                        st.setString(1, "%");
                    }
                }
                if (type.compareToIgnoreCase("double") == 0 || type.compareToIgnoreCase("Counter") == 0)
                {
                    if (Utilitaire.stringToInt((string)valeur) != 0)
                    {
                        st.setInt(1, Utilitaire.stringToInt((string)valeur));
                    }
                    else
                    {
                        st.setString(1, "%");
                    }
                }
                if (type.compareToIgnoreCase("Date") == 0)
                {
                    Date date1 = Utilitaire.string_date("dd/MM/yyyy", (string)valeur);
                    st.setDate(1, date1);
                }
                rs = st.executeQuery();
                return resultatGen(rs);
            }
            catch (SQLException s)
            {
                s.printStackTrace();
                Console.WriteLine("RechercheExecution2222 par Reference " + s.getMessage());
                throw new Exception(s.getMessage());
            }
            finally
            {
                if (rs != null) rs.close();
                if (st != null) st.close();
            }
        }

        public virtual object[] rechercher(int numChamp, object valeur)
        {
            UtilDB util = null;
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return rechercher(numChamp, valeur, c);
            }
            catch (Exception s)
            {
                s.printStackTrace();
                Console.WriteLine("RechercheExecution2222 par Reference " + s.getMessage());
                return null;
            }
            finally
            {
                try
                {
                    if (c != null) c.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution " + e.getMessage());
                }
            }
        }

        public virtual object[] rechercher(int numChamp, object valeur, object valeurSup)
        {
            UtilDB util = null;
            PreparedStatement st = null;
            ResultSet rs = null;
            Connection c = null;
            string nomColonne = this.champ[numChamp - 1].getNomColonne();
            string type = this.champ[numChamp - 1].getTypeColonne();
            try
            {
                util = new UtilDB();
                c = util.GetConn();
                string param = "SELECT * FROM " + getNomTable() + " WHERE " + nomColonne + " <= ? and " + nomColonne + " >=?";
                st = c.prepareStatement(param, 1004, 1008);
                if (type.compareToIgnoreCase("Number") == 0 || type.compareToIgnoreCase("Counter") == 0)
                {
                    if (Utilitaire.stringToInt((string)valeur) != 0)
                    {
                        st.setInt(1, Utilitaire.stringToInt((string)valeur));
                        st.setInt(2, Utilitaire.stringToInt((string)valeurSup));
                    }
                    else
                    {
                        st.setString(1, "%");
                    }
                }
                if (type.compareToIgnoreCase("Date") == 0)
                {
                    Date date1 = Utilitaire.string_date("dd/MM/yyyy", (string)valeur);
                    Date date2 = Utilitaire.string_date("dd/MM/yyyy", (string)valeurSup);
                    st.setDate(1, date1);
                    st.setDate(2, date2);
                }
                rs = st.executeQuery();
                return resultatGen(rs);
            }
            catch (SQLException s)
            {
                Console.WriteLine("RechercheExecution333 par Reference " + s.getMessage());
                return null;
            }
            finally
            {
                try
                {
                    if (rs != null) rs.close();
                    if (st != null) st.close();
                    if (c != null) c.close();
                    util.close_connection();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution " + e.getMessage());
                }
            }
        }

        public virtual object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, int numPage)
        {
            return rechercher(numChamp, valeur, apresWhere, (int[])null, (string[])null, numPage);
        }

        public virtual object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, Connection c, int[] numChampDaty, string[] daty, int numPage)
        {
            UtilDB util = null;
            PreparedStatement st = null;
            ResultSet rs = null;
            int indiceInf = 0;
            int indiceSup = 0;
            int nbParPage = Parametre.getNbParPage();
            try
            {
                int[] num = { 1 }; string[] val = { "1" };
                indiceInf = nbParPage * (numPage - 1) + 1;
                indiceSup = nbParPage * numPage;
                string param = "select * from (select " + getListeChampPage() + ",rowNum as r from (select * from " + getNomTable() + " where " + makeWhere(numChamp, valeur) + " " + makeWhereIntervalle(numChampDaty, daty) + " " + apresWhere + ")) where r between " + indiceInf + " and " + indiceSup;
                st = preparerStatement(param, numChamp, valeur, c);
                rs = st.executeQuery();
                return resultatGen(rs);
            }
            catch (Exception s)
            {
                Console.WriteLine("Erreur dans Recherche multicritere rechercher(int[] numChamp,Object[] valeur,String apresWhere,Connection c,int numChampDaty[],String daty[],int numPage " + s.getMessage());
                return null;
            }
            finally
            {
                try
                {
                    if (rs != null) rs.close();
                    if (st != null) st.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution " + e.getMessage());
                }
            }
        }

        public virtual object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, int[] numChampDaty, string[] daty, int numPage)
        {
            UtilDB util = null;
            Connection c = null;
            int indiceInf = 0;
            int indiceSup = 0;
            try
            {
                util = new UtilDB();
                c = util.GetConn();
                return rechercher(numChamp, valeur, apresWhere, c, numChampDaty, daty, numPage);
            }
            catch (Exception s)
            {
                s.printStackTrace();
                return null;
            }
            finally
            {
                try
                {
                    if (c != null) c.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution " + e.getMessage());
                }
            }
        }

        public virtual object[] rechercher(int[] numChamp, object[] valeur, int numPage)
        {
            return rechercher(numChamp, valeur, "", numPage);
        }

        public virtual object[] rechercher(int[] numChamp, object[] valeur)
        {
            try
            {
                return rechercher(numChamp, valeur, "");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
        }

        public virtual object[] rechercher(int[] numChamp, object[] valeur, string apresWhere)
        {
            UtilDB util = null;
            Connection c = null;
            try
            {
                util = new UtilDB();
                c = util.GetConn();
                return rechercher(numChamp, valeur, apresWhere, c);
            }
            catch (Exception s)
            {
                s.printStackTrace();
                throw;
            }
            finally
            {
                try
                {
                    if (c != null) c.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution " + e.getMessage());
                }
            }
        }

        public virtual object[] rechercherVect(int[] numChamp, object[] valeur, string apresWhere)
        {
            UtilDB util = null;
            Connection c = null;
            try
            {
                util = new UtilDB();
                c = util.GetConn();
                return rechercherVect(numChamp, valeur, apresWhere, c);
            }
            catch (Exception s)
            {
                Console.WriteLine("Erreur dans Recherche multicritere 2" + s.getMessage());
                throw new Exception(s.getMessage());
            }
            finally
            {
                try
                {
                    if (c != null) c.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution " + e.getMessage());
                }
            }
        }

        public virtual object[] rechercherVect(int[] numChamp, object[] valeur, string apresWhere, Connection c)
        {
            ResultSet rs = null;
            List<object> v = null;
            try
            {
                rs = rechercherResult(numChamp, valeur, apresWhere, c);
                v = resultToVect(rs);
            }
            catch (Exception)
            {
                throw new Exception();
            }
            finally
            {
                if (rs != null) rs.close();
            }
            return resultatGen(v);
        }

        public virtual object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, Connection c)
        {
            PreparedStatement st = null;
            ResultSet rs = null;
            try
            {
                string param = "SELECT * FROM " + getNomTable() + " WHERE " + makeWhere(numChamp, valeur) + " " + apresWhere;
                Console.WriteLine("param = " + param);
                st = preparerStatement(param, numChamp, valeur, c);
                rs = st.executeQuery();
                return resultatGen(rs);
            }
            catch (SQLException s)
            {
                Console.WriteLine("Erreur dans Recherche multicritere 1" + s.getMessage());
                throw new Exception(s.getMessage());
            }
            finally
            {
                try
                {
                    if (rs != null) rs.close();
                    if (st != null) st.close();
                }
                catch (SQLException e)
                {
                    e.printStackTrace();
                    throw;
                }
            }
        }

        public virtual ResultSet rechercherResult(int[] numChamp, object[] valeur, string apresWhere, Connection c)
        {
            PreparedStatement st = null;
            ResultSet rs = null;
            try
            {
                string param = "SELECT * FROM " + getNomTable() + " WHERE " + makeWhere(numChamp) + " " + apresWhere;
                st = c.prepareStatement(param);
                for (int j = 0; j < valeur.Length; j++)
                {
                    string type = this.champ[numChamp[j] - 1].getTypeColonne();
                    if (type.compareToIgnoreCase("Varchar2") == 0 || type.compareToIgnoreCase("char") == 0)
                    {
                        string temp = (string)valeur[j];
                        if (temp.compareTo("") == 0 || temp == null)
                            valeur[j] = "%";
                        st.setString(j + 1, (string)valeur[j]);
                    }
                    if (type.compareToIgnoreCase("Number") == 0 || type.compareToIgnoreCase("Counter") == 0)
                    {
                        if (((string)valeur[j]).compareTo("%") == 0 || ((string)valeur[j]).compareTo("") == 0 || valeur[j] == null)
                        {
                            st.setString(j + 1, "%");
                        }
                        else
                        {
                            st.setInt(j + 1, Utilitaire.stringToInt((string)valeur[j]));
                        }
                    }
                    if (type.compareToIgnoreCase("Date") == 0)
                    {
                        Date date1 = Utilitaire.string_date("dd/MM/yyyy", (string)valeur[j]);
                        st.setDate(j + 1, date1);
                    }
                }
                rs = st.executeQuery();
                return rs;
            }
            catch (SQLException s)
            {
                Console.WriteLine("Erreur dans Recherche multicritere 1" + s.getMessage());
                throw new Exception(s.getMessage());
            }
            finally
            {
                try
                {
                    if (rs != null) rs.close();
                    if (st != null) st.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution " + e.getMessage());
                }
            }
        }

        public virtual int calculNombreLigne(int[] numChamp, object[] valeur, string apresWhere)
        {
            Connection c = null;
            try
            {
                UtilDB util = new UtilDB();
                c = util.GetConn();
                c.setAutoCommit(true);
                return calculNombreLigne(numChamp, valeur, apresWhere, c);
            }
            catch (Exception s)
            {
                throw new Exception(s.getMessage());
            }
            finally
            {
                try
                {
                    if (c != null) c.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL Calcul Nombre" + e.getMessage());
                }
            }
        }

        public virtual int calculNombreLigne(int[] numChamp, object[] valeur, string apresWhere, Connection c)
        {
            PreparedStatement st = null;
            ResultSet rs = null;
            try
            {
                string param = "SELECT count(*) FROM " + getNomTable() + " WHERE " + makeWhere(numChamp) + " " + apresWhere;
                st = preparerStatement(param, numChamp, valeur, c);
                rs = st.executeQuery();
                rs.next();
                return rs.getInt(1);
            }
            catch (SQLException s)
            {
                Console.WriteLine("Erreur dans Recherche multicritere " + s.getMessage());
                throw new Exception(s.getMessage());
            }
            finally
            {
                try
                {
                    if (rs != null) rs.close();
                    if (st != null) st.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution " + e.getMessage());
                }
            }
        }

        public virtual string getListeChampPage()
        {
            string retour = null;
            retour = getChamp()[0].getNomColonne();
            for (int i = 1; i < (getChamp()).Length; i++)
            {
                retour = retour + "," + getChamp()[i].getNomColonne();
            }
            return retour;
        }

        public virtual string makeWhere(int[] numChamp, object[] val)
        {
            string retour = null;
            retour = "UPPER(" + this.champ[numChamp[0] - 1].getNomColonne() + ") like UPPER(?)";
            for (int i = 1; i < numChamp.Length; i++)
            {
                string mot = (string)val[i];
                if (val[i] != null && mot.compareTo("%") != 0 && mot.compareTo("") != 0)
                {
                    retour = retour + " AND UPPER(" + this.champ[numChamp[i] - 1].getNomColonne() + ") like UPPER(?)";
                }
            }
            if (retour == null) return "1<2";
            return retour;
        }

        public virtual string makeWhereIntervalle(int[] numChamp, string[] val)
        {
            string retour = "";
            if (numChamp == null || val == null) return "";
            val = Utilitaire.remplacerNullParBlanc(val, "");
            for (int i = 0; i < numChamp.Length; i++)
            {
                if ((val[2 * i].compareTo("") > 0) & (val[2 * i + 1].compareTo("") == 0))
                    retour = retour + " AND " + this.champ[numChamp[i] - 1].getNomColonne() + " >= '" + val[2 * i] + "'";
                if ((val[2 * i].compareTo("") == 0) & (val[2 * i + 1].compareTo("") > 0))
                    retour = retour + " AND " + this.champ[numChamp[i] - 1].getNomColonne() + " <= '" + val[2 * i + 1] + "'";
                if ((val[2 * i].compareTo("") > 0) & (val[2 * i + 1].compareTo("") > 0))
                    retour = retour + " AND " + this.champ[numChamp[i] - 1].getNomColonne() + " >= '" + val[2 * i] + "' AND " + this.champ[numChamp[i] - 1].getNomColonne() + " <= '" + val[2 * i + 1] + "'";
            }
            return retour;
        }

        public virtual string makeWhere(int[] numChamp)
        {
            string retour = null;
            retour = "UPPER(" + this.champ[numChamp[0] - 1].getNomColonne() + ") like UPPER(?)";
            for (int i = 1; i < numChamp.Length; i++)
            {
                retour = retour + " AND UPPER(" + this.champ[numChamp[i] - 1].getNomColonne() + ") like UPPER(?)";
            }
            return retour;
        }

        public virtual List<object> resultToVect(ResultSet rs)
        {
            try
            {
                List<string> obj = new List<string>();
                List<object> result = new List<object>();
                ResultSetMetaData md = rs.getMetaData();
                int nbColonne = md.getColumnCount();
                while (rs.next())
                {
                    for (int i = 0; i < nbColonne; i++)
                    {
                        obj.add(rs.getString(i));
                    }
                    result.add(obj);
                }
                return result;
            }
            catch (SQLException)
            {
                throw new Exception();
            }
        }

        public virtual object[] resultatGen(List<object> v)
        {
            return null;
        }

        public abstract object[] resultatLimit(int paramInt, ResultSet paramResultSet);

        public virtual void setNomClasse(string nomClasse)
        {
            this.nomClasse = nomClasse;
        }

        public virtual string getNomClasse()
        {
            return this.nomClasse;
        }

        public virtual object[] rechercher(int[] numChamp, object[] valeur, int[] numChampDaty, string[] daty)
        {
            try
            {
                return rechercher(numChamp, valeur, "", numChampDaty, daty);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
        }

        public virtual string getColonneSomme(string[] listeCol)
        {
            if (listeCol == null || listeCol.Length == 0)
                return "0";
            string retour = "sum(" + listeCol[0] + ")";
            for (int i = 1; i < listeCol.Length; i++)
            {
                retour = retour + ",sum(" + listeCol[i] + ")";
            }
            return retour;
        }

        public virtual double[] calculSommeNombre(int[] numChamp, object[] valeur, string apresWhere, int[] numChampDaty, string[] daty, string[] nomColSomme)
        {
            PreparedStatement st = null;
            ResultSet rs = null;
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return calculSommeNombre(numChamp, valeur, apresWhere, c, numChampDaty, daty, nomColSomme);
            }
            catch (SQLException s)
            {
                Console.WriteLine("Erreur dans calculSommeNombre multicritere 1" + s.getMessage());
                throw new Exception(s.getMessage());
            }
            finally
            {
                try
                {
                    if (c != null) c.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL calculSommeNombre " + e.getMessage());
                }
            }
        }

        public virtual double[] calculSommeNombre(int[] numChamp, object[] valeur, string apresWhere, Connection c, int[] numChampDaty, string[] daty, string[] nomColSomme)
        {
            PreparedStatement st = null;
            ResultSet rs = null;
            try
            {
                string param = "SELECT " + getColonneSomme(nomColSomme) + ",COUNT(*) FROM " + getNomTable() + " WHERE " + makeWhere(numChamp, valeur) + " " + makeWhereIntervalle(numChampDaty, daty) + " " + apresWhere;
                st = preparerStatement(param, numChamp, valeur, c);
                rs = st.executeQuery();
                double[] retour = null;
                if (nomColSomme == null)
                {
                    retour = new double[2];
                }
                else
                {
                    retour = new double[nomColSomme.Length + 1];
                }
                rs.next();
                int i = 0;
                for (i = 0; i < retour.Length - 1; i++)
                {
                    retour[i] = rs.getDouble(i + 1);
                }
                retour[i] = rs.getDouble(i + 1);
                return retour;
            }
            catch (SQLException s)
            {
                s.printStackTrace();
                Console.WriteLine("Erreur dans Recherche multicritere 1" + s.getMessage());
                throw new Exception(s.getMessage());
            }
            finally
            {
                try
                {
                    if (rs != null) rs.close();
                    if (st != null) st.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution " + e.getMessage());
                }
            }
        }

        public virtual PreparedStatement preparerStatement(string param, int[] numChamp, object[] valeur, Connection c)
        {
            PreparedStatement st = c.prepareStatement(param, 1004, 1008);
            for (int j = 0, k = 0; j < valeur.Length; j++)
            {
                string type = this.champ[numChamp[j] - 1].getTypeColonne();
                if (type.compareToIgnoreCase("Varchar2") == 0 || type.compareToIgnoreCase("char") == 0 || type.compareToIgnoreCase("character varying") == 0 || type.compareToIgnoreCase("varchar") == 0 || type.compareToIgnoreCase("text") == 0)
                {
                    if (valeur[j] == null || ((string)valeur[j]).compareTo("%") == 0 || ((string)valeur[j]).compareTo("") == 0)
                    {
                        if (j == 0)
                        {
                            st.setString(k + 1, "%");
                            k++;
                        }
                    }
                    else
                    {
                        st.setString(k + 1, (string)valeur[j]);
                        k++;
                    }
                }
                if (type.compareToIgnoreCase("Number") == 0 || type.compareToIgnoreCase("Counter") == 0 || type.compareToIgnoreCase("integer") == 0 || type.compareToIgnoreCase("smallint") == 0 || type.compareToIgnoreCase("bigint") == 0 || type.compareToIgnoreCase("bigint") == 0)
                {
                    if (((string)valeur[j]).compareTo("%") == 0 || ((string)valeur[j]).compareTo("") == 0 || valeur[j] == null)
                    {
                        if (j == 0)
                        {
                            st.setString(k + 1, "%");
                            k++;
                        }
                    }
                    else
                    {
                        st.setInt(k + 1, Utilitaire.stringToInt((string)valeur[j]));
                        k++;
                    }
                }
                if (type.compareToIgnoreCase("Float") == 0 || type.compareToIgnoreCase("real") == 0 || type.compareToIgnoreCase("double precision") == 0 || type.compareToIgnoreCase("decimal") == 0 || type.compareToIgnoreCase("numeric") == 0)
                {
                    if (((string)valeur[j]).compareTo("%") == 0 || ((string)valeur[j]).compareTo("") == 0 || valeur[j] == null)
                    {
                        if (j == 0)
                        {
                            st.setString(k + 1, "%");
                            k++;
                        }
                    }
                    else
                    {
                        st.setDouble(k + 1, Utilitaire.stringToDouble((string)valeur[j]));
                        k++;
                    }
                }
                if (type.compareToIgnoreCase("Date") == 0 || type.compareToIgnoreCase("date") == 0)
                {
                    if (((string)valeur[j]).compareTo("%") == 0 || ((string)valeur[j]).compareTo("") == 0 || valeur[j] == null)
                    {
                        if (j == 0)
                        {
                            st.setString(k + 1, "%");
                            k++;
                        }
                    }
                    else
                    {
                        Date date1 = Utilitaire.string_date("dd/MM/yyyy", (string)valeur[j]);
                        st.setDate(k + 1, date1);
                        k++;
                    }
                }
            }
            return st;
        }

        public virtual object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, Connection c, int[] numChampDaty, string[] daty)
        {
            PreparedStatement st = null;
            ResultSet rs = null;
            try
            {
                string param = "SELECT * FROM " + getNomTable() + " WHERE " + makeWhere(numChamp, valeur) + " " + makeWhereIntervalle(numChampDaty, daty) + " " + apresWhere;
                st = preparerStatement(param, numChamp, valeur, c);
                rs = st.executeQuery();
                return resultatGen(rs);
            }
            catch (SQLException s)
            {
                Console.WriteLine("Erreur dans Recherche multicritere 1" + s.getMessage());
                throw new Exception(s.getMessage());
            }
            finally
            {
                try
                {
                    if (rs != null) rs.close();
                    if (st != null) st.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution " + e.getMessage());
                }
            }
        }

        public virtual object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, int[] numChampDaty, string[] daty)
        {
            UtilDB util = null;
            Connection c = null;
            try
            {
                util = new UtilDB();
                c = util.GetConn();
                return rechercher(numChamp, valeur, apresWhere, c, numChampDaty, daty);
            }
            catch (Exception s)
            {
                Console.WriteLine("Erreur dans Recherche multicritere 2" + s.getMessage());
                s.printStackTrace();
                throw new Exception(s.getMessage());
            }
            finally
            {
                try
                {
                    if (c != null) c.close();
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution " + e.getMessage());
                }
            }
        }

        public virtual object[] resultatGen(ResultSet rs)
        {
            List<object> list = new List<object>();
            List<ClassMAPTable> v = new List<ClassMAPTable>();
            Type cls = null;
            try
            {
                cls = JClass.forName(getNomClasse());
            }
            catch (ClassNotFoundException e)
            {
                e.printStackTrace();
            }
            object[] aret = null;
            try
            {
                ClassMAPTable temp = (ClassMAPTable)cls.newInstance();
                FieldInfo[] fields = temp.getFieldList();
                while (rs.next())
                {
                    ClassMAPTable obj = (ClassMAPTable)cls.newInstance();
                    obj.setNomTable(getNomTable());
                    for (int i = 0; i < fields.Length; i++)
                    {
                        FieldInfo fld = fields[i];
                        switch (obj.getTypeMAPField(fld))
                        {
                            case 0:
                                setValField(obj, fld, rs.getBoolean(fld.getName()));
                                break;
                            case 1:
                                setValField(obj, fld, (sbyte)rs.getByte(fld.getName()));
                                break;
                            case 2:
                                setValField(obj, fld, rs.getShort(fld.getName()));
                                break;
                            case 3:
                                setValField(obj, fld, rs.getInt(fld.getName()));
                                break;
                            case 4:
                                setValField(obj, fld, rs.getLong(fld.getName()));
                                break;
                            case 5:
                                setValField(obj, fld, rs.getFloat(fld.getName()));
                                break;
                            case 6:
                                setValField(obj, fld, rs.getDouble(fld.getName()));
                                break;
                            case 10:
                                setValField(obj, fld, rs.getString(fld.getName()));
                                break;
                            case 21:
                                setValField(obj, fld, rs.getDate(fld.getName()));
                                break;
                            case 33:
                                setValField(obj, fld, rs.getInt(fld.getName()));
                                break;
                        }
                    }
                    v.add(obj);
                }
                aret = (object[])Array.CreateInstance(cls.newInstance().GetType(), v.size());
                v.copyInto(aret);
                return aret;
            }
            catch (Exception)
            {
                return aret;
            }
        }

        public virtual object setValField(object obj, FieldInfo f, object value)
        {
            try
            {
                string nomMethode = "set" + Utilitaire.convertDebutMajuscule(f.getName());
                Type[] paramT = { f.getType() };
                object[] args = { value };
                object o = JClass.getMethod(obj.GetType(), nomMethode, paramT).invoke(obj, args);
                return o;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                return null;
            }
        }

        public virtual int getNbChampaMapper()
        {
            return this.nbChampaMapper;
        }

        public virtual void setNbChampaMapper(int nbChampaMapper)
        {
            this.nbChampaMapper = nbChampaMapper;
        }

        public virtual ResultatEtSomme rechercherPage(int[] numChamp, object[] valeur, string apresWhere, Connection c, int[] numChampDaty, string[] daty, int numPage, string[] nomColSom)
        {
            object[] ret = rechercher(numChamp, valeur, apresWhere, c, numChampDaty, daty, numPage);
            double[] sommeNombre = calculSommeNombre(numChamp, valeur, apresWhere, c, numChampDaty, daty, nomColSom);
            return new ResultatEtSomme(ret, sommeNombre);
        }

        public virtual ResultatEtSomme rechercherPage(int[] numChamp, object[] valeur, string apresWhere, int[] numChampDaty, string[] daty, int numPage, string[] nomColSom)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return rechercherPage(numChamp, valeur, apresWhere, c, numChampDaty, daty, numPage, nomColSom);
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                if (c != null) c.close();
            }
        }

        public virtual object[] rechercher(int[] numChamp, object[] valeur, Connection c)
        {
            try
            {
                return rechercher(numChamp, valeur, "", c);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
        }

        public virtual object[] rechercher(int[] numChamp, object[] valeur, string apresWhere, int[] numChampDaty, string[] daty, Connection c)
        {
            UtilDB util = null;
            try
            {
                util = new UtilDB();
                return rechercher(numChamp, valeur, apresWhere, c, numChampDaty, daty);
            }
            catch (Exception s)
            {
                s.printStackTrace();
                throw new Exception(s.getMessage());
            }
        }
    }
}
