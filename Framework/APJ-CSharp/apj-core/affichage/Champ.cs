using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using bean;
using JavaCompat;
using user;
using utilitaire;

namespace affichage
{
    [Serializable]
    public class Champ
    {
        private string nom;
        private string defaut = "";
        private string css = "form-control";
        private string type = constante.ConstanteAffichage.typeTextBox;
        private string libelle;
        private string pageAppel;
        private string cssLibelle = "left";
        private string html;
        private int taille;
        private string valeur;
        internal string valeurDirect;
        private string typeData = constante.ConstanteAffichage.typeTexte;
        [NonSerialized] private FieldInfo attribut;
        private int estIntervalle = 0;
        private string autre;
        private string libelleAffiche;
        private string htmlInsert;
        private bool visible = true;
        private bool photo = false;
        private string htmlTableauInsert;
        private string htmlTableau;
        private string champReturn;
        private string apresLienPageappel = "";
        private string urlFiche = "";
        private bool autoComplete = false;
        private string valeur_ac;
        private string[] colFiltre;
        private string[] valFiltre;
        private string pageAddnew;
        private string ac_affiche;
        private string ac_valeur;
        private string ac_nomTable;
        private string ac_aWhere;
        private bool autocomplete = false;
        private Ac_object[] tab_ac;
        private ClassMAPTable[] @base;
        private ClassMAPTable mine;
        [NonSerialized] private ClassMAPTable objet;
        private bool estMultiple = false;
        private bool estRadio = false;
        private string ac_classeMapping;
        private bool autocompleteDynamique;
        private bool useMotCle;
        private string champUrl;
        private string pageAppelInsert;
        private string champRetour = "";
        private string champRetourMapping = "";
        private UserEJB userEJB;
        internal string tailleImage = "100";
        internal string autreHidden = "";
        private bool autocomplete2 = false;
        private ClassMAPTable classMAPTableToFind;
        private string nomColonneAutoComplete;
        private string nomColonneAutoCompleteToReturn;
        private string champDependant = "";
        private string jsonData;
        private bool _isPropre;
        private bool isDateHeure = false;
        private bool estMoitier = false;
        private bool estVide;
        private bool recherchePrecis = false;
        [NonSerialized] internal Formulaire formulaire;
        private string valeurLibelle;
        internal PageConsulteLien lien;

        public virtual bool isEstVide()
        {
            return this.estVide;
        }

        public virtual void setEstVide(bool estVide)
        {
            this.estVide = estVide;
        }

        public virtual void ajouterVide()
        {
            setEstVide(true);
        }

        public virtual bool getEstMoitier()
        {
            return this.estMoitier;
        }

        public virtual void setEstMoitier(bool estMoitier)
        {
            this.estMoitier = estMoitier;
        }

        public virtual bool getEstRadio()
        {
            return this.estRadio;
        }

        public virtual void setEstRadio(bool estRadio)
        {
            this.estRadio = estRadio;
        }

        public virtual bool getIsDateHeure()
        {
            return this.isDateHeure;
        }

        public virtual void setIsDateHeure(bool dateHeure)
        {
            this.isDateHeure = dateHeure;
        }

        public virtual bool isPropre()
        {
            return this._isPropre;
        }

        public virtual void setPropre(bool propre)
        {
            this._isPropre = propre;
        }

        public virtual string getJsonData()
        {
            return this.jsonData;
        }

        public virtual void setJsonData(string jsonData)
        {
            this.jsonData = jsonData;
        }

        public virtual string getChampDependant()
        {
            return this.champDependant;
        }

        public virtual void setChampDependant(string champDependant)
        {
            this.champDependant = champDependant;
        }

        public virtual string getNomColonneAutoCompleteToReturn()
        {
            return this.nomColonneAutoCompleteToReturn;
        }

        public virtual void setNomColonneAutoCompleteToReturn(string nomColonneAutoCompleteToReturn)
        {
            this.nomColonneAutoCompleteToReturn = nomColonneAutoCompleteToReturn;
        }

        public virtual string getNomColonneAutoComplete()
        {
            return this.nomColonneAutoComplete;
        }

        public virtual void setNomColonneAutoComplete(string nomColonneAutoComplete)
        {
            this.nomColonneAutoComplete = nomColonneAutoComplete;
        }

        public virtual ClassMAPTable getClassMAPTableToFind()
        {
            return this.classMAPTableToFind;
        }

        public virtual void setClassMAPTableToFind(ClassMAPTable classMAPTableToFind)
        {
            this.classMAPTableToFind = classMAPTableToFind;
        }

        public virtual bool isAutocomplete2()
        {
            return this.autocomplete2;
        }

        public virtual void setAutocomplete2(bool autocomplete2)
        {
            this.autocomplete2 = autocomplete2;
        }

        public virtual string getPageAddnew()
        {
            return this.pageAddnew;
        }

        public virtual void setPageAddnew(string pageAddnew)
        {
            this.pageAddnew = pageAddnew;
        }

        public virtual string getAutreHidden()
        {
            return this.autreHidden;
        }

        public virtual void setAutreHidden(string autreHidden)
        {
            this.autreHidden = autreHidden;
        }

        public virtual string getTailleImage()
        {
            return this.tailleImage;
        }

        public virtual void setTailleImage(string tailleImage)
        {
            this.tailleImage = tailleImage;
        }

        public virtual UserEJB getUserEJB()
        {
            return this.userEJB;
        }

        public virtual void setUserEJB(UserEJB userEJB)
        {
            this.userEJB = userEJB;
        }

        public virtual string getValeurDirect()
        {
            return this.valeurDirect;
        }

        public virtual void setValeurDirect(string valeurDirect)
        {
            this.valeurDirect = valeurDirect;
        }

        public virtual string getChampRetour()
        {
            return this.champRetour;
        }

        public virtual void setPageAppel(string pageAppel, string champReturnn, string pageInsert)
        {
            this.pageAppel = pageAppel;
            this.champReturn = champReturnn;
            this.pageAddnew = pageInsert;
        }

        public virtual void setChampRetour(string champRetour)
        {
            this.champRetour = champRetour;
        }

        public virtual string getChampRetourMapping()
        {
            return this.champRetourMapping;
        }

        public virtual void setChampRetourMapping(string champRetourMapping)
        {
            this.champRetourMapping = champRetourMapping;
        }

        public virtual string getChampUrl()
        {
            return this.champUrl;
        }

        public virtual void setChampUrl(string champUrl)
        {
            this.champUrl = champUrl;
        }

        public virtual string getPageAppelInsert()
        {
            return this.pageAppelInsert;
        }

        public static void setPageAppelInsert(Champ[] tChamps, string pageAppelInsert)
        {
            foreach (Champ champ in tChamps)
                champ.setPageAppelInsert(pageAppelInsert);
        }

        public static void setPageAppelInsert(Champ[] tChamps, string pageAppelInsert, string champUrl)
        {
            foreach (Champ champ in tChamps)
                champ.setPageAppelInsert(pageAppelInsert, champ.getNom() + ";" + champ.getNom() + "libelle", champUrl);
        }

        public virtual void setPageAppelInsert(string pageAppelInsert)
        {
            this.pageAppelInsert = pageAppelInsert;
            this.champReturn = getNom() + ";" + getNom() + "libelle";
            this.champUrl = "id;id";
        }

        public virtual void setPageAppelInsert(string pageAppelInsert, string champUrl)
        {
            this.pageAppelInsert = pageAppelInsert;
            this.champReturn = getNom() + ";" + getNom() + "libelle";
            this.champUrl = champUrl;
        }

        public static void setPageAppelInsert(Champ[] tChamps, string pageAppelInsert, string champReturn, string champUrl)
        {
            foreach (Champ champ in tChamps)
            {
                champ.setPageAppelInsert(pageAppelInsert, champReturn, champUrl);
            }
        }

        public virtual void setPageAppelInsert(string pageAppelInsert, string champReturn, string champUrl)
        {
            this.pageAppelInsert = pageAppelInsert;
            this.champReturn = champReturn;
            this.champUrl = champUrl;
        }

        public virtual string getHtmlPageAppelInsert()
        {
            string rep = "";
            if (this.pageAppelInsert != null)
            {
                rep = rep + "<button type='button' class='btn btn-secondary btn-small' onclick=pagePopUp('modulePopup.jsp?but=" + this.pageAppelInsert + "&champReturn=" + getChampReturn() + "&champUrl=" + this.champUrl + getApresLienPageappel() + "')><i class=\"material-symbols-rounded\">add</i></button>";
            }
            return rep;
        }

        public virtual Formulaire getFormulaire()
        {
            return this.formulaire;
        }

        public virtual void setFormulaire(Formulaire formulaire)
        {
            this.formulaire = formulaire;
        }

        public virtual ClassMAPTable getMine()
        {
            return this.mine;
        }

        public virtual void setMine(ClassMAPTable mine)
        {
            this.mine = mine;
        }

        public virtual bool getEstMultiple()
        {
            return this.estMultiple;
        }

        public virtual string getAc_classeMapping()
        {
            return this.ac_classeMapping;
        }

        public virtual void setAc_classeMapping(string ac_classeMapping)
        {
            this.ac_classeMapping = ac_classeMapping;
        }

        public virtual bool isAutocompleteDynamique()
        {
            return this.autocompleteDynamique;
        }

        public virtual void setAutocompleteDynamique(bool autocompleteDynamique)
        {
            this.autocompleteDynamique = autocompleteDynamique;
        }

        public virtual bool isUseMotCle()
        {
            return this.useMotCle;
        }

        public virtual void setUseMotCle(bool useMotCle)
        {
            this.useMotCle = useMotCle;
        }

        public static void setPageAppelComplete(Champ[] tChamps, string ac_classeMapping, string ac_valeur, string ac_nomTable)
        {
            foreach (Champ champ in tChamps)
            {
                champ.setPageAppelComplete(ac_classeMapping, ac_valeur, ac_nomTable);
            }
        }

        public static void setPageAppelComplete(Champ[] tChamps, string ac_classeMapping, string ac_valeur, string ac_nomTable, string champRetour, string champRetourMapping)
        {
            for (int i = 0; i < tChamps.Length; i++)
            {
                tChamps[i].setPageAppelComplete(ac_classeMapping, ac_valeur, ac_nomTable);
                tChamps[i].setChampRetour(champRetour + ";" + champRetour);
                int nb_mappings = (champRetourMapping.split(";")).Length;
                string[] tmappings = new string[nb_mappings + nb_mappings];
                string[] mappings = champRetourMapping.split(";");
                for (int a = 0; a < mappings.Length; a++)
                {
                    int num = a + nb_mappings;
                    tmappings[a] = mappings[a] + "_" + i;
                    tmappings[num] = mappings[a] + "_" + i + "libelle";
                    if (mappings[a].contains("libelle"))
                    {
                        tmappings[a] = mappings[a].replace("libelle_" + i, "_" + i + "libelle");
                    }
                }
                tChamps[i].setChampRetourMapping(string.Join(";", tmappings.Select(x => JString.valueOf(x))));
            }
        }

        public static void setPageAppelCompleteAWhere(Champ[] tChamps, string ac_classeMapping, string ac_valeur, string ac_nomTable, string champRetour, string champRetourMapping, string AWhere)
        {
            for (int i = 0; i < tChamps.Length; i++)
            {
                tChamps[i].setPageAppelCompleteAWhere(ac_classeMapping, ac_valeur, ac_nomTable, champRetour, champRetourMapping, AWhere);
                tChamps[i].setChampRetour(champRetour + ";" + champRetour);
                int nb_mappings = (champRetourMapping.split(";")).Length;
                string[] tmappings = new string[nb_mappings + nb_mappings];
                string[] mappings = champRetourMapping.split(";");
                for (int a = 0; a < mappings.Length; a++)
                {
                    int num = a + nb_mappings;
                    tmappings[a] = mappings[a] + "_" + i;
                    tmappings[num] = mappings[a] + "_" + i + "libelle";
                    if (mappings[a].contains("libelle"))
                    {
                        tmappings[a] = mappings[a].replace("libelle_" + i, "_" + i + "libelle");
                    }
                }
                tChamps[i].setChampRetourMapping(string.Join(";", tmappings.Select(x => JString.valueOf(x))));
            }
        }

        public static void setPageAppelCompletePropre(Champ[] tChamps, string ac_classeMapping, string ac_valeur, string ac_nomTable, string champRetour, string champRetourMapping, string AWhere)
        {
            for (int i = 0; i < tChamps.Length; i++)
            {
                tChamps[i].setPageAppelCompleteAWhere(ac_classeMapping, ac_valeur, ac_nomTable, champRetour, champRetourMapping, AWhere);
                tChamps[i].setChampRetour(champRetour + ";" + champRetour);
                int nb_mappings = (champRetourMapping.split(";")).Length;
                string[] tmappings = new string[nb_mappings + nb_mappings];
                string[] mappings = champRetourMapping.split(";");
                for (int a = 0; a < mappings.Length; a++)
                {
                    int num = a + nb_mappings;
                    tmappings[a] = mappings[a] + "_" + i;
                    tmappings[num] = mappings[a] + "_" + i + "libelle";
                    if (mappings[a].contains("libelle"))
                    {
                        tmappings[a] = mappings[a].replace("libelle_" + i, "_" + i + "libelle");
                    }
                }
                tChamps[i].setChampRetourMapping(string.Join(";", tmappings.Select(x => JString.valueOf(x))));
                tChamps[i].setPropre(true);
            }
        }

        public virtual void setAutocompleteDynamique(string ac_classeMapping, string ac_affiche, string ac_valeur, string ac_nomTable)
        {
            setAc_classeMapping(ac_classeMapping);
            setAc_affiche(ac_affiche);
            setAc_valeur(ac_valeur);
            setAc_nomTable(ac_nomTable);
            setAutocompleteDynamique(true);
            setUseMotCle(false);
        }

        public virtual void setPageAppelComplete(string ac_classeMapping, string ac_valeur, string ac_nomTable, string champRetour, string champRetourMapping)
        {
            setPageAppelComplete(ac_classeMapping, ac_valeur, ac_nomTable);
            setChampRetour(champRetour);
            setChampRetourMapping(champRetourMapping);
        }

        public virtual void setPageAppelCompleteAWhere(string ac_classeMapping, string ac_valeur, string ac_nomTable, string champRetour, string champRetourMapping, string aWhere)
        {
            setPageAppelComplete(ac_classeMapping, ac_valeur, ac_nomTable);
            setChampRetour(champRetour);
            setChampRetourMapping(champRetourMapping);
            setAc_aWhere(aWhere);
        }

        public virtual void setPageAppelComplete(string ac_classeMapping, string ac_valeur, string ac_nomTable)
        {
            setAc_classeMapping(ac_classeMapping);
            setAc_valeur(ac_valeur);
            setAc_nomTable(ac_nomTable);
            setUseMotCle(true);
            setAutocompleteDynamique(true);
        }

        public virtual void setPageAppelCompletePropre(string ac_classeMapping, string ac_valeur, string ac_nomTable, string champRetour, string champRetourMapping, string aWhere)
        {
            setPageAppelComplete(ac_classeMapping, ac_valeur, ac_nomTable);
            setChampRetour(champRetour);
            setChampRetourMapping(champRetourMapping);
            setAc_aWhere(aWhere);
            setPropre(true);
        }

        public virtual void setPageAppelCompleteInsert(string ac_classeMapping, string ac_valeur, string ac_nomTable, string pageAppelInsert, string champReturn, string champUrl)
        {
            setPageAppelComplete(ac_classeMapping, ac_valeur, ac_nomTable);
            setPageAppelInsert(pageAppelInsert, champReturn, champUrl);
        }

        public virtual void setPageAppelCompleteInsert(string ac_classeMapping, string ac_valeur, string ac_nomTable, string champRetour, string champRetourMapping, string pageAppelInsert, string champReturn, string champUrl)
        {
            setPageAppelComplete(ac_classeMapping, ac_valeur, ac_nomTable);
            setChampRetour(champRetour);
            setChampRetourMapping(champRetourMapping);
            setPageAppelInsert(pageAppelInsert, champReturn, champUrl);
        }

        public virtual void setPageAppelCompleteInsert(string ac_classeMapping, string ac_valeur, string ac_nomTable, string pageAppelInsert, string champUrl)
        {
            setPageAppelComplete(ac_classeMapping, ac_valeur, ac_nomTable);
            setPageAppelInsert(pageAppelInsert, champUrl);
        }

        public virtual void setPageAppelCompleteInsert(string ac_classeMapping, string ac_valeur, string ac_nomTable, string champRetour, string champRetourMapping, string pageAppelInsert, string champUrl)
        {
            setPageAppelComplete(ac_classeMapping, ac_valeur, ac_nomTable);
            setChampRetour(champRetour);
            setChampRetourMapping(champRetourMapping);
            setPageAppelInsert(pageAppelInsert, champUrl);
        }

        public virtual void setEstMultiple(bool estMultiple)
        {
            this.estMultiple = estMultiple;
        }

        public virtual ClassMAPTable[] getBase()
        {
            return this.@base;
        }

        public virtual void setBase(ClassMAPTable[] @base)
        {
            this.@base = @base;
        }

        public virtual bool isAutocomplete()
        {
            return this.autocomplete;
        }

        public virtual void setAutocomplete(bool autocomplete)
        {
            this.autocomplete = autocomplete;
        }

        public virtual string getAc_affiche()
        {
            return this.ac_affiche;
        }

        public virtual void setAc_affiche(string ac_affiche)
        {
            this.ac_affiche = ac_affiche;
        }

        public virtual string getAc_valeur()
        {
            return this.ac_valeur;
        }

        public virtual void setAc_valeur(string ac_valeur)
        {
            this.ac_valeur = ac_valeur;
        }

        public virtual string getAc_nomTable()
        {
            return this.ac_nomTable;
        }

        public virtual void setAc_nomTable(string ac_nomTable)
        {
            this.ac_nomTable = ac_nomTable;
        }

        public virtual Ac_object[] getTab_ac()
        {
            return this.tab_ac;
        }

        public virtual void setTab_ac(Ac_object[] tab_ac)
        {
            this.tab_ac = tab_ac;
            transformToStringAc();
        }

        public virtual void setOptions(string[] valeurs, string[] libelles)
        {
            if (valeurs == null || libelles == null || valeurs.Length != libelles.Length)
            {
                return;
            }
            Ac_object[] opts = new Ac_object[valeurs.Length];
            for (int i = 0; i < valeurs.Length; i++)
            {
                opts[i] = new Ac_object(valeurs[i], libelles[i]);
            }
            setTab_ac(opts);
        }

        public virtual string getAc_aWhere()
        {
            return this.ac_aWhere;
        }

        public virtual void setAc_aWhere(string ac_aWhere)
        {
            this.ac_aWhere = ac_aWhere;
        }

        public virtual string[] getColFiltre()
        {
            return this.colFiltre;
        }

        public virtual void setColFiltre(string[] colFiltre)
        {
            this.colFiltre = colFiltre;
        }

        public virtual string[] getValFiltre()
        {
            return this.valFiltre;
        }

        public virtual void setValFiltre(string[] valFiltre)
        {
            this.valFiltre = valFiltre;
        }

        public virtual void setPageAppelAvecFiltre(string pageAppel, string champReturnn, string[] col, string[] val)
        {
            this.pageAppel = pageAppel;
            this.champReturn = champReturnn;
            setColFiltre(col);
            setValFiltre(val);
        }

        public virtual string getValeur_ac()
        {
            return this.valeur_ac;
        }

        public virtual void setValeur_ac(string valeur_ac)
        {
            this.valeur_ac = valeur_ac;
        }

        public virtual string getUrlFiche()
        {
            return this.urlFiche;
        }

        public virtual void setUrlFiche(string urlFiche)
        {
            this.urlFiche = urlFiche;
        }

        public virtual string getApresLienPageappel()
        {
            return this.apresLienPageappel;
        }

        public virtual void setApresLienPageappel(string apresLienPageappel)
        {
            this.apresLienPageappel = apresLienPageappel;
        }

        public virtual PageConsulteLien getLien()
        {
            return this.lien;
        }

        public virtual void setLien(PageConsulteLien lien)
        {
            this.lien = lien;
        }

        public virtual void setLien(string lien, string queryString)
        {
            setLien(new PageConsulteLien(lien, queryString));
        }

        public virtual bool isPhoto()
        {
            return this.photo;
        }

        public virtual void setPhoto(bool photo)
        {
            this.photo = photo;
        }

        public Champ(string nom)
        {
            setNom(nom);
        }

        public virtual Champ copierConfiguration(string nouveauNom)
        {
            Champ copie = (Champ)JClass.newInstance(GetType());
            Type classe = GetType();
            while (classe != null && typeof(Champ).IsAssignableFrom(classe))
            {
                foreach (FieldInfo champ in classe.getDeclaredFields())
                {
                    string nomChamp = champ.getName();
                    if (!nomChamp.Equals("nom") && !nomChamp.Equals("defaut") && !nomChamp.Equals("valeur") && !nomChamp.Equals("valeurDirect") && !nomChamp.Equals("formulaire") && !nomChamp.startsWith("html"))
                    {
                        if (champ.IsLiteral) continue;
                        champ.setAccessible(true);
                        champ.set(copie, champ.get(this));
                    }
                }
                classe = classe.getSuperclass();
            }
            copie.setNom(nouveauNom);
            copie.setDefaut("");
            copie.setValeur("");
            return copie;
        }

        public override string ToString()
        {
            return getNom();
        }

        public virtual string getNom()
        {
            return this.nom;
        }

        public virtual void setNom(string nom)
        {
            this.nom = nom;
        }

        public virtual void setDefaut(string defaut)
        {
            this.defaut = defaut;
        }

        public static void setDefaut(Champ[] tChamp, string defaut)
        {
            foreach (Champ c in tChamp)
            {
                c.setDefaut(defaut);
            }
        }

        public virtual string getDefaut()
        {
            return this.defaut;
        }

        public virtual void setCss(string css)
        {
            this.css = css;
        }

        public static void setCss(Champ[] tChamp, string css)
        {
            foreach (Champ c in tChamp)
                c.setCss(css);
        }

        public virtual string getCss()
        {
            return this.css;
        }

        public virtual void setType(string type)
        {
            this.type = type;
        }

        public virtual string getType()
        {
            return this.type;
        }

        public virtual void setLibelle(string libelle)
        {
            this.libelle = libelle;
        }

        public virtual string getLibelle()
        {
            if (getUserEJB() != null)
            {
                if (this.libelle == null || this.libelle.compareToIgnoreCase("") == 0)
                {
                    return getUserEJB().getTraduction(this.nom);
                }
                return getUserEJB().getTraduction(this.libelle);
            }
            if (this.libelle == null || this.libelle.compareToIgnoreCase("") == 0)
            {
                return this.nom;
            }
            return this.libelle;
        }

        public virtual void setPageAppel(string pageAppel)
        {
            this.pageAppel = pageAppel;
            this.champReturn = getNom() + ";" + getNom() + "libelle";
        }

        public static void setPageAppel(Champ[] tChamp, string pageAppel, string champReturn)
        {
            foreach (Champ c in tChamp)
            {
                c.pageAppel = pageAppel;
                c.champReturn = champReturn;
            }
        }

        public static void setAutocomplete(Champ[] tChamp, string affiche, string valeur, string nomTable, string aWhere)
        {
            foreach (Champ c in tChamp)
            {
                c.ac_affiche = affiche;
                c.ac_valeur = valeur;
                c.ac_nomTable = nomTable;
                c.autocomplete = true;
                c.ac_aWhere = aWhere;
            }
        }

        public virtual string getChampReturn()
        {
            return this.champReturn;
        }

        public virtual void setChampReturn(string champReturn)
        {
            this.champReturn = champReturn;
        }

        public virtual void setPageAppel(string pageAppel, string champReturnn)
        {
            this.pageAppel = pageAppel;
            this.champReturn = champReturnn;
        }

        public virtual string getPageAppel()
        {
            return this.pageAppel;
        }

        public virtual void setCssLibelle(string cssLibelle)
        {
            this.cssLibelle = cssLibelle;
        }

        public virtual string getCssLibelle()
        {
            return this.cssLibelle;
        }

        public virtual void setHtml(string html)
        {
            this.html = html;
        }

        public virtual void setHtmlTableau(string htmlTableau)
        {
            this.htmlTableau = htmlTableau;
        }

        public virtual string getHtml()
        {
            if (this.html == null || this.html.compareToIgnoreCase("") == 0)
            {
                makeHtml();
            }
            return this.html;
        }

        public virtual string getHtmlTableau(int i)
        {
            makeHtmlTableau(i);
            return this.htmlTableau;
        }

        public virtual void makeHtml()
        {
            string temp = "";
            if (getNom().contains("motsClesss"))
            {
                setVisible(false);
            }
            if (!getVisible())
            {
                temp = "<input data-type='String' name='" + getNom() + "' type='hidden' class=" + getCss() + "  id=" + getNom() + " value='" + getValeur() + "' " + getAutre() + ">";
            }
            else if (getNom().contains("image"))
            {
                string name = getNom() + "_img";
                temp = "<img name=" + name + " id=" + name + " src=\"/dossier/async/" + getValeur() + "\" style=\"width:" + getTailleImage() + "%;\">";
                temp = temp + "<input name='" + getNom() + "' type='hidden' id=" + getNom() + " value='" + getValeur() + "'>";
            }
            else if (this.type.compareTo(constante.ConstanteAffichage.editor) == 0)
            {
                string nb = "";
                Pattern pattern = Pattern.compile(".*_(\\d+)$");
                Matcher matcher = pattern.matcher(getNom());
                if (matcher.matches())
                {
                    string number = matcher.group(1);
                    nb = number;
                }
                temp = temp + "<div id=\"initial_" + getNom() + "\" style=\"display:none;\">" + getValeur() + "</div>";
                temp = temp + "<input data-type=\"String\" type=\"hidden\" id=\"" + getNom() + "\" name=\"" + getNom() + "\" value=\"" + escapeHtml(getValeur()) + "\" class=\"" + getCss() + "\">";
                temp = temp + toEditorFull(new string[] { getNom() });
            }
            else if (this.type.compareTo(constante.ConstanteAffichage.typeMdp) == 0)
            {
                temp = temp + "<div class='d-flex gap-2 w-100'>";
                temp = temp + "<input name=" + getNom() + " type=" + getType() + " class=" + getCss() + " id=" + getNom() + " value=\"" + getValeur() + "\" " + getAutre() + " data-text=\"Sélectionnez votre fichier\" oninput=\"if(this.value !== '') { synchro(this,checkbox.id) }\">";
                temp = temp + "<button class=\"btn btn-secondary btn-small\" type=\"button\" onclick=\"togglePassword_" + getNom() + "()\"><i id=\"toggleIcon_" + getNom() + "\" class=\"material-symbols-rounded\">visibility</i></button>";
                temp = temp + "<script>function togglePassword_" + getNom() + "() {  const input = document.getElementById('" + getNom() + "');  const icon = document.getElementById('toggleIcon_" + getNom() + "');  if (input.type === 'password') {    input.type = 'text';    icon.textContent = 'visibility_off';  } else {    input.type = 'password';    icon.textContent = 'visibility';  }}</script>";
                temp = temp + "</div>";
            }
            else if (getEstMultiple() && getTab_ac() != null && (getTab_ac()).Length > 0)
            {
                List<string> selected = parseSelectedValues(getValeur());
                string idBloc = getNom() + "_ms";
                temp = temp + "<div class='dropdown multiselect-checkbox' id='" + idBloc + "' style='width:100%;'>";
                temp = temp + "  <button type='button' class='dropdown-toggle'>";
                temp = temp + "    <span class='dropdown-label'>Choisir</span><i class='material-symbols-rounded'>expand_more</i>";
                temp = temp + "  </button>";
                temp = temp + "  <div class='dropdown-menu'>";
                foreach (Ac_object opt in getTab_ac())
                {
                    string valOpt = (opt.getValeur() != null) ? JString.valueOf(opt.getValeur()) : "";
                    string libOpt = (opt.getAffiche() != null) ? JString.valueOf(opt.getAffiche()) : "";
                    bool @checked = selected.contains(valOpt);
                    temp = temp + "    <label class='dropdown-item'>";
                    temp = temp + "      <input type='checkbox' name='" + getNom() + "' value='" + escapeHtml(valOpt) + "' " + (@checked ? "checked" : "") + ">";
                    temp = temp + "      <span>" + escapeHtml(libOpt) + "</span>";
                    temp = temp + "    </label>";
                }
                temp = temp + "    <div class='dropdown-item text-right'><button type='button' class='clear-multi'>R&eacute;initialiser</button></div>";
                temp = temp + "  </div>";
                temp = temp + "</div>";
                temp = temp + "<script>\n(function () {\n    const root = document.getElementById('" + idBloc + "');\n    if (!root) return;\n\n    const btn = root.querySelector('.dropdown-toggle');\n    const menu = root.querySelector('.dropdown-menu');\n    const label = root.querySelector('.dropdown-label');\n    const boxes = [...root.querySelectorAll(\"input[type='checkbox']\")];\n    const clearBtn = root.querySelector('.clear-multi');\n\n    function updateLabel() {\n        const selected = boxes.filter(cb => cb.checked);\n\n        if (selected.length === 0) {\n            label.textContent = \"Choisir\";\n        } else if (selected.length === 1) {\n            label.textContent = selected[0].parentNode.textContent.trim();\n        } else {\n            label.textContent = selected.length + \" s&eacute;lectionn&eacute;s\";\n        }\n    }\n\n    btn.addEventListener('click', (e) => {\n        e.stopPropagation();\n        menu.classList.toggle('show');\n    });\n\n    boxes.forEach(cb => {\n        cb.addEventListener('change', updateLabel);\n    });\n\n    if (clearBtn) {\n        clearBtn.addEventListener('click', (e) => {\n            e.stopPropagation();\n            boxes.forEach(cb => cb.checked = false);\n            updateLabel();\n        });\n    }\n\n    document.addEventListener('click', (e) => {\n        if (!root.contains(e.target)) {\n            menu.classList.remove('show');\n        }\n    });\n\n    updateLabel();\n})();\n</script>";
            }
            else if (this.type.compareTo(constante.ConstanteAffichage.textarea) == 0)
            {
                temp = "<textarea data-type='String' name='" + getNom() + "' class='" + getCss() + "' id='" + getNom() + "' style='resize: none;'>" + getValeur() + "</textarea>";
            }
            else if (this.typeData.compareTo(constante.ConstanteAffichage.typeDaty) == 0)
            {
                if (getIsDateHeure())
                {
                    temp = "<input data-type='date' name=" + getNom() + " type='datetime-local' class=" + getCss() + "  id=" + getNom() + " value='" + getValeur() + "' " + getAutre() + ">";
                }
                else
                {
                    temp = "<input data-type='date' name=" + getNom() + " type=" + getType() + " class=" + getCss() + "  id=" + getNom() + " value='" + getValeur() + "' onmouseover=\"datepicker('" + getNom() + "')\" " + getAutre() + ">";
                }
            }
            else if (isAutocompleteDynamique())
            {
                temp = temp + getInputHiddenAutoComplete();
            }
            else if (!isPhoto())
            {
                string nb = "";
                Pattern pattern = Pattern.compile(".*_(\\d+)$");
                Matcher matcher = pattern.matcher(getNom());
                if (matcher.matches())
                {
                    string number = matcher.group(1);
                    nb = number;
                }
                temp = "<input data-type='String' name=" + getNom() + " type=" + getType() + " class=" + getCss() + "  id=" + getNom() + " value=\"" + getValeur() + "\" " + getAutre() + " data-text=\"Sélectionnez votre fichier\" oninput=\"if(this.value !== '') { synchro(this,checkbox" + nb + ".id) }\">";
                if (!isAutoComplete())
                {
                    temp = temp + "<input data-type='String' type=hidden value='' name=" + getNom() + "auto>";
                }
            }
            else
            {
                temp = "<input data-type='String' name=" + getNom() + " type=\"file\" class=" + getCss() + " id=" + getNom() + " " + getAutre() + " data-text=\"Sélectionnez votre photo\">";
                if (!getValeur().isEmpty())
                {
                    temp = temp + "<input data-type='String' type=\"hidden\" value=\"" + getValeur() + "\" name=\"" + getNom() + "2\">";
                }
            }
            setHtml(temp);
        }

        private static string escapeHtml(string value)
        {
            if (value == null) return "";
            return value.replace("&", "&amp;")
                .replace("<", "&lt;")
                .replace(">", "&gt;")
                .replace("\"", "&quot;")
                .replace("'", "&#39;");
        }

        private List<string> parseSelectedValues(string raw)
        {
            List<string> res = new List<string>();
            if (raw == null || raw.trim().isEmpty())
            {
                return res;
            }
            string cleaned = raw.replace("'", "");
            string[] parts = cleaned.split("[,;]");
            foreach (string p in parts)
            {
                if (p != null && !p.trim().isEmpty())
                {
                    res.add(p.trim());
                }
            }
            return res;
        }

        public virtual void makeHtmlTableau(int i)
        {
            string temp = "";
            if (!getVisible())
            {
                temp = "<input name='" + getNom() + "' type='hidden' class=" + getCss() + "  id=" + getNom() + " value=\"" + getValeur() + "\" " + getAutre() + ">";
            }
            else if (this.type.compareTo(constante.ConstanteAffichage.textarea) == 0)
            {
                temp = "<textarea name='" + getNom() + "' class='" + getCss() + "' id='" + getNom() + "' style='resize: none;'>" + getValeur() + "</textarea>";
            }
            else if (isAutocompleteDynamique())
            {
                temp = temp + getInputHiddenAutoCompleteAutoCheck(i);
                temp = temp + getHtmlPageAppelInsert();
            }
            else if (getTypeData().compareTo(constante.ConstanteAffichage.typeDaty) == 0)
            {
                if (getIsDateHeure())
                {
                    temp = "<input name=" + getNom() + " type='datetime-local' class=" + getCss() + "  id=" + getNom() + " value='" + getValeur() + "' " + getAutre() + ">";
                }
                else
                {
                    temp = "<input name=" + getNom() + " type=" + getType() + " class=" + getCss() + "  id=" + getNom() + " value='" + getValeur() + "' onmouseover=\"datepicker('" + getNom() + "')\" " + getAutre() + ">";
                }
            }
            else if (!isPhoto())
            {
                temp = "<input name='" + getNom() + "' type=" + getType() + " class=" + getCss() + "  id=" + getNom() + " value=\"" + getValeur() + "\" " + getAutre() + " data-text=\"Sélectionnez votre fichier\" oninput=\"if(this.value !== '') { synchro(this,checkbox" + i + ".id) }\">";
            }
            else
            {
                temp = "<input name='" + getNom() + "' type=\"file\" class=" + getCss() + " id=" + getNom() + " " + getAutre() + "  data-text=\"Sélectionnez votre fichier\">";
                if (!getValeur().isEmpty())
                {
                    temp = temp + "<input type=\"hidden\" value=\"" + getValeur() + "\" name=\"" + getNom() + "2_" + i + "\">";
                }
            }
            setHtmlTableau(temp);
        }

        public virtual void makeHtmlInsert() { }

        public virtual void setTaille(int taille)
        {
            this.taille = taille;
        }

        public static void setTaille(Champ[] tChamp, int taille)
        {
            foreach (Champ c in tChamp)
                c.setTaille(taille);
        }

        public virtual int getTaille()
        {
            return this.taille;
        }

        public virtual void setValeur(string valeur)
        {
            this.valeur = valeur;
        }

        public static void setValeur(Champ[] tChamp, string valeur)
        {
            foreach (Champ c in tChamp)
            {
                c.setValeur(valeur);
            }
        }

        public virtual string getValeur()
        {
            if (this.valeur == null || this.valeur.compareToIgnoreCase("null") == 0 || this.valeur.compareToIgnoreCase("") == 0)
            {
                if (getDefaut() == null || getDefaut().compareToIgnoreCase("null") == 0)
                {
                    return "";
                }
                return getDefaut();
            }
            if (getValeurDirect() != null) return getValeurDirect();
            return this.valeur;
        }

        public virtual string getValeurLibelle()
        {
            if (this.valeurLibelle == null || this.valeurLibelle.compareToIgnoreCase("null") == 0 || this.valeurLibelle.compareToIgnoreCase("") == 0)
            {
                if (getDefaut() == null || getDefaut().compareToIgnoreCase("null") == 0)
                {
                    return getValeur();
                }
                return getValeur();
            }
            string valeur = this.valeurLibelle;
            if (valeur != null && valeur.contains("'"))
            {
                valeur = valeur.replaceAll("'", "&apos;");
            }
            return valeur;
        }

        public virtual void setValeurLibelle(string valeurLibelle)
        {
            this.valeurLibelle = valeurLibelle;
        }

        public virtual void setTypeData(string typeData)
        {
            this.typeData = typeData;
        }

        public static void setTypeData(Champ[] tChamp, string typeData)
        {
            foreach (Champ c in tChamp)
                c.setTypeData(typeData);
        }

        public virtual string getTypeData()
        {
            return this.typeData;
        }

        public virtual void setAttribut(FieldInfo attribut)
        {
            this.attribut = attribut;
        }

        public virtual void setObjet(ClassMAPTable objet)
        {
            this.objet = objet;
        }

        public virtual ClassMAPTable getObjet()
        {
            return this.objet;
        }

        public virtual FieldInfo getAttribut()
        {
            return this.attribut;
        }

        public virtual void setEstIntervalle(int estIntervalle)
        {
            this.estIntervalle = estIntervalle;
        }

        public virtual int getEstIntervalle()
        {
            return this.estIntervalle;
        }

        public virtual void setRecherchePrecis(bool recherchePrecis)
        {
            this.recherchePrecis = recherchePrecis;
        }

        public virtual bool isRecherchePrecis()
        {
            return this.recherchePrecis;
        }

        public static void setRecherchePrecis(Champ[] tChamp, bool recherchePrecis)
        {
            if (tChamp == null)
            {
                return;
            }
            foreach (Champ c in tChamp)
            {
                if (c != null)
                {
                    c.setRecherchePrecis(recherchePrecis);
                }
            }
        }

        public virtual void findDataAutoComplete(Connection c)
        {
            if (isAutocomplete())
            {
                Ac_object[] ac_objt = null;
                ResultSet dr = null;
                Statement st = null;
                try
                {
                    string req = "select " + getAc_affiche() + ", " + getAc_valeur() + " from " + getAc_nomTable() + " where 1<2 " + getAc_aWhere();
                    st = c.createStatement(1004, 1007);
                    dr = st.executeQuery(req);
                    List<Ac_object> liste = new List<Ac_object>();
                    while (dr.next())
                    {
                        Ac_object aco = new Ac_object(dr.getObject(getAc_valeur()), dr.getObject(getAc_affiche()));
                        liste.add(aco);
                    }
                    if (liste.size() > 0)
                    {
                        ac_objt = new Ac_object[liste.size()];
                        for (int k = 0; k < liste.size(); k++)
                        {
                            ac_objt[k] = liste.get(k);
                        }
                        setTab_ac(ac_objt);
                    }
                }
                catch (SQLException)
                {
                    throw;
                }
                finally
                {
                    if (st != null)
                    {
                        st.close();
                    }
                    if (dr != null)
                        dr.close();
                }
            }
        }

        public virtual void findAutocompleteDisplayValue(Connection c)
        {
            string displayValue;
            if (!isAutocompleteDynamique() || c == null || getValeur() == null ||
                getValeur().isEmpty() || getValeur().contains("---") || (this.valeurLibelle != null &&
                !this.valeurLibelle.isEmpty()) ||
                getAc_classeMapping() == null || getAc_classeMapping().isEmpty() ||
                getAc_nomTable() == null || getAc_nomTable().isEmpty())
            {
                return;
            }
            ClassMAPTable mapping = (ClassMAPTable)JClass.forName(getAc_classeMapping()).newInstance();
            mapping.setValChamp(mapping.getAttributIDName(), getValeur());
            ClassMAPTable result = findAutocompleteObject(c, mapping);
            if (result == null)
            {
                return;
            }
            if (isUseMotCle())
            {
                displayValue = CGenUtil.getValeurFieldByMotCle(result);
            }
            else
            {
                string displayColumn = getAutocompleteDisplayColumn();
                if (displayColumn == null || displayColumn.isEmpty())
                {
                    return;
                }
                object value = CGenUtil.getValeurFieldByMethod(result, displayColumn);
                displayValue = (value == null) ? "" : JString.valueOf(value);
            }
            if (!displayValue.isEmpty())
            {
                setValeurLibelle(displayValue);
            }
        }

        private ClassMAPTable findAutocompleteObject(Connection c, ClassMAPTable mapping)
        {
            try
            {
                ClassMAPTable[] objects = (ClassMAPTable[])CGenUtil.rechercher(mapping, null, null, c, "");
                if (objects.Length > 0) return objects[0];
            }
            catch (Exception)
            {
                return null;
            }
            return null;
        }

        private string getAutocompleteDisplayColumn()
        {
            if (getAc_affiche() != null && !getAc_affiche().trim().isEmpty())
            {
                return getAc_affiche();
            }
            if (getAc_classeMapping() == null || getAc_classeMapping().trim().isEmpty())
            {
                return null;
            }
            try
            {
                ClassMAPTable mapping = (ClassMAPTable)JClass.forName(getAc_classeMapping()).newInstance();
                return mapping.getValColLibelle();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public virtual void findData(Connection c) { }

        public virtual void setAutre(string autre)
        {
            this.autre = autre;
        }

        public static void setAutre(Champ[] tChamp, string autre)
        {
            foreach (Champ c in tChamp)
            {
                c.setAutre(autre);
            }
        }

        public static void setAutreHidden(Champ[] tChamp, string autre)
        {
            foreach (Champ c in tChamp)
            {
                c.setAutreHidden(autre);
            }
        }

        public virtual string getAutre()
        {
            if (this.autre == null)
            {
                return "";
            }
            return this.autre;
        }

        public virtual void setLibelleAffiche(string libelleAffiche)
        {
            this.libelleAffiche = libelleAffiche;
        }

        public virtual string getLibelleAffiche()
        {
            if (getUserEJB() != null)
            {
                if (this.libelleAffiche == null || this.libelleAffiche.compareToIgnoreCase("") == 0)
                {
                    return getLibelle();
                }
                return getUserEJB().getTraduction(this.libelleAffiche);
            }
            if (this.libelleAffiche == null || this.libelleAffiche.compareToIgnoreCase("") == 0)
            {
                return getLibelle();
            }
            return this.libelleAffiche;
        }

        public virtual string getLibelleAfficheAnnotation()
        {
            if (this.libelleAffiche != null && !this.libelleAffiche.trim().isEmpty())
            {
                return getLibelleAffiche();
            }
            if (this.libelle != null && !this.libelle.trim().isEmpty())
            {
                return getLibelleAffiche();
            }
            try
            {
                FieldInfo f = null;
                if (getAttribut() != null)
                {
                    f = getAttribut();
                }
                else if (getObjet() != null)
                {
                    f = CGenUtil.getField(getObjet(), getNom());
                    if (f == null)
                    {
                        f = CGenUtil.getField(getObjet(), getNomSansIndiceLigne());
                    }
                }
                else if (getFormulaire() != null && getFormulaire().getObjet() != null)
                {
                    f = CGenUtil.getField(getFormulaire().getObjet(), getNom());
                    if (f == null)
                    {
                        f = CGenUtil.getField(getFormulaire().getObjet(), getNomSansIndiceLigne());
                    }
                }
                if (f != null)
                {
                    LibelleAffichage la = f.getAnnotation<LibelleAffichage>();
                    if (la != null && la.value() != null && !la.value().trim().isEmpty())
                    {
                        if (getUserEJB() != null)
                        {
                            return getUserEJB().getTraduction(la.value());
                        }
                        return la.value();
                    }
                }
            }
            catch (Exception e)
            {
                e.printStackTrace();
            }
            return getLibelleAffiche();
        }

        private string getNomSansIndiceLigne()
        {
            string nom = getNom();
            if (nom != null)
            {
                nom = nom.replaceAll("_[0-9]+$", "");
            }
            return nom;
        }

        public virtual void setHtmlInsert(string htmlInsert)
        {
            this.htmlInsert = htmlInsert;
        }

        public virtual string getHtmlInsert()
        {
            if (this.htmlInsert == null || this.htmlInsert.compareToIgnoreCase("") == 0)
            {
                makeHtmlInsert();
            }
            if (this.htmlInsert == null || this.htmlInsert.compareToIgnoreCase("") == 0)
            {
                this.htmlInsert = getHtml();
            }
            return this.htmlInsert;
        }

        public virtual string getInputHidden()
        {
            makeInputPopup();
            return this.htmlInsert;
        }

        public virtual string getInputHiddenAutoComplete()
        {
            string temp = "";
            string nb = "";
            Pattern pattern = Pattern.compile(".*_(\\d+)$");
            Matcher matcher = pattern.matcher(getNom());
            if (matcher.matches())
            {
                string number = matcher.group(1);
                nb = number;
            }
            if (this.pageAppelInsert != null)
            {
                temp = temp + "<div class='d-flex gap-2 col-md-12 nopadding'>";
            }
            temp = temp + "<div class=\"d-flex input-with-addons\" style='display: inline-flex; align-items: baseline;'>";
            if ((getValeur().split("---")).Length > 1)
            {
                temp = temp + "<input data-type='String' name='" + getNom() + "libelle' type='" + getType() + "' class='" + getCss() + "' id='" + getNom() + "libelle' value='" + getValeur().split("---")[1] + "' " + getAutre() + " oninput=\"if(this.value !== '') { synchro(this,checkbox" + nb + ".id) }\">";
                temp = temp + "<input data-type='String' type='hidden' value='" + getValeur().split("---")[0] + "' name='" + getNom() + "' id='" + getNom() + "' " + getAutreHidden() + ">";
            }
            else
            {
                temp = temp + "<input data-type='String' name='" + getNom() + "libelle' type='" + getType() + "' class='" + getCss() + "' id='" + getNom() + "libelle' value='" + getValeurLibelle() + "' " + getAutre() + " oninput=\"if(this.value !== '') { synchro(this,checkbox" + nb + ".id) }\">";
                temp = temp + "<input data-type='String' type='hidden' value='" + getValeur() + "' name='" + getNom() + "' id='" + getNom() + "' " + getAutreHidden() + ">";
            }
            temp = temp + "<button type='button' class='btn btn-secondary btn-small' id='" + getNom() + "searchBtn'><i class=\"material-symbols-rounded\">search</i></button>";
            temp = temp + "</div>";
            if (this.pageAppelInsert != null)
            {
                temp = temp + getHtmlPageAppelInsert();
                temp = temp + "</div>";
            }
            return temp;
        }

        public virtual string getInputHiddenAutoCompleteAutoCheck(int i)
        {
            string temp = "";
            temp = temp + "<div class=\"d-flex input-with-addons\" style='display: inline-flex; align-items: center;'>";
            temp = temp + "<input data-type='String' name='" + getNom() + "libelle' type='" + getType() + "' class='" + getCss() + "' id='" + getNom() + "libelle' value='" + getValeurLibelle() + "' ' " + getAutre() + "' onchange='synchro(this,checkbox" + i + ".id)'>";
            temp = temp + "<input data-type='String' type='hidden' value='" + getValeur() + "' name='" + getNom() + "' id='" + getNom() + "'>";
            temp = temp + "<button type='button' class='btn btn-secondary btn-small' id='" + getNom() + "searchBtn'><i class=\"material-symbols-rounded\">search</i></button>";
            temp = temp + "</div>";
            return temp;
        }

        public virtual void makeInputPopup()
        {
            string temp = "";
            string[] val = getNom().split("_");
            if (val.Length > 1 && Utilitaire.checkNumber(val[1]))
            {
                temp = "<input name=" + val[0] + "libelle_" + val[1] + " type=" + getType() + " class=" + getCss() + "  id=" + val[0] + "libelle_" + val[1] + " value='" + getValeurLibelle() + "' " + getAutre() + ">";
                temp = temp + "<input type='hidden' value='" + getValeur() + "' name='" + getNom() + "' id='" + getNom() + "'>";
            }
            else
            {
                temp = "<input name=" + getNom() + "libelle type=" + getType() + " class=" + getCss() + "  id=" + getNom() + "libelle value='" + getValeurLibelle() + "' " + getAutre() + ">";
                temp = temp + "<input type='hidden' value='" + getValeur() + "' name='" + getNom() + "' id='" + getNom() + "'>";
            }
            setHtml(temp);
            setHtmlInsert(temp);
        }

        public virtual void setHtmlTableauInsert(string htmlTableauInsert)
        {
            this.htmlTableauInsert = htmlTableauInsert;
        }

        public virtual string getHtmlTableauInsert(int i)
        {
            this.htmlTableauInsert = null;
            makeHtmlInsertTableau(i);
            if (this.htmlTableauInsert == null || this.htmlTableauInsert.compareToIgnoreCase("") == 0)
            {
                this.htmlTableauInsert = getHtmlTableau(i);
            }
            return this.htmlTableauInsert;
        }

        public virtual void setVisible(bool visible)
        {
            this.visible = visible;
        }

        public static void setVisible(Champ[] tChamp, bool visible)
        {
            foreach (Champ c in tChamp)
            {
                c.setVisible(visible);
            }
        }

        public virtual bool getVisible()
        {
            return this.visible;
        }

        public virtual void setAutocomplete(string affiche, string valeur, ClassMAPTable classMapTable, UserEJB u, Connection c)
        {
            int indice = 0;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    indice = 1;
                }
                this.autoComplete = true;
                object[] liste = CGenUtil.rechercher(classMapTable, null, null, c, "");
                Type clazz = JClass.forName(classMapTable.getClassName());
                StringBuilder sbA = new StringBuilder();
                sbA = new StringBuilder();
                sbA.append("get")
                    .append(affiche.substring(0, 1).toUpperCase())
                    .append(affiche.substring(1));
                string getterAffiche = sbA.toString();
                StringBuilder sbV = new StringBuilder();
                sbV = new StringBuilder();
                sbV.append("get")
                    .append(valeur.substring(0, 1).toUpperCase())
                    .append(valeur.substring(1));
                string getterValeur = sbV.toString();
                string jsons = "[{";
                for (int i = 0; i < liste.Length; i++)
                {
                    MethodInfo getter = JClass.getMethod(clazz, getterAffiche);
                    MethodInfo getter2 = JClass.getMethod(clazz, getterValeur);
                    jsons = jsons + "value : '" + JString.valueOf(getter.invoke(liste[i], new object[0])) + "',";
                    jsons = jsons + "label:'" + JString.valueOf(getter.invoke(liste[i], new object[0])) + "',";
                    jsons = jsons + "id:'" + JString.valueOf(getter2.invoke(liste[i], new object[0])) + "'";
                    if (i < liste.Length - 1)
                    {
                        jsons = jsons + "},{ ";
                    }
                }
                jsons = jsons + "}]";
                u.getMapAutoComplete().put(getNom(), jsons);
                Console.WriteLine(jsons);
                Console.WriteLine(JString.valueOf(isAutoComplete()));
                if (indice == 1) c.commit();
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                throw;
            }
            finally
            {
                if (indice == 1 && c != null) c.close();
            }
        }

        public virtual bool isAutoComplete()
        {
            return this.autoComplete;
        }

        public virtual void setAutoComplete(bool autoComplete)
        {
            this.autoComplete = autoComplete;
        }

        public virtual string getChampReturn(int indexe)
        {
            string champ = "";
            string[] tchampReturn = Utilitaire.split(this.champReturn, ";");
            for (int i = 0; i < tchampReturn.Length; i++)
            {
                string[] champRet = tchampReturn[i].split("_");
                if (champRet.Length > 1 && Utilitaire.checkNumber(champRet[1]))
                {
                    champ = champ + tchampReturn[i];
                }
                else
                {
                    champ = champ + tchampReturn[i] + "_" + indexe;
                }
                if (i != tchampReturn.Length - 1)
                    champ = champ + ";";
            }
            return champ;
        }

        public virtual void makeHtmlInsertTableau(int indice) { }

        public virtual string getHtmlTableauInsert(int i, string valeur)
        {
            this.htmlTableauInsert = null;
            makeHtmlInsertTableau(i, valeur);
            if (this.htmlTableauInsert == null || this.htmlTableauInsert.compareToIgnoreCase("") == 0)
            {
                this.htmlTableauInsert = getHtmlTableau(i, valeur);
            }
            return this.htmlTableauInsert;
        }

        public virtual void makeHtmlInsertTableau(int indice, string valeur) { }

        public virtual string getHtmlTableau(int i, string valeur)
        {
            makeHtmlTableau(i, valeur);
            return this.htmlTableau;
        }

        public virtual void makeHtmlTableau(int i, string valeur)
        {
            string temp = "";
            setValeur(valeur);
            if (this.type.compareTo(constante.ConstanteAffichage.textarea) == 0)
            {
                temp = "<textarea name='" + getNom() + "_" + i + "' class='" + getCss() + "' id='" + getNom() + "_" + i + "' style='resize: none;'>" + getValeur() + "</textarea>";
            }
            else if (this.typeData.compareTo(constante.ConstanteAffichage.typeDaty) == 0)
            {
                if (getIsDateHeure())
                {
                    temp = "<input name=" + getNom() + "_" + i + " type='datetime-local' class='" + getCss() + "'  id=" + getNom() + "_" + i + " value='" + getValeur() + "' " + getAutre() + ">";
                }
                else
                {
                    temp = "<input name=" + getNom() + "_" + i + " type=" + getType() + " class='" + getCss() + " datepicker'  id=" + getNom() + "_" + i + " value='" + getValeur() + "' " + getAutre() + ">";
                }
            }
            else if (!isPhoto())
            {
                temp = "<input name=" + getNom() + "_" + i + " type=" + getType() + " class=" + getCss() + "  id=" + getNom() + "_" + i + " value='" + getValeur() + "' " + getAutre() + ">";
            }
            else
            {
                temp = "<input name=" + getNom() + "_" + i + " type=\"file\" class=" + getCss() + " id=" + getNom() + "_" + i + " " + getAutre() + " data-text=\"Sélectionnez votre fichier\">";
                if (!getValeur().isEmpty())
                {
                    temp = temp + "<input type=\"hidden\" value=\"" + getValeur() + "\" name=\"" + getNom() + "_" + i + "2\">";
                }
            }
            setHtmlTableau(temp);
        }

        public virtual void setPageAppelIndice(string pageAppel, int i)
        {
            this.pageAppel = pageAppel;
            string[] tGetNom = getNom().split("_");
            if (tGetNom.Length > 0)
            {
                this.champReturn = getNom() + ";" + tGetNom[0] + "libelle_" + tGetNom[1];
            }
        }

        public virtual void setAutocomplete(string affiche, string valeur, string nomTable, string aWhere)
        {
            this.ac_affiche = affiche;
            this.ac_valeur = valeur;
            this.ac_nomTable = nomTable;
            this.autocomplete = true;
            this.ac_aWhere = aWhere;
        }

        public virtual void transformToStringAc()
        {
            string jsons = "";
            if (getTab_ac() != null && (getTab_ac()).Length > 0)
            {
                jsons = jsons + "[";
                for (int i = 0; i < (getTab_ac()).Length; i++)
                {
                    if (getTab_ac()[i].getAffiche() != null)
                    {
                        jsons = jsons + "\"" + JString.valueOf(getTab_ac()[i].getAffiche()).replace("'", " ").replace("\"", " ") + " :: " + JString.valueOf(getTab_ac()[i].getValeur() ?? throw new NullReferenceException()).replace("'", " ").replace("\"", " ") + "\"";
                        if (i < (getTab_ac()).Length - 1)
                        {
                            jsons = jsons + ", ";
                        }
                    }
                }
                jsons = jsons + "]";
                setValeur_ac(jsons);
            }
        }

        public static void setPageAppel(Champ[] tChamp, string pageAppel, string champReturn, bool isautocomplete)
        {
            foreach (Champ c in tChamp)
            {
                c.pageAppel = pageAppel;
                c.champReturn = champReturn;
            }
        }

        public virtual string getAutocompleteDynamiqueJs()
        {
            if (isAutocompleteDynamique())
            {
                string nomlib = getNom() + "libelle";
                string nomlibNext = Utilitaire.incrementLastNumber(getNom()) + "libelle";
                string nom = getNom();
                string acAffiche = getAutocompleteDisplayColumn();
                string acValeur = getAc_valeur();
                string apresW = getAc_aWhere();
                string[] maps = getChampRetourMapping().split(";");
                string rep = "if (!document.getElementById('moteur-autocomplete-style')) {\n    const style = document.createElement('style');\n    style.id = 'moteur-autocomplete-style';\n    style.textContent = `\n      .ui-autocomplete {\n        max-height: 25em !important;\n        overflow-y: auto !important;\n        overflow-x: hidden !important;\n        z-index: 999999 !important;\n      }\n    `;\n    document.head.appendChild(style);\n  }\n$(function() {\n    var autocompleteTriggered = false;\n    $(\"#" + nomlib + "\").autocomplete({\n        source: function(request, response) {\n            if (autocompleteTriggered) {\n";
                if (!isPropre()) rep = rep + " fetchAutocomplete(request, response, \"" + JString.valueOf(acAffiche) + "\", \"" + JString.valueOf(acValeur) + "\", \"" + JString.valueOf(acAffiche) + "\", \"" + JString.valueOf(getAc_nomTable()) + "\", \"" + JString.valueOf(getAc_classeMapping()) + "\", \"" + JString.valueOf(isUseMotCle()) + "\", \"" + JString.valueOf(getChampRetour()) + "\", \"" + JString.valueOf(apresW) + "\");\n            }\n";
                if (isPropre()) rep = rep + " fetchAutocomplete(request, response, \"" + JString.valueOf(acAffiche) + "\", \"" + JString.valueOf(acValeur) + "\", \"" + JString.valueOf(acAffiche) + "\", \"" + JString.valueOf(getAc_nomTable()) + "\", \"" + JString.valueOf(getAc_classeMapping()) + "\", \"" + JString.valueOf(isUseMotCle()) + "\", \"" + JString.valueOf(getChampRetour()) + "\", \"" + JString.valueOf(apresW) + "\", \"" + JString.valueOf(isPropre()) + "\");\n            }\n";
                rep = rep + "        },\n        open: function() {\n             var wrapper = $(this).closest('.d-flex.input-with-addons');\n             var width = wrapper.length ? wrapper.outerWidth() : $(this).outerWidth();\n             $(this).autocomplete('widget').width(width);\n        },\n        select: function(event, ui) {\n            $(\"#" + nomlib + "\").val(ui.item.label);\n            $(\"#" + nom + "\").val(ui.item.value);\n            var champsDependant = [" + string.Join(",", this.champRetourMapping.split(";").Select(v => "'" + v + "'")) + "            ];\n            if (ui.item.retour) {\n                var valeurs = ui.item.retour.split(';');\n                for (let i = 0; i < champsDependant.length; i++) {\n                    var champId = champsDependant[i];\n                    if ($('#' + champId).length) {\n                        $('#' + champId).val(valeurs[i]);\n                    }\n                }\n            }\n            setTimeout(function(){\n                $(\"#" + nom + "\").trigger('change');\n            }, 100);\n            autocompleteTriggered = false;\n            $(\"#" + nomlibNext + "\").focus();\n            return false;\n        }\n    }).autocomplete('disable');\n    $(\"#" + nomlib + "\").keydown(function(event) {\n        if (event.key === 'Tab') {\n            event.preventDefault();\n            var cursorPos = this.selectionStart;\n            autocompleteTriggered = true;\n            $(this).autocomplete('enable').autocomplete('search', $(this).val());\n            var el = this;\n            el.focus();\n            el.setSelectionRange(cursorPos, cursorPos);\n        }\n    });\n    $(\"#" + nomlib + "\").on('input', function() {\n        $(\"#" + nom + "\").val('');\n        autocompleteTriggered = false;\n        $(this).autocomplete('disable');\n    });\n    $(\"#" + getNom() + "searchBtn\").click(function() {\n        autocompleteTriggered = true;\n        $(\"#" + nomlib + "\").autocomplete('enable').autocomplete('search', $(\"#" + nomlib + "\").val());\n    });\n});\n";
                return rep;
            }
            return "";
        }

        public static string toEditor(string[] ids)
        {
            StringBuilder script = new StringBuilder();
            script.append("<script>\n");
            foreach (string id in ids)
            {
                script.append("makeRichEditor(\"").append(id).append("\");\n");
            }
            script.append("</script>\n");
            return script.toString();
        }

        public static string toEditorFull(string[] ids)
        {
            StringBuilder script = new StringBuilder();
            script.append("<script>\n");
            script.append("function makeRichEditor(id) {\n")
                .append("    const original = document.getElementById(id);\n")
                .append("    if (!original) return;\n")
                .append("    if (original.contentEditable === 'true') return;\n")
                .append("    const initialValue = original.value || '';\n")
                .append("    if (!document.getElementById('rich-editor-style')) {\n")
                .append("        const link = document.createElement('link');\n")
                .append("        link.rel = 'stylesheet';\n")
                .append("        link.href = 'https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css';\n")
                .append("        document.head.appendChild(link);\n")
                .append("        const style = document.createElement('style');\n")
                .append("        style.id = 'rich-editor-style';\n")
                .append("        style.textContent = `\n")
                .append("            .toolbar { background:#f8f8f8; padding:5px; border:1px solid #ccc; display:flex; flex-wrap:wrap; gap:5px; align-items:center; margin-bottom:5px;border-radius:4px; }\n")
                .append("            .toolbar button, .toolbar select { padding:5px 8px; border:1px solid #aaa; border-radius:5px; background:white; cursor:pointer; }\n")
                .append("            .toolbar button:hover { background:#eee; }\n")
                .append("            .color-palette { display:flex; gap:3px; margin-left:5px; }\n")
                .append("            .color { width:18px; height:18px; border:1px solid #ccc; border-radius:3px; cursor:pointer; }\n")
                .append("            .color:hover { border:2px solid #000; }\n")
                .append("            .rich-editor { min-height:72px; border:1px solid #ccc; padding:8px; margin-top:5px; outline:none; overflow:auto; resize:both;border-radius:4px; }\n")
                .append("            .rich-editor:empty:before { content:attr(data-placeholder); color:#888; }\n")
                .append("            .rich-editor-wrapper { display:block; min-width:291px;width:100%;}\n")
                .append("            table { border-collapse:collapse; margin:5px 0; }\n")
                .append("            td, th { border:1px solid #999; padding:5px; }\n")
                .append("        `;\n")
                .append("        document.head.appendChild(style);\n")
                .append("    }\n")
                .append("    const wrapper = document.createElement('div');\n")
                .append("    wrapper.className = 'rich-editor-wrapper';\n")
                .append("    const toolbar = document.createElement('div');\n")
                .append("    toolbar.className = 'toolbar';\n")
                .append("    toolbar.innerHTML = `\n")
                .append("        <button type='button' onclick=\"exec('bold')\" title='Gras'><i class='fas fa-bold'></i></button>\n")
                .append("        <button type='button' onclick=\"exec('italic')\" title='Italique'><i class='fas fa-italic'></i></button>\n")
                .append("        <button type='button' onclick=\"exec('underline')\" title='Souligné'><i class='fas fa-underline'></i></button>\n")
                .append("        <button type='button' onclick=\"exec('insertUnorderedList')\" title='Liste à puces'><i class='fas fa-list-ul'></i></button>\n")
                .append("        <button type='button' onclick=\"exec('insertOrderedList')\" title='Liste numérotée'><i class='fas fa-list-ol'></i></button>\n")
                .append("        <button type='button' onclick=\"indent()\" title='Indenter'><i class='fas fa-indent'></i></button>\n")
                .append("        <button type='button' onclick=\"outdent()\" title='Désindenter'><i class='fas fa-outdent'></i></button>\n")
                .append("        <button type='button' onclick=\"insertTable()\" title='Insérer tableau'><i class='fas fa-table'></i></button>\n")
                .append("        <div class='color-palette'>\n")
                .append("            <i class='fas fa-palette' style='margin-right:5px;color:#666;'></i>\n")
                .append("            <div class='color' style='background:#000000' onclick=\"applyColor('#000000')\" title='Noir'></div>\n")
                .append("            <div class='color' style='background:#ff0000' onclick=\"applyColor('#ff0000')\" title='Rouge'></div>\n")
                .append("            <div class='color' style='background:#00aa00' onclick=\"applyColor('#00aa00')\" title='Vert'></div>\n")
                .append("            <div class='color' style='background:#0000ff' onclick=\"applyColor('#0000ff')\" title='Bleu'></div>\n")
                .append("            <div class='color' style='background:#ffa500' onclick=\"applyColor('#ffa500')\" title='Orange'></div>\n")
                .append("            <div class='color' style='background:#800080' onclick=\"applyColor('#800080')\" title='Violet'></div>\n")
                .append("        </div>\n")
                .append("        <select onchange=\"exec('fontSize', this.value)\">\n")
                .append("            <option value='2'>Texte</option>\n")
                .append("            <option value='3' selected>Moyen</option>\n")
                .append("            <option value='5'>Grand</option>\n")
                .append("        </select>\n")
                .append("    `;\n")
                .append("    const editor = document.createElement('div');\n")
                .append("    editor.className = 'rich-editor';\n")
                .append("    editor.contentEditable = true;\n")
                .append("    editor.id = id + '_editor';\n")
                .append("    editor.dataset.placeholder = '';\n")
                .append("    editor.innerHTML = initialValue;\n")
                .append("    const hidden = original;\n")
                .append("    hidden.style.display = 'none';\n")
                .append("    hidden.parentNode.insertBefore(wrapper, hidden);\n")
                .append("    wrapper.appendChild(toolbar);\n")
                .append("    wrapper.appendChild(editor);\n")
                .append("    function syncHidden() {\n")
                .append("        hidden.value = editor.innerHTML;\n")
                .append("        if (hidden.oninput && typeof hidden.oninput === 'function') {\n")
                .append("            hidden.oninput();\n")
                .append("        }\n")
                .append("        const event = new Event('input', { bubbles: true });\n")
                .append("        hidden.dispatchEvent(event);\n")
                .append("    }\n")
                .append("    editor.addEventListener('input', syncHidden);\n")
                .append("    editor.addEventListener('DOMSubtreeModified', syncHidden);\n")
                .append("    const form = editor.closest('form');\n")
                .append("    if (form) form.addEventListener('submit', syncHidden);\n")
                .append("    editor.addEventListener('keydown', function(e) {\n")
                .append("        if (e.key === 'Enter') {\n")
                .append("            const sel = window.getSelection();\n")
                .append("            if (!sel.rangeCount) return;\n")
                .append("            const range = sel.getRangeAt(0);\n")
                .append("            let listItem = range.startContainer;\n")
                .append("            while (listItem && listItem !== editor) {\n")
                .append("                if (listItem.nodeName === 'LI') break;\n")
                .append("                listItem = listItem.parentNode;\n")
                .append("            }\n")
                .append("            if (listItem && listItem.nodeName === 'LI') {\n")
                .append("                e.preventDefault();\n")
                .append("                const isEmpty = listItem.textContent.trim() === '';\n")
                .append("                if (isEmpty) {\n")
                .append("                    const parentList = listItem.parentNode;\n")
                .append("                    const grandParentLi = parentList.parentNode;\n")
                .append("                    if (grandParentLi && grandParentLi.nodeName === 'LI') {\n")
                .append("                        const newLi = document.createElement('li');\n")
                .append("                        newLi.innerHTML = '<br>';\n")
                .append("                        grandParentLi.parentNode.insertBefore(newLi, grandParentLi.nextSibling);\n")
                .append("                        listItem.remove();\n")
                .append("                        range.setStart(newLi, 0);\n")
                .append("                        range.collapse(true);\n")
                .append("                        sel.removeAllRanges();\n")
                .append("                        sel.addRange(range);\n")
                .append("                    } else {\n")
                .append("                        document.execCommand('outdent');\n")
                .append("                        const br = document.createElement('br');\n")
                .append("                        range.insertNode(br);\n")
                .append("                        range.setStartAfter(br);\n")
                .append("                        range.collapse(true);\n")
                .append("                        sel.removeAllRanges();\n")
                .append("                        sel.addRange(range);\n")
                .append("                    }\n")
                .append("                } else {\n")
                .append("                    const newLi = document.createElement('li');\n")
                .append("                    newLi.innerHTML = '<br>';\n")
                .append("                    const nestedList = listItem.querySelector('ul, ol');\n")
                .append("                    if (nestedList) {\n")
                .append("                        nestedList.insertBefore(newLi, nestedList.firstChild);\n")
                .append("                    } else {\n")
                .append("                        listItem.parentNode.insertBefore(newLi, listItem.nextSibling);\n")
                .append("                    }\n")
                .append("                    range.setStart(newLi, 0);\n")
                .append("                    range.collapse(true);\n")
                .append("                    sel.removeAllRanges();\n")
                .append("                    sel.addRange(range);\n")
                .append("                }\n")
                .append("            } else {\n")
                .append("                e.preventDefault();\n")
                .append("                const br = document.createElement('br');\n")
                .append("                range.insertNode(br);\n")
                .append("                range.setStartAfter(br);\n")
                .append("                range.setEndAfter(br);\n")
                .append("                sel.removeAllRanges();\n")
                .append("                sel.addRange(range);\n")
                .append("            }\n")
                .append("        }\n")
                .append("        if (e.key === 'Tab') {\n")
                .append("            e.preventDefault();\n")
                .append("            if(e.shiftKey) outdent(); else indent();\n")
                .append("        }\n")
                .append("    });\n")
                .append("    window.applyColor = function(color) {\n")
                .append("        try { document.execCommand('styleWithCSS', false, true); } catch(e){}\n")
                .append("        const sel = window.getSelection();\n")
                .append("        if (sel.rangeCount && sel.getRangeAt) {\n")
                .append("            sel.removeAllRanges();\n")
                .append("            sel.addRange(sel.getRangeAt(0));\n")
                .append("        }\n")
                .append("        editor.focus();\n")
                .append("        document.execCommand('foreColor', false, color);\n")
                .append("    };\n")
                .append("}\n\n")
                .append("function exec(cmd, value=null){ document.execCommand(cmd,false,value); }\n")
                .append("function indent(){ document.execCommand('indent'); }\n")
                .append("function outdent(){ document.execCommand('outdent'); }\n")
                .append("function insertTable(rows=2,cols=2){\n")
                .append("    let table='<table>'; for(let r=0;r<rows;r++){ table+='<tr>'; for(let c=0;c<cols;c++) table+='<td> </td>'; table+='</tr>'; } table+='</table>';\n")
                .append("    document.execCommand('insertHTML', false, table);\n")
                .append("}\n");
            foreach (string id in ids)
            {
                script.append("makeRichEditor('").append(id).append("');\n");
            }
            script.append("</script>\n");
            return script.toString();
        }

        public static string richEditorScript(string[] ids)
        {
            if (ids == null || ids.Length == 0) return "";
            StringBuilder sb = new StringBuilder();
            sb.append("<script>\n");
            sb.append("function exec(cmd, value=null){ document.execCommand(cmd,false,value); }\n");
            sb.append("function indent(){ document.execCommand('indent'); }\n");
            sb.append("function outdent(){ document.execCommand('outdent'); }\n");
            sb.append("function insertTable(rows=2,cols=2){\n")
                .append("  let table='<table style=\"border-collapse:collapse;width:100%\">';\n")
                .append("  for(let r=0;r<rows;r++){ table+='<tr>'; for(let c=0;c<cols;c++) table+='<td style=\"border:1px solid #999;padding:5px;\"> </td>'; table+='</tr>'; }\n")
                .append("  table+='</table>'; document.execCommand('insertHTML', false, table);\n")
                .append("}\n");
            sb.append("window.savedSelection=null;\n");
            sb.append("window.saveSelection=function(){\n")
                .append("  const sel=window.getSelection();\n")
                .append("  if(sel.rangeCount>0){\n")
                .append("    window.savedSelection=sel.getRangeAt(0);\n")
                .append("  }\n")
                .append("};\n");
            sb.append("window.restoreSelection=function(){\n")
                .append("  const sel=window.getSelection();\n")
                .append("  if(window.savedSelection){\n")
                .append("    sel.removeAllRanges();\n")
                .append("    sel.addRange(window.savedSelection);\n")
                .append("  }\n")
                .append("};\n");
            sb.append("window.applyColor=function(color){\n")
                .append("  window.restoreSelection();\n")
                .append("  try{ document.execCommand('styleWithCSS', false, true); }catch(e){}\n")
                .append("  document.execCommand('foreColor', false, color);\n")
                .append("};\n");
            sb.append("function findNextFocusableElement(currentElement){\n")
                .append("  const focusableSelector='input:not([disabled]):not([type=\"hidden\"]),select:not([disabled]),textarea:not([disabled]),button:not([disabled]),[tabindex]:not([tabindex=\"-1\"]):not([disabled]),[contenteditable=true]';\n")
                .append("  const focusableElements=Array.from(document.querySelectorAll(focusableSelector));\n")
                .append("  const currentIndex=focusableElements.indexOf(currentElement);\n")
                .append("  return focusableElements[currentIndex+1]||null;\n")
                .append("}\n");
            sb.append("function handleListEnter(editor){\n")
                .append("  const sel=window.getSelection();\n")
                .append("  if(!sel.rangeCount) return false;\n")
                .append("  const range=sel.getRangeAt(0);\n")
                .append("  let currentElement=range.startContainer;\n")
                .append("  if(currentElement.nodeType===Node.TEXT_NODE) currentElement=currentElement.parentNode;\n")
                .append("  let listItem=currentElement;\n")
                .append("  while(listItem && listItem!==editor){\n")
                .append("    if(listItem.nodeName==='LI') break;\n")
                .append("    listItem=listItem.parentNode;\n")
                .append("  }\n")
                .append("  if(!listItem || listItem.nodeName!=='LI') return false;\n")
                .append("  const parentList=listItem.parentNode;\n")
                .append("  const isOrderedList=parentList.nodeName==='OL';\n")
                .append("  const isEmpty=listItem.textContent.trim()==='';\n")
                .append("  if(isEmpty){\n")
                .append("    document.execCommand('outdent');\n")
                .append("    const br=document.createElement('br');\n")
                .append("    range.insertNode(br);\n")
                .append("    range.setStartAfter(br);\n")
                .append("    range.collapse(true);\n")
                .append("    sel.removeAllRanges();\n")
                .append("    sel.addRange(range);\n")
                .append("  } else {\n")
                .append("    const newLi=document.createElement('li');\n")
                .append("    newLi.innerHTML='<br>';\n")
                .append("    listItem.parentNode.insertBefore(newLi,listItem.nextSibling);\n")
                .append("    range.setStart(newLi,0);\n")
                .append("    range.collapse(true);\n")
                .append("    sel.removeAllRanges();\n")
                .append("    sel.addRange(range);\n")
                .append("  }\n")
                .append("  return true;\n")
                .append("}\n");
            sb.append("function makeRichEditor(hiddenId){\n")
                .append(" const hidden=document.getElementById(hiddenId);\n")
                .append(" if(!hidden) return;\n")
                .append(" const editorId=hiddenId+'_editor'; if(document.getElementById(editorId)) return;\n")
                .append(" if(!document.getElementById('rich-editor-style')){\n")
                .append("  const link=document.createElement('link'); link.rel='stylesheet'; link.href='https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css'; document.head.appendChild(link);\n")
                .append("  const style=document.createElement('style'); style.id='rich-editor-style'; style.textContent=`\n")
                .append("  .toolbar{background:#f8f8f8;padding:5px;border:1px solid #ccc;display:flex;flex-wrap:wrap;gap:5px;align-items:center;margin-bottom:5px;}\n")
                .append("  .toolbar button,.toolbar select{padding:5px 8px;border:1px solid #aaa;border-radius:5px;background:white;cursor:pointer;}\n")
                .append("  .toolbar button:hover{background:#eee;}\n")
                .append("  .color-palette{display:flex;gap:3px;margin-left:5px;align-items:center;}\n")
                .append("  .color{width:18px;height:18px;border:1px solid #ccc;border-radius:3px;cursor:pointer;}\n")
                .append("  .color:hover{border:2px solid #000;}\n")
                .append("  .rich-editor{min-height:200px;border:1px solid #ccc;padding:8px;margin-top:5px;outline:none;overflow:auto;resize:vertical;background:white;}\n")
                .append("  .rich-editor:empty:before{content:attr(data-placeholder);color:#888;}\n")
                .append("  table{border-collapse:collapse;margin:5px 0;} td,th{border:1px solid #999;padding:5px;}`;\n")
                .append("  document.head.appendChild(style);\n")
                .append(" }\n")
                .append(" const toolbar=document.createElement('div'); toolbar.className='toolbar';\n")
                .append(" toolbar.innerHTML=`\n")
                .append("  <button type='button' onclick=\"exec('bold')\" title='Gras'><i class='fas fa-bold'></i></button>\n")
                .append("  <button type='button' onclick=\"exec('italic')\" title='Italique'><i class='fas fa-italic'></i></button>\n")
                .append("  <button type='button' onclick=\"exec('underline')\" title='Souligné'><i class='fas fa-underline'></i></button>\n")
                .append("  <button type='button' onclick=\"exec('insertUnorderedList')\" title='Liste à puces'><i class='fas fa-list-ul'></i></button>\n")
                .append("  <button type='button' onclick=\"exec('insertOrderedList')\" title='Liste numérotée'><i class='fas fa-list-ol'></i></button>\n")
                .append("  <button type='button' onclick=\"indent()\" title='Indenter'><i class='fas fa-indent'></i></button>\n")
                .append("  <button type='button' onclick=\"outdent()\" title='Désindenter'><i class='fas fa-outdent'></i></button>\n")
                .append("  <button type='button' onclick=\"insertTable()\" title='Insérer tableau'><i class='fas fa-table'></i></button>\n")
                .append("  <button type='button' onclick=\"exec('insertLineBreak')\" title='Aller à la ligne'><i class='fas fa-level-down-alt'></i></button>\n")
                .append("  <div class='color-palette'>\n")
                .append("    <i class='fas fa-palette' style='margin-right:5px;color:#666;'></i>\n")
                .append("    <div class='color' style='background:#000000' onclick=\"applyColor('#000000')\" title='Noir'></div>\n")
                .append("    <div class='color' style='background:#ff0000' onclick=\"applyColor('#ff0000')\" title='Rouge'></div>\n")
                .append("    <div class='color' style='background:#00aa00' onclick=\"applyColor('#00aa00')\" title='Vert'></div>\n")
                .append("    <div class='color' style='background:#0000ff' onclick=\"applyColor('#0000ff')\" title='Bleu'></div>\n")
                .append("    <div class='color' style='background:#ffa500' onclick=\"applyColor('#ffa500')\" title='Orange'></div>\n")
                .append("    <div class='color' style='background:#800080' onclick=\"applyColor('#800080')\" title='Violet'></div>\n")
                .append("  </div>\n")
                .append("  <select onchange=\"exec('fontSize', this.value)\">\n")
                .append("    <option value='2'>Texte</option>\n")
                .append("    <option value='3' selected>Moyen</option>\n")
                .append("    <option value='5'>Grand</option>\n")
                .append("  </select>`;\n")
                .append(" const editor=document.createElement('div'); editor.className='rich-editor'; editor.contentEditable=true; editor.id=editorId; editor.dataset.placeholder=hidden.getAttribute('data-placeholder')||'Ecris ici...';\n")
                .append(" editor.innerHTML=hidden.value||'';\n")
                .append(" hidden.style.display='none'; hidden.parentNode.insertBefore(toolbar,hidden); hidden.parentNode.insertBefore(editor,hidden);\n")
                .append(" function syncHidden(){ hidden.value=editor.innerHTML; hidden.dispatchEvent(new Event('input',{bubbles:true})); }\n")
                .append(" editor.addEventListener('input',syncHidden);\n")
                .append(" editor.addEventListener('DOMSubtreeModified',syncHidden);\n")
                .append(" editor.addEventListener('mouseup',saveSelection);\n")
                .append(" editor.addEventListener('keyup',saveSelection);\n")
                .append(" editor.addEventListener('focus',saveSelection);\n")
                .append(" editor.addEventListener('keydown',function(e){\n")
                .append("   if(e.key==='Enter'){\n")
                .append("     e.preventDefault();\n")
                .append("     if(!handleListEnter(editor)){\n")
                .append("       document.execCommand('insertHTML',false,'<div><br></div>');\n")
                .append("     }\n")
                .append("   }\n")
                .append("   else if(e.key==='Tab'){\n")
                .append("     e.preventDefault();\n")
                .append("     if(e.shiftKey){\n")
                .append("       document.execCommand('outdent');\n")
                .append("     } else {\n")
                .append("       const nextElement=findNextFocusableElement(editor);\n")
                .append("       if(nextElement){\n")
                .append("         nextElement.focus();\n")
                .append("       } else {\n")
                .append("         document.execCommand('indent');\n")
                .append("       }\n")
                .append("     }\n")
                .append("   }\n")
                .append(" });\n")
                .append(" editor.addEventListener('paste',function(e){ e.preventDefault(); const text=(e.clipboardData||window.clipboardData).getData('text/plain'); document.execCommand('insertText',false,text); });\n")
                .append(" const form=editor.closest('form'); if(form) form.addEventListener('submit',syncHidden);\n")
                .append("}\n");
            sb.append("(function(){\n");
            foreach (string id in ids)
            {
                sb.append("  var initial=document.getElementById('initial_").append(id).append("');\n");
                sb.append("  var hidden=document.getElementById('").append(id).append("');\n");
                sb.append("  if(initial && hidden){ hidden.value=initial.innerHTML; }\n");
                sb.append("  makeRichEditor('").append(id).append("');\n");
            }
            sb.append("})();\n");
            sb.append("</script>\n");
            return sb.toString();
        }

        public virtual void setAutoCompleteDependanteValeur(string champDependante, string mapping, string nomTable, string ac_valeur, string filtre, string champRetour, string champRetourMapping)
        {
            setAutre("onBlur=\"dynamicAutocompleteDependantOne(this, '" + filtre + "', 'LIKE', '" + champDependante + "', 'null', '" + ac_valeur + "', 'null', '" + nomTable + "', '" + mapping + "', 'true', '" + champRetour + "', '" + champRetourMapping + "')\"");
        }

        public virtual void setAutoCompleteDependante(string champDependante, string mapping, string nomTable, string ac_valeur, string filtre, string champRetour, string champRetourMapping, string aWhere)
        {
            setAutre("onBlur=\"dynamicAutocompleteDependantOne(this, '" + filtre + "', 'LIKE', '" + champDependante + "', 'null', '" + ac_valeur + "', 'null', '" + nomTable + "', '" + mapping + "', 'true', '" + champRetour + "', '" + champRetourMapping + "', '" + aWhere + "')\"");
        }

        public static void setAutoCompleteDependanteValeur(Champ[] tChamp, Champ[] champDependante, string mapping, string ac_valeur, string nomTable, string filtre, string champRetour, string champRetourMapping)
        {
            int i = 0;
            foreach (Champ c in tChamp)
            {
                c.setAutoCompleteDependanteValeur(champDependante[i].getNom(), mapping, nomTable, ac_valeur, filtre, champRetour, champRetourMapping);
                i++;
            }
        }

        public static void setAutoCompleteDependante(Champ[] tChamp, Champ[] champDependante, string mapping, string ac_valeur, string nomTable, string filtre, string champRetour, string champRetourMapping, string aWhere)
        {
            int i = 0;
            foreach (Champ c in tChamp)
            {
                c.setAutoCompleteDependante(champDependante[i].getNom(), mapping, ac_valeur, nomTable, filtre, champRetour, champRetourMapping, aWhere);
                i++;
            }
        }

        public virtual void setAutoCompleteDependante(string champDependante, string mapping, string nomTable, string filtre, string champRetour, string champRetourMapping)
        {
            setAutre("onBlur=\"dynamicAutocompleteDependantOne(this, '" + filtre + "', 'LIKE', '" + champDependante + "', 'null', 'id', 'null', '" + nomTable + "', '" + mapping + "', 'true', '" + champRetour + "', '" + champRetourMapping + "')\"");
        }

        public virtual void setAutoCompleteDependante(string champDependante, string mapping, string nomTable, string filtre, string champRetour, string champRetourMapping, string aWhere)
        {
            setAutre("onBlur=\"dynamicAutocompleteDependantOne(this, '" + filtre + "', 'LIKE', '" + champDependante + "', 'null', 'id', 'null', '" + nomTable + "', '" + mapping + "', 'true', '" + champRetour + "', '" + champRetourMapping + "', '" + aWhere + "')\"");
        }

        public static void setAutoCompleteDependante(Champ[] tChamp, Champ[] champDependante, string mapping, string nomTable, string filtre, string champRetour, string champRetourMapping)
        {
            int i = 0;
            foreach (Champ c in tChamp)
            {
                c.setAutoCompleteDependante(champDependante[i].getNom(), mapping, nomTable, filtre, champRetour, champRetourMapping);
                i++;
            }
        }

        public static void setAutoCompleteDependante(Champ[] tChamp, Champ[] champDependante, string mapping, string nomTable, string filtre, string champRetour, string champRetourMapping, string aWhere)
        {
            int i = 0;
            foreach (Champ c in tChamp)
            {
                c.setAutoCompleteDependante(champDependante[i].getNom(), mapping, nomTable, filtre, champRetour, champRetourMapping, aWhere);
                i++;
            }
        }

        public Champ() { }
    }
}
