using System;
using System.Collections.Generic;
using System.Reflection;
using bean;
using JavaCompat;
using user;
using utilitaire;

namespace affichage
{
    public class PageUpload : PageInsert
    {
        protected internal Dictionary<string, string> valeurFromFileUpload;
        protected internal List<FileItem> fileItems;

        public PageUpload() { }

        public PageUpload(ClassMAPTable o, HttpServletRequest req, UserEJB u)
        {
            setBase(o);
            setReq(req);
            setUtilisateur(u);
            makeFormulaire();
        }

        public PageUpload(ClassMAPTable o, HttpServletRequest req)
        {
            setBase(o);
            setReq(req);
        }

        public PageUpload(DiskFileItem[] items)
        {
            init(items);
            setBase(getInitiale());
        }

        public virtual Dictionary<string, string> getValeurFromFileUpload()
        {
            return this.valeurFromFileUpload;
        }

        public virtual List<FileItem> getFileItems()
        {
            return this.fileItems;
        }

        protected internal virtual ClassMAPTable getInitiale()
        {
            string classe = getValeur("classe");
            return (ClassMAPTable)JClass.forName(classe).newInstance();
        }

        public virtual string getValeur(string nom)
        {
            return this.valeurFromFileUpload.get(nom);
        }

        private void init(DiskFileItem[] items)
        {
            this.valeurFromFileUpload = new Dictionary<string, string>();
            this.fileItems = new List<FileItem>();
            foreach (DiskFileItem diskFileItem in items)
            {
                if (diskFileItem.isFormField())
                {
                    this.valeurFromFileUpload.put(diskFileItem.getFieldName(), diskFileItem.getString("UTF-8"));
                }
                else
                {
                    this.fileItems.add(diskFileItem);
                }
            }
        }

        public override ClassMAPTable getObjectAvecValeur()
        {
            try
            {
                if (this.valeurFromFileUpload == null)
                {
                    return base.getObjectAvecValeur();
                }
                FieldInfo[] tempChamp = ListeColonneTable.getFieldListeHeritage(getBase());
                for (int i = 0; i < tempChamp.Length; i++)
                {
                    FieldInfo f = tempChamp[i];
                    string valeur = getValeur(f.getName());
                    if (valeur != null)
                    {
                        getBase().setMode("modif");
                        if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0)
                        {
                            CGenUtil.setValChamp(getBase(), f, valeur);
                        }
                        if (f.getType().getName().compareToIgnoreCase("java.sql.Date") == 0)
                        {
                            CGenUtil.setValChamp(getBase(), f, Utilitaire.string_date("dd/MM/yyyy", valeur));
                        }
                        if (f.getType().getName().compareToIgnoreCase("java.lang.Double") == 0)
                        {
                            CGenUtil.setValChamp(getBase(), f, (object)Utilitaire.stringToDouble(valeur));
                        }
                        if (f.getType().getName().compareToIgnoreCase("java.lang.Integer") == 0)
                        {
                            if (valeur == null || valeur.compareToIgnoreCase("") == 0)
                            {
                                CGenUtil.setValChamp(getBase(), f, (object)0);
                            }
                            else
                            {
                                CGenUtil.setValChamp(getBase(), f, (object)Integer.parseInt(valeur));
                            }
                        }
                        if (f.getType().getName().compareToIgnoreCase("float") == 0)
                        {
                            CGenUtil.setValChamp(getBase(), f, (object)Utilitaire.stringToFloat(valeur));
                        }
                        if (f.getType().getName().compareToIgnoreCase("double") == 0)
                        {
                            CGenUtil.setValChamp(getBase(), f, (object)Utilitaire.stringToDouble(valeur));
                        }
                        if (f.getType().getName().compareToIgnoreCase("int") == 0)
                        {
                            CGenUtil.setValChamp(getBase(), f, (object)Utilitaire.stringToInt(valeur));
                        }
                        if (f.getType().getName().compareToIgnoreCase("java.sql.Time") == 0)
                        {
                            string[] val = valeur.split(":");
                            CGenUtil.setValChamp(getBase(), f, new Time(
                                Integer.parseInt(val[0]), Integer.parseInt(val[1]), Integer.parseInt(val[2])));
                        }
                    }
                }
                string nomTable = getValeur("nomtable");
                if (nomTable != null)
                {
                    getBase().setNomTable(nomTable);
                }
                return getBase();
            }
            catch (NumberFormatException)
            {
                throw new Exception("format de nombre invalide");
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
