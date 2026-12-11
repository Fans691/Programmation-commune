using System;
using JavaCompat;

namespace utilitaire
{
    public class Parametre
    {
        public static void getParametre()
        {
            Connection c = null;
            PreparedStatement st = null;
            try
            {
                c = (new UtilDB()).GetConn();
                string param = "SELECT * FROM parametre WHERE ref LIKE ?";
                st = c.prepareStatement(param);
                st.setString(1, "1");
                ResultSet rs = st.executeQuery();
                rs.next();
                nbParPage = rs.getInt(3);
                exercice = rs.getInt(2);
            }
            catch (SQLException s)
            {
                Console.WriteLine("Parametre non recu ".concat(JString.valueOf(JString.valueOf(s.getMessage()))));
            }
            finally
            {
                try
                {
                    if (st != null)
                        st.close();
                    if (c != null)
                    {
                        c.close();
                    }
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL Parametre ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                }
            }
        }

        public static int updParametre()
        {
            Connection c = null;
            PreparedStatement st = null;
            try
            {
                c = (new UtilDB()).GetConn();
                string param = "update parametre set reductionTrafic=?,nbPage=? ref LIKE ?";
                st = c.prepareStatement(param);
                st.setInt(1, reductionTrafic);
                st.setInt(2, nbParPage);
                st.setInt(4, 1);
                int i = st.executeUpdate();
                return i;
            }
            catch (SQLException s)
            {
                Console.WriteLine("Parametre non recu ".concat(JString.valueOf(JString.valueOf(s.getMessage()))));
                int j = 0;
                return j;
            }
            finally
            {
                try
                {
                    if (st != null)
                        st.close();
                    if (c != null)
                    {
                        c.close();
                    }
                }
                catch (SQLException e)
                {
                    Console.WriteLine("Erreur Fermeture SQL Parametre ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
                }
            }
        }

        public static string getNomJndiDB() { return nomJndiDB; }
        public static void setNomJndiDB(string nomJnd) { nomJndiDB = nomJnd; }
        public static string getPwd() { return pwd; }
        public static void setPwd(string pwdd) { pwd = pwdd; }
        public static string getServeurApp() { return serveurApp; }
        public static void setServeurApp(string serveurAppl) { serveurApp = serveurAppl; }
        public static string getUser() { return user; }
        public static void setUser(string usere) { user = usere; }
        public static string getMonographieJNDI() { return monographieJNDI; }
        public static void setMonographieJNDI(string mono) { monographieJNDI = mono; }
        public static string getEntrepriseJNDI() { return entrepriseJNDI; }
        public static void setEntrepriseJNDI(string mono) { entrepriseJNDI = mono; }
        public static string getTransportJNDI() { return transportJNDI; }
        public static void setTransportJNDI(string mono) { transportJNDI = mono; }
        public static string getSanteJNDI() { return santeJNDI; }
        public static void setSanteJNDI(string mono) { santeJNDI = mono; }
        public static string getTelecomJNDI() { return telecomJNDI; }
        public static void setTelecomJNDI(string mono) { telecomJNDI = mono; }
        public static void setReductionTrafic(int red) { reductionTrafic = red; }
        public static int getReductionTrafic() { return reductionTrafic; }
        public static void setNbParPage(int page) { nbParPage = page; }
        public static int getNbParPage() { return nbParPage; }

        internal static string @ref = "1";
        internal static string user = "haja";
        internal static string pwd = "haja";
        internal static string serveurApp = "localhost";
        internal static string nomJndiDB = "Port";
        internal static string monographieJNDI = "MonographieJNDI";
        internal static string entrepriseJNDI = "Entreprise";
        internal static string transportJNDI = "TransportRemote";
        internal static string santeJNDI = "CentresanteRemote";
        internal static string telecomJNDI = "Telecom";
        internal static string trasnportJNDI = "Transport";
        internal static string ministereJNDI = "Ministere";
        internal static string serviceadmJNDI = "Serviceadm";
        internal static string infoetcommunicJNDI = "Infoetcommunic";
        internal static int reductionTrafic = 20;
        internal static int nbParPage = 100;
        internal static int exercice = 2009;
        public const int maxRecherche = 50;
    }
}
