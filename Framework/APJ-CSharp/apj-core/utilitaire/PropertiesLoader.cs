using System;
using JavaCompat;

namespace utilitaire
{
    public class PropertiesLoader
    {
        private static PropertiesLoader propertiesLoader;
        private Properties properties;

        private PropertiesLoader()
        {
            try
            {
                this.properties = new Properties();
                // getContextClassLoader().getResourceAsStream("apj.properties") :
                // le fichier est cherche dans le repertoire de l'application (bin) puis le repertoire courant.
                var stream = JClass.getResourceAsStream("apj.properties");
                if (stream == null) throw new NullReferenceException("apj.properties introuvable");
                using (stream) this.properties.load(stream);
            }
            catch (Exception e)
            {
                e.printStackTrace();
            }
        }

        public static PropertiesLoader getInstance()
        {
            if (propertiesLoader == null)
            {
                propertiesLoader = new PropertiesLoader();
            }
            return propertiesLoader;
        }

        public Properties getProperties()
        {
            return this.properties;
        }

        public void setProperties(Properties properties)
        {
            this.properties = properties;
        }
    }
}
