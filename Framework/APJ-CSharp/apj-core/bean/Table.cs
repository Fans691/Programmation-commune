using System;
using System.Collections.Generic;
using System.Text;
using JavaCompat;
using utilitaire;

namespace bean
{
    public class Table
    {
        internal string nomTable;
        internal int nombreCol;
        internal Champ[] champ;

        public Table() { }

        public Table(string nom)
        {
            this.nomTable = nom;
        }

        public Table(string nom, Connection c)
        {
            this.nomTable = nom;
        }

        public virtual Champ[] getChamp()
        {
            findInfoTable();
            return this.champ;
        }

        public virtual Champ[] getChamp(Connection c)
        {
            findInfoTable(c);
            return this.champ;
        }

        public virtual string getNomTable()
        {
            return this.nomTable;
        }

        public virtual void findInfoTable()
        {
            UtilDB util = null;
            Connection c = null;
            try
            {
                util = new UtilDB();
                c = util.GetConn();
                findInfoTable(c);
            }
            catch (Exception s)
            {
                Console.WriteLine(JString.valueOf(JString.valueOf((new StringBuilder("RechercheExecution44444 ")).append(getNomTable()).append(" par Reference ").append(s.getMessage()))));
            }
            finally
            {
                try
                {
                    if (c != null)
                    {
                        c.close();
                    }
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                }
            }
        }

        public virtual void findInfoTable(Connection c)
        {
            UtilDB util = null;
            PreparedStatement st = null;
            ResultSet rs = null;
            try
            {
                string param = "SELECT * FROM USER_TAB_COLUMNS where table_Name = upper(?) order by column_id asc";
                st = c.prepareStatement(param);
                st.setString(1, this.nomTable);
                rs = st.executeQuery();
                List<Champ> v = new List<Champ>();
                while (rs.next())
                {
                    v.add(new Champ(rs.getString(2), rs.getString(3), rs.getInt(7), rs.getInt(8)));
                }
                this.champ = new Champ[v.size()];
                v.copyInto(this.champ);
            }
            catch (Exception s)
            {
                s.printStackTrace();
                Console.WriteLine("findInfoTable " + getNomTable() + " par Reference ");
            }
            finally
            {
                try
                {
                    if (st != null)
                    {
                        st.close();
                    }
                    if (rs != null)
                    {
                        rs.close();
                    }
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL RechercheExecution ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                }
            }
        }

        public virtual void setNomTable(string nomTable)
        {
            this.nomTable = nomTable;
        }
    }
}
