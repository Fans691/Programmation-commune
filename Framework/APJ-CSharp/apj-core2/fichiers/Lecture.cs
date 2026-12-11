using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;

using BeanChamp = bean.Champ;

namespace fichiers
{
    public class Lecture
    {
  private static FileInputStream inputStream = null;
  private static InputStreamReader lecteur = null;
  private static BufferedReader buffer = null;
  public static List<string> lireFichier(string cheminFichier) {
    List<string> liste = null;
    string ligne = null;
    try {
      if (cheminFichier == null || cheminFichier.compareTo("") == 0) {
        throw new Exception("Chemin invalide");
      }
      liste = new List<string>();
      inputStream = new FileInputStream(cheminFichier);
      lecteur = new InputStreamReader(inputStream, "ISO-8859-1");
      buffer = new BufferedReader(lecteur, 8192);
      while ((ligne = buffer.readLine()) != null) {
        liste.add(ligne);
      }
      return liste;
    } catch (Exception e) {
      throw;
    } finally {
      if (buffer != null) buffer.close();
      if (lecteur != null) lecteur.close();
      if (inputStream != null) inputStream.close();
    }
  }
  public static void writetofile(string path, string element) {
    PrintWriter writer = null;
    try {
      writer = new PrintWriter(new JFile(path), "UTF-8");
      writer.write(element);
    }
    catch (JavaCompat.FileNotFoundException e) {
      Console.WriteLine(e.getMessage());
    } catch (UnsupportedEncodingException e) {
      e.printStackTrace();
    } finally {
      writer.close();
    }
  }
    }
}
