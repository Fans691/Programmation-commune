using System;
using bean;
using JavaCompat;

namespace utilitaire
{
    public class UtilitaireMetier
    {
        public static string mapperMereToFille(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU, Connection c)
        {
            return mapperMereToFille(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, montant, refU, "0", c);
        }

        public static string mapperMereToFille(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU, string etat, Connection c)
        {
            try
            {
                int[] tab = { 2, 3 };
                string[] val = { idMere, idFille };
                UnionIntraTable uit = new UnionIntraTable();
                uit.setNomTable(nomtableMappage);
                uit.setId1(idMere);
                uit.setId2(idFille);
                UnionIntraTable[] uu = (UnionIntraTable[])CGenUtil.rechercher((ClassMAPTable)uit, null, null, c, "");
                if (uu.Length > 0)
                {
                    throw new Exception("Objet déjà attribué");
                }
                UnionIntraTable u = null;
                u = new UnionIntraTable(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, Utilitaire.stringToDouble(montant), Utilitaire.stringToInt(etat));
                u.insertToTableWithHisto(refU, c);
                return u.getId();
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                return null;
            }
        }

        public static string mapperMereToFille(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU, string etat)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                c.setAutoCommit(false);
                string g = mapperMereToFille(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, montant, refU, etat, c);
                c.commit();
                return g;
            }
            catch (Exception)
            {
                c.rollback();
                return null;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public static string mapperMereToFille(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU)
        {
            return mapperMereToFille(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, montant, refU, "0");
        }

        public static void deleteMereToFille(string nomtable, string idMere, string idFille, string refU, Connection c)
        {
            try
            {
                UnionIntraTable uti = new UnionIntraTable();
                uti.setNomTable(nomtable);
                uti.setId1(idMere);
                uti.setId2(idFille);
                UnionIntraTable[] ui = (UnionIntraTable[])CGenUtil.rechercher((ClassMAPTable)uti, null, null, c, "");
                if (ui != null && ui.Length > 0)
                {
                    ui[0].setNomTable(nomtable);
                    ui[0].deleteToTableWithHisto(refU, c);
                }
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
        }

        public static string mapperMereToFilleMetier(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU)
        {
            return mapperMereToFilleMetier(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, montant, refU, "0");
        }

        public static string mapperMereToFilleMetier(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU, string etat)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                c.setAutoCommit(false);
                string g = mapperMereToFilleMetier(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, montant, refU, etat, c);
                c.commit();
                return g;
            }
            catch (Exception)
            {
                c.rollback();
                return null;
            }
            finally
            {
                if (c != null)
                {
                    c.close();
                }
            }
        }

        public static string mapperMereToFilleMetier(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU, Connection c)
        {
            return mapperMereToFilleMetier(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, montant, refU, "0", c);
        }

        public static string mapperMereToFilleMetier(string nomtableMappage, string nomFonctMap, string suffixeMap, string idMere, string idFille, string rem, string montant, string refU, string etat, Connection c)
        {
            try
            {
                int[] tab = { 2, 3 };
                string[] val = { idMere, idFille };
                UnionIntraTable uit = new UnionIntraTable();
                uit.setNomTable(nomtableMappage);
                uit.setId1(idMere);
                uit.setId2(idFille);
                UnionIntraTable[] uu = (UnionIntraTable[])CGenUtil.rechercher((ClassMAPTable)uit, null, null, c, "");
                UnionIntraTable u = null;
                u = new UnionIntraTable(nomtableMappage, nomFonctMap, suffixeMap, idMere, idFille, rem, Utilitaire.stringToDouble(montant), Utilitaire.stringToInt(etat));
                if (uu.Length > 0)
                {
                    throw new Exception("Objet déjà attribué");
                }
                u.insertToTableWithHisto(refU, c);
                return u.getId();
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                c.rollback();
                throw;
            }
        }
    }
}
