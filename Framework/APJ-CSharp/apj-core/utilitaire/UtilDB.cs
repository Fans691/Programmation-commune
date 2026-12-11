using System;
using JavaCompat;

namespace utilitaire
{
    public class UtilDB
    {
        Connection conn;
        public static PropertiesLoader loader = PropertiesLoader.getInstance();
        public static Properties properties = loader.getProperties();
        static int COUNT_CONN = 0;

        public const string INITIAL_CONTEXT_FACTORY = "org.jnp.interfaces.NamingContextFactory";

        public const string PROVIDER_URL = "localhost:1099";

        public static InitialContext getContext()
        {
            Properties env = new Properties();
            env.put("java.naming.factory.initial", "org.jnp.interfaces.NamingContextFactory");
            env.put("java.naming.provider.url", "localhost:1099");
            env.put("java.naming.rmi.security.manager", "yes");
            env.put("java.naming.factory.url.pkgs", "org.jboss.naming");
            return new InitialContext(env);
        }

        public UtilDB(string user, string passWOracle)
        {
            this.conn = null;
            try
            {
                InitialContext jndiContext = getContext();
                DataSource ds = (DataSource)jndiContext.lookup("java:VVFinances");
                this.conn = ds.getConnection(user, passWOracle);
            }
            catch (NamingException ne)
            {
                Console.WriteLine("UtilDB Erreur Naming : ".concat(JString.valueOf(JString.valueOf(ne.getMessage()))));
            }
            catch (SQLException se)
            {
                Console.WriteLine("UtilDB Erreur Connexion : ".concat(JString.valueOf(JString.valueOf(se.getMessage()))));
            }
        }

        public UtilDB()
        {
            this.conn = null;
        }

        public static int getOpenConnectionCount()
        {
            return ConnectionProxy.getOpenConnectionCount();
        }

        public static void printOpenConnections()
        {
            ConnectionProxy.printOpenConnections();
        }

        public static int closeAllOpenConnections()
        {
            return ConnectionProxy.closeAllOpenConnections();
        }

        private void setDefaulteDateFormat(Connection con)
        {
            if (con == null)
                return;
            Statement stmt = null;
            try
            {
                stmt = con.createStatement();
                PropertiesLoader loader = PropertiesLoader.getInstance();
                Properties properties = loader.getProperties();
                string req = "";
                if (properties.getProperty("apj.connection.driver") == null || properties.getProperty("apj.connection.driver").contains("oracle"))
                {
                    req = "ALTER SESSION SET NLS_DATE_FORMAT = 'dd/mm/yyyy'";
                }
                else if (properties.getProperty("apj.connection.driver").contains("postgresql"))
                {
                    req = "SET datestyle TO DMY";
                }
                stmt.executeUpdate(req);
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
            finally
            {
                if (stmt != null)
                {
                    stmt.close();
                }
            }
        }

        public Connection GetConn()
        {
            Connection conn = null;
            try
            {
                string datasource = properties.getProperty("apj.datasource");
                if (datasource == null || datasource.isEmpty())
                {
                    JavaCompat.TimeZone timeZone = JavaCompat.TimeZone.getTimeZone("Asia/Baghdad");
                    JavaCompat.TimeZone.setDefault(timeZone);
                    string driver = "oracle.jdbc.driver.OracleDriver";
                    if (properties.getProperty("apj.connection.driver") != null)
                    {
                        driver = properties.getProperty("apj.connection.driver");
                    }
                    DriverManager.loadDriver(driver);
                    string url = properties.getProperty("apj.connection.url");
                    string user = properties.getProperty("apj.connection.user");
                    string password = properties.getProperty("apj.connection.password");
                    conn = DriverManager.getConnection(url, user, password);
                    setDefaulteDateFormat(conn);
                }
                else
                {
                    InitialContext jndiContext = new InitialContext();
                    DataSource ds = (DataSource)jndiContext.lookup("java:/" + datasource);
                    conn = ds.getConnection();
                }
            }
            catch (Exception ne)
            {
                Console.WriteLine("Erreur etablissement connection : " + ne.getMessage());
            }
            return conn;
        }

        public Connection GetConnFinance()
        {
            Connection conn = null;

            try
            {
                DriverManager.loadDriver("oracle.jdbc.driver.OracleDriver");
                conn = DriverManager.getConnection("jdbc:oracle:thin:@192.168.88.18:1521:orcl", "financemax", "financemax");
                Connection connection2 = conn;
                return connection2;
            }
            catch (SQLException var4)
            {
                SQLException ex = var4;
                Console.WriteLine("UtilDB Erreur Connexion : ".concat(JString.valueOf(JString.valueOf(ex.getMessage()))));
            }

            return null;
        }

        public void commitON()
        {
            try
            {
                this.conn.setAutoCommit(true);
            }
            catch (Exception e)
            {
                Console.WriteLine(" ** Erreur commit on: ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
            }
        }

        public void commitOFF()
        {
            try
            {
                this.conn.setAutoCommit(false);
            }
            catch (Exception e)
            {
                e.printStackTrace();
            }
        }

        public void close_connection()
        {
            try
            {
                if (this.conn != null)
                {
                    this.conn.close();
                }
            }
            catch (Exception e)
            {
                e.printStackTrace();
            }
        }

        public void valider()
        {
            try
            {
                this.conn.commit();
            }
            catch (Exception e)
            {
                e.printStackTrace();
            }
        }

        public void annuler()
        {
            try
            {
                this.conn.rollback();
            }
            catch (Exception e)
            {
                e.printStackTrace();
            }
        }
    }
}
