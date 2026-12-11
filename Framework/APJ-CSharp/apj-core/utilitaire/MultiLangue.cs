using System;
using System.Collections.Generic;
using System.IO;
using JavaCompat;

namespace utilitaire
{
    public class MultiLangue
    {
        public static Dictionary<string, string> fileToHash(TextReader fileReader)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            try
            {
                using (TextReader br = fileReader)
                {
                    string ligne;
                    while ((ligne = br.ReadLine()) != null)
                    {
                        string[] paires = ligne.split(";;");
                        foreach (string paire in paires)
                        {
                            string[] kv = paire.split("::", 2);
                            if (kv.Length == 2)
                            {
                                result.put(kv[0].trim(), kv[1].trim());
                            }
                        }
                    }
                }
            }
            catch (System.IO.FileNotFoundException e)
            {
                throw new RuntimeException(e);
            }
            catch (IOException e)
            {
                throw new RuntimeException(e);
            }
            return result;
        }
    }
}
