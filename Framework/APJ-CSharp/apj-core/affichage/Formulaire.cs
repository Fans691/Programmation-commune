using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using bean;
using JavaCompat;
using user;
using utilitaire;
using BeanChamp = bean.Champ;

namespace affichage
{
    public class Formulaire
    {
        private Champ[] listeChamp;
        private Champ[][] listeChampTableau;
        private string id;
        private int nbRangee = 2;
        private string html;
        private string tailleTableau = "100%";
        private string htmlNew;
        private string cssTableau = "monographe";
        private string cssClass;
        private ClassMAPTable objet;
        private Champ[] crtFormu;
        private int nbIntervalle = 0;
        private string htmlTri;
        private string htmlButton;
        private string htmlInsert;
        private string htmlAutoComplete;
        private Champ[] champGroupe;
        private Champ[] champTableauAff;
        private string htmlGroupe;
        private string htmlTableauAff;
        private string htmlTableauAffNew;
        private string htmlTableauInsert;
        private int nbLigne = 0;
        internal string recapcheck = "";
        public string lang = "fr";
        internal bool estFille = false;
        internal string[] colOrdre = null;
        private ClassMAPTable[] dataFille;
        private AnalyseLien[] liens;
        private string currentEtat;
        private string[] etatAff;
        private string[] etatVal;
        internal string classeFille;
        internal string pageActuelle;
        internal bool checkAuto;
        internal int nbrCheck = 0;
        internal string checkBoxName = "ids";
        internal HttpServletRequest reqqq;
        internal bool groupee = false;
        private string titre = "Saisie";
        internal int nbColonne = 2;
        internal int nbChemin = 0;
        internal Dictionary<string, string> valeurs = new Dictionary<string, string>();
        private Dictionary<string, string[]> rubrique;
        internal string anotherButton = "";
        private string htmlChampCacheSupplementaire = "";
        internal string[] ordre;
        private string apres;
        private string rajoutLien;

        public virtual bool isGroupee()
        {
            return this.groupee;
        }

        public virtual void setGroupee(bool groupee)
        {
            this.groupee = groupee;
        }

        public virtual HttpServletRequest getReqqq()
        {
            return this.reqqq;
        }

        public virtual void setReqqq(HttpServletRequest reqqq)
        {
            this.reqqq = reqqq;
        }

        public virtual string getHtmlChampCacheSupplementaire()
        {
            return this.htmlChampCacheSupplementaire;
        }

        public virtual void setHtmlChampCacheSupplementaire(string htmlChampCacheSupplementaire)
        {
            this.htmlChampCacheSupplementaire = (htmlChampCacheSupplementaire == null) ? "" : htmlChampCacheSupplementaire;
        }

        public virtual string getAnotherButton()
        {
            return this.anotherButton;
        }

        public virtual void setAnotherButton(string anotherButton)
        {
            this.anotherButton = anotherButton;
        }

        public virtual Dictionary<string, string> getValeurs()
        {
            return this.valeurs;
        }

        public virtual void setValeurs(Dictionary<string, string> valeurs)
        {
            this.valeurs = valeurs;
        }

        public virtual string getNomChampUnic(string libelle)
        {
            if (libelle == null)
            {
                return null;
            }
            string trouve = null;
            for (int i = 0; i < (getListeChamp()).Length; i++)
            {
                Champ c = getListeChamp()[i];
                if (c.getLibelleAfficheAnnotation() != null && c
                    .getLibelleAfficheAnnotation().Equals(libelle) &&
                    !c.getValeur().Equals("") &&
                    !c.getValeur().Equals("%") && c
                    .getNom().compareToIgnoreCase("colonne") > 0 &&
                    !c.getNom().Equals("ordre"))
                {
                    if (trouve != null)
                    {
                        return null;
                    }
                    trouve = c.getNom();
                }
            }
            return trouve;
        }

        public virtual Dictionary<string, string[]> getRubrique()
        {
            return this.rubrique;
        }

        public virtual void setRubrique(Dictionary<string, string[]> rubrique)
        {
            this.rubrique = rubrique;
        }

        public virtual bool isCheckAuto()
        {
            return this.checkAuto;
        }

        public virtual void setCheckAuto(bool checkAuto)
        {
            this.checkAuto = checkAuto;
        }

        public virtual void setCheckAuto(bool checkAuto, int nbrLigne)
        {
            this.checkAuto = checkAuto;
            setNbrCheck(nbrLigne);
        }

        public virtual int getNbrCheck()
        {
            return this.nbrCheck;
        }

        public virtual void setNbrCheck(int nbrCheck)
        {
            this.nbrCheck = nbrCheck;
        }

        public virtual string getClasseFille()
        {
            return this.classeFille;
        }

        public virtual void setClasseFille(string classeFille)
        {
            this.classeFille = classeFille;
        }

        public virtual string getPageActuelle()
        {
            return this.pageActuelle;
        }

        public virtual void setPageActuelle(string pageActuelle)
        {
            this.pageActuelle = pageActuelle;
        }

        public virtual string getCheckBoxName()
        {
            return this.checkBoxName;
        }

        public virtual void setCheckBoxName(string checkBoxName)
        {
            this.checkBoxName = checkBoxName;
        }

        public virtual int getNbChemin()
        {
            return this.nbChemin;
        }

        public virtual void setNbChemin(int nbChemin)
        {
            this.nbChemin = nbChemin;
        }

        public virtual int getNbColonne()
        {
            return this.nbColonne;
        }

        public virtual void setNbColonne(int nbColonne)
        {
            this.nbColonne = nbColonne;
        }

        public virtual string getTitre()
        {
            return this.titre;
        }

        public virtual void setTitre(string titre)
        {
            this.titre = titre;
        }

        public virtual string getCurrentEtat()
        {
            return this.currentEtat;
        }

        public virtual void setCurrentEtat(string currentEtat)
        {
            this.currentEtat = currentEtat;
        }

        public virtual string[] getEtatAff()
        {
            return this.etatAff;
        }

        public virtual void setEtatAff(string[] etatAff)
        {
            this.etatAff = etatAff;
        }

        public virtual string[] getEtatVal()
        {
            return this.etatVal;
        }

        public virtual void setEtatVal(string[] etatVal)
        {
            this.etatVal = etatVal;
        }

        public virtual AnalyseLien[] getLiens()
        {
            return this.liens;
        }

        public virtual void setLiens(AnalyseLien[] liens)
        {
            this.liens = liens;
        }

        public virtual ClassMAPTable[] getDataFille()
        {
            return this.dataFille;
        }

        public virtual void setDataFille(ClassMAPTable[] dataFille)
        {
            this.dataFille = dataFille;
        }

        public virtual string[] getColOrdre()
        {
            return this.colOrdre;
        }

        public virtual void setColOrdre(string[] colOrdre)
        {
            this.colOrdre = colOrdre;
        }

        public virtual bool isEstFille()
        {
            return this.estFille;
        }

        public virtual void setEstFille(bool estFille)
        {
            this.estFille = estFille;
        }

        public virtual string getLang()
        {
            return this.lang;
        }

        public virtual void setLang(string lang)
        {
            this.lang = lang;
        }

        public virtual string[] getOrdre()
        {
            return this.ordre;
        }

        public virtual string getHtmlNew()
        {
            if (this.htmlNew == null || this.htmlNew.compareToIgnoreCase("") == 0)
            {
                makeHtmlNew();
            }
            return JString.valueOf(this.htmlNew) + getHtmlChampCacheSupplementaire();
        }

        public virtual void setHtmlNew(string htmlNew)
        {
            this.htmlNew = htmlNew;
        }

        public virtual string getHtmlTableauAffNew()
        {
            return this.htmlTableauAffNew;
        }

        public virtual void setHtmlTableauAffNew(string htmlTableauAffNew)
        {
            this.htmlTableauAffNew = htmlTableauAffNew;
        }

        public virtual ListeChamp getChampMulitple(string nom)
        {
            List<Champ> lc = new List<Champ>();
            foreach (Champ ch in getListeChamp())
            {
                string[] split = Utilitaire.split(ch.getNom(), "_");
                string gauche = "";
                for (int i = 0; i < split.Length - 1; i++)
                {
                    gauche = gauche + split[i];
                }
                if (split.Length >= 2 && gauche.compareToIgnoreCase(nom) == 0)
                {
                    lc.add(ch);
                }
            }
            ListeChamp lca = new ListeChamp(this, lc);
            return lca;
        }

        public virtual void setOrdre(string[] ordre)
        {
            this.ordre = ordre;
            Champ[] listeVaovao = new Champ[(getListeChamp()).Length];
            int iVao = 0;
            for (int i = 0; i < ordre.Length; i++)
            {
                for (int j = 0; j < this.listeChamp.Length; j++)
                {
                    if (this.listeChamp[j].getNom().equalsIgnoreCase(ordre[i]))
                    {
                        listeVaovao[iVao++] = this.listeChamp[j];
                        break;
                    }
                }
            }
            for (int iListe = 0; iListe < this.listeChamp.Length; iListe++)
            {
                bool dejaAjoute = false;
                for (int j = 0; j < iVao; j++)
                {
                    if (listeVaovao[j] == this.listeChamp[iListe])
                    {
                        dejaAjoute = true;
                        break;
                    }
                }
                if (!dejaAjoute)
                {
                    listeVaovao[iVao++] = this.listeChamp[iListe];
                }
            }
            setListeChamp(listeVaovao);
        }

        public virtual void insererChamp(string nom, int rang)
        {
            List<Champ> liste = new List<Champ>();
            liste.AddRange(this.listeChamp);
            int i = 1;
            foreach (Champ c in liste)
            {
                if (c.getNom().compareToIgnoreCase(nom) == 0)
                {
                    liste.Insert(rang, c);
                    liste.RemoveAt(i);
                    break;
                }
                i++;
            }
            liste.toArray(this.listeChamp);
        }

        public virtual string getHtmlAutoComplete()
        {
            return this.htmlAutoComplete;
        }

        public virtual void setHtmlAutoComplete(string htmlAutoComplete)
        {
            this.htmlAutoComplete = htmlAutoComplete;
        }

        public virtual string getRecapcheck()
        {
            return this.recapcheck;
        }

        public virtual void setRecapcheck(string recapcheck)
        {
            this.recapcheck = recapcheck;
        }

        public virtual int getNbLigne()
        {
            return this.nbLigne;
        }

        public virtual void setNbLigne(int nbLigne)
        {
            this.nbLigne = nbLigne;
        }

        public Formulaire() { }

        public static Champ[] transformerEnChamp(string[] list)
        {
            Champ[] ret = new Champ[list.Length];
            for (int i = 0; i < list.Length; i++)
            {
                ret[i] = new Champ(list[i]);
            }
            return ret;
        }

        public virtual void mergeCritereFormu(Champ[] list)
        {
            Console.WriteLine("Changer en champs");
            int nombre = list.Length;
            for (int i = 0; i < nombre; i++)
            {
                for (int j = 0; j < this.crtFormu.Length; j++)
                {
                    bool condition = (this.crtFormu[j].getNom().compareToIgnoreCase(list[i].getNom()) == 0);
                    if (condition == true)
                    {
                        this.crtFormu[j].setEstMultiple(list[i].getEstMultiple());
                    }
                }
            }
        }

        public virtual void changerEnChamp(Champ[] list)
        {
            int nombre = list.Length;
            bool chargerAutocomplete = false;
            foreach (Champ champ in list)
            {
                if (champ != null && champ.isAutocompleteDynamique())
                {
                    chargerAutocomplete = true;
                    break;
                }
            }
            Connection connexion = null;
            try
            {
                if (chargerAutocomplete)
                {
                    connexion = (new UtilDB()).GetConn();
                }
                for (int i = 0; i < nombre; i++)
                {
                    for (int j = 0; j < this.listeChamp.Length; j++)
                    {
                        bool condition = (this.listeChamp[j].getNom().compareToIgnoreCase(list[i].getNom()) == 0);
                        if (isEstFille() == true) condition = this.listeChamp[j].getNom().startsWith(list[i].getNom() + "_");
                        string valeurChamp = this.listeChamp[j].getValeur();
                        if (condition == true)
                        {
                            list[i].setValeur(this.listeChamp[j].getValeur());
                            if (list[i].getNom().compareToIgnoreCase("mois2") == 0)
                            {
                                ((Liste)list[i]).setDefaultSelected("12");
                            }
                            if (!isEstFille())
                            {
                                Champ ancien = this.listeChamp[j];
                                this.listeChamp[j] = list[i];
                                if (connexion != null)
                                {
                                    this.listeChamp[j].findAutocompleteDisplayValue(connexion);
                                }
                                if (this.listeChamp[j].getAttribut() == null)
                                {
                                    this.listeChamp[j].setAttribut(ancien.getAttribut());
                                }
                                if (getCrtFormu() != null)
                                {
                                    for (int k = 0; k < (getCrtFormu()).Length; k++)
                                    {
                                        if (getCrtFormu()[k].getNom().compareToIgnoreCase(list[i].getNom()) == 0)
                                        {
                                            getCrtFormu()[k] = list[i];
                                        }
                                    }
                                }
                                break;
                            }
                            if (list[i] is Liste)
                            {
                                Champ ancien = this.listeChamp[j];
                                Liste lis = (Liste)list[i];
                                if (lis.getValeurBrute() != null && (lis.getValeurBrute()).Length > 0)
                                {
                                    this.listeChamp[j] = new Liste(this.listeChamp[j].getNom(), lis.getValeurBrute(), lis.getColValeurBrute());
                                }
                                else
                                {
                                    this.listeChamp[j] = new Liste(this.listeChamp[j].getNom(), lis.getSingleton(), lis.getColAffiche(), lis.getColValeur(), lis.getApresW());
                                    this.listeChamp[j].setValeur(valeurChamp);
                                }
                                if (lis.isAutocompleteDynamique())
                                {
                                    this.listeChamp[j].setAutocompleteDynamique(lis.getAc_classeMapping(), lis.getAc_affiche(), lis.getAc_valeur(), lis.getAc_nomTable());
                                    this.listeChamp[j].setUseMotCle(lis.isUseMotCle());
                                    this.listeChamp[j].setAc_aWhere(lis.getAc_aWhere());
                                    this.listeChamp[j].setChampRetour(lis.getChampRetour());
                                    this.listeChamp[j].setChampRetourMapping(lis.getChampRetourMapping());
                                    this.listeChamp[j].setPropre(lis.isPropre());
                                }
                                if (connexion != null)
                                {
                                    this.listeChamp[j].findAutocompleteDisplayValue(connexion);
                                }
                                this.listeChamp[j].setAutre(lis.getAutre());
                                this.listeChamp[j].setEstMultiple(list[i].getEstMultiple());
                                this.listeChamp[j].setEstVide(lis.isEstVide());
                                this.listeChamp[j].setAttribut(ancien.getAttribut());
                            }
                            else
                            {
                                Champ ancien = this.listeChamp[j];
                                string ancienNom = this.listeChamp[j].getNom();
                                this.listeChamp[j] = list[i];
                                if (this.listeChamp[j].getAttribut() == null)
                                {
                                    this.listeChamp[j].setAttribut(ancien.getAttribut());
                                }
                                if (this.estFille == true)
                                {
                                    this.listeChamp[j].setNom(ancienNom);
                                }
                            }
                        }
                    }
                }
            }
            finally
            {
                if (connexion != null)
                {
                    connexion.close();
                }
            }
        }

        public Formulaire(Champ[] listeC, int range)
        {
            setListeChamp(listeC);
            setNbRangee(range);
        }

        public Formulaire(string[] listeC, int range)
        {
            setListeChamp(transformerEnChamp(listeC));
            setNbRangee(range);
        }

        public virtual string makeHtmlForm()
        {
            string retour = "";
            return retour;
        }

        public virtual void makeHtmlTri()
        {
            ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(this.lang));
            string temp = "";
            temp = temp + "<div class='triecolonne'>";
            temp = temp + "<h3 class='box-title h520pxSemibold m-0' color='#103a8e'><span color='#103a8e' multi-lang>" + RB.getString("tri") + "</span></h3>";
            temp = temp + "<div class='input-container'>";
            temp = temp + "<div class='form-input'>";
            temp = temp + "<label for='Colonne' multi-lang>Colonne</label>";
            temp = temp + getListeChamp()[(getListeChamp()).Length - 2].getHtml();
            temp = temp + "</div>";
            temp = temp + "<div class='form-input'>";
            temp = temp + "<label for='Ordre' multi-lang>Ordre</label>";
            temp = temp + getListeChamp()[(getListeChamp()).Length - 1].getHtml();
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            setHtmlTri(temp);
        }

        public virtual string makeHtmlButton()
        {
            ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(this.lang));
            string temp = "";
            temp = temp + "<div class='col-xs-4' align='center'>";
            temp = temp + "<button type='reset' class='btn btn-default'>" + RB.getString("reinitialiser") + "</button>";
            temp = temp + "</div>";
            temp = temp + "<div class='col-xs-4' align='center'>";
            temp = temp + "<input name='afficher' value='" + RB.getString("afficher") + "' type='submit' class='btn' style='background:" + constante.ConstanteAffichage.couleurPrimaire + "; color:white' id='btnListe'/>";
            temp = temp + "</div>";
            return temp;
        }

        public virtual void setDefaut(ClassMAPTable def)
        {
            Champ[] listeChamp = getListeChamp();
            Connection connexion = null;
            try
            {
                foreach (Champ c in listeChamp)
                {
                    if (c.isAutocompleteDynamique())
                    {
                        connexion = (new UtilDB()).GetConn();
                        break;
                    }
                }
                foreach (Champ c in listeChamp)
                {
                    try
                    {
                        c.setDefaut(CGenUtil.getValeurInsert(def, c.getNom()));
                        if (connexion != null)
                        {
                            c.findAutocompleteDisplayValue(connexion);
                        }
                    }
                    catch (Exception) { }
                }
            }
            finally
            {
                if (connexion != null)
                {
                    connexion.close();
                }
            }
        }

        public virtual Champ[] getListeIntervalle()
        {
            List<Champ> ret = new List<Champ>();
            for (int i = 0; i < (getListeChamp()).Length; i++)
            {
                if (getListeChamp()[i].getEstIntervalle() == 1)
                {
                    ret.add(getListeChamp()[i]);
                }
            }
            Champ[] retour = new Champ[ret.size()];
            ret.copyInto(retour);
            return retour;
        }

        public virtual string getHtmlEnsemble()
        {
            return getHtmlEnsembleTemplate();
        }

        public virtual string getHtmlTemplate()
        {
            if (this.html == null || this.html.compareToIgnoreCase("") == 0)
            {
                makeHtmlTemplate();
            }
            return JString.valueOf(this.html) + getHtmlChampCacheSupplementaire();
        }

        public virtual void ajouterChampAttacherFichier()
        {
            ajouterChamp(new string[] { "fichierUploadInsert", "fichierUploadInsertName", "fichierUploadInsertData" });
            getChamp("fichierUploadInsert").setLibelle("Attacher Fichier");
            getChamp("fichierUploadInsert").setType("file");
            getChamp("fichierUploadInsertName").setVisible(false);
            getChamp("fichierUploadInsertData").setVisible(false);
        }

        public virtual void ajouterChamp(string[] champs)
        {
            Champ[] champSup = new Champ[champs.Length];
            for (int i = 0; i < champs.Length; i++)
            {
                champSup[i] = new Champ(champs[i]);
            }
            Champ[] ancienListeChamp = getListeChamp();
            int taille = ancienListeChamp.Length;
            int nbAvantDerniers = taille - 2;
            Champ[] listeChampNouveau = new Champ[taille + champSup.Length];
            JSystem.arraycopy(ancienListeChamp, 0, listeChampNouveau, 0, nbAvantDerniers);
            JSystem.arraycopy(champSup, 0, listeChampNouveau, nbAvantDerniers, champSup.Length);
            JSystem.arraycopy(ancienListeChamp, nbAvantDerniers, listeChampNouveau, nbAvantDerniers + champSup.Length, 2);
            setListeChamp(listeChampNouveau);
        }

        public virtual void makeHtmlTemplate()
        {
            updateEstMoitier();
            ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(this.lang));
            string temp = "";
            temp = temp + "<div class=\"modal fade\" id=\"filtre-modal\" tabindex=\"-1\" role=\"dialog\" aria-labelledby=\"filtre-modal\" aria-hidden=\"true\">\n  <div class=\"modal-dialog clavier\" role=\"document\">\n    <div class=\"modal-content\">\n       <div class=\"modal-body\">";
            temp = temp + "<div class='box cardsearch' id='pagerecherche'>";
            temp = temp + "<div class='box-body'>";
            temp = temp + "<h3 class=\"h520pxSemibold m-0\" multi-lang=\"\">Filtre</h3>";
            temp = temp + "<div class='input-container'>";
            for (int j = 0; j < (getListeChamp()).Length; j++)
            {
                Champ c = this.listeChamp[j];
                string nomLower = c.getNom().toLowerCase();
                if (c.getVisible())
                {
                    if (!c.getValeur().Equals("") && !c.getValeur().Equals("%") && c.getNom().compareToIgnoreCase("colonne") > 0 && !c.getNom().Equals("ordre"))
                    {
                        if (getValeurs() == null)
                        {
                            setValeurs(new Dictionary<string, string>());
                        }
                        string valeurAffiche = c.getValeur();
                        if (c.getEstMultiple() && valeurAffiche != null)
                        {
                            valeurAffiche = valeurAffiche.replace("','", ", ");
                        }
                        getValeurs().put(c.getLibelleAfficheAnnotation(), valeurAffiche);
                    }
                    string classCssInputContainer = c.getEstMoitier() ? "form-input w-25" : "form-input";
                    temp = temp + "<div class='" + classCssInputContainer + "'>";
                    c.setAutre(c.getAutre() + " onkeydown='return searchKeyPress(event)'");
                    string troisiemeTd = "";
                    if (c.getPageAppel() != null && c.getPageAppel().compareToIgnoreCase("") != 0)
                    {
                        string autre = "";
                        if (c.getColFiltre() != null && c.getValFiltre() != null)
                        {
                            for (int i = 0; i < (c.getColFiltre()).Length; i++)
                            {
                                autre = autre + "&" + c.getColFiltre()[i] + "=" + c.getValFiltre()[i];
                            }
                        }
                        temp = temp + "<div class='d-flex gp-2 col-md-12 nopadding'>";
                        temp = temp + "<span class='input-span'>" + getListeChamp()[j].getInputHidden() + "</span>";
                        troisiemeTd = "<input name='choix' type='button' class='submit btnheight' onclick=pagePopUp('" + c.getPageAppel() + "?champReturn=" + c.getChampReturn() + "&apresLienPageAppel=" + c.getApresLienPageappel() + autre + "') value=... />";
                        temp = temp + "<span style='text-align:right;' class=''>" + troisiemeTd + "</span>";
                        temp = temp + "</div>";
                    }
                    temp = temp + "<label class=' input-label' for=" + c.getLibelleAfficheAnnotation() + " multi-lang>" + c.getLibelleAfficheAnnotation() + "</label>";
                    temp = temp + c.getHtml();
                    temp = temp + troisiemeTd;
                    temp = temp + "</div>";
                }
                else
                {
                    temp = temp + c.getHtml();
                }
            }
            temp = temp + "</div>";
            temp = temp + "</div><div class='box-footer borderless'>";
            temp = temp + "<input name='afficher' multi-lang value='Filtrer' style='min-width:92px' type='submit' class='btn btn-primary pull-right' id='btnListe'/>";
            temp = temp + "<button class='btn btn-secondary pull-right' style='margin-right:8px' type=\"reset\">R&eacute;initialiser</button>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "<button class='btn-exit' data-dismiss=\"modal\" type='button'><i class='fa fa-close'></i></button>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "<button class=\"btn-secondary btn-bg-white btn btn-small btn-filtre\" data-toggle=\"modal\" data-target=\"#filtre-modal\" type=\"button\" ><i class='material-symbols-rounded'>filter_alt</i> Filtre <span class='filtre-nb' >" + getValeurs().size() + "</span></button>";
            temp = temp + getHtmlAutocomplete();
            setHtml(temp);
        }

        public virtual void makeHtmlTableauAffTemplate()
        {
            ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(this.lang));
            if (getChampTableauAff() == null)
            {
                setHtmlTableauAff("");
                return;
            }
            string temp = "";
            temp = temp + "<div class=\"modal fade\" id=\"filtreColonnne\" tabindex=\"-1\" role=\"dialog\" aria-labelledby=\"filtreColonnneTitle\" aria-hidden=\"true\">\r\n  <div style='width:480px;' class=\"modal-dialog modal-dialog-centered\" role=\"document\">\r\n    <div style=\"border-radius: 16px;padding:15px;\" class=\"modal-content\">\r\n      <div style=\"padding: 0 30px 0 30px;\" class=\"modal-body\">\r\n      <h3 class='filtretitle h520pxSemibold '>Choix des colonnes &agrave; afficher</h3>\r\n";
            temp = temp + "<div class='box-body row' id='pagerecherche'>";
            int reste = (getChampTableauAff()).Length % getNbRangee();
            int nombreLigne = 0;
            setNbRangee(1);
            if (reste != 0)
            {
                nombreLigne = (getChampTableauAff()).Length / getNbRangee() + 1;
            }
            else
            {
                nombreLigne = (getChampTableauAff()).Length / getNbRangee();
            }
            for (int i = 0; i < nombreLigne; i++)
            {
                temp = temp + "<div class='col-md-6'>";
                temp = temp + "<div class='form-group'>";
                for (int j = 0; j < getNbRangee() &&
                    i * getNbRangee() + j != (getChampTableauAff()).Length; j++)
                {
                    Champ c = getChampTableauAff()[i * getNbRangee() + j];
                    temp = temp + "<label class=' labelinput' for=" + c.getNom() + ">" + c.getLibelleAfficheAnnotation() + "</label>";
                    temp = temp + c.getHtml();
                }
                temp = temp + "</div>";
                temp = temp + "</div>";
            }
            temp = temp + "</div>";
            temp = temp + "<div class=\"row\" style=\"padding: 15px;\">\r\n";
            temp = temp + "<input name='afficher' value='" + RB.getString("afficher") + "' type='submit' class='btn btnradius' style='background:" + constante.ConstanteAffichage.couleurPrimaireTemplate + "; color:white;width:100%;height: 30px;padding: 0;' id='btnListe'/>";
            temp = temp + "          </div>";
            temp = temp + "</div>\r\n    </div>\r\n  </div>\r\n</div>";
            setHtmlTableauAff(temp);
        }

        public virtual void makeHtmlGroupeTemplate()
        {
            if (getChampGroupe() == null)
            {
                setHtmlGroupe("");
                return;
            }
            string temp = "";
            temp = temp + "<div class=\"modal fade\" id=\"exampleModalCenter\" tabindex=\"-1\" role=\"dialog\" aria-labelledby=\"exampleModalCenterTitle\" aria-hidden=\"true\">\r\n  <div class=\"modal-dialog modal-dialog-centered\" role=\"document\">\r\n    <div class=\"modal-content\">\r\n      <div class=\"modal-body row\">\r\n      <h3 class='filtretitle h520pxSemibold ' multi-lang>Choix des colonnes \u00E0 afficher</h3>\r\n";
            temp = temp + "<div class='box-body' id='pagerecherche'>";
            int reste = (getChampGroupe()).Length % getNbRangee();
            int nombreLigne = 0;
            if (reste != 0)
            {
                nombreLigne = (getChampGroupe()).Length / getNbRangee() + 1;
            }
            else
            {
                nombreLigne = (getChampGroupe()).Length / getNbRangee();
            }
            for (int i = 0; i < nombreLigne; i++)
            {
                temp = temp + "<div class='col-md-4'>";
                temp = temp + "<div class='form-group'>";
                for (int j = 0; j < getNbRangee() &&
                    i * getNbRangee() + j != (getChampGroupe()).Length; j++)
                {
                    Champ c = getChampGroupe()[i * getNbRangee() + j];
                    temp = temp + "<label for=" + c.getNom() + ">" + c.getLibelleAfficheAnnotation() + "</label>";
                    temp = temp + c.getHtml();
                }
                temp = temp + "</div>";
                temp = temp + "</div>";
            }
            temp = temp + "</div>";
            temp = temp + "</div>\r\n    </div>\r\n  </div>\r\n</div>";
            setHtmlGroupe(temp);
        }

        public virtual string getHtmlFiltre()
        {
            string temp = "";
            temp = temp + "<div class='row m-0'>";
            temp = temp + "<div class='col-md-12 nopadding'>";
            temp = temp + getHtmlTemplate();
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            return temp;
        }

        public virtual string getHtmlEnsembleTemplate()
        {
            string temp = "";
            temp = temp + "<div class='d-flex gap-2 w-100' style='justify-content:space-between;flex-wrap:wrap'>";
            temp = temp + "<div class='d-flex'>";
            temp = temp + getHtmlTemplate();
            makeHtmlGroupe();
            temp = temp + JString.valueOf(getHtmlGroupe());
            makeHtmlTableauAff();
            temp = temp + JString.valueOf(getHtmlTableauAff());
            temp = temp + "</div>";
            temp = temp + "<div class='d-flex gap-2' style='flex-wrap:wrap' >";
            if (isGroupee())
            {
                temp = temp + "<button class=\"btn-secondary btn-bg-white btn btn-small filtre-btn \" data-toggle=\"modal\" data-target=\"#exporter\" type=\"button\" style='display:none;'><i class='material-symbols-rounded'>file_export</i> Exporter</button>";
            }
            else
            {
                temp = temp + "<button class=\"btn-secondary btn-bg-white btn btn-small filtre-btn \" data-toggle=\"modal\" data-target=\"#exporter\" type=\"button\" ><i class='material-symbols-rounded'>file_export</i> Exporter</button>";
            }
            temp = temp + JString.valueOf(getAnotherButton());
            temp = temp + "</div>";
            temp = temp + "</div>";
            if (getValeurs() != null && getValeurs().size() > 0)
            {
                temp = temp + "<div class='value-container d-flex'>";
                foreach (KeyValuePair<string, string> valeur in getValeurs().entrySet())
                {
                    string libelle = valeur.getKey();
                    string nomChamp = getNomChampUnic(libelle);
                    temp = temp + "<div style='align-items:center' class='form-value'>";
                    temp = temp + "<strong>" + JString.valueOf(libelle) + "</strong>: " + JString.valueOf((string)valeur.getValue());
                    if (nomChamp != null)
                    {
                        temp = temp + "<i class='material-symbols-rounded form-value-cancel'  onclick=\"removeCriteres('" + nomChamp + "')\" title=\"Retirer ce critère\" style='font-size:20px;cursor:pointer;align-tems:center' >cancel</i>";
                    }
                    temp = temp + "</div>";
                }
                temp = temp + "</div>";
                temp = temp + "<script>\r\nfunction removeCriteres(nom){\r\n    if(!nom){ return; }\r\n    var champs = document.querySelectorAll('[name=\"'+nom+'\"]');\r\n    for(var i=0;i<champs.length;i++){\r\n        if(champs[i].type === 'checkbox' || champs[i].type === 'radio'){ champs[i].checked = false; }\r\n        else { champs[i].value = ''; }\r\n    }\r\n    var libelleEls = document.querySelectorAll('[name=\"'+nom+'libelle\"]');\r\n    for(var j=0;j<libelleEls.length;j++){ libelleEls[j].value = ''; }\r\n    var input = document.getElementById(nom);\r\n    var form = input ? input.closest('form') : document.querySelector('form');\r\n    if(form){ form.submit(); }\r\n}\r\n</script>";
            }
            temp = temp + getRechercheMotsClesss();
            return temp;
        }

        public virtual string getHtmlEnsembleNew()
        {
            string temp = "";
            temp = temp + "<div class='row m-0'>";
            temp = temp + "<div class=\"filter p-3 mt-3 mb-3\">";
            temp = temp + getHtmlNew();
            makeHtmlGroupe();
            temp = temp + JString.valueOf(getHtmlGroupe());
            makeHtmlTableauAffNew();
            temp = temp + JString.valueOf(getHtmlTableauAffNew());
            temp = temp + "</div>";
            temp = temp + "</div>";
            return temp;
        }

        public virtual string getHtmlSimple()
        {
            string temp = "";
            temp = temp + "<div class='row'>";
            temp = temp + "<div class='row col-md-12'>";
            temp = temp + JString.valueOf(getHtml());
            temp = temp + "<div class='box-footer'>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "<div class='row col-md-12'>";
            temp = temp + makeHtmlButton();
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            return temp;
        }

        public virtual Champ getChamp(string nomChamp)
        {
            if (getListeChamp() == null)
            {
                return null;
            }
            for (int i = 0; i < (getListeChamp()).Length; i++)
            {
                if (getListeChamp()[i] != null && getListeChamp()[i].getNom().compareToIgnoreCase(nomChamp) == 0)
                {
                    return getListeChamp()[i];
                }
            }
            return null;
        }

        public virtual void updateEstMoitier()
        {
            if (getCrtFormu() == null || getListeChamp() == null)
            {
                return;
            }
            foreach (Champ c in getCrtFormu())
            {
                if (c != null && c.getEstIntervalle() == 1)
                {
                    string t1 = c.getNom() + "1";
                    string t2 = c.getNom() + "2";
                    Champ champ1 = getChamp(t1);
                    Champ champ2 = getChamp(t2);
                    if (champ1 != null && champ2 != null)
                    {
                        if (champ1.getVisible() && champ2.getVisible())
                        {
                            champ1.setEstMoitier(true);
                            champ2.setEstMoitier(true);
                        }
                        else
                        {
                            champ1.setEstMoitier(false);
                            champ2.setEstMoitier(false);
                        }
                    }
                }
            }
        }

        public virtual void changerLibelle(string[] libelle)
        {
            if (libelle.Length != (getListeChamp()).Length)
            {
                throw new Exception("nombre de champ different de linitial");
            }
            for (int i = 0; i < (getListeChamp()).Length; i++)
            {
                getListeChamp()[i].setLibelle(libelle[i]);
            }
        }

        public virtual void makeChampFormu(string[] crt, string[] listeInterval, int nbRange)
        {
            setCrtFormu(transformerEnChamp(crt));
            List<Champ> liste = new List<Champ>();
            for (int i = 0; i < crt.Length; i++)
            {
                string type = ListeColonneTable.getChamp(getObjet(), crt[i]).getTypeColonne();
                if (Utilitaire.estIlDedans(crt[i], listeInterval) != -1)
                {
                    getCrtFormu()[i].setEstIntervalle(1);
                    setNbIntervalle(getNbIntervalle() + 1);
                    string t1 = crt[i] + "1";
                    string t2 = crt[i] + "2";
                    Champ champ1 = new Champ(t1);
                    Champ champ2 = new Champ(t2);
                    if (type.compareToIgnoreCase("Date") == 0)
                    {
                        getCrtFormu()[i].setType(constante.ConstanteAffichage.typeDaty);
                        champ1.setType(constante.ConstanteAffichage.typeDaty);
                        champ1.setTypeData(constante.ConstanteAffichage.typeDaty);
                        champ2.setType(constante.ConstanteAffichage.typeDaty);
                        champ2.setTypeData(constante.ConstanteAffichage.typeDaty);
                        champ1.setType("text");
                        champ2.setType("text");
                    }
                    liste.add(champ1);
                    liste.add(champ2);
                }
                else
                {
                    liste.add(new Champ(crt[i]));
                }
            }
            BeanChamp[] nomCol = ListeColonneTable.getFromListe(getObjet(), null);
            Champ col = new Liste("colonne", (object[])nomCol);
            string[] val = { "-", "DESC", "ASC" };
            Champ ord = new Liste("ordre", (object[])val);
            liste.add(col);
            liste.add(ord);
            Champ[] listeForm = new Champ[liste.size()];
            liste.copyInto(listeForm);
            setListeChamp(listeForm);
            setNbRangee(nbRange);
        }

        public virtual void makeChampFormuInsert() { }

        public virtual string makeHtmlAutoComplete(UserEJB u)
        {
            string html = "";
            html = html + "$(document).ready(function () {";
            Champ[] champListe = getListeChamp();
            int count = 1;
            for (int i = 0; i < champListe.Length; i++)
            {
                string[] valColonne = champListe[i].getNom().split("_");
                string nameInput = "";
                if (valColonne.Length > 1 && Utilitaire.checkNumber(valColonne[1]))
                {
                    nameInput = valColonne[0] + "libelle_" + valColonne[1];
                }
                else
                {
                    nameInput = champListe[i].getNom() + "libelle";
                }
                if (champListe[i].isAutoComplete() && champListe[i].getPageAppel() != null && champListe[i].getPageAppel().compareToIgnoreCase("") != 0)
                {
                    string liste = (string)u.getMapAutoComplete().get(champListe[i].getNom());
                    html = html + "var liste" + count + " = " + JString.valueOf(liste) + "; ";
                    html = html + "$('#" + nameInput + "').autocomplete({";
                    html = html + "source: liste" + count + ",";
                    html = html + "minLength: 2,";
                    html = html + "select : function(event,ui){";
                    html = html + "$('#" + nameInput + "').val(ui.item.id);";
                    html = html + "}";
                    html = html + "});";
                }
                else if (champListe[i].isAutoComplete())
                {
                    string liste = (string)u.getMapAutoComplete().get(champListe[i].getNom());
                    html = html + "var liste" + count + " = " + JString.valueOf(liste) + "; ";
                    html = html + "$('#" + champListe[i].getNom() + "libelle').autocomplete({";
                    html = html + "source: liste" + count + ",";
                    html = html + "minLength: 2,";
                    html = html + "select : function(event,ui){";
                    html = html + "$('#" + champListe[i].getNom() + "').val(ui.item.id);";
                    html = html + "}";
                    html = html + "});";
                }
                count++;
            }
            html = html + "});";
            setHtmlAutoComplete(html);
            return html;
        }

        public virtual void makeHtml()
        {
            updateEstMoitier();
            ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(this.lang));
            string temp = "";
            temp = temp + "<div style='border-top-right-radius: 10px;border-top-left-radius: 16px;border-bottom-right-radius: 16px;border-bottom-left-radius: 16px;' class='box collapsed collapsed-box'>";
            temp = temp + "<div style='padding: 16px;' class='box-header'>";
            temp = temp + "<h3 class='box-title' color='#103a8e'><span color='#103a8e' class=' filtretitle h520pxSemibold'>" + RB.getString("Recherche_avance") + "</span></h3>";
            temp = temp + "<div class='box-tools pull-right'><button data-original-title='Collapse' class='btn btn-box-tool' data-widget='collapse' data-toggle='tooltip' title=''><i class='fa fa-plus'></i></button> </div>";
            temp = temp + "</div>";
            temp = temp + "<div class='box-body' id='pagerecherche'>";
            int reste = this.listeChamp.Length % getNbRangee();
            int nombreLigne = 0;
            if (reste != 0)
            {
                nombreLigne = this.listeChamp.Length / getNbRangee();
            }
            else
            {
                nombreLigne = this.listeChamp.Length / getNbRangee() + 1;
            }
            for (int i = 0; i < nombreLigne; i++)
            {
                temp = temp + "<div class='form-group'>";
                for (int j = 0; j < getNbRangee(); j++)
                {
                    temp = temp + "<div class='col-md-4'>";
                    if (i * getNbRangee() + j >= this.listeChamp.Length - 2)
                    {
                        temp = temp + "</div>";
                        break;
                    }
                    Champ c = this.listeChamp[i * getNbRangee() + j];
                    c.setAutre(c.getAutre() + " onkeydown='return searchKeyPress(event)'");
                    string troisiemeTd = "";
                    if (c.getPageAppel() != null && c.getPageAppel().compareToIgnoreCase("") != 0)
                    {
                        troisiemeTd = "<input name='choix' type='button' class='submit' onclick=pagePopUp('" + c.getPageAppel() + "?champReturn=" + c.getNom() + "&apresLienPageAppel=" + c.getApresLienPageappel() + "') value=... />";
                    }
                    temp = temp + "<label for=" + c.getLibelleAfficheAnnotation() + ">" + c.getLibelleAfficheAnnotation() + "</label>";
                    temp = temp + c.getHtml();
                    temp = temp + troisiemeTd;
                    temp = temp + "</div>";
                }
                temp = temp + "</div>";
            }
            temp = temp + "</div>";
            setHtml(temp);
        }

        private string getFiltreEtat()
        {
            string temp = "";
            if (this.etatVal != null)
            {
                temp = "<div class=\"filter-header d-flex flex-row\">\n";
                for (int i = 0; i < this.etatVal.Length; i++)
                {
                    string selected = "";
                    if ((this.currentEtat == null && i == 0) || this.etatVal[i].Equals(this.currentEtat))
                    {
                        selected = "checked";
                    }
                    temp = temp + "          <div class=\"type text-center etat " + selected + "\" onclick=\"changeEtat('" + this.etatVal[i] + "')\" value=\"" + this.etatVal[i] + "\">" + this.etatAff[i] + "</div>\n";
                }
                temp = temp + "</div>";
                temp = temp + "<input type=\"hidden\" id=\"etat_table\" name=\"etat_table\" />";
            }
            return temp;
        }

        private string getHtmlRechercheButton()
        {
            string temp = "";
            temp = temp + "<div class=\"form-group p-3 col-md-3 col-sm-6 d-flex align-items-center justify-content-start filter-option \">\n                    <img src='../assets/img/Show-filter.svg' alt=\" \" srcset=\" \" class=\"show-btn\">\n";
            temp = temp + "<input name='afficher' value='Rechercher' type='submit' class='btn btn-search' style='background:" + constante.ConstanteAffichage.couleurPrimaire + "; color:white' id='btnListe'/>";
            temp = temp + "<button type='reset' class='btn btn-reset'>reinitialiser</button></div>";
            return temp;
        }

        public virtual void makeHtmlNew()
        {
            ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(this.lang));
            string temp = "";
            temp = temp + "<div class='row'>";
            temp = temp + "<div class=\"filter p-3 mt-3 mb-3\">";
            temp = temp + getFiltreEtat();
            temp = temp + "<div class=\"filter-body d-flex flex-wrap align-items-end p-1 \">";
            int nombreLigne = this.listeChamp.Length - 2;
            for (int i = 0; i < nombreLigne; i++)
            {
                for (int j = 0; j < 1; j++)
                {
                    string hideChamp = (i > 2) ? "hidden-input" : "";
                    temp = temp + "<div class='form-group p-3 col-md-3 col-sm-6 " + hideChamp + "'>";
                    Champ c = this.listeChamp[i];
                    c.setAutre(c.getAutre() + " onkeydown='return searchKeyPress(event)'");
                    string troisiemeTd = "";
                    if (c.getPageAppel() != null && c.getPageAppel().compareToIgnoreCase("") != 0)
                    {
                        troisiemeTd = "<input name='choix' type='button' class='submit' onclick=pagePopUp('" + c.getPageAppel() + "?champReturn=" + c.getNom() + "&apresLienPageAppel=" + c.getApresLienPageappel() + "') value=... />";
                    }
                    temp = temp + "<label for=" + c.getLibelleAfficheAnnotation() + ">" + c.getLibelleAfficheAnnotation() + "</label>";
                    temp = temp + c.getHtml();
                    temp = temp + troisiemeTd;
                    temp = temp + "</div>";
                }
                if (i == 2)
                {
                    temp = temp + getHtmlRechercheButton();
                }
            }
            if (nombreLigne <= 2)
            {
                temp = temp + getHtmlRechercheButton();
            }
            temp = temp + "</div>";
            temp = temp + "</div>";
            setHtmlNew(temp);
        }

        public virtual void makeChampTableauAffiche(int nbTabAffiche, string[] defaut)
        {
            Champ[] listeAff = new Champ[nbTabAffiche];
            BeanChamp[] nomCol = ListeColonneTable.getFromListe(getObjet(), null);
            object[] valeur = new object[nomCol.Length + 1];
            valeur[0] = "-";
            for (int k = 0; k < nomCol.Length; k++)
            {
                valeur[k + 1] = nomCol[k];
            }
            for (int i = 0; i < nbTabAffiche; i++)
            {
                listeAff[i] = new Liste("colAffiche" + (i + 1), "Colonne " + (i + 1), valeur);
                ((Liste)listeAff[i]).setDefaultSelected(defaut[i]);
            }
            setChampTableauAff(listeAff);
        }

        public virtual void makeChampGroupe(int nombreChamp, int nbsomme)
        {
            makeChampGroupe(nombreChamp, nombreChamp, nbsomme);
        }

        public virtual void makeChampGroupe(int nombreLigne, int nombreColonne, int nbsomme)
        {
            Champ[] listeGroupe = new Champ[nombreLigne + nombreColonne + nbsomme];
            BeanChamp[] nomCol = ListeColonneTable.getFromListe(getObjet(), null);
            object[] valeur = new object[nomCol.Length + 1];
            valeur[0] = "-";
            for (int k = 0; k < nomCol.Length; k++)
            {
                valeur[k + 1] = nomCol[k];
            }
            for (int i = 0; i < nombreLigne + nombreColonne + nbsomme; i++)
            {
                if (i < nombreLigne)
                {
                    int numeroLigne = i + 1;
                    listeGroupe[i] = new Liste("colGroupe" + numeroLigne, "Ligne Group&eacute;e " + numeroLigne, valeur);
                }
                else if (i < nombreLigne + nombreColonne)
                {
                    int numeroColonne = i - nombreLigne + 1;
                    listeGroupe[i] = new Liste("ligneGroupe" + numeroColonne, "Colonne Group&eacute;e " + numeroColonne, valeur);
                }
                else
                {
                    int numeroSomme = i - nombreLigne - nombreColonne + 1;
                    listeGroupe[i] = new Liste("colSomme" + numeroSomme, "ColSomme " + numeroSomme, valeur);
                }
            }
            setChampGroupe(listeGroupe);
        }

        public virtual void makeHtmlTableauAff()
        {
            ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(this.lang));
            if (getChampTableauAff() == null)
            {
                setHtmlTableauAff("");
                return;
            }
            string temp = "";
            temp = temp + "<span class=\"separator\"></span>";
            temp = temp + "<button class=\"btn-secondary btn-bg-white btn btn-small\" data-toggle=\"modal\" data-target=\"#colonne-modal\" type=\"button\" ><i class='material-symbols-rounded'>view_column</i> R&eacute;organiser</button>";
            temp = temp + "<div class=\"modal fade\" id=\"colonne-modal\" tabindex=\"-1\" role=\"dialog\" aria-labelledby=\"colonne-modal\" aria-hidden=\"true\">\n  <div class=\"modal-dialog clavier\" role=\"document\">\n    <div class=\"modal-content\">\n       <div class=\"modal-body\">";
            temp = temp + "<div class='box' id=\"pagerecherche\">";
            temp = temp + "<div class='box-body'>";
            temp = temp + "<div class='tableauaffiche'>";
            temp = temp + "<h3 class='h520pxSemibold m-0' multi-lang>" + RB.getString("Choix_col") + "</h3>";
            int reste = (getChampTableauAff()).Length % getNbRangee();
            int nombreLigne = 0;
            if (reste != 0)
            {
                nombreLigne = (getChampTableauAff()).Length / getNbRangee() + 1;
            }
            else
            {
                nombreLigne = (getChampTableauAff()).Length / getNbRangee();
            }
            for (int i = 0; i < nombreLigne; i++)
            {
                temp = temp + "<div class='input-container'>";
                for (int j = 0; j < getNbRangee() &&
                    i * getNbRangee() + j != (getChampTableauAff()).Length; j++)
                {
                    Champ c = getChampTableauAff()[i * getNbRangee() + j];
                    string classCssInputContainer = c.getEstMoitier() ? "form-input w-25" : "form-input";
                    temp = temp + "<div class='" + classCssInputContainer + "'>";
                    temp = temp + "<label class='input-label' for=" + c.getNom() + " multi-lang>" + c.getLibelleAfficheAnnotation() + "</label>";
                    temp = temp + c.getHtml();
                    temp = temp + "</div>";
                }
                temp = temp + "</div>";
            }
            temp = temp + "</div>";
            temp = temp + JString.valueOf(getHtmlTri());
            temp = temp + "<div class='box-footer borderless'>";
            temp = temp + "<input name='afficher' multi-lang value='" + RB.getString("afficher") + "' type='submit' class='btn btn-primary pull-right' id='btnListe'/>";
            temp = temp + "<button class='btn btn-secondary pull-right' style='margin-right:8px' type=\"reset\">R&eacute;initialiser</button>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "<button class='btn-exit' data-dismiss=\"modal\" type='button'><i class='fa fa-close'></i></button>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            setHtmlTableauAff(temp);
        }

        public virtual void makeHtmlTableauAffNew()
        {
            ResourceBundle RB = ResourceBundle.getBundle("text", new Locale(this.lang));
            if (getChampTableauAff() == null)
            {
                setHtmlTableauAff("");
                return;
            }
            string temp = "";
            temp = temp + "<span class=\"separator\"></span>";
            int reste = (getChampTableauAff()).Length % getNbRangee();
            int nombreLigne = 0;
            if (reste != 0)
            {
                nombreLigne = (getChampTableauAff()).Length / getNbRangee() + 1;
            }
            else
            {
                nombreLigne = (getChampTableauAff()).Length / getNbRangee();
            }
            for (int i = 0; i < nombreLigne; i++)
            {
                for (int j = 0; j < getNbRangee() &&
                    i * getNbRangee() + j != (getChampTableauAff()).Length; j++)
                {
                    temp = temp + "<div class='form-group p-3 col-md-4 col-sm-6 hidden-input'>";
                    Champ c = getChampTableauAff()[i * getNbRangee() + j];
                    temp = temp + "<label for=" + c.getNom() + ">" + c.getLibelleAfficheAnnotation() + "</label>";
                    temp = temp + c.getHtml();
                    temp = temp + "</div>";
                }
            }
            setHtmlTableauAffNew(temp);
        }

        public virtual void makeHtmlGroupe()
        {
            if (getChampGroupe() == null)
            {
                setHtmlGroupe("");
                return;
            }
            string temp = "";
            temp = temp + "<span class=\"separator\"></span>";
            temp = temp + "<button class=\"btn-secondary btn-bg-white btn btn-small\" data-toggle=\"modal\" data-target=\"#colonne-groupe-modal\" type=\"button\" ><i class='material-symbols-rounded'>view_column</i> Colonne</button>";
            temp = temp + "<div class=\"modal fade\" id=\"colonne-groupe-modal\" tabindex=\"-1\" role=\"dialog\" aria-labelledby=\"colonne-modal\" aria-hidden=\"true\">\n  <div class=\"modal-dialog clavier\" role=\"document\">\n    <div class=\"modal-content\">\n       <div class=\"modal-body\">";
            temp = temp + "<div class='box' id=\"pagerecherche\">";
            temp = temp + "<div class='box-body'>";
            temp = temp + "<div class='tableauaffiche'>";
            temp = temp + "<h3 class='h520pxSemibold m-0' multi-lang>Choix des colonnes group&eacute;es &agrave; afficher</h3>";
            setNbRangee(2);
            int reste = (getChampGroupe()).Length % getNbRangee();
            int nombreLigne = 0;
            if (reste != 0)
            {
                nombreLigne = (getChampGroupe()).Length / getNbRangee() + 1;
            }
            else
            {
                nombreLigne = (getChampGroupe()).Length / getNbRangee();
            }
            for (int i = 0; i < nombreLigne; i++)
            {
                temp = temp + "<div class='input-container'>";
                for (int j = 0; j < getNbRangee() &&
                    i * getNbRangee() + j != (getChampGroupe()).Length; j++)
                {
                    Champ c = getChampGroupe()[i * getNbRangee() + j];
                    string classCssInputContainer = c.getEstMoitier() ? "form-input w-25" : "form-input";
                    temp = temp + "<div class='" + classCssInputContainer + "'>";
                    temp = temp + "<label class='input-label' for=" + c.getNom() + " multi-lang>" + c.getLibelleAfficheAnnotation() + "</label>";
                    temp = temp + c.getHtml();
                    temp = temp + "</div>";
                }
                temp = temp + "</div>";
            }
            temp = temp + "</div>";
            temp = temp + JString.valueOf(getHtmlTri());
            temp = temp + "<div class='box-footer borderless'>";
            temp = temp + "<input name='afficher' multi-lang value='Afficher' type='submit' class='btn btn-primary pull-right' id='btnListe'/>";
            temp = temp + "<button class='btn btn-secondary pull-right' style='margin-right:8px' type=\"reset\">R&eacute;initialiser</button>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "<button class='btn-exit' data-dismiss=\"modal\" type='button'><i class='fa fa-close'></i></button>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            temp = temp + "</div>";
            setHtmlGroupe(temp);
        }

        public virtual void gsetLibelleAffiche(string[] liste)
        {
            for (int i = 0; i < liste.Length; i++)
            {
                this.listeChamp[i].setLibelleAffiche(liste[i]);
            }
        }

        public virtual void setLibelleAffiche(string libelle, int numeroLib)
        {
            this.listeChamp[numeroLib].setLibelleAffiche(libelle);
        }

        public virtual void makeHtmlInsertTemplate()
        {
            string temp = "";
            temp = temp + getUploadForm();
            temp = temp + "<div class='col-md-12 cardradius input-container' >";
            for (int i = 0; i < (getListeChamp()).Length; i++)
            {
                Champ c = getListeChamp()[i];
                string troisiemeTd = "";
                if (c.getNom().compareToIgnoreCase("iduser") == 0)
                {
                    c.setVisible(false);
                }
                if (c.getVisible() == true)
                {
                    string labelAutre = c.getAutre();
                    c.setAutre("tabindex='" + (i + 1) + "'" + c.getAutre());
                    string classCssInputContainer = c.getEstMoitier() ? "form-input w-25" : "form-input";
                    temp = temp + "<div class='" + classCssInputContainer + "'>";
                    temp = temp + "<label multi-lang class='input-label' for='" + getListeChamp()[i].getLibelleAfficheAnnotation() + "' " + labelAutre + ">" + getListeChamp()[i].getLibelleAfficheAnnotation() + "</label>";
                    if (c.getPageAppel() != null && c.getPageAppel().compareToIgnoreCase("") != 0)
                    {
                        string autre = "";
                        if (c.getColFiltre() != null && c.getValFiltre() != null)
                        {
                            for (int j = 0; j < (c.getColFiltre()).Length; j++)
                            {
                                autre = autre + "&" + c.getColFiltre()[j] + "=" + c.getValFiltre()[j];
                            }
                        }
                        temp = temp + "<div class='d-flex gp-2 col-md-12 nopadding'>";
                        temp = temp + "<span class='input-span'>" + getListeChamp()[i].getInputHidden() + "</span>";
                        troisiemeTd = "<input name='choix' type='button' class='submit btnheight' onclick=pagePopUp('" + c.getPageAppel() + "?champReturn=" + c.getChampReturn() + "&apresLienPageAppel=" + c.getApresLienPageappel() + autre + "') value=... />";
                        temp = temp + "<span style='text-align:right;' class=''>" + troisiemeTd + "</span>";
                        temp = temp + "</div>";
                    }
                    else
                    {
                        temp = temp + "<span class='col-md-12 nopadding'>" + getListeChamp()[i].getHtmlInsert() + "</span>";
                    }
                    if (c.getTypeData() != null && c.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeDaty) == 0)
                    {
                        troisiemeTd = "<a href='javascript:cal.popup()'><img src='calendar/img/cal.gif' alt='Cliquez ici pour choisir une date' width=16 height=16 border=0 align='absmiddle' /></a>";
                        temp = temp + "<span>" + troisiemeTd + "</span>";
                    }
                    temp = temp + "</div>";
                }
            }
            temp = temp + "</div>";
            temp = temp + getHtmlAutocomplete();
            setHtmlInsert(temp);
        }

        public virtual void makeHtmlInsert()
        {
            makeHtmlInsertTemplate();
        }

        public virtual void makeHtmlAddTabIndex()
        {
            string temp = "";
            temp = temp + "<div class='row'>";
            temp = temp + "<div class='col-md-3'></div>";
            temp = temp + "<div class='col-md-6'>";
            temp = temp + "<div class='box-insert-amadia'>";
            temp = temp + "<div class='box box-primary'>";
            temp = temp + "<div class='box-body'>";
            temp = temp + "<table class='table '>";
            for (int i = 0; i < (getListeChamp()).Length; i++)
            {
                Champ c = getListeChamp()[i];
                string troisiemeTd = "";
                if (c.getNom().compareToIgnoreCase("iduser") == 0)
                {
                    c.setVisible(false);
                }
                if (c.getVisible() == true)
                {
                    c.setAutre("tabindex='" + (i + 1) + "'" + c.getAutre());
                    temp = temp + "<tr>";
                    temp = temp + "<th><label for='" + getListeChamp()[i].getLibelleAfficheAnnotation() + "' " + c.getAutre() + ">" + getListeChamp()[i].getLibelleAfficheAnnotation() + "</label></th>";
                    if (c.getPageAppel() != null && c.getPageAppel().compareToIgnoreCase("") != 0)
                    {
                        temp = temp + "<td>" + getListeChamp()[i].getInputHidden() + "</td>";
                        troisiemeTd = "<input name='choix' type='button' class='submit' onclick=pagePopUp('" + c.getPageAppel() + "?champReturn=" + c.getChampReturn() + "&apresLienPageAppel=" + c.getApresLienPageappel() + "') value=... />";
                        temp = temp + "<td>" + troisiemeTd + "</td>";
                    }
                    else
                    {
                        temp = temp + "<td>" + getListeChamp()[i].getHtmlInsert() + "</td>";
                    }
                    if (c.getTypeData() != null && c.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeDaty) == 0)
                    {
                        troisiemeTd = "<a href='javascript:cal.popup()'><img src='calendar/img/cal.gif' alt='Cliquez ici pour choisir une date' width=16 height=16 border=0 align='absmiddle' /></a>";
                        temp = temp + "<td>" + troisiemeTd + "</td>";
                    }
                    temp = temp + "</tr>";
                }
            }
            temp = temp + "</table>";
            temp = temp + "</div>";
            temp = temp + "<div class='box-footer'>";
            temp = temp + "<div class='box-footer borderless nopadding'>";
            temp = temp + "<button type='submit' name='Submit2' class='btn btn-primary pull-right' style='margin-right: 25px;' tabIndex='" + (getListeChamp()).Length + '\u0001' + "'>Ajouter</button> ";
            temp = temp + "<button type='reset' name='Submit2' class='btn btn-secondary pull-right' style='margin-right: 15px;' tabIndex='" + (getListeChamp()).Length + '\u0002' + "'>R&eacute;initialiser</button>";
            temp = temp + "</div></div></div></div></div>";
            temp = temp + "<div class='col-md-3'></div>";
            temp = temp + "</div>";
            setHtmlInsert(temp);
        }

        public virtual void makeHtmlInsertTabIndex()
        {
            makeHtmlInsertTabIndexTemplate();
        }

        public virtual void makeHtmlInsertTabIndexTemplate()
        {
                string temp = "";
                if (getRubrique() == null) {
                  if ((getListeChamp()).Length < 10 && getNbColonne() < 2) {
                    List<Champ> listeChampInvisible = new List<Champ>();
                    temp = temp + "<div class='row'>";
                    temp = temp + "<div class='col-md-4'></div>";
                    temp = temp + "<div class='col-md-4 cardradius'>";
                    temp = temp + "<h1 class=\"box-title cardtitle \" align=\"left\">" + getTitre() + "</h1>";
                    temp = temp + "<div class='row' >"; int i;
                    for (i = 0; i < (getListeChamp()).Length; i++) {
                      Champ c = getListeChamp()[i];
                      string troisiemeTd = "";
                      if (c.getNom().compareToIgnoreCase("iduser") == 0) {
                        c.setVisible(false);
                      }
                      if (c.getNom().compareToIgnoreCase("motsClesss") == 0) {
                        c.setVisible(false);
                      }
                      if (c.getVisible() == true) {
                        string labelAutre = c.getAutre();
                        c.setAutre("tabindex='" + (i + 1) + "'" + c.getAutre());
                        string classCssInputContainer = c.getEstMoitier() ? "form-input w-25" : "form-input";
                        temp = temp + "<div class='" + classCssInputContainer + "'>";
                        temp = temp + "<label class='input-label' for='" + getListeChamp()[i].getLibelleAfficheAnnotation() + "' " + labelAutre + ">" + getListeChamp()[i].getLibelleAfficheAnnotation() + "</label>";
                        if (c.getPageAppel() != null && c.getPageAppel().compareToIgnoreCase("") != 0) {
                          string autre = "";
                          if (c.getColFiltre() != null && c.getValFiltre() != null) {
                            for (int j = 0; j < (c.getColFiltre()).Length; j++) {
                              autre = autre + "&" + c.getColFiltre()[j] + "=" + c.getValFiltre()[j];
                            }
                          }
                          temp = temp + "<div class='d-flex gp-2 col-md-12 nopadding'>";
                          temp = temp + "<span class='input-span'>" + getListeChamp()[i].getInputHidden() + "</span>";
                          troisiemeTd = "<input name='choix' type='button' class='submit btnheight' onclick=pagePopUp('" + c.getPageAppel() + "?champReturn=" + c.getChampReturn() + "&apresLienPageAppel=" + c.getApresLienPageappel() + autre + "') value=... />";
                          temp = temp + "<span style='text-align:right;' class=''>" + troisiemeTd + "</span>";
                          temp = temp + "</div>";
                        }
                        else {
                          temp = temp + "<span class='col-md-12 nopadding'>" + getListeChamp()[i].getHtmlInsert() + "</span>";
                        }
                        if (c.getTypeData() != null && c.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeDaty) == 0) {
                          troisiemeTd = "<a href='javascript:cal.popup()'><img src='calendar/img/cal.gif' alt='Cliquez ici pour choisir une date' width=16 height=16 border=0 align='absmiddle' /></a>";
                          temp = temp + "<span>" + troisiemeTd + "</span>";
                        }
                        temp = temp + "</div>";
                      }
                      if (!c.getVisible())
                      {
                        listeChampInvisible.add(c);
                      }
                    }
                    temp = temp + "<div class='box-footer borderless nopadding'>";
                    temp = temp + "<button type='submit' name='Submit2' class='btn btn-primary pull-right' style='margin-right: 0;margin-top: 1rem;' tabIndex='" + (getListeChamp()).Length + '\u0001' + "' multi-lang>Enregistrer</button> ";
                    temp = temp + "<button type='reset' name='Submit2' class='btn btn-secondary pull-right' style='margin-right: 15px;margin-top: 1rem;' tabIndex='" + (getListeChamp()).Length + '\u0002' + "' multi-lang>R&eacute;initialiser</button>";
                    temp = temp + "</div>";
                    temp = temp + "</div>";
                    temp = temp + "</div>";
                    temp = temp + "<div class='col-md-4'></div>";
                    temp = temp + "</div>";
                    for (i = 0; i < listeChampInvisible.size(); i++) {
                      temp = temp + "<input name='" + ((Champ)listeChampInvisible.get(i)).getNom() + "' type='hidden' class=" + ((Champ)listeChampInvisible.get(i)).getCss() + "  id=" + ((Champ)listeChampInvisible.get(i)).getNom() + " value='" + ((Champ)listeChampInvisible.get(i)).getValeur() + "' " + ((Champ)listeChampInvisible.get(i)).getAutre() + ">";
                    }
                  } else {
                    temp = temp + "<div class='col-md-12 cardradius' >";
                    temp = temp + "<div class='input-container' >";
                    List<Champ> listeChampInvisible = new List<Champ>(); int i;
                    for (i = 0; i < (getListeChamp()).Length; i++) {
                      Champ c = getListeChamp()[i];
                      string troisiemeTd = "";
                      if (c.getNom().compareToIgnoreCase("iduser") == 0) {
                        c.setVisible(false);
                      }
                      if (c.getNom().compareToIgnoreCase("motsClesss") == 0) {
                        c.setVisible(false);
                      }
                      if (c.getVisible() == true) {
                        string labelAutre = c.getAutre();
                        c.setAutre("tabindex='" + (i + 1) + "'" + c.getAutre());
                        string classCssInputContainer = c.getEstMoitier() ? "form-input w-25" : "form-input";
                        temp = temp + "<div class='" + classCssInputContainer + "'>";
                        temp = temp + "<label multi-lang class='input-label' for='" + getListeChamp()[i].getLibelleAfficheAnnotation() + "' " + labelAutre + ">" + getListeChamp()[i].getLibelleAfficheAnnotation() + "</label>";
                        if (c.getPageAppel() != null && c.getPageAppel().compareToIgnoreCase("") != 0) {
                          string autre = "";
                          if (c.getColFiltre() != null && c.getValFiltre() != null) {
                            for (int j = 0; j < (c.getColFiltre()).Length; j++) {
                              autre = autre + "&" + c.getColFiltre()[j] + "=" + c.getValFiltre()[j];
                            }
                          }
                          temp = temp + "<div class='d-flex gp-2 col-md-12 nopadding'>";
                          temp = temp + "<span class='input-span'>" + getListeChamp()[i].getInputHidden() + "</span>";
                          troisiemeTd = "<input name='choix' type='button' class='submit btnheight' onclick=pagePopUp('" + c.getPageAppel() + "?champReturn=" + c.getChampReturn() + "&apresLienPageAppel=" + c.getApresLienPageappel() + autre + "') value=... />";
                          temp = temp + "<span style='text-align:right;' class=''>" + troisiemeTd + "</span>";
                          temp = temp + "</div>";
                        }
                        else {
                          temp = temp + "<span class='d-flex gap-2'>" + getListeChamp()[i].getHtmlInsert() + "</span>";
                        }
                        if (c.getTypeData() != null && c.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeDaty) == 0) {
                          troisiemeTd = "<a href='javascript:cal.popup()'><img src='calendar/img/cal.gif' alt='Cliquez ici pour choisir une date' width=16 height=16 border=0 align='absmiddle' /></a>";
                          temp = temp + "<span>" + troisiemeTd + "</span>";
                        }
                        temp = temp + "</div>";
                      }
                      if (!c.getVisible())
                      {
                        listeChampInvisible.add(c);
                      }
                    }
                    temp = temp + "</div>";
                    temp = temp + "<div class='box-footer borderless nopadding' style='margin-top: 1rem;'>";
                    temp = temp + "<button type='submit' name='Submit2' class='btn btn-primary pull-right' style='margin-right: 0;' tabIndex='" + (getListeChamp()).Length + '\u0001' + "' multi-lang>Enregistrer</button> ";
                    temp = temp + "<button type='reset' name='Submit2' class='btn btn-secondary pull-right' style='margin-right: 15px;' tabIndex='" + (getListeChamp()).Length + '\u0002' + "' multi-lang>R&eacute;initialiser</button>";
                    temp = temp + "</div>";
                    temp = temp + "</div>";
                    for (i = 0; i < listeChampInvisible.size(); i++) {
                      temp = temp + "<input name='" + ((Champ)listeChampInvisible.get(i)).getNom() + "' type='hidden' class=" + ((Champ)listeChampInvisible.get(i)).getCss() + "  id=" + ((Champ)listeChampInvisible.get(i)).getNom() + " value='" + ((Champ)listeChampInvisible.get(i)).getValeur() + "' " + ((Champ)listeChampInvisible.get(i)).getAutre() + ">";
                    }
                  }
                }
                else {
                  HashSet<string> champsAssignes = new HashSet<string>();
                  foreach (KeyValuePair<string, string[]> entry in getRubrique().entrySet()) {
                    foreach (string nomChamp in (string[])entry.getValue()) {
                      champsAssignes.add(nomChamp.toLowerCase());
                    }
                  }
                  bool hasAutres = false;
                  for (int i = 0; i < (getListeChamp()).Length; i++) {
                    Champ champ = getListeChamp()[i];
                    if (!champsAssignes.contains(champ.getNom().toLowerCase()) && champ.getVisible()) {
                      hasAutres = true;
                      break;
                    }
                  }
                  int nombreRubriques = getRubrique().size();
                  if (hasAutres) {
                    nombreRubriques++;
                  }
                  int indexRubrique = 0;
                  foreach (KeyValuePair<string, string[]> entry in getRubrique().entrySet()) {
                    indexRubrique++;
                    string titreRubrique = entry.getKey();
                    string[] nomsChamps = entry.getValue();
                    bool estDerniereRubrique = (indexRubrique == nombreRubriques);
                    temp = temp + "<div class='rubrique-section' style='margin-bottom: 25px;'>";
                    temp = temp + "<div class='rubrique-header' style='padding-top: 8px;'>";
                    temp = temp + "<h5 class='Body14pxSemiBold' >" + titreRubrique + "</h5>";
                    temp = temp + "</div>";
                    if ((getListeChamp()).Length < 10 && getNbColonne() < 2) {
                      temp = temp + "<div class='row'>";
                      temp = temp + "<div class='col-md-4'></div>";
                      temp = temp + "<div class='col-md-4 cardradius'>";
                      temp = temp + "<h1 class=\"box-title cardtitle \" align=\"left\">" + getTitre() + "</h1>";
                      temp = temp + "<div class='row' >";
                    } else {
                      temp = temp + "<div class='col-md-12 cardradius' style='margin-bottom: 2em;'>";
                      temp = temp + "<div class='input-container' >";
                    }
                    for (int j = 0; j < (getListeChamp()).Length; j++) {
                      Champ c = getListeChamp()[j];
                      bool appartientRubrique = false;
                      foreach (string nomChamp in nomsChamps) {
                        if (c.getNom().equalsIgnoreCase(nomChamp)) {
                          appartientRubrique = true;
                          break;
                        }
                      }
                      if (appartientRubrique) {
                        string troisiemeTd = "";
                        if (c.getNom().compareToIgnoreCase("iduser") == 0) {
                          c.setVisible(false);
                        }
                        if (c.getVisible() == true) {
                          string labelAutre = c.getAutre();
                          c.setAutre("tabindex='" + (j + 1) + "'" + c.getAutre());
                          string classCssInputContainer = c.getEstMoitier() ? "form-input w-25" : "form-input";
                          temp = temp + "<div class='" + classCssInputContainer + "'>";
                          temp = temp + "<label class='input-label' for='" + getListeChamp()[j].getLibelleAfficheAnnotation() + "' " + labelAutre + ">" + getListeChamp()[j].getLibelleAfficheAnnotation() + "</label>";
                          if (c.getPageAppel() != null && c.getPageAppel().compareToIgnoreCase("") != 0) {
                            string autre = "";
                            if (c.getColFiltre() != null && c.getValFiltre() != null) {
                              for (int k = 0; k < (c.getColFiltre()).Length; k++) {
                                autre = autre + "&" + c.getColFiltre()[k] + "=" + c.getValFiltre()[k];
                              }
                            }
                            temp = temp + "<div class='d-flex gp-2 col-md-12 nopadding'>";
                            temp = temp + "<span class='input-span'>" + getListeChamp()[j].getInputHidden() + "</span>";
                            troisiemeTd = "<input name='choix' type='button' class='submit btnheight' onclick=pagePopUp('" + c.getPageAppel() + "?champReturn=" + c.getChampReturn() + "&apresLienPageAppel=" + c.getApresLienPageappel() + autre + "') value=... />";
                            temp = temp + "<span style='text-align:right;' class=''>" + troisiemeTd + "</span>";
                            temp = temp + "</div>";
                          }
                          else if ((getListeChamp()).Length < 10 && getNbColonne() < 2) {
                            temp = temp + "<span class='col-md-12 nopadding'>" + getListeChamp()[j].getHtmlInsert() + "</span>";
                          } else {
                            temp = temp + "<span class='d-flex gap-2'>" + getListeChamp()[j].getHtmlInsert() + "</span>";
                          }
                          if (c.getTypeData() != null && c.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeDaty) == 0) {
                            troisiemeTd = "<a href='javascript:cal.popup()'><img src='calendar/img/cal.gif' alt='Cliquez ici pour choisir une date' width=16 height=16 border=0 align='absmiddle' /></a>";
                            temp = temp + "<span>" + troisiemeTd + "</span>";
                          }
                          temp = temp + "</div>";
                        }
                      }
                    }
                    if (estDerniereRubrique) {
                      if ((getListeChamp()).Length < 10 && getNbColonne() < 2) {
                        temp = temp + "<div class='box-footer borderless nopadding'>";
                        temp = temp + "<button type='submit' name='Submit2' class='btn btn-primary pull-right' style='margin-right: 0;margin-top: 1rem;' tabIndex='" + (getListeChamp()).Length + '\u0001' + "' multi-lang>Enregistrer</button> ";
                        temp = temp + "<button type='reset' name='Submit2' class='btn btn-secondary pull-right' style='margin-right: 15px;margin-top: 1rem;' tabIndex='" + (getListeChamp()).Length + '\u0002' + "' multi-lang>R&eacute;initialiser</button>";
                        temp = temp + "</div>";
                        temp = temp + "</div>";
                        temp = temp + "</div>";
                        temp = temp + "<div class='col-md-4'></div>";
                        temp = temp + "</div>";
                      } else {
                        temp = temp + "</div>";
                        temp = temp + "<div class='box-footer borderless nopadding' style='margin-top: 1rem;'>";
                        temp = temp + "<button type='submit' name='Submit2' class='btn btn-primary pull-right' style='margin-right: 0;' tabIndex='" + (getListeChamp()).Length + '\u0001' + "' multi-lang>Enregistrer</button> ";
                        temp = temp + "<button type='reset' name='Submit2' class='btn btn-secondary pull-right' style='margin-right: 15px;' tabIndex='" + (getListeChamp()).Length + '\u0002' + "' multi-lang>R&eacute;initialiser</button>";
                        temp = temp + "</div>";
                        temp = temp + "</div>";
                      }
                    }
                    else if ((getListeChamp()).Length < 10 && getNbColonne() < 2) {
                      temp = temp + "</div>";
                      temp = temp + "</div>";
                      temp = temp + "<div class='col-md-4'></div>";
                      temp = temp + "</div>";
                    } else {
                      temp = temp + "</div>";
                      temp = temp + "</div>";
                    }
                    temp = temp + "</div>";
                  }
                  if (hasAutres) {
                    temp = temp + "<div class='rubrique-section' style='margin-bottom: 25px;'>";
                    temp = temp + "<div class='rubrique-header' style='padding-top: 8px;'>";
                    temp = temp + "<h5 class='Body14pxSemiBold' >Autres</h5>";
                    temp = temp + "</div>";
                    if ((getListeChamp()).Length < 10 && getNbColonne() < 2) {
                      temp = temp + "<div class='row'>";
                      temp = temp + "<div class='col-md-4'></div>";
                      temp = temp + "<div class='col-md-4 cardradius'>";
                      temp = temp + "<h1 class=\"box-title cardtitle \" align=\"left\">" + getTitre() + "</h1>";
                      temp = temp + "<div class='row' >";
                    } else {
                      temp = temp + "<div class='col-md-12 cardradius' >";
                      temp = temp + "<div class='input-container' >";
                    }
                    for (int j = 0; j < (getListeChamp()).Length; j++) {
                      Champ c = getListeChamp()[j];
                      if (!champsAssignes.contains(c.getNom().toLowerCase()) && c.getVisible()) {
                        string troisiemeTd = "";
                        if (c.getNom().compareToIgnoreCase("iduser") == 0) {
                          c.setVisible(false);
                        }
                        if (c.getVisible() == true) {
                          string labelAutre = c.getAutre();
                          c.setAutre("tabindex='" + (j + 1) + "'" + c.getAutre());
                          string classCssInputContainer = c.getEstMoitier() ? "form-input w-25" : "form-input";
                          temp = temp + "<div class='" + classCssInputContainer + "'>";
                          temp = temp + "<label class='input-label' for='" + getListeChamp()[j].getLibelleAfficheAnnotation() + "' " + labelAutre + ">" + getListeChamp()[j].getLibelleAfficheAnnotation() + "</label>";
                          if (c.getPageAppel() != null && c.getPageAppel().compareToIgnoreCase("") != 0) {
                            string autre = "";
                            if (c.getColFiltre() != null && c.getValFiltre() != null) {
                              for (int k = 0; k < (c.getColFiltre()).Length; k++) {
                                autre = autre + "&" + c.getColFiltre()[k] + "=" + c.getValFiltre()[k];
                              }
                            }
                            temp = temp + "<div class='d-flex gp-2 col-md-12 nopadding'>";
                            temp = temp + "<span class='input-span'>" + getListeChamp()[j].getInputHidden() + "</span>";
                            troisiemeTd = "<input name='choix' type='button' class='submit btnheight' onclick=pagePopUp('" + c.getPageAppel() + "?champReturn=" + c.getChampReturn() + "&apresLienPageAppel=" + c.getApresLienPageappel() + autre + "') value=... />";
                            temp = temp + "<span style='text-align:right;' class=''>" + troisiemeTd + "</span>";
                            temp = temp + "</div>";
                          }
                          else if ((getListeChamp()).Length < 10 && getNbColonne() < 2) {
                            temp = temp + "<span class='col-md-12 nopadding'>" + getListeChamp()[j].getHtmlInsert() + "</span>";
                          } else {
                            temp = temp + "<span class='d-flex gap-2'>" + getListeChamp()[j].getHtmlInsert() + "</span>";
                          }
                          if (c.getTypeData() != null && c.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeDaty) == 0) {
                            troisiemeTd = "<a href='javascript:cal.popup()'><img src='calendar/img/cal.gif' alt='Cliquez ici pour choisir une date' width=16 height=16 border=0 align='absmiddle' /></a>";
                            temp = temp + "<span>" + troisiemeTd + "</span>";
                          }
                          temp = temp + "</div>";
                        }
                      }
                    }
                    if ((getListeChamp()).Length < 10 && getNbColonne() < 2) {
                      temp = temp + "<div class='box-footer borderless nopadding'>";
                      temp = temp + "<button type='submit' name='Submit2' class='btn btn-primary pull-right' style='margin-right: 0;margin-top: 1rem;' tabIndex='" + (getListeChamp()).Length + '\u0001' + "' multi-lang>Enregistrer</button> ";
                      temp = temp + "<button type='reset' name='Submit2' class='btn btn-secondary pull-right' style='margin-right: 15px;margin-top: 1rem;' tabIndex='" + (getListeChamp()).Length + '\u0002' + "' multi-lang>R&eacute;initialiser</button>";
                      temp = temp + "</div>";
                      temp = temp + "</div>";
                      temp = temp + "</div>";
                      temp = temp + "<div class='col-md-4'></div>";
                      temp = temp + "</div>";
                    } else {
                      temp = temp + "</div>";
                      temp = temp + "<div class='box-footer borderless nopadding' style='margin-top: 1rem;'>";
                      temp = temp + "<button type='submit' name='Submit2' class='btn btn-primary pull-right' style='margin-right: 0;' tabIndex='" + (getListeChamp()).Length + '\u0001' + "' multi-lang>Enregistrer</button> ";
                      temp = temp + "<button type='reset' name='Submit2' class='btn btn-secondary pull-right' style='margin-right: 15px;' tabIndex='" + (getListeChamp()).Length + '\u0002' + "' multi-lang>R&eacute;initialiser</button>";
                      temp = temp + "</div>";
                      temp = temp + "</div>";
                    }
                    temp = temp + "</div>";
                  }
                }
                temp = temp + getHtmlAutocomplete();
                temp = temp + getHtmlChampInvisible();
                setHtmlInsert(temp);
        }

        public virtual void makeHtmlInsertSimple()
        {
                string temp = "";
                int nb2 = (getListeChamp()).Length / 2;
                for (int i = 0; i < (getListeChamp()).Length; i++) {
                  Champ c = getListeChamp()[i];
                  string troisiemeTd = "";
                  if (c.getNom().compareToIgnoreCase("iduser") == 0) {
                    c.setVisible(false);
                  }
                  if (c.getVisible() == true) {
                    c.setAutre("tabindex='" + (i + 1) + "'" + c.getAutre());
                    temp = temp + "<div class=\"form-group col-lg-4 col-md-6 col-sm-6 btn-group-container p-1\">";
                    temp = temp + "<label class='apj-label' for='" + getListeChamp()[i].getLibelleAfficheAnnotation() + "' " + c.getAutre() + ">" + getListeChamp()[i].getLibelleAfficheAnnotation() + "</label>";
                    if (c.getPageAppel() != null && c.getPageAppel().compareToIgnoreCase("") != 0) {
                      string autre = "";
                      if (c.getColFiltre() != null && c.getValFiltre() != null) {
                        for (int j = 0; j < (c.getColFiltre()).Length; j++) {
                          autre = autre + "&" + c.getColFiltre()[j] + "=" + c.getValFiltre()[j];
                        }
                      }
                      troisiemeTd = "<div class=\"apj-pop-up-container\">";
                      troisiemeTd = troisiemeTd + getListeChamp()[i].getInputHidden();
                      troisiemeTd = troisiemeTd + "<input name='choix' type='button' class='apj-pop-up btn btn-apj-primary' onclick=pagePopUp('" + c.getPageAppel() + "?champReturn=" + c.getChampReturn() + "&apresLienPageAppel=" + c.getApresLienPageappel() + autre + "') value=\"...\" />";
                      troisiemeTd = troisiemeTd + "</div>";
                      temp = temp + troisiemeTd;
                    } else {
                      temp = temp + getListeChamp()[i].getHtmlInsert();
                    }
                    if (c.getTypeData() != null && c.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeDaty) == 0) {
                      troisiemeTd = "<a href='javascript:cal.popup()'><img src='calendar/img/cal.gif' alt='Cliquez ici pour choisir une date' width=16 height=16 border=0 align='absmiddle' /></a>";
                      temp = temp + troisiemeTd;
                    }
                    temp = temp + "</div>";
                  }
                }
                temp = temp + "<div class=\"form-group p-1 col-lg-12 col-md-12 col-sm-12 d-flex justify-content-end align-items-center filter-option \">";
                temp = temp + "<button type='reset' name='Submit2' class='btn btn-apj-primary' tabIndex='" + (getListeChamp()).Length + '\u0002' + "' multi-lang>R&eacute;initialiser</button>";
                temp = temp + "<button type='submit' name='Submit2' class='btn btn-apj-secondary' tabIndex='" + (getListeChamp()).Length + '\u0001' + "' multi-lang>Enregistrer</button> ";
                temp = temp + "</div>";
                temp = temp + getHtmlAutocomplete();
                temp = temp + getHtmlChampInvisible();
                setHtmlInsert(temp);
        }

        public virtual List<Champ> getChampInvisible()
        {
                List<Champ> lc = new List<Champ>();
                foreach (Champ c in getListeChamp()) {
                  if (!c.getVisible()) lc.add(c);
                }
                return lc;
        }

        public virtual string getHtmlChampInvisible()
        {
                string retour = "";
                List<Champ> lc = getChampInvisible();
                foreach (Champ c in lc)
                {
                  retour = retour + c.getHtml();
                }
                return retour;
        }

        public virtual string getHtmlAutocomplete()
        {
                string retour = "<script>";
                if ((getListeChamp()).Length > 0) {
                  Dictionary<string, string> map = new Dictionary<string, string>();
                  for (int j = 0; j < (getListeChamp()).Length; j++) {
                    Champ cTemp = getListeChamp()[j];
                    if (cTemp.getValeur_ac() != null) {
                      map.put("data_" + cTemp.getNom(), cTemp.getValeur_ac());
                    }
                  }
                  foreach (KeyValuePair<string, string> me in map.entrySet()) {
                    retour = retour + "var " + me.getKey() + " = " + me.getValue() + "; \n";
                  }
                }
                retour = retour + " jQuery(document).ready(function () {";
                for (int i = 0; i < (getListeChamp()).Length; i++) {
                  Champ c = getListeChamp()[i];
                  if (c.getValeur_ac() != null && c.getPageAppel() != null && c.getPageAppel().compareToIgnoreCase("") != 0) {
                    string nameInput = "";
                    string[] valColonne = c.getNom().split("_");
                    if (valColonne.Length > 1 && Utilitaire.checkNumber(valColonne[1])) {
                      nameInput = valColonne[0] + "libelle_" + valColonne[1];
                    } else {
                      nameInput = c.getNom() + "libelle";
                    }
                    retour = retour + "$(document).on('keydown', '#" + nameInput + "', function (e) {\n            var keyCode = e.keyCode || e.which;\n            if ((keyCode == 9 || keyCode == 13)) {\n                var prest = $('#" + nameInput + "').val();\n                if (prest != null && prest.trim() != \"\") {\n                    var temp = prest.split(\"::\");\n                    $('#" + nameInput + "').val(temp[0].trim());\n                }\n\n            } else {\n                $('#" + nameInput + "').autocomplete({\n                    source: function (request, response) {\n                         var matches = $.map(data_" + c.getNom() + ", function (acItem) {\n                            if (acItem.toUpperCase().indexOf(request.term.toUpperCase()) === 0) {\n                                return acItem;\n                            }\n                        });\n                        response(matches);\n                    },\n                    minLength: 0,\n                    select: function (e, ui) {\n                        var selectedObj = ui.item;\n                        var prest = selectedObj.value;\n                        var temp = prest.split(\"::\");\n                        var compte = temp[1].trim();\n$('#" + nameInput + "').focusout(function() {                         $('#" + nameInput + "').val(compte);\n                        console.log(compte);\n                        console.log(selectedObj);\n                        console.log(prest);\n                        console.log(temp);\n                        document.querySelector('input[name=\"" + nameInput + "auto\"]').value = compte;\n});                    }\n                });\n            }\n        });";
                  }
                  else if (c.getValeur_ac() != null) {
                    retour = retour + "$(document).on('keydown', '#" + c.getNom() + "', function (e) {\n            var keyCode = e.keyCode || e.which;\n            if ((keyCode == 9 || keyCode == 13)) {\n                var prest = $('#" + c.getNom() + "').val();\n                if (prest != null && prest.trim() != \"\") {\n                    var temp = prest.split(\"::\");\n                    $('#" + c.getNom() + "').val(temp[0].trim());\n                }\n\n            } else {\n                $('#" + c.getNom() + "').autocomplete({\n                    source: function (request, response) {\n                        var matches = $.map(data_" + c.getNom() + ", function (acItem) {\n                            if (acItem.toUpperCase().indexOf(request.term.toUpperCase()) === 0) {\n                                return acItem;\n                            }\n                        });\n                        response(matches);\n                    },\n                    minLength: 0,\n                    select: function (e, ui) {\n                        var selectedObj = ui.item;\n                        var prest = selectedObj.value;\n                        var temp = prest.split(\"::\");\n                        var compte = temp[1].trim();\n$('#" + c.getNom() + "').focusout(function() {                         $('#" + c.getNom() + "').val(compte);\n                        console.log(compte);\n                        console.log(selectedObj);\n                        console.log(prest);\n                        console.log(temp);\n                        document.querySelector('input[name=\"" + c.getNom() + "auto\"]').value = compte;\n});                    }\n                });\n            }\n        });";
                  }
                  retour = retour + c.getAutocompleteDynamiqueJs();
                }
                retour = retour + "}); </script>";
                return retour;
        }

        public virtual void makeHtmlUpdateTableauIndex()
        {
                string temp = "";
                temp = temp + "<div class='row'>";
                temp = temp + "<div class='row col-md-12'>";
                temp = temp + "<div class='box'>";
                temp = temp + "<div class='box box-primary'>";
                temp = temp + "<div class='box-body'>";
                temp = temp + "<table class=\"table \">";
                temp = temp + "<tr>";
                for (int i = 0; i < (getListeChamp()).Length; i++) {
                  Champ c = getListeChamp()[i];
                  if (c.getVisible() == true) {
                    c.setAutre("tabindex='" + (i + 1) + "'" + c.getAutre());
                    temp = temp + "<th style='background-color:#103a8e'><label for='" + getListeChamp()[i].getLibelleAfficheAnnotation() + "' " + c.getAutre() + ">" + getListeChamp()[i].getLibelleAfficheAnnotation() + "</label></th>";
                  }
                }
                temp = temp + "</tr>";
                for (int iLigne = 0; iLigne < getNbLigne(); iLigne++) {
                  string troisiemeTd = "";
                  temp = temp + "<tr>";
                  for (int iCol = 0; iCol < (getListeChamp()).Length; iCol++) {
                    Champ ch = getListeChamp()[iCol];
                    temp = temp + "<td>" + getListeChampTableau()[iLigne][iCol].getHtmlTableauInsert(iLigne) + "</td>";
                    if (ch.getPageAppel() != null && ch.getPageAppel().compareToIgnoreCase("") != 0) {
                      troisiemeTd = "<input name='choix' type='button' class='submit btnheight' onclick=pagePopUp('" + ch.getPageAppel() + "?champReturn=" + ch.getNom() + "_" + iLigne + "') value=... />";
                      temp = temp + "<td>" + troisiemeTd + "</td>";
                    }
                    if (ch.getTypeData() != null && ch.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeDaty) == 0) {
                      troisiemeTd = "<a href='javascript:cal.popup()'><img src='calendar/img/cal.gif' alt='Cliquez ici pour choisir une date' width=16 height=16 border=0 align='absmiddle' /></a>";
                      temp = temp + "<td>" + troisiemeTd + "</td>";
                    }
                  }
                  temp = temp + "</tr>";
                }
                temp = temp + "</table>";
                temp = temp + "</div>";
                temp = temp + "<div class='box-footer'>";
                temp = temp + "<div class='box-footer borderless nopadding'>";
                temp = temp + "<button type='submit' name='Submit2' class='btn btn-success pull-right' style='margin-right: 25px;' tabIndex='" + (getListeChamp()).Length + '\u0001' + "'>Modifier</button> ";
                temp = temp + "</div>";
                temp = temp + "</div>";
                temp = temp + "</div>";
                temp = temp + "</div>";
                temp = temp + "</div>";
                temp = temp + "</div>";
                setHtmlTableauInsert(temp);
        }

        public virtual string getBoutonsValiderAnnulerTabIndex()
        {
                string temp = "";
                temp = temp + "<input type='submit' name='Submit2' value='valider' class='submit' tabIndex='" + (getListeChamp()).Length + '\u0001' + "'>";
                temp = temp + "<input type='reset' name='Submit2' value='Annuler' class='submit' tabIndex='" + (getListeChamp()).Length + '\u0002' + "'>";
                return temp;
        }

        public virtual string getListeCritereString()
        {
                string retour = "";
                for (int i = 0; i < (getListeChamp()).Length; i++) {
                  Champ temp = getListeChamp()[i];
                  string valeur = temp.getValeur();
                  if (temp.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeTexte) == 0) {
                    valeur = Utilitaire.remplacePourcentage(valeur);
                  }
                  retour = retour + "&" + temp.getNom() + "=" + valeur;
                }
                if (getChampGroupe() != null) {
                  for (int j = 0; j < (getChampGroupe()).Length; j++) {
                    Champ temp = getChampGroupe()[j];
                    string valeur = temp.getValeur();
                    if (temp.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeTexte) == 0) {
                      valeur = Utilitaire.remplacePourcentage(valeur);
                    }
                    retour = retour + "&" + temp.getNom() + "=" + valeur;
                  }
                }
                if (getChampTableauAff() != null) {
                  for (int j = 0; j < (getChampTableauAff()).Length; j++) {
                    Champ temp = getChampTableauAff()[j];
                    string valeur = temp.getValeur();
                    if (temp.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeTexte) == 0) {
                      valeur = Utilitaire.remplacePourcentage(valeur);
                    }
                    retour = retour + "&" + temp.getNom() + "=" + valeur;
                  }
                }
                return retour;
        }

        public virtual string getListeCritereStringCheckbox(PageRecherche pr)
        {
                string retour = "";
                for (int i = 0; i < (getListeChamp()).Length; i++) {
                  Champ temp = getListeChamp()[i];
                  if (temp.getEstMultiple()) {
                    string[] valeurs = pr.getReq().getParameterValues(temp.getNom());
                    if (valeurs != null && valeurs.Length > 0 && !valeurs[0].isEmpty()) {
                      for (int j = 0; j < valeurs.Length; j++) {
                        retour = retour + "&" + temp.getNom() + "=" + valeurs[j];
                      }
                    }
                  } else {
                    string valeur = temp.getValeur();
                    if (temp.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeTexte) == 0) {
                      valeur = Utilitaire.remplacePourcentage(valeur);
                    }
                    retour = retour + "&" + temp.getNom() + "=" + valeur;
                  }
                }
                if (getChampGroupe() != null) {
                  for (int j = 0; j < (getChampGroupe()).Length; j++) {
                    Champ temp = getChampGroupe()[j];
                    string valeur = temp.getValeur();
                    if (temp.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeTexte) == 0) {
                      valeur = Utilitaire.remplacePourcentage(valeur);
                    }
                    retour = retour + "&" + temp.getNom() + "=" + valeur;
                  }
                }
                if (getChampTableauAff() != null) {
                  for (int j = 0; j < (getChampTableauAff()).Length; j++) {
                    Champ temp = getChampTableauAff()[j];
                    string valeur = temp.getValeur();
                    if (temp.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeTexte) == 0) {
                      valeur = Utilitaire.remplacePourcentage(valeur);
                    }
                    retour = retour + "&" + temp.getNom() + "=" + valeur;
                  }
                }
                return retour;
        }

        public virtual void getAllDataFille(Connection c)
        {
            BeanChamp[] champfle = ListeColonneTable.getFromListe(getObjet(), c);
                int nbChampFille = champfle.Length;
                for (int i = 0; i < (getListeChamp()).Length; i++) {
                  if (i < nbChampFille) {
                    getListeChamp()[i].findData(c);
                    getListeChamp()[i].findDataAutoComplete(c);
                    getListeChamp()[i].findAutocompleteDisplayValue(c);
                  }
                  else {
                    getListeChamp()[i].setBase(getListeChamp()[i % nbChampFille].getBase());
                    getListeChamp()[i].setTab_ac(getListeChamp()[i % nbChampFille].getTab_ac());
                    getListeChamp()[i].findAutocompleteDisplayValue(c);
                  }
                }
        }

        public virtual void getAllData(Connection c)
        {
                for (int i = 0; i < (getListeChamp()).Length; i++) {
                  if (!isEstFille()) {
                    getListeChamp()[i].findData(c);
                    getListeChamp()[i].findDataAutoComplete(c);
                    getListeChamp()[i].findAutocompleteDisplayValue(c);
                  }
                }
        }

        public virtual Champ[] getListeChamp()
        {
            return this.listeChamp;
        }

        public virtual void setListeChamp(Champ[] listeChamp)
        {
            this.listeChamp = listeChamp;
            foreach (Champ c in listeChamp)
            {
                c.setFormulaire(this);
            }
        }

        public virtual void ajouterLignes(int nombreLigne)
        {
                if (this.listeChamp == null || this.listeChamp.Length == 0 || getNbLigne() <= 0 || nombreLigne <= 0) {
                  return;
                }
                int nombreChampsParLigne = getNombreChampsParLigne();
                Champ[] champs = new Champ[this.listeChamp.Length + nombreLigne * nombreChampsParLigne];
                JSystem.arraycopy(this.listeChamp, 0, champs, 0, this.listeChamp.Length);
                int premiereLigne = getNbLigne();
                for (int ligne = premiereLigne; ligne < premiereLigne + nombreLigne; ligne++) {
                  int ligneSource = ligne % premiereLigne;
                  for (int colonne = 0; colonne < nombreChampsParLigne; colonne++) {
                    Champ source = this.listeChamp[ligneSource * nombreChampsParLigne + colonne];
                    string nom = source.getNom().substring(0, source.getNom().lastIndexOf('_')) + "_" + ligne;
                    champs[this.listeChamp.Length + (ligne - premiereLigne) * nombreChampsParLigne + colonne] = source.copierConfiguration(nom);
                  }
                }
                setListeChamp(champs);
                setNbLigne(premiereLigne + nombreLigne);
        }

        private int getNombreChampsParLigne()
        {
            return this.listeChamp.Length / getNbLigne();
        }

        public virtual Champ[][] getListeChampTableau()
        {
            return this.listeChampTableau;
        }

        public virtual void setListeChampTableau(Champ[][] listeChamp)
        {
            this.listeChampTableau = listeChamp;
        }

        public virtual void setId(string id)
        {
            this.id = id;
        }

        public virtual string getId()
        {
            return this.id;
        }

        public virtual void setNbRangee(int nbRangee)
        {
            this.nbRangee = nbRangee;
        }

        public virtual int getNbRangee()
        {
            return this.nbRangee;
        }

        public virtual void setHtml(string html)
        {
            this.html = html;
        }

        public virtual string getHtml()
        {
            if (this.html == null || this.html.compareToIgnoreCase("") == 0)
            {
                makeHtml();
            }
            return JString.valueOf(this.html) + getHtmlChampCacheSupplementaire();
        }

        public virtual void setTailleTableau(string tailleTableau)
        {
            this.tailleTableau = tailleTableau;
        }

        public virtual string getTailleTableau()
        {
            return this.tailleTableau;
        }

        public virtual void setCssTableau(string cssTableau)
        {
            this.cssTableau = cssTableau;
        }

        public virtual string getCssTableau()
        {
            return this.cssTableau;
        }

        public virtual void setObjet(ClassMAPTable objet)
        {
            this.objet = objet;
        }

        public virtual ClassMAPTable getObjet()
        {
            return this.objet;
        }

        public virtual void setCrtFormu(Champ[] crtFormu)
        {
            this.crtFormu = crtFormu;
            if (crtFormu != null)
            {
                foreach (Champ c in crtFormu)
                {
                    c.setFormulaire(this);
                }
            }
        }

        public virtual Champ[] getCrtFormu()
        {
            return this.crtFormu;
        }

        public virtual void setNbIntervalle(int nbIntervalle)
        {
            this.nbIntervalle = nbIntervalle;
        }

        public virtual int getNbIntervalle()
        {
            return this.nbIntervalle;
        }

        public virtual void setHtmlTri(string htmlTri)
        {
            this.htmlTri = htmlTri;
        }

        public virtual string getHtmlTri()
        {
            if (this.htmlTri == null || this.htmlTri.compareToIgnoreCase("") == 0)
            {
                makeHtmlTri();
            }
            return this.htmlTri;
        }

        public virtual void setHtmlButton(string htmlButton)
        {
            this.htmlButton = htmlButton;
        }

        public virtual string getHtmlButton()
        {
            return this.htmlButton;
        }

        public virtual void setHtmlInsert(string htmlInsert)
        {
            this.htmlInsert = htmlInsert;
        }

        public virtual string getHtmlInsertTemplate()
        {
            if (this.htmlInsert == null || this.htmlInsert.compareToIgnoreCase("") == 0)
            {
                makeHtmlInsertTemplate();
            }
            return this.htmlInsert;
        }

        public virtual string getHtmlInsert()
        {
            return getHtmlInsertTemplate();
        }

        public virtual string getHtmlAdd()
        {
            if (this.htmlInsert == null || this.htmlInsert.compareToIgnoreCase("") == 0)
            {
                makeHtmlInsert();
            }
            return this.htmlInsert;
        }

        public virtual string getHtmlTableauInsert()
        {
            return getHtmlTableauInsertTemplate();
        }

        public virtual string getHtmlTableauInsertTemplate()
        {
            if (this.htmlTableauInsert == null || this.htmlTableauInsert.compareToIgnoreCase("") == 0)
            {
                makeHtmlInsertTemplate();
            }
            return this.htmlTableauInsert;
        }

        public virtual void setHtmlTableauInsert(string htmlTableauInsert)
        {
            this.htmlTableauInsert = htmlTableauInsert;
        }

        public virtual void setChampGroupe(Champ[] champGroupe)
        {
            this.champGroupe = champGroupe;
        }

        public virtual Champ[] getChampGroupe()
        {
            return this.champGroupe;
        }

        public virtual void setHtmlGroupe(string htmlGroupe)
        {
            this.htmlGroupe = htmlGroupe;
        }

        public virtual string getHtmlGroupe()
        {
            return this.htmlGroupe;
        }

        public virtual Champ[] getChampTableauAff()
        {
            return this.champTableauAff;
        }

        public virtual void setChampTableauAff(Champ[] champTableauAff)
        {
            this.champTableauAff = champTableauAff;
        }

        public virtual string getHtmlTableauAff()
        {
            return this.htmlTableauAff;
        }

        public virtual void setHtmlTableauAff(string htmlTableauAff)
        {
            this.htmlTableauAff = htmlTableauAff;
        }

        public virtual void setCssClass(string cssClass)
        {
            this.cssClass = cssClass;
        }

        public virtual string getCssClass()
        {
            return this.cssClass;
        }

        public virtual void makeHtmlInsertCommande()
        {
                string temp = "";
                temp = temp + "<div class='row'>";
                temp = temp + "<div class='insertFormulaire'>";
                temp = temp + "<div>";
                temp = temp + "<div class='box box-primary'>";
                temp = temp + "<div class='box-body'>";
                temp = temp + "<table class=\"table \">";
                for (int i = 0; i < (getListeChamp()).Length; i++) {
                  Champ c = getListeChamp()[i];
                  string troisiemeTd = "";
                  if (c.getNom().compareToIgnoreCase("iduser") == 0) {
                    c.setVisible(false);
                  }
                  if (c.getVisible() == true) {
                    c.setAutre("tabindex='" + (i + 1) + "'" + c.getAutre());
                    temp = temp + "<tr>";
                    temp = temp + "<th><label for='" + getListeChamp()[i].getLibelleAfficheAnnotation() + "' " + c.getAutre() + ">" + getListeChamp()[i].getLibelleAfficheAnnotation() + "</label></th>";
                    if (c.getPageAppel() != null && c.getPageAppel().compareToIgnoreCase("") != 0) {
                      temp = temp + "<td>" + getListeChamp()[i].getInputHidden() + "</td>";
                      troisiemeTd = "<input name='choix' type='button' class='submit' onclick=pagePopUp('" + c.getPageAppel() + "?champReturn=" + c.getChampReturn() + "&apresLienPageAppel=" + c.getApresLienPageappel() + "') value=... />";
                      temp = temp + "<td>" + troisiemeTd + "</td>";
                    } else {
                      temp = temp + "<td>" + getListeChamp()[i].getHtmlInsert() + "</td>";
                    }
                    if (c.getTypeData() != null && c.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeDaty) == 0) {
                      troisiemeTd = "<a href='javascript:cal.popup()'><img src='calendar/img/cal.gif' alt='Cliquez ici pour choisir une date' width=16 height=16 border=0 align='absmiddle' /></a>";
                      temp = temp + "<td>" + troisiemeTd + "</td>";
                    }
                    temp = temp + "</tr>";
                  }
                }
                temp = temp + "</table>";
                temp = temp + "</div>";
                temp = temp + "<div class='box-footer'>";
                temp = temp + "<div class='box-footer borderless nopadding'>";
                temp = temp + "</div>";
                temp = temp + "</div>";
                temp = temp + "</div>";
                temp = temp + "</div>";
                temp = temp + "</div>";
                temp = temp + "</div>";
                setHtmlInsert(temp);
        }

        public virtual void makeHtmlInsertTableauIndex()
        {
            makeHtmlInsertTableauIndexTemplate();
        }

        public virtual void makeHtmlInsertTableauIndexTemplate()
        {
                string temp = "";
                string acstring = "";
                temp = temp + "<div id='butfillejsp'>";
                temp = temp + "<div class='col-md-12 cardradius' style='background: white;padding: 15px;margin-top: 20px;'>";
                temp = temp + getUploadForm();
                temp = temp + "<h1 class=\"box-title cardtitle \" align=\"left\">" + getTitre() + "</h1>";
                temp = temp + "<input id='nbrLigne' name='nbrLigne' type='hidden' value='" + getNbLigne() + "'/>";
                temp = temp + "<input name='indexMultiple' id='indexMultiple' type='hidden' value='" + getNbLigne() + "'/>";
                temp = temp + "<div class='table-container nopadding borderless'>";
                temp = temp + "<table class='table ' style=\"margin-top: 15px;\">";
                temp = temp + "<thead>";
                temp = temp + "<tr>";
            string[] colonne = null;
            if (getColOrdre() != null) { colonne = getColOrdre(); }
            else
            {
                BeanChamp[] champfle = ListeColonneTable.getFromListe(getObjet(), null);
                colonne = new string[champfle.Length];
                for (int j = 0; j < champfle.Length; j++)
                {
                    colonne[j] = champfle[j].getNomColonne();
                }
            }
                for (int i = 0; i < colonne.Length; i++) {
                  Champ c = getChamp(colonne[i] + "_" + 0);   // champ de la premiere ligne (bytecode Java : append(int 0))
                  if (i == 0)
                    temp = temp + "<th class='contenuetable ' style=' text-align: center' colspan='1'><input onclick=\"CocheToutCheckbox(this, '" + getCheckBoxName() + "')\" type=\"checkbox\"></th>";
                  if (c.getVisible() == true) {
                    string labelAutre = c.getAutre();
                    c.setAutre("tabindex='" + (i + 1) + "'" + c.getAutre());
                    if (c.getLibelleAfficheAnnotation().equalsIgnoreCase("image")) c.setTaille(10);
                    if (c.getTaille() > 0) temp = temp + "<th class='contenuetable ' style=' width: " + c.getTaille() + "%;' colspan='1'><label for='" + c.getNom() + "' " + labelAutre + " multi-lang >" + c.getLibelleAfficheAnnotation() + "</label></th>";
                    if (!c.getNom().contains("motsClesss")) temp = temp + "<th class='contenuetable ' style='color:white;' colspan='1'><label for='" + c.getNom() + "' " + labelAutre + " multi-lang >" + c.getLibelleAfficheAnnotation() + "</label></th>";
                  }
                  if (i == colonne.Length - 1) {
                    temp = temp + "<th style='color:white;' colspan='1'></th>";
                  }
                }
                temp = temp + "</tr>";
                temp = temp + "</thead>";
                temp = temp + "<tbody id='ajout_multiple_ligne'>";
                for (int iLigne = 0; iLigne < getNbLigne(); iLigne++) {
                  string idFille = "";
                  string liendelete = "#";
                  acstring = acstring + getHtmlAutocomplete(iLigne);
                  string troisiemeTd = "";
                  temp = temp + "<tr id='ligne-multiple-" + iLigne + "'>";
                  temp = temp + "<td style=\"text-align: center;vertical-align: middle;\" align=center>";
                  if (isCheckAuto() && iLigne <= getNbrCheck() - 1) {
                    temp = temp + "<input type='checkbox' value='" + iLigne + "' name='" + getCheckBoxName() + "' id='checkbox" + iLigne + "' checked/>";
                  } else {
                    temp = temp + "<input type='checkbox' value='" + iLigne + "' name='" + getCheckBoxName() + "' id='checkbox" + iLigne + "'/>";
                  }
                  temp = temp + "</td>";
                  if (isEstFille() &&
                    getDataFille() != null && iLigne < (getDataFille()).Length) {
                    ClassMAPTable t = getDataFille()[iLigne];
                    if (t != null)
                      idFille = t.getTuppleID();
                    liendelete = "module.jsp?but=apresTarif.jsp&amp;id=" + idFille + "&amp;acte=delete&amp;bute=" + getApres() + "&rajoutLienFormu=" + getRajoutLien() + "&amp;classe=" + getObjet().getClassName();
                  }
                  for (int iCol = 0; iCol < colonne.Length; iCol++) {
                    Champ ch = getChamp(colonne[iCol] + "_" + iLigne);
                    if (ch.getPageAppel() != null && ch.getPageAppel().compareToIgnoreCase("") != 0)
                    { string autre = "";
                      if (ch.getColFiltre() != null && ch.getValFiltre() != null) {
                        for (int j = 0; j < (ch.getColFiltre()).Length; j++) {
                          autre = autre + "&" + ch.getColFiltre()[j] + "=" + ch.getValFiltre()[j];
                        }
                      }
                      temp = temp + "<td style=\"display: inline-flex;width: 100%;\">" + ch.getInputHidden();
                      troisiemeTd = "<input name='choix' type='button' class='submit' onclick=pagePopUp('" + ch.getPageAppel() + "?champReturn=" + ch.getChampReturn(iLigne) + "&apresLienPageAppel=" + ch.getApresLienPageappel() + autre + "') value=... />";
                      temp = temp + troisiemeTd + "</td>";
                       }
                    else if (ch.getVisible() == true) { temp = temp + "<td>" + ch.getHtmlInsert() + "</td>"; }
                    else { temp = temp + ch.getHtmlTableauInsert(iLigne); }
                  }
                  temp = temp + "<td style=\"text-align: center;vertical-align: middle;\"><a href='javascript:void(0)' onclick='delete_line(" + iLigne + ")'><span class='glyphicon glyphicon-remove'></span></a></td>";
                  temp = temp + "<td style=\"text-align: center;vertical-align: middle;\"><a href='javascript:void(0)' onclick='duplicateSingleRow(" + iLigne + ")'><span class='glyphicon glyphicon-duplicate'></span></a></td>";
                  temp = temp + "</tr>";
                }
                temp = temp + "</tbody>";
                temp = temp + "</table>";
                temp = temp + "</div>";
                temp = temp + "<div class='box-footer borderless nopadding'>";
                Gson gson = new Gson();
                string json = gson.toJson(getListeChamp());
                temp = temp + "<button type='submit' name='Submit2' class='btn btn-primary btnradius pull-right ' style='margin-right: 25px;' tabIndex='" + (getListeChamp()).Length + '\u0001' + "' multi-lang>Enregistrer</button> ";
                temp = temp + "<button type='reset' name='Submit2' class='btn btn-secondary btnradius pull-right ' style='margin-right: 15px;' tabIndex='" + (getListeChamp()).Length + '\u0002' + "' multi-lang>R&eacute;initialiser</button>";
                temp = temp + "<button type='submit' name='acte' value='deleteFille' class='btn btn-danger btnradius pull-left' style='margin-right: 15px;' tabIndex='" + (getListeChamp()).Length + '\u0001' + "' multi-lang>Supprimer</button>";
                temp = temp + "<button type='button' class='btn btn-tertiary pull-right ' onclick='add_line_tab(JSON.stringify(" + json + "))' style='margin-right: 25px;min-width: fit-content;' id='addLines' multi-lang>Ajouter une ligne</button>";
                temp = temp + "<button type='button' class='btn btn-tertiary pull-right ' onclick='add_line_tabs(JSON.stringify(" + json + "))' style='margin-right: 15px;min-width: fit-content;' id='addLine' multi-lang>Ajouter dix lignes</button>";
                temp = temp + "</div>";
                temp = temp + "</div>";
                temp = temp + "</div>";
                temp = temp + acstring;
                temp = temp + getHtmlAutocomplete();
                temp = temp + getHtmlChampInvisible();
                temp = temp + "<script>\n(function(){\n  var tbody = document.getElementById('ajout_multiple_ligne');\n  if(!tbody) return;\n  function buildGrid(){\n    var rows = Array.from(tbody.querySelectorAll('tr'));\n    var grid = [];\n    rows.forEach(function(r){\n      var focusables = Array.from(r.querySelectorAll('input:not([type=hidden]):not([disabled]), select:not([disabled]), textarea:not([disabled]), button:not([disabled])')).filter(function(el){ return el.offsetParent !== null; });\n      if(focusables.length>0) grid.push(focusables);\n    });\n    return grid;\n  }\n  document.addEventListener('keydown', function(e){\n    if(e.key !== 'Tab') return;\n    var active = document.activeElement;\n    if(!tbody.contains(active)) return;\n    e.preventDefault();\n    var grid = buildGrid();\n    var found = null;\n    for(var r=0;r<grid.length;r++){\n      for(var c=0;c<grid[r].length;c++){\n        if(grid[r][c]===active){ found={r:r,c:c}; break; }\n      }\n      if(found) break;\n    }\n    if(!found) return;\n    var r = found.r; var c = found.c;\n    if(e.shiftKey){\n      // previous: move left in row, else to end of previous row\n      if(c>0) c = c-1; else { r = (r-1+grid.length)%grid.length; c = grid[r].length-1; }\n    } else {\n      // next: move right in row, else to first of next row\n      if(c < grid[r].length-1) c = c+1; else { r = (r+1)%grid.length; c = 0; }\n    }\n    try{\n      var target = grid[r] && grid[r][c];\n      if(target) target.focus();\n    }catch(err){}\n  }, true);\n})();\n</script>";
                setHtmlTableauInsert(temp);
        }

        public virtual void makeHtmlInsertMultiple()
        {
                string temp = "";
                string acstring = "";
                temp = temp + "<div class='row' >";
                temp = temp + "<div class='col-md-12 cardradius' style='background: white;padding: 15px;margin-top: 20px;'>";
                temp = temp + "<h1 class=\"box-title cardtitle \" align=\"left\">" + getTitre() + "</h1>";
                temp = temp + "<input id='nbrLigne' name='nbrLigne' type='hidden' value='" + getNbLigne() + "'/>";
                temp = temp + "<input name='indexMultiple' id='indexMultiple' type='hidden' value='" + getNbLigne() + "'/>";
                temp = temp + "<table class='table ' style=\"margin-top: 15px;\">";
                temp = temp + "<tr>";
                string[] colonne = null;
                Champ[] champfle = getListeChamp();
                if (getColOrdre() != null) { colonne = getColOrdre(); }
                else
                { colonne = new string[champfle.Length]; }
                for (int i = 0; i < champfle.Length; i++) {
                  Champ c = champfle[i];
                  if (i == 0)
                    temp = temp + "<th class='contenuetable ' style=' text-align: center' colspan='1'><input onclick=\"CocheToutCheckbox(this, 'ids')\" type=\"checkbox\"></th>";
                  if (c.getVisible() == true) {
                    c.setAutre("tabindex='" + (i + 1) + "'" + c.getAutre());
                    temp = temp + "<th class='contenuetable ' style='color:white;' colspan='1'><label for='" + c.getNom() + "' " + c.getAutre() + ">" + c.getLibelleAfficheAnnotation() + "</label></th>";
                  }
                  if (i == colonne.Length - 1) {
                    temp = temp + "<th style='color:white;' colspan='1'></th>";
                  }
                }
                temp = temp + "</tr>";
                temp = temp + "<tbody id='ajout_multiple_ligne'>";
                Champ[] nouvelleListeChamp = new Champ[this.nbLigne * (getListeChamp()).Length];
                int iNvLC = 0;
                for (int iLigne = 0; iLigne < getNbLigne(); iLigne++) {
                  string idFille = "";
                  string liendelete = "#";
                  acstring = acstring + getHtmlAutocomplete(iLigne);
                  string troisiemeTd = "";
                  temp = temp + "<tr id='ligne-multiple-" + iLigne + "'>";
                  temp = temp + "<td style=\"text-align: center;vertical-align: middle;\" align=center><input type='checkbox' value='" + iLigne + "' name='ids' id='checkbox" + iLigne + "'/></td>";
                  for (int iCol = 0; iCol < champfle.Length; iCol++) {
                    Champ ch = champfle[iCol];
                    ch.setNom(ch.getNom().split("_")[0]);
                    ch.setNom(ch.getNom() + "_" + iLigne);
                    if (ch.getPageAppel() != null && ch.getPageAppel().compareToIgnoreCase("") != 0) {
                      string autre = "";
                      if (ch.getColFiltre() != null && ch.getValFiltre() != null) {
                        for (int j = 0; j < (ch.getColFiltre()).Length; j++) {
                          autre = autre + "&" + ch.getColFiltre()[j] + "=" + ch.getValFiltre()[j];
                        }
                      }
                      ch.makeHtml();
                      temp = temp + "<td style=\"display: inline-flex;width: 100%;\">" + ch.getInputHidden();
                      troisiemeTd = "<input name='choix' type='button' class='submit' onclick=pagePopUp('" + ch.getPageAppel() + "?champReturn=" + ch.getChampReturn(iLigne) + "&apresLienPageAppel=" + ch.getApresLienPageappel() + autre + "') value=... />";
                      temp = temp + troisiemeTd + "</td>";
                    }
                    else {
                      ch.makeHtml();
                      if (ch.getVisible() == true) { temp = temp + "<td>" + ch.getHtml() + "</td>"; }
                      else { temp = temp + ch.getHtml(); }
                    }  Champ nch = new Champ(ch.getNom());
                    nch.setType(ch.getType());
                    nch.setHtml(ch.getHtml());
                    nouvelleListeChamp[iNvLC] = ch;
                    iNvLC++;
                  }
                  temp = temp + "<td style=\"text-align: center;vertical-align: middle;\"><a href='javascript:void(0)' onclick='delete_line(" + iLigne + ")'><span class='glyphicon glyphicon-remove'></span></a></td>";
                  temp = temp + "</tr>";
                }
                setListeChamp(nouvelleListeChamp);
                temp = temp + "</tbody>";
                temp = temp + "</table>";
                temp = temp + "<div class='box-footer borderless nopadding'>";
                Gson gson = new Gson();
                string json = gson.toJson(getListeChamp());
                temp = temp + "<button type='submit' name='Submit2' class='btn btn-primary btnradius pull-right ' style='margin-right: 25px;' tabIndex='" + (getListeChamp()).Length + '\u0001' + "' multi-lang>Enregistrer</button> ";
                temp = temp + "<button type='reset' name='Submit2' class='btn btn-secondary btnradius pull-right ' style='margin-right: 15px;' tabIndex='" + (getListeChamp()).Length + '\u0002' + "' multi-lang>R&eacute;initialiser</button>";
                temp = temp + "<button type='button' class='btn btn-tertiary pull-right ' onclick='add_line_tab(JSON.stringify(" + json + "))' style='margin-right: 25px;min-width: fit-content;'>Ajouter une ligne</button>";
                temp = temp + "<button type='button' class='btn btn-tertiary pull-right ' onclick='add_line_tabs(JSON.stringify(" + json + "))' style='margin-right: 15px;min-width: fit-content;'>Ajouter dix lignes</button>";
                temp = temp + "</div>";
                temp = temp + "</div>";
                temp = temp + "</div>";
                temp = temp + acstring;
                temp = temp + getHtmlAutocomplete();
                temp = temp + getHtmlChampInvisible();
                setHtmlTableauInsert(temp);
        }

        public virtual void makeHtmlInsertTableauSimple()
        {
                string temp = "";
                string acstring = "";
                temp = temp + "<input id='nbrLigne' name='nbrLigne' type='hidden' value='" + getNbLigne() + "'/>";
                temp = temp + "<input name='indexMultiple' id='indexMultiple' type='hidden' value='" + getNbLigne() + "'/>";
                temp = temp + "<table class='table table-insert'>";
                temp = temp + "<tr class=\"table-header\">";
            string[] colonne = null;
            if (getColOrdre() != null) { colonne = getColOrdre(); }
            else
            {
                BeanChamp[] champfle = ListeColonneTable.getFromListe(getObjet(), null);
                colonne = new string[champfle.Length];
                for (int j = 0; j < champfle.Length; j++)
                {
                    colonne[j] = champfle[j].getNomColonne();
                }
            }
                for (int i = 0; i < colonne.Length; i++) {
                  Champ c = getChamp(colonne[i] + "_" + 0);   // champ de la premiere ligne (bytecode Java : append(int 0))
                  if (i == 0)
                    temp = temp + "<th style='background-color:#bed1dd; text-align: center' colspan='1'><input onclick=\"CocheToutCheckbox(this, 'ids')\" type=\"checkbox\" class=\"form-check-input search-check\"></th>";
                  if (c.getVisible() == true)
                  {
                    temp = temp + "<th class='apj-label' " + c.getAutre() + ">" + c.getLibelleAfficheAnnotation() + "</th>";
                  }
                }
                temp = temp + "<th></th>";
                temp = temp + "</tr>";
                for (int iLigne = 0; iLigne < getNbLigne(); iLigne++) {
                  string idFille = "";
                  string liendelete = "#";
                  acstring = acstring + getHtmlAutocomplete(iLigne);
                  string troisiemeTd = "";
                  temp = temp + "<tr id='ligne-multiple-" + iLigne + "'>";
                  temp = temp + "<td align=center><input type='checkbox' value='" + iLigne + "' name='id' id='checkbox" + iLigne + "' class=\"form-check-input search-check\"/></td>";
                  if (isEstFille() &&
                    getDataFille() != null && iLigne < (getDataFille()).Length) {
                    ClassMAPTable t = getDataFille()[iLigne];
                    if (t != null)
                      idFille = t.getTuppleID();
                    liendelete = "module.jsp?but=apresTarif.jsp&amp;id=" + idFille + "&amp;acte=delete&amp;bute=" + getApres() + "&rajoutLienFormu=" + getRajoutLien() + "&amp;classe=" + getObjet().getClassName();
                  }
                  for (int iCol = 0; iCol < colonne.Length; iCol++) {
                    Champ ch = getChamp(colonne[iCol] + "_" + iLigne);
                    if (ch.getPageAppel() != null && ch.getPageAppel().compareToIgnoreCase("") != 0)
                    { string autre = "";
                      if (ch.getColFiltre() != null && ch.getValFiltre() != null) {
                        for (int j = 0; j < (ch.getColFiltre()).Length; j++) {
                          autre = autre + "&" + ch.getColFiltre()[j] + "=" + ch.getValFiltre()[j];
                        }
                      }
                      temp = temp + "<td style=\"display: inline-flex;\">" + ch.getInputHidden();
                      troisiemeTd = "<input name='choix' type='button' class='submit' onclick=pagePopUp('" + ch.getPageAppel() + "?champReturn=" + ch.getChampReturn(iLigne) + "&apresLienPageAppel=" + ch.getApresLienPageappel() + autre + "') value=... />";
                      temp = temp + troisiemeTd + "</td>";
                       }
                    else if (ch.getVisible() == true) { temp = temp + "<td>" + ch.getHtmlTableauInsert(iLigne) + "</td>"; }
                    else { temp = temp + ch.getHtmlTableauInsert(iLigne); }
                    if (ch.getTypeData() != null && ch.getTypeData().compareToIgnoreCase(constante.ConstanteAffichage.typeDaty) == 0) {
                      troisiemeTd = "<a href='javascript:cal.popup()'><img src='calendar/img/cal.gif' alt='Cliquez ici pour choisir une date' width=16 height=16 border=0 align='absmiddle' /></a>";
                      temp = temp + "<td>" + troisiemeTd + "</td>";
                      temp = temp + "<td></td>";
                    }
                  }
                  temp = temp + "<td class='cancel'><a href='" + liendelete + "'><span class=\"\">&times;</span></a></td>";
                  temp = temp + "</tr>";
                }
                temp = temp + "<tr>";
                temp = temp + "<td colspan='100%'>";
                Gson gson = new Gson();
                string json = gson.toJson(getListeChamp());
                temp = temp + "<button type='submit' name='Submit2' class='btn btn-apj-secondary pull-right' style='margin-right: 25px;' tabIndex='" + (getListeChamp()).Length + '\u0001' + "' multi-lang>Enregistrer</button> ";
                temp = temp + "<button type='reset' name='Submit2' class='btn btn-apj-primary pull-right' style='margin-right: 15px;' tabIndex='" + (getListeChamp()).Length + '\u0002' + "' multi-lang>R&eacute;initialiser</button>";
                temp = temp + "<button type='button' class='btn btn-tertiary pull-right' onclick='add_line_tab(JSON.stringify(" + json + "))' style='margin-right: 15px;min-width: fit-content;' multi-lang>Ajouter une ligne</button>";
                temp = temp + "<button type='button' class='btn btn-tertiary pull-right' onclick='add_line_tabs(JSON.stringify(" + json + "))' style='margin-right: 15px;min-width: fit-content;' multi-lang>Ajouter dix lignes</button>";
                temp = temp + "</td>";
                temp = temp + "</table>";
                temp = temp + acstring;
                temp = temp + getHtmlAutocomplete();
                temp = temp + getHtmlChampInvisible();
                setHtmlTableauInsert(temp);
        }

        public virtual string getHtmlAutocomplete(int k)
        {
            string retour = "";
            return retour;
        }

        public virtual Champ[] getChampFille(string colonne)
        {
            Champ[] tChamp = new Champ[getNbLigne()];
            int iV = 0;
            BeanChamp[] champfle = ListeColonneTable.getFromListe(getObjet(), null);
                for (int ligne = 0; ligne < getNbLigne(); ligne++) {
                  for (int i = 0; i < champfle.Length; i++) {
                    if (colonne.compareToIgnoreCase(champfle[i].getNomColonne()) == 0) {
                      tChamp[iV] = getChamp(colonne + "_" + ligne);
                      iV++;
                    }
                  }
                }
                return tChamp;
        }

        public virtual void makeChampFormuLigne(string[] aAff)
        {
            List<Champ> liste = new List<Champ>();
            for (int i = 0; i < aAff.Length; i++)
            {
                string type = ListeColonneTable.getChamp(getObjet(), aAff[i]).getTypeColonne();
                liste.add(new Champ(aAff[i]));
            }
            BeanChamp[] nomCol = ListeColonneTable.getFromListe(getObjet(), null);
            Champ[] listeForm = new Champ[liste.size()];
            liste.copyInto(listeForm);
            setListeChamp(listeForm);
        }

        public virtual string makeHtmlUpdateTableau(string libEntete, string valeur, int iLigne)
        {
                string temp = "";
                string troisiemeTd = "";
                Champ ch = getChamp(libEntete);
                if (ch != null && ch.getVisible() == true) {
                  temp = temp + "<td><div class='d-flex gap-2'>" + ch.getHtmlTableauInsert(iLigne, valeur);
                  if (ch.getPageAppel() != null && ch.getPageAppel().compareToIgnoreCase("") != 0) {
                    troisiemeTd = "<input name='choix' type='button' class='submit' onclick=pagePopUp('" + ch.getPageAppel() + "?champReturn=" + ch.getNom() + "_" + iLigne + "') value=... />";
                    temp = temp + troisiemeTd;
                  }
                  temp = temp + "</div></td>";
                }
                return temp;
        }

        public virtual string getApres()
        {
            return this.apres;
        }

        public virtual void setApres(string apres)
        {
            this.apres = apres;
        }

        public virtual string getRajoutLien()
        {
            return this.rajoutLien;
        }

        public virtual void setRajoutLien(string rajoutLien)
        {
            this.rajoutLien = rajoutLien;
        }

        public virtual Champ[] getChampsAvecPrefix(string prefix)
        {
                List<Champ> v = new List<Champ>();
                Champ[] initial = getListeChamp();
                for (int i = 0; i < initial.Length; i++) {
                  if (initial[i].getNom().startsWith(prefix)) {
                    v.add(initial[i]);
                    Console.WriteLine("Champ :" + initial[i].getNom());
                  }
                }
                Champ[] retour = new Champ[v.size()];
                v.copyInto((object[])retour);
                return retour;
        }

        public virtual string getUploadForm()
        {
            string ret = "";
            Console.WriteLine(JString.valueOf(getPageActuelle()) + " | " + JString.valueOf(getClasseFille()));
            ret = ret + "<div id=\"uploadBox\"><div style=\"margin-bottom: 1rem;padding: 0;\" class=\"col-md-12 mb-5 import-input\">\n<input name=\"classeUpload\" type=\"hidden\" id=\"classeUpload\" value=\"" + getClasseFille() + "\"><input name=\"previousUrl\" type=\"hidden\" id=\"previousUrl\" value=\"" + getPageActuelle() + "\">  <div class=\"form-input\" style='margin-right:8px' >\n    <label class=\"input-label\" for=\"upload\" multi-lang>Entrez le chemin de votre fichier Excel</label>\n    <span class=\"col-md-12 nopadding\">\n      <input name=\"file\" type=\"file\" class=\"form-control\" id=\"fileInput\" value=\"\" accept=\".xls\">\n    </span>\n  </div>\n  <button type=\"button\" class=\"btn btn-secondary\" style=\"min-height: 34px;height:34px;\" onclick=\"uploadFormWS(event, 'uploadBox')\" multi-lang>Importer</button></div></div>";
            return ret;
        }

        public virtual string getRechercheMotsClesss()
        {
            string val = "";
            if (getReqqq() != null && getReqqq().getParameter("motsclesss") != null)
            {
                val = Utilitaire.escapeHtml(getReqqq().getParameter("motsclesss"));
            }
            string motsClesss = "            <br>\n            <div class=\"mots-cless\">\n                <div class=\"label-motsclesss\">\n                    <label class=\"input-label\" for=\"motsclesss\">Recherche par mots-cl&eacute;s</label>\n                </div>\n                <div class=\"input-motsclesss\" style=\"display: -webkit-inline-box\">\n                    <input style=\"height: 100%; margin-right: 8px;\" class=\"form-control\" id=\"motsclesss\" type=\"text\" name=\"motsclesss\" value='" + val + "' onkeydown=\"if(event.key==='Enter'||event.keyCode===13){event.preventDefault();var f=this.form||this.closest('form');if(f){if(typeof f.onsubmit==='function'){var r=f.onsubmit();if(r===false)return;}f.submit();}}\">\n                    <button class=\"btn btn-secondary btn-small btn-bg-white\" type=\"submit\"><i class='material-symbols-rounded'>search</i></button>\n                </div>\n            </div>";
            return motsClesss;
        }
    }
}
