using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using historique;
using JavaCompat;
using notification;
using user;
using utilitaire;

namespace bean
{
    [Serializable]
    public abstract class ClassMAPTable
    {
        public const string histoSync = "REQUETE_A_ENVOYER";
        internal string nomChampDatyDuplique = "daty";
        internal string nomChampTotalPrev = null;
        internal string sensPrev = "credit";
        internal bool estIndexable = false;
        internal string attrMere;
        internal string classMere;
        internal UserEJBBean userEJBBean;
        internal UserEJB userEJB;
        public const bool isMirroring = false;
        internal Date dateHistoriqueValeur;
        internal string idHistoriqueValeur;

        public virtual bool getIsMirroring()
        {
            return false;
        }

        internal int nombreApresVirgule = 5;
        internal string requete;
        internal string actionValidation;
        internal string motsClesss = "";
        internal IDictionary<string, string[]> paramsMultiple;
        internal ISet<string> attributsRecherchePrecis;
        internal string messageNotif;
        internal string notifAWhere;
        internal string _fichierUploadInsert;
        internal string fichierUploadInsertData;
        internal string fichierUploadInsertName;
        internal string nomTableHistoriqueValeur;
        internal const int TYPE_CLASS_MAP_BOOLEAN = 0;
        internal const int TYPE_CLASS_MAP_BYTE = 1;
        internal const int TYPE_CLASS_MAP_SHORT = 2;
        internal const int TYPE_CLASS_MAP_INT = 3;
        internal const int TYPE_CLASS_MAP_LONG = 4;
        internal const int TYPE_CLASS_MAP_FLOAT = 5;
        internal const int TYPE_CLASS_MAP_DOUBLE = 6;
        internal const int TYPE_CLASS_MAP_STRING = 10;
        internal const int TYPE_CLASS_MAP_WBYTE = 11;
        internal const int TYPE_CLASS_MAP_WSHORT = 12;
        internal const int TYPE_CLASS_MAP_WINT = 13;
        internal const int TYPE_CLASS_MAP_WLONG = 14;
        internal const int TYPE_CLASS_MAP_WFLOAT = 15;
        internal const int TYPE_CLASS_MAP_WDOUBLE = 16;
        internal const int TYPE_CLASS_MAP_DATE = 21;
        internal const int TYPE_CLASS_MAP_TIME = 22;
        internal const int TYPE_CLASS_MAP_BLOB = 31;
        internal const int TYPE_CLASS_MAP_CLOB = 32;
        internal const int TYPE_CLASS_MAP_INTEGER = 33;
        internal string nomTable;
        internal List<object> champ;
        internal int nombreChamp;
        internal Type cls;
        internal string INDICE_PK;
        internal string nomProcedureSequence;
        internal int longuerClePrimaire;
        internal string nomTableSelect;
        private string mode;
        private string columnlibelle;
        private bool groupee;
        private int nombrepargroupe;
        internal string nomSequenceDirecte;
        internal bool estHistorise;
        internal string memo;

        public virtual string getFichierUploadInsertData()
        {
            return this.fichierUploadInsertData;
        }

        public virtual void setFichierUploadInsertData(string fichierUploadInsertData)
        {
            this.fichierUploadInsertData = fichierUploadInsertData;
        }

        public virtual string getFichierUploadInsertName()
        {
            return this.fichierUploadInsertName;
        }

        public virtual void setFichierUploadInsertName(string fichierUploadInsertName)
        {
            this.fichierUploadInsertName = fichierUploadInsertName;
        }

        public virtual string getFichierUploadInsert()
        {
            return this._fichierUploadInsert;
        }

        public virtual void setFichierUploadInsert(string fichierUploadInsert)
        {
            this._fichierUploadInsert = fichierUploadInsert;
        }

        public virtual string getGroupeTable()
        {
            string retour = (string)ListeColonneTable.getClasseEtPackage().get(getClassName());
            if ((retour == null || retour.compareToIgnoreCase("") == 0) && GetType().Namespace != null) return GetType().Namespace;
            return retour;
        }

        public virtual bool estDansleGroupeTable(string groupeTable)
        {
            string gp = getGroupeTable();
            if (gp.toLowerCase().contains(groupeTable.toLowerCase())) return true;
            return false;
        }

        public virtual UserEJB getUserEJB()
        {
            return this.userEJB;
        }

        public virtual void setUserEJB(UserEJB userEjb)
        {
            this.userEJB = userEjb;
        }

        public virtual string getMessageNotif()
        {
            return this.messageNotif;
        }

        public virtual void setMessageNotif(string messageNotif)
        {
            this.messageNotif = messageNotif;
        }

        public virtual string getNotifAWhere()
        {
            return this.notifAWhere;
        }

        public virtual void setNotifAWhere(string notifAWhere)
        {
            this.notifAWhere = notifAWhere;
        }

        public virtual IDictionary<string, string[]> getParamsMultiple()
        {
            return this.paramsMultiple;
        }

        public virtual void setParamsMultiple(IDictionary<string, string[]> paramsMultiple)
        {
            this.paramsMultiple = paramsMultiple;
        }

        public virtual void addAttributRecherchePrecis(string nomAttribut)
        {
            string nomNormalise = normaliserNomAttributRecherchePrecis(nomAttribut);
            if (nomNormalise == null)
            {
                return;
            }
            if (this.attributsRecherchePrecis == null)
            {
                this.attributsRecherchePrecis = new HashSet<string>();
            }
            this.attributsRecherchePrecis.add(nomNormalise);
        }

        public virtual bool isRecherchePrecis(string nomAttribut)
        {
            if (this.attributsRecherchePrecis == null)
            {
                return false;
            }
            string nomNormalise = normaliserNomAttributRecherchePrecis(nomAttribut);
            return (nomNormalise != null && this.attributsRecherchePrecis.contains(nomNormalise));
        }

        public virtual ISet<string> getAttributsRecherchePrecis()
        {
            return this.attributsRecherchePrecis;
        }

        private string normaliserNomAttributRecherchePrecis(string nomAttribut)
        {
            if (nomAttribut == null)
            {
                return null;
            }
            string nomNormalise = nomAttribut.trim().toLowerCase(Locale.ROOT);
            return nomNormalise.isEmpty() ? null : nomNormalise;
        }

        public virtual string getMotsClesss()
        {
            return this.motsClesss;
        }

        public virtual void setMotsClesss(string motsClesss)
        {
            this.motsClesss = motsClesss;
        }

        public virtual string getActionValidation()
        {
            return this.actionValidation;
        }

        public virtual void setActionValidation(string action)
        {
            this.actionValidation = action;
        }

        public virtual string getRequete()
        {
            return this.requete;
        }

        public virtual void setRequete(string requete)
        {
            this.requete = requete;
        }

        public virtual int getNombreApresVirgule()
        {
            return this.nombreApresVirgule;
        }

        public virtual void setNombreApresVirgule(int nombreApresVirgule)
        {
            this.nombreApresVirgule = nombreApresVirgule;
        }

        public virtual bool isEstIndexable()
        {
            return this.estIndexable;
        }

        public virtual bool isGroupee()
        {
            return this.groupee;
        }

        public virtual bool isEstHistorise()
        {
            return this.estHistorise;
        }

        public virtual string getIdHistoriqueValeur()
        {
            return this.idHistoriqueValeur;
        }

        public virtual void setHistoSync(string histoSync) { }

        public virtual string getHistoSync()
        {
            return "REQUETE_A_ENVOYER";
        }

        public virtual void setIdHistoriqueValeur(string idHistoriqueValeur)
        {
            this.idHistoriqueValeur = idHistoriqueValeur;
        }

        public virtual UserEJBBean getUserEJBBean()
        {
            return this.userEJBBean;
        }

        public virtual void setUserEJBBean(UserEJBBean userEJBBean)
        {
            this.userEJBBean = userEJBBean;
        }

        public virtual string getNomChampTotalPrev()
        {
            return this.nomChampTotalPrev;
        }

        public virtual bool getEstIndexable()
        {
            return this.estIndexable;
        }

        public virtual void setEstIndexable(bool estIndexable)
        {
            this.estIndexable = estIndexable;
        }

        public virtual Date getDateHistoriqueValeur()
        {
            return this.dateHistoriqueValeur;
        }

        public virtual void setDateHistoriqueValeur(Date dateHistoriqueValeur)
        {
            this.dateHistoriqueValeur = dateHistoriqueValeur;
        }

        public virtual void setNomChampTotalPrev(string nomChampTotalPrev)
        {
            this.nomChampTotalPrev = nomChampTotalPrev;
        }

        public virtual string getSensPrev()
        {
            return this.sensPrev;
        }

        public virtual void setSensPrev(string sensPrev)
        {
            this.sensPrev = sensPrev;
        }

        public virtual string getNomChampDatyDuplique()
        {
            return this.nomChampDatyDuplique;
        }

        public virtual void setNomChampDatyDuplique(string nomChampDatyDuplique)
        {
            this.nomChampDatyDuplique = nomChampDatyDuplique;
        }

        public virtual bool isSynchro()
        {
            return false;
        }

        public virtual void appendCsv(CSVPrinter printer, string[] entete)
        {
            printer.printRecord(CGenUtil.getValFromEntete(this, entete));
        }

        public virtual void appendCsv(string filename, string[] entete)
        {
            using (TextWriter fileWriter = new StreamWriter(filename, true))
            using (CSVPrinter csvPrinter = new CSVPrinter(fileWriter, CSVFormat.DEFAULT))
            {
                appendCsv(csvPrinter, entete);
            }
        }

        public virtual void saveCsv(CSVPrinter printer, string[] entetesAffiche, string[] entete)
        {
            printer.printRecord((object[])entetesAffiche);
            printer.printRecord(CGenUtil.getValFromEntete(this, entete));
        }

        public virtual void saveCsv(string filename, string[] entetesAffiche, string[] entete)
        {
            using (TextWriter fileWriter = new StreamWriter(filename, false))
            using (CSVPrinter csvPrinter = new CSVPrinter(fileWriter, CSVFormat.DEFAULT))
            {
                saveCsv(csvPrinter, entetesAffiche, entete);
            }
        }

        public static void appendCsv(ClassMAPTable[] objects, string filename, string[] entete)
        {
            using (TextWriter fileWriter = new StreamWriter(filename, true))
            using (CSVPrinter csvPrinter = new CSVPrinter(fileWriter, CSVFormat.DEFAULT))
            {
                for (int i = 0; i < objects.Length; i++)
                    objects[i].appendCsv(csvPrinter, entete);
            }
        }

        public static void saveCsv(ClassMAPTable[] objects, string filename, string[] entetesAffiche, string[] entete)
        {
            using (TextWriter fileWriter = new StreamWriter(filename, false))
            using (CSVPrinter csvPrinter = new CSVPrinter(fileWriter, CSVFormat.DEFAULT))
            {
                for (int i = 0; i < objects.Length; i++)
                {
                    if (i == 0)
                    {
                        objects[i].saveCsv(csvPrinter, entetesAffiche, entete);
                    }
                    else
                    {
                        objects[i].appendCsv(csvPrinter, entete);
                    }
                }
            }
        }

        public virtual ClassMAPTable dupliquerSansBase()
        {
            bool estOuvert = false;

            try
            {
                ClassMAPTable retour = (ClassMAPTable)JClass.forName(getClassName()).newInstance();
                FieldInfo[] listeC = getFieldList();
                foreach (FieldInfo f in listeC)
                {
                    CGenUtil.setValChamp(retour, f, CGenUtil.getValeurFieldByMethod(this, f));
                }
                return retour;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public virtual ClassMAPTable[] dupliquerSansBase(object[] valeurs, string col)
        {
            try
            {
                ClassMAPTable[] retour = (ClassMAPTable[])Array.CreateInstance(GetType(), valeurs.Length);
                for (int i = 0; i < valeurs.Length; i++)
                {
                    ClassMAPTable classMAPTable = (ClassMAPTable)JClass.forName(getClassName()).newInstance();
                    FieldInfo[] listeC = getFieldList();
                    foreach (FieldInfo f in listeC)
                    {
                        CGenUtil.setValChamp(classMAPTable, f, CGenUtil.getValeurFieldByMethod(this, f));
                    }
                    retour[i] = classMAPTable;
                    CGenUtil.setValChamp(retour[i], getFieldByName(col), valeurs[i]);
                }
                return retour;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public virtual void createObjectDupliquerBatch(string u, Connection c, ClassMAPTable[] duplications)
        {
            Statement st = c.createStatement();
            for (int i = 0; i < duplications.Length; i++)
            {
                duplications[i].createObjectBatch(u, st);
            }
            st.executeBatch();
        }

        public virtual ClassMAPTable dupliquer(string user, Connection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    estOuvert = true;
                    c = (new UtilDB()).GetConn();
                }
                ClassMAPTable retour = (ClassMAPTable)JClass.forName(getClassName()).newInstance();
                FieldInfo[] listeC = getFieldList();
                foreach (FieldInfo f in listeC)
                {
                    CGenUtil.setValChamp(retour, f, CGenUtil.getValeurFieldByMethod(this, f));
                }
                retour.construirePK(c);
                return retour;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (c != null && estOuvert == true) c.close();
            }
        }

        public virtual ClassMAPTable dupliquer(int freqMois, int qte, string user, Connection c)
        {
            return null;
        }

        public virtual string genererHistoSync(string acte, string req)
        {
            if (!isSynchro()) return "";
            if (getNomTable().compareTo("REQUETE_A_ENVOYER") != 0 && getNomTable().compareToIgnoreCase("HISTORIQUE") != 0)
            {
                string query = "INSERT INTO REQUETE_A_ENVOYER (ID,ACTION,TABLECONCERNE,REQUETE,DATY,HEURE,SERVEUR) VALUES";
                req = req.replace("'", "''");
                query = query + "('RQ'||getSeqRequeteAEnvoyer,'" + acte + "','" + getNomTable() + "','" + req + "','" + Utilitaire.dateDuJour() + "','" + Utilitaire.heureCourante() + "',null)";
                return query;
            }
            return "";
        }

        public virtual ClassMAPTable createObjectBatch(string u, Statement st)
        {
            controlerBatch(st);
            if (getTuppleID() == null || getTuppleID().compareToIgnoreCase("") == 0 || getTuppleID().compareToIgnoreCase("0") == 0) construirePK(st.getConnection());
            insertToTableWithHistoBatch(u, st);
            return this;
        }

        public virtual void controlerBatch(Statement st)
        {
            controler(st.getConnection());
        }

        public virtual void controlerUpdateBatch(Statement st)
        {
            controler(st.getConnection());
        }

        public virtual void controlerClotureBatch(Statement st)
        {
            controler(st.getConnection());
        }

        public virtual void insertToTableWithHistoBatch(string refUser, Statement st)
        {
            if (refUser != null && refUser.contains("/"))
            {
                string[] g = Utilitaire.split(refUser, "/");
                refUser = g[0];
            }
            MapHistorique histo = new MapHistorique(getNomTable(), "Insertion par " + refUser, refUser, getTuppleID());
            histo.setIdHistorique(histo.makePK(st.getConnection()));
            insertToTableBatch(st);
            histo.construirePK(st.getConnection());
            histo.insertToTableBatch(st);
            if (getEstIndexable())
            {
                HistoInsert histoInsert = new HistoInsert(getClassName(), "Insertion par " + refUser, refUser, getTuppleID(), st.getConnection());
                histoInsert.setRemarque(findRemarque(st.getConnection()));
                histoInsert.setRemarque(histoInsert.getRemarque() + " " + rajoutRemarque(st.getConnection()));
                histoInsert.insertToTableBatch(st);
            }
        }

        public virtual void insertToTableBatch(Statement st)
        {
            string s = getComandeInsert(st.getConnection());
            st.addBatch(s);
            if (isSynchro() == true)
            {
                string recSync = genererHistoSync("INSERT", s);
                if (recSync != null && recSync.compareToIgnoreCase("") != 0) st.addBatch(recSync);
            }
        }

        public virtual void updateToTableWithHistoBatch(string refUser, Statement st)
        {
            if (refUser != null && refUser.contains("/"))
            {
                string[] g = Utilitaire.split(refUser, "/");
                refUser = g[0];
            }
            MapHistorique histo = new MapHistorique(getNomTable(), "update par " + refUser, refUser, getTuppleID());
            updateToTableBatch(st);
            histo.construirePK(st.getConnection());
            histo.insertToTableBatch(st);
        }

        public virtual void deleteToTableWithHistoBatch(string refUser, Statement st)
        {
            if (refUser != null && refUser.contains("/"))
            {
                string[] g = Utilitaire.split(refUser, "/");
                refUser = g[0];
            }
            MapHistorique histo = new MapHistorique(getNomTable(), "delete par " + refUser, refUser, getTuppleID());
            deleteToTableBatch(st);
            histo.insertToTableBatch(st);
        }

        public virtual void updateToTableBatch(Statement st)
        {
            string s = getComandeUpdate(st.getConnection());
            st.addBatch(s);
            if (isSynchro() == true)
            {
                string recSync = genererHistoSync("UPDATE", s);
                if (recSync != null && recSync.compareToIgnoreCase("") != 0) st.addBatch(recSync);
            }
        }

        public virtual string getCommandeDelete()
        {
            string sqlQry = "DELETE FROM " + getNomTable() + " WHERE " + getAttributIDName() + " = '" + getTuppleID() + "'";
            return sqlQry;
        }

        public virtual void deleteToTableBatch(Statement stmt)
        {
            string s = getCommandeDelete();
            stmt.addBatch(s);
            if (isSynchro())
            {
                string recSync = genererHistoSync("INSERT", s);
                stmt.addBatch(recSync);
            }
        }

        public virtual ClassMAPTable createObject(string u, Connection c)
        {
            controler(c);
            if (getMessageNotif() != null && !getMessageNotif().isEmpty()) creerNotification(u, c);
            if (getTuppleID() == null || getTuppleID().compareToIgnoreCase("") == 0 || getTuppleID().compareToIgnoreCase("0") == 0) construirePK(c);
            insertToTableWithHisto(u, c);
            fichierUploadInsert(u, c);
            return this;
        }

        public virtual ClassMAPTable createObject(MapUtilisateur u, Connection c)
        {
            return createObject(u.getTuppleID(), c);
        }

        public virtual int updateObject(string u, Connection c)
        {
            return updateToTableWithHisto(u, c);
        }

        public virtual ClassMAPTable getById(string id, string nTable, Connection c)
        {
            bool estOuvert = false;

            try
            {
                if (nTable != null) setNomTable(nTable);
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                setTuppleId(id);
                ClassMAPTable[] valiny = (ClassMAPTable[])CGenUtil.rechercher(this, null, null, c, "");

                if (valiny.Length > 0) return valiny[0];
                return null;
            }
            catch (Exception e)
            {
                e.printStackTrace();
                if (c != null && estOuvert == true) c.rollback();
                throw;
            }
            finally
            {
                if (c != null && estOuvert == true) c.close();
            }
        }

        public virtual string makePK(Connection c)
        {
            int maxSeq = Utilitaire.getMaxSeq(this.nomProcedureSequence, c);
            string nombre = Utilitaire.completerInt(this.longuerClePrimaire, maxSeq);
            if (isSynchro())
            {
                return JString.valueOf(this.INDICE_PK) + JString.valueOf(nombre) + Utilitaire.heureCouranteHMSSansSeparateur();
            }
            return JString.valueOf(this.INDICE_PK) + JString.valueOf(nombre);
        }

        public virtual void construirePK(Connection c)
        {
            setTuppleId(makePK(c));
        }

        public virtual void controler(Connection c) { }

        public virtual void controlerCloture(Connection c) { }

        public virtual void controlerUpdate(Connection c) { }

        public virtual void setTuppleId(string val)
        {
            setValChamp(getAttributIDName(), val);
        }

        public virtual string makePK()
        {
            int maxSeq = Utilitaire.getMaxSeq(this.nomProcedureSequence);
            string nombre = Utilitaire.completerInt(this.longuerClePrimaire, maxSeq);
            if (isSynchro())
            {
                return JString.valueOf(this.INDICE_PK) + JString.valueOf(nombre) + Utilitaire.heureCouranteHMSSansSeparateur();
            }
            return JString.valueOf(this.INDICE_PK) + JString.valueOf(nombre);
        }

        public virtual string makePK(string indicePK, string fonct)
        {
            preparePk(indicePK, fonct);
            return makePK();
        }

        public virtual string makePKCFin(string daty)
        {
            int maxSeq = getMaxColonneFactFin(daty) + 1;
            string nombre = Utilitaire.completerInt(this.longuerClePrimaire, maxSeq);
            return JString.valueOf(this.INDICE_PK) + JString.valueOf(nombre);
        }

        public virtual string makePKCFinEntite(string daty, string entite)
        {
            int maxSeq = getMaxColonneFactFinEntite(daty, entite) + 1;
            string nombre = Utilitaire.completerInt(this.longuerClePrimaire, maxSeq);
            return JString.valueOf(this.INDICE_PK) + JString.valueOf(nombre);
        }

        public virtual void setIndicePk(string indice)
        {
            this.INDICE_PK = indice;
        }

        public virtual void setNomProcedureSequence(string seq)
        {
            this.nomProcedureSequence = seq;
        }

        public virtual void setLonguerClePrimaire(int longueur)
        {
            if (longueur > 0)
            {
                this.longuerClePrimaire = longueur;
            }
        }

        public virtual string getNomTable()
        {
            if (this.nomTable == null)
            {
                if (this.nomTableSelect == null)
                {
                    return getClassName();
                }
                return this.nomTableSelect.trim();
            }
            return this.nomTable.trim();
        }

        public virtual void setNomTable(string table)
        {
            if (table != null && table.compareTo("") != 0)
            {
                this.nomTable = table;
            }
        }

        public virtual string getClassName()
        {
            return GetType().getName();
        }

        public virtual string getValColLibelle()
        {
            return this.columnlibelle;
        }

        public virtual void setValColLibelle(string columnlib)
        {
            this.columnlibelle = columnlib;
        }

        public virtual FieldInfo[] getFieldList()
        {
            return ListeColonneTable.getFieldListeHeritage(this);
        }

        public virtual void setNombreChamp()
        {
            Type cls = GetType();
            FieldInfo[] fieldlist = cls.getDeclaredFields();
            this.nombreChamp = fieldlist.Length;
        }

        public virtual void setNombreChamp(int nouveau)
        {
            this.nombreChamp = nouveau;
        }

        public virtual void setFieldList()
        {
            try
            {
                this.cls = GetType();
                FieldInfo[] fieldlist = this.cls.getDeclaredFields();
                for (int i = 0; i < fieldlist.Length; i++)
                {
                    this.champ.add(i, fieldlist[i]);
                }

                this.nombreChamp = fieldlist.Length;
            }
            catch (Exception) { }
        }

        public virtual void setFieldList(FieldInfo a)
        {
            try
            {
                this.champ.add(this.nombreChamp, a);
                this.nombreChamp++;
            }
            catch (Exception) { }
        }

        protected internal virtual int getTypeMAPField(FieldInfo fld)
        {
            string nomClasse = fld.getType().getName();
            if (nomClasse.equals("boolean"))
            {
                return 0;
            }
            if (nomClasse.equals("byte"))
            {
                return 1;
            }
            if (nomClasse.equals("short"))
            {
                return 2;
            }
            if (nomClasse.equals("int"))
            {
                return 3;
            }
            if (nomClasse.equals("long"))
            {
                return 4;
            }
            if (nomClasse.equals("float"))
            {
                return 5;
            }
            if (nomClasse.equals("Real"))
            {
                return 5;
            }
            if (nomClasse.equals("double"))
            {
                return 6;
            }
            if (nomClasse.equals("java.lang.String"))
            {
                return 10;
            }
            if (nomClasse.equals("java.sql.Date"))
            {
                return 21;
            }
            if (nomClasse.equals("java.sql.Time"))
            {
                return 22;
            }
            if (nomClasse.equals("java.sql.Blob"))
            {
                return 31;
            }
            if (nomClasse.equals("java.sql.Clob"))
            {
                return 32;
            }
            if (nomClasse.equals("java.lang.Number"))
            {
                return 34;
            }
            if (nomClasse.equals("java.sql.Timestamp"))
            {
                return 35;
            }
            return !nomClasse.equals("java.lang.Integer") ? -1 : 33;
        }

        public virtual int deleteToTableWithHisto(string refUser, Connection con)
        {
            try
            {
                string temps = refUser;
                if (refUser != null && refUser.contains("/"))
                {
                    string[] g = Utilitaire.split(refUser, "/");
                    refUser = g[0];
                }
                controlerDelete(con);
                MapHistorique histo = new MapHistorique(getNomTable(), "Suppression par " + temps, refUser, getTuppleID());

                histo.setObjet(getClassName());

                ClassMAPTable obj = (ClassMAPTable)JClass.forName(getClassName()).newInstance();
                obj.setNomTable(getNomTable());
                if (obj != null) { }

                int r = deleteToTable(con);
                if (r >= 1)
                {
                    histo.insertToTable(con);
                    return r;
                }
            }
            catch (Exception ex)
            {
                if (con != null) con.rollback();

                throw new Exception(ex.getMessage());
            }
            return 0;
        }

        public virtual int deleteToTableWithHisto(string refUser)
        {
            Connection con = null;
            try
            {
                con = (new UtilDB()).GetConn();
                con.setAutoCommit(false);
                deleteToTableWithHisto(refUser, con);
                con.commit();
                return 1;
            }
            catch (SQLException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (con != null) con.rollback();
                ex.printStackTrace();
                throw new Exception(ex.getMessage());
            }
            finally
            {
                if (con != null)
                {
                    con.close();
                }
            }
        }

        public virtual int deleteToTable(Connection cDb)
        {
            PreparedStatement insertHistoSync = null;

            string tableName = getNomTable();
            PreparedStatement stmt = null;
            FieldInfo fld = null;
            string sqlQry = "DELETE FROM " + tableName;
            int retoure = 0;

            try
            {
                sqlQry = sqlQry + " WHERE " + getAttributIDName() + " = '" + getTuppleID() + "'";
                stmt = cDb.prepareStatement(sqlQry);
                retoure = stmt.executeUpdate();
                if ((isSynchro() & (retoure == 1)) &&
                  tableName.compareTo("REQUETE_A_ENVOYER") != 0 && tableName.compareToIgnoreCase("HISTORIQUE") != 0)
                {
                    string query = "INSERT INTO REQUETE_A_ENVOYER (ID,ACTION,TABLECONCERNE,REQUETE,DATY,HEURE,SERVEUR) VALUES ('RQ'||getSeqRequeteAEnvoyer,?,?,?,?,?,null)";
                    insertHistoSync = cDb.prepareStatement(query);
                    insertHistoSync.setString(1, "DELETE");
                    insertHistoSync.setString(2, tableName);
                    insertHistoSync.setString(3, sqlQry);
                    insertHistoSync.setDate(4, Utilitaire.dateDuJourSql());
                    insertHistoSync.setString(5, Utilitaire.heureCourante());
                    if (UtilDB.properties.getProperty("apj.debug") != null && UtilDB.properties.getProperty("apj.debug").equalsIgnoreCase("true"))
                        Console.WriteLine("Requete Delete : " + query);
                    insertHistoSync.executeUpdate();
                }

                return retoure;
            }
            catch (SQLException sqlex) { throw new Exception(sqlex.getMessage()); }
            catch (Exception) { throw; }
            finally
            {
                try
                {
                    if (stmt != null)
                        stmt.close();
                    if (insertHistoSync != null)
                        insertHistoSync.close();
                }
                catch (Exception) { Log.setLog(getClassName() + " - probleme de fermeture d'1 Statement "); }
            }
        }

        public virtual int deleteToTable(string where, Connection cDb)
        {
            string tableName = getNomTable();
            PreparedStatement stmt = null;
            FieldInfo fld = null;
            string sqlQry = "DELETE FROM " + tableName;
            int retoure = 0;

            try
            {
                sqlQry = sqlQry + " WHERE " + where;
                stmt = cDb.prepareStatement(sqlQry);

                return retoure;
            }
            catch (SQLException sqlex) { throw new Exception(sqlex.getMessage()); }
            catch (Exception) { throw; }
            finally
            {
                try
                {
                    if (stmt != null)
                        stmt.close();
                }
                catch (Exception)
                {
                    Log.setLog(getClassName() + " - probleme de fermeture d'1 Statement ");
                }
            }
        }

        public virtual int deleteToTableGroupe(Connection cDb)
        {
            string tableName = getNomTable();
            Statement stmt = null;
            FieldInfo fld = null;
            string sqlQry = "DELETE FROM " + tableName;
            int retoure = 0;

            try
            {
                sqlQry = sqlQry + " WHERE " + CGenUtil.makeWhere(this);
                stmt = cDb.createStatement();

                int retour = stmt.executeUpdate(sqlQry);

                return retoure;
            }
            catch (Exception) { throw; }
            finally
            {
                try
                {
                    if (stmt != null)
                        stmt.close();
                }
                catch (Exception) { Log.setLog(getClassName() + " - probleme de fermeture d'1 Statement "); }
            }
        }

        public virtual int deleteToTable()
        {
            UtilDB util = new UtilDB();
            Connection c = null;

            try
            {
                c = util.GetConn();
                c.setAutoCommit(false);
                int i = deleteToTable(c);
                return i;
            }
            catch (Exception)
            {
                if (c != null)
                {
                    try
                    {
                        c.rollback();
                    }
                    catch (SQLException e1)
                    {
                        e1.printStackTrace();
                    }
                }

                int j = 0;
                return j;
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
                catch (Exception) { }
            }
        }

        public virtual int deleteToTable(ClassMAPTable histo)
        {
            UtilDB util = new UtilDB();
            Connection c = null;
            try
            {
                c = util.GetConn();
                c.setAutoCommit(false);
                histo.insertToTable(c);
                int i = deleteToTable(c);
                c.commit();
                int j = 1;
                return j;
            }
            catch (Exception e)
            {
                try
                {
                    if (c != null) c.rollback();
                    throw new ErreurDAO(JString.valueOf(JString.valueOf((new StringBuilder("ERREUR deleteToTable ")).append(e.getMessage()).append(" ").append(e.getMessage()))));
                }
                catch (Exception ee)
                {
                    throw new ErreurDAO(JString.valueOf(JString.valueOf((new StringBuilder("ERREUR SQL ")).append(e.getMessage()).append(" ").append(ee.getMessage()))));
                }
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
                catch (Exception) { }
            }
        }

        public virtual string getComandeUpdate(Connection cDb)
        {
            string retour = "update " + getNomTable() + " set ";
            FieldInfo[] fieldlist = ListeColonneTable.getChampBase(this, cDb);
            for (int i = 0; i < fieldlist.Length; i++)
            {
                FieldInfo fld = fieldlist[i];
                string valStr = "''";
                if (getValField(fld) != null)
                {
                    int it; long lo;
                    switch (getTypeMAPField(fld))
                    {
                        case 0:
                            valStr = "'" + JString.valueOf((bool)getValField(fld)) + "'";
                            break;
                        case 1:
                            valStr = "'" + (sbyte)getValField(fld) + "'";
                            break;
                        case 2:
                            valStr = "'" + (sbyte)getValField(fld) + "'";
                            break;
                        case 3:
                            it = (int)getValField(fld);
                            valStr = "" + it + "";
                            break;
                        case 4:
                            lo = (long)getValField(fld);
                            valStr = "" + lo + "";
                            break;
                        case 5:
                            valStr = "" + JString.valueOf((float)getValField(fld)) + "";
                            break;
                        case 6:
                            valStr = "" + JString.valueOf((double)getValField(fld)) + "";
                            break;
                        case 10:
                            valStr = "'" + Utilitaire.champNull((string)getValField(fld)).replace("'", "`") + "'";
                            break;
                        case 21:
                            if ((Date)getValField(fld) != null)
                            {
                                valStr = "'" + Utilitaire.formatterDatySql((Date)getValField(fld)) + "'"; break;
                            }
                            valStr = "'null'";
                            break;
                        case 35:
                            if ((Timestamp)getValField(fld) != null)
                            {
                                valStr = "TO_TIMESTAMP('" + JString.valueOf((Timestamp)getValField(fld)) + "','YYYY-MM-DD HH24:MI:SS:FF')"; break;
                            }
                            valStr = "null";
                            break;
                    }
                }
                retour = retour + fld.getName() + " = " + valStr + " ";
                if (i + 1 < fieldlist.Length)
                {
                    retour = retour + ", ";
                }
            }
            retour = retour + " where " + getAttributIDName() + "='" + getTuppleID() + "'";
            return retour;
        }

        public virtual int updateToTable(Connection cDb)
        {
            string tableName = getNomTable();
            PreparedStatement stmt = null, insertHistoSync = null;
            FieldInfo fld = null;
            string sqlQry = JString.valueOf(JString.valueOf((new StringBuilder("UPDATE ")).append(tableName).append(" SET ")));
            try
            {
                FieldInfo[] fieldlist = ListeColonneTable.getChampBase(this, cDb);
                for (int i = 0; i < fieldlist.Length; i++)
                {
                    fld = fieldlist[i];
                    sqlQry = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(sqlQry)))).append(fld.getName()).append(" = ? ")));
                    if (i + 1 < fieldlist.Length)
                    {
                        sqlQry = JString.valueOf(JString.valueOf(sqlQry)).concat(", ");
                    }
                }
                sqlQry = JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(sqlQry)))).append(" WHERE ").append(getAttributIDName()).append(" = ? ")));
                stmt = cDb.prepareStatement(sqlQry);
                string enTete = "UPDATE " + tableName + " SET ";
                for (int k = 0; k < fieldlist.Length; k++)
                {
                    int it; long lo;
                    fld = fieldlist[k];
                    string valStr = "";
                    switch (getTypeMAPField(fld))
                    {
                        case 0:
                            stmt.setBoolean(k + 1, (bool)getValField(fld));
                            valStr = "'" + JString.valueOf((bool)getValField(fld)) + "'";
                            break;
                        case 1:
                            stmt.setByte(k + 1, (byte)(sbyte)getValField(fld));
                            valStr = "'" + (sbyte)getValField(fld) + "'";
                            break;
                        case 2:
                            stmt.setShort(k + 1, (short)getValField(fld));
                            valStr = "'" + (sbyte)getValField(fld) + "'";
                            break;
                        case 3:
                            it = (int)getValField(fld);
                            stmt.setInt(k + 1, it);
                            valStr = "" + it + "";
                            break;
                        case 4:
                            lo = (long)getValField(fld);
                            stmt.setLong(k + 1, lo);
                            valStr = "" + lo + "";
                            break;
                        case 5:
                            stmt.setFloat(k + 1, (float)getValField(fld));
                            valStr = "" + JString.valueOf((float)getValField(fld)) + "";
                            break;
                        case 6:
                            stmt.setDouble(k + 1, (double)getValField(fld));
                            valStr = "" + JString.valueOf((double)getValField(fld)) + "";
                            break;
                        case 10:
                            stmt.setString(k + 1, (string)getValField(fld));
                            valStr = "'" + Utilitaire.champNull((string)getValField(fld)).replace("'", "`") + "'";
                            break;
                        case 21:
                            stmt.setDate(k + 1, (Date)getValField(fld));
                            if ((Date)getValField(fld) != null)
                            {
                                valStr = "'" + Utilitaire.formatterDatySql((Date)getValField(fld)) + "'"; break;
                            }
                            valStr = "'null'";
                            break;
                        case 33:
                            stmt.setInt(k + 1, (int)getValField(fld));
                            break;
                        case 35:
                            stmt.setTimestamp(k + 1, (Timestamp)getValField(fld));
                            if ((Timestamp)getValField(fld) != null)
                            {
                                valStr = "TO_TIMESTAMP('" + JString.valueOf((Timestamp)getValField(fld)) + "','YYYY-MM-DD HH24:MI:SS:FF')"; break;
                            }
                            valStr = "null";
                            break;
                    }
                    valStr = (valStr.compareToIgnoreCase("'null'") == 0) ? null : valStr;
                    if (k + 1 < fieldlist.Length)
                    {
                        enTete = enTete + fld.getName() + "=" + JString.valueOf(valStr) + ", ";
                    }
                    else
                    {
                        enTete = enTete + fld.getName() + "=" + JString.valueOf(valStr) + " ";
                    }
                }
                stmt.setString(fieldlist.Length + 1, getTuppleID());
                int retour = stmt.executeUpdate();
                if (retour == 0)
                {
                    throw new Exception("Erreur modification dans la table");
                }
                enTete = enTete + " WHERE " + getAttributIDName() + " = '" + getTuppleID() + "'";
                if (UtilDB.properties.getProperty("apj.debug") != null && UtilDB.properties.getProperty("apj.debug").equalsIgnoreCase("true"))
                    Console.WriteLine("Requete update : " + enTete);
                if ((isSynchro() & (retour == 1)) &&
                  tableName.compareTo("REQUETE_A_ENVOYER") != 0 && tableName.compareToIgnoreCase("HISTORIQUE") != 0)
                {
                    string query = "INSERT INTO REQUETE_A_ENVOYER (ID,ACTION,TABLECONCERNE,REQUETE,DATY,HEURE,SERVEUR) VALUES ('RQ'||getSeqRequeteAEnvoyer,?,?,?,?,?,null)";
                    insertHistoSync = cDb.prepareCall(query);
                    insertHistoSync.setString(1, "INSERT");
                    insertHistoSync.setString(2, tableName);
                    insertHistoSync.setString(3, enTete);
                    insertHistoSync.setDate(4, Utilitaire.dateDuJourSql());
                    insertHistoSync.setString(5, Utilitaire.heureCourante());
                    insertHistoSync.executeUpdate();
                }
                int j = 1;
                return j;
            }
            catch (Exception e)
            {
                e.printStackTrace();
                if (cDb != null)
                {
                    cDb.rollback();
                }
                throw new Exception("Erreur update dans la table " + getNomTable() + " message " + e.getMessage());
            }
            finally
            {
                try
                {
                    if (stmt != null)
                    {
                        stmt.close();
                    }
                }
                catch (SQLException)
                {
                    Log.setLog(JString.valueOf(JString.valueOf(getClassName())).concat(" - probleme de fermeture d'1 Statement "));
                }
            }
        }

        public virtual int updateToTableMultiple(string col, string valCol, string[] id, Connection c)
        {
            string apresSet = col + "='" + valCol + "'";
            string aWhere = Utilitaire.tabToString(id, "'", ",");
            aWhere = " where id in(" + aWhere + ")";
            return updateToTable(apresSet + aWhere, c);
        }

        public virtual int updateToTableMultiple(string col, string valCol, string[] id, string apresWhere, Connection c)
        {
            string apresSet = col + "='" + valCol + "'";
            string aWhere = Utilitaire.tabToString(id, "'", ",");
            aWhere = " where id in(" + aWhere + ")";
            if (apresWhere == null) apresWhere = "";
            return updateToTable(apresSet + aWhere + " " + apresWhere, c);
        }

        public virtual int updateToTableMultiple(string col, Timestamp date, string[] id, Connection c)
        {
            string apresSet = col + "=TO_TIMESTAMP('" + JString.valueOf(date) + "','YYYY-MM-DD HH24:MI:SS:FF')";
            string aWhere = Utilitaire.tabToString(id, "'", ",");
            aWhere = " where id in(" + aWhere + ")";
            return updateToTable(apresSet + aWhere, c);
        }

        public virtual int updateToTableMultiple(string col, Timestamp date, string[] id, string apresWhere, Connection c)
        {
            string apresSet = col + "=TO_TIMESTAMP('" + JString.valueOf(date) + "','YYYY-MM-DD HH24:MI:SS:FF')";
            string aWhere = Utilitaire.tabToString(id, "'", ",");
            aWhere = " where id in(" + aWhere + ")";
            if (apresWhere == null) apresWhere = "";
            return updateToTable(apresSet + aWhere + " " + apresWhere, c);
        }

        public virtual int updateToTable(string apresSet, Connection cDb)
        {
            string tableName = getNomTable();
            Statement stmt = null;
            try
            {
                string sqlQry = "UPDATE " + tableName + " SET " + apresSet;
                if (UtilDB.properties.getProperty("apj.debug") != null && UtilDB.properties.getProperty("apj.debug").equalsIgnoreCase("true"))
                    Console.WriteLine("Requete update : " + sqlQry);
                stmt = cDb.createStatement();
                int retour = stmt.executeUpdate(sqlQry);
                if (retour == 0)
                {
                    throw new Exception("Erreur modification dans la table");
                }
                saveSynchronisation(isSynchro(), cDb, retour, "UPDATE", sqlQry);
                return retour;
            }
            catch (Exception e)
            {
                e.printStackTrace();
                if (cDb != null)
                {
                    cDb.rollback();
                }
                throw new Exception("Erreur update dans la table " + getNomTable() + " message" + e.getMessage());
            }
            finally
            {
                try
                {
                    if (stmt != null)
                    {
                        stmt.close();
                    }
                }
                catch (SQLException)
                {
                    Log.setLog(JString.valueOf(JString.valueOf(getClassName())).concat(" - probleme de fermeture d'1 Statement "));
                }
            }
        }

        public virtual string getListeChampAInserer(Connection c)
        {
            Champ[] listeC = ListeColonneTable.getFromListe(this, c);
            string retour = "(";
            for (int i = 0; i < listeC.Length; i++)
            {
                if (i < listeC.Length - 1)
                {
                    retour = retour + listeC[i].getNomColonne() + ",";
                }
                else
                {
                    retour = retour + listeC[i].getNomColonne() + ")";
                }
            }
            return retour;
        }

        public virtual string getComandeInsert(Connection c)
        {
            Champ[] listeC = ListeColonneTable.getFromListe(this, c);
            string comande = "insert into " + getNomTable() + " " + getListeChampAInserer(c) + " values (";
            comande = comande + "'" + JString.valueOf(CGenUtil.getValeurFieldByMethod(this, listeC[0].getNomColonne())) + "'";
            for (int i = 1; i < listeC.Length; i++)
            {
                comande = comande + ",";
                if (CGenUtil.getValeurFieldByMethod(this, listeC[i].getNomColonne()) == null)
                {
                    comande = comande + " null ";
                }
                else
                {
                    string valeurInsert = JString.valueOf(CGenUtil.getValeurFieldByMethod(this, listeC[i].getNomColonne()));
                    if (listeC[i].getTypeColonne().compareToIgnoreCase("date") == 0)
                    {
                        valeurInsert = "'" + Utilitaire.formatterDatySql((Date)CGenUtil.getValeurFieldByMethod(this, listeC[i].getNomColonne())) + "'";
                    }
                    if (listeC[i].getTypeColonne().contains("char"))
                    {
                        if (valeurInsert != null)
                        {
                            valeurInsert = valeurInsert.replace("'", " ");
                        }
                        valeurInsert = "'" + valeurInsert + "'";
                    }
                    if (listeC[i].getTypeColonne().compareToIgnoreCase("timestamp") == 0)
                    {
                        valeurInsert = "TO_TIMESTAMP('" + JString.valueOf((Timestamp)CGenUtil.getValeurFieldByMethod(this, listeC[i].getNomColonne())) + "','YYYY-MM-DD HH24:MI:SS:FF')";
                    }
                    comande = comande + valeurInsert;
                }
            }
            comande = comande + ")";
            return comande;
        }

        public virtual int executeWithRequete(string requete, Connection cDb)
        {
            Statement stmt = null;
            try
            {
                stmt = cDb.createStatement();
                int retour = stmt.executeUpdate(requete);
                if (retour == 0)
                {
                    throw new Exception("Erreur modification dans la table");
                }
                return retour;
            }
            catch (Exception e)
            {
                e.printStackTrace();
                if (cDb != null)
                {
                    cDb.rollback();
                }
                throw new Exception("Erreur update dans la table " + getNomTable() + " message : " + e.getMessage());
            }
            finally
            {
                try
                {
                    if (stmt != null)
                    {
                        stmt.close();
                    }
                }
                catch (SQLException)
                {
                    Log.setLog(JString.valueOf(JString.valueOf(getClassName())).concat(" - probleme de fermeture d'1 Statement "));
                }
            }
        }

        public virtual int updateToTable(string nomAttributValeur, string valeur, string nomAttributFiltre, string[] valeurFiltre, Connection cDb)
        {
            string apresSet = nomAttributValeur + "=" + valeur + " where ";
            if (nomAttributFiltre == null || valeurFiltre == null || valeurFiltre.Length == 0)
            {
                return updateToTable(apresSet + "1<2", cDb);
            }
            apresSet = apresSet + nomAttributFiltre + " in (";
            for (int i = 0; i < valeurFiltre.Length; i++)
            {
                apresSet = apresSet + "'" + valeurFiltre[i] + "'";
                if (i < valeurFiltre.Length - 1)
                {
                    apresSet = apresSet + ",";
                }
            }
            apresSet = apresSet + ")";
            return updateToTable(apresSet, cDb);
        }

        public virtual int upDateToTable()
        {
            UtilDB util = new UtilDB();
            Connection c = null;
            try
            {
                c = util.GetConn();
                c.setAutoCommit(false);
                int i = updateToTable(c);
                c.commit();
                return i;
            }
            catch (Exception)
            {
                if (c != null)
                {
                    try
                    {
                        c.rollback();
                    }
                    catch (SQLException e1)
                    {
                        e1.printStackTrace();
                    }
                }
                int j = 0;
                return j;
            }
            finally
            {
                try
                {
                    if (c != null)
                    {
                        c.close();
                    }
                    util.close_connection();
                }
                catch (Exception) { }
            }
        }

        private Historique_valeur genereHistorique(ClassMAPTable objet, MapHistorique histo, string idHistoriqueValeur, Connection c)
        {
            Historique_valeur valeur = new Historique_valeur();
            Champ[] champs = ListeColonneTable.getFromListe(objet, c);
            for (int i = 0; i < champs.Length; i++)
            {
                int temp = i + 1;
                valeur.setValChamp("val" + temp, champs[i].getNomColonne() + ":" + JString.valueOf(objet.getValInsert(champs[i].getNomColonne())));
            }
            valeur.setIdhisto(histo.getIdHistorique());
            valeur.setRefhisto(objet.getTuppleID());
            valeur.setNom_table(objet.getValInsert("nomTable"));
            valeur.setNom_classe(objet.getClassName());
            valeur.setVal40(getMemo());
            valeur.setIpuser(idHistoriqueValeur);
            valeur.construirePK(c);
            return valeur;
        }

        public virtual string getNomTableHistoriqueValeur()
        {
            if (this.nomTableHistoriqueValeur == null) return this.nomTable;
            return this.nomTableHistoriqueValeur;
        }

        public virtual void setNomTableHistoriqueValeur(string nomTableHistoriqueValeur)
        {
            this.nomTableHistoriqueValeur = nomTableHistoriqueValeur;
        }

        public virtual int updateToTableWithHisto(string refUser, Connection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                string temps = refUser;
                if (refUser != null && refUser.contains("/"))
                {
                    string[] g = Utilitaire.split(refUser, "/");
                    refUser = g[0];
                }
                string action = "Modification";
                if (this is ClassEtat && getActionValidation() != null && !getActionValidation().equalsIgnoreCase("")) action = "Validation";
                MapHistorique histo = new MapHistorique(getNomTable(), action + " par " + temps, refUser, getTuppleID(), c);
                histo.setObjet(getClassName());
                ClassMAPTable obj = (ClassMAPTable)JClass.forName(getClassName()).newInstance();
                if (obj != null)
                {
                    ClassMAPTable[] tabObj = null;
                    if (getEstHistorise())
                    {
                        obj.setNomTableSelect(getNomTableHistoriqueValeur());
                        tabObj = (ClassMAPTable[])CGenUtil.rechercher(obj, null, null, c, " and " + obj.getAttributIDName() + " = '" + getTuppleID() + "'");
                    }
                    if (tabObj != null && tabObj.Length != 0)
                    {
                        Historique_valeur valeur = genereHistorique(tabObj[0], histo, null, c);
                        valeur.insertToTable(c);
                        if (this is ClassMere)
                        {
                            ClassMere mere = (ClassMere)this;
                            ClassFille classFille = (ClassFille)JClass.forName(mere.getNomClasseFille()).newInstance();
                            ClassFille[] filles = mere.getFille(classFille.getNomTableHistoriqueValeur(), c, "");
                            for (int i = 0; i < filles.Length; i++)
                            {
                                Historique_valeur historiqueFille = genereHistorique(filles[i], histo, valeur.getId(), c);
                                historiqueFille.insertToTable(c);
                            }
                        }
                    }
                }
                return updateToTableWithHisto((ClassMAPTable)histo, c);
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw new Exception("ERREUR UPDATE 2" + e.getMessage() + " message erruer " + e.getMessage());
            }
            finally
            {
                if (c != null && estOuvert)
                {
                    c.close();
                }
            }
        }

        public virtual int updateToTableWithHisto(string refUser)
        {
            UtilDB util = new UtilDB();
            Connection c = null;
            try
            {
                c = util.GetConn();
                c.setAutoCommit(false);
                int i = updateToTableWithHisto(refUser, c);
                c.commit();
                return i;
            }
            catch (Exception e)
            {
                if (c != null)
                {
                    try
                    {
                        c.rollback();
                    }
                    catch (SQLException e1)
                    {
                        e1.printStackTrace();
                    }
                }
                throw new Exception("ERREUR Update 1 ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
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
                catch (Exception) { }
            }
        }

        public virtual int insertToTableWithHisto(string refUser)
        {
            try
            {
                string temps = refUser;
                if (refUser != null && refUser.contains("/"))
                {
                    string[] g = Utilitaire.split(refUser, "/");
                    refUser = g[0];
                }
                MapHistorique histo = new MapHistorique(getNomTable(), "Insertion par " + temps, refUser, getTuppleID());
                int i = insertToTable((ClassMAPTable)histo);
                if (getEstIndexable())
                {
                    HistoInsert histoInsert = new HistoInsert(getClassName(), "Insertion par " + temps, refUser, getTuppleID());
                    histoInsert.setRemarque(findRemarque());
                    histoInsert.insertToTable();
                }
                return i;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public virtual void saveSynchronisation(bool isMirroring, Connection c, int retour, string action, string requette)
        {
            PreparedStatement insertHistoSync = null;
            try
            {
                if (isSynchro())
                {
                    if ((isSynchro() & (retour == 1)))
                    {
                        if (getNomTable().compareTo("REQUETE_A_ENVOYER") != 0)
                        {
                            string query = "INSERT INTO REQUETE_A_ENVOYER (ID,ACTION,TABLECONCERNE,REQUETE,DATY,HEURE) VALUES ('RAE00'||getSeqRequeteAEnvoyer,?,?,?,?,?)";
                            insertHistoSync = c.prepareCall(query);
                            insertHistoSync.setString(1, action);
                            insertHistoSync.setString(2, getNomTable());
                            insertHistoSync.setString(3, requette);
                            insertHistoSync.setDate(4, Utilitaire.dateDuJourSql());
                            insertHistoSync.setString(5, Utilitaire.heureCouranteHMS());
                            insertHistoSync.executeUpdate();
                        }
                    }
                }
            }
            catch (Exception)
            {
                c.rollback();
                throw;
            }
            finally
            {
                if (insertHistoSync != null)
                {
                    insertHistoSync.close();
                }
            }
        }

        public virtual int updateToTableDirecte(string req, Connection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = false;
                }
                Statement s = c.createStatement();
                int valiny = s.executeUpdate(req);
                saveSynchronisation(isSynchro(), c, valiny, "UPDATE", req);
                return valiny;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (c != null && estOuvert == true) c.close();
            }
        }

        public virtual ClassMAPTable getFK(string attributName, ClassMAPTable classeFK, string nT, Connection c)
        {
            string valAttr = CGenUtil.getValeurInsert(this, attributName);
            classeFK.setTuppleId(valAttr);
            if (nT != null && nT.compareToIgnoreCase("") != 0) classeFK.setNomTable(nT);
            return classeFK.getById(classeFK.getTuppleID(), null, c);
        }

        public virtual string findRemarque(Connection c)
        {
            string remarques = "";
            try
            {
                Champ[] fields = ListeColonneTable.getFromListe(this, c);
                for (int i = 0; i < fields.Length; i++)
                {
                    if (fields[i].getNomColonne().compareToIgnoreCase("remarque") == 0)
                    {
                        remarques = remarques + JString.valueOf(CGenUtil.getValeurInsert(this, "remarque"));
                        remarques = remarques + " ";
                    }
                    else if (fields[i].getNomColonne().compareToIgnoreCase("libelle") == 0)
                    {
                        remarques = remarques + JString.valueOf(CGenUtil.getValeurInsert(this, "libelle"));
                        remarques = remarques + " ";
                    }
                    else if (fields[i].getNomColonne().compareToIgnoreCase("designation") == 0)
                    {
                        remarques = remarques + JString.valueOf(CGenUtil.getValeurInsert(this, "designation"));
                        remarques = remarques + " ";
                    }
                    else if (fields[i].getNomColonne().compareToIgnoreCase("val") == 0)
                    {
                        remarques = remarques + JString.valueOf(CGenUtil.getValeurInsert(this, "val"));
                        remarques = remarques + " ";
                    }
                    else if (fields[i].getNomColonne().compareToIgnoreCase("explication") == 0)
                    {
                        remarques = remarques + JString.valueOf(CGenUtil.getValeurInsert(this, "explication"));
                        remarques = remarques + " ";
                    }
                    else if (fields[i].getNomColonne().compareToIgnoreCase("numero") == 0)
                    {
                        remarques = remarques + JString.valueOf(CGenUtil.getValeurInsert(this, "numero"));
                        remarques = remarques + " ";
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return remarques;
        }

        public virtual string findRemarque()
        {
            string remarques = "";
            try
            {
                Champ[] fields = ListeColonneTable.getFromListe(this, null);
                for (int i = 0; i < fields.Length; i++)
                {
                    if (fields[i].getNomColonne().compareToIgnoreCase("remarque") == 0)
                    {
                        remarques = remarques + JString.valueOf(CGenUtil.getValeurInsert(this, "remarque"));
                        remarques = remarques + " ";
                    }
                    else if (fields[i].getNomColonne().compareToIgnoreCase("libelle") == 0)
                    {
                        remarques = remarques + JString.valueOf(CGenUtil.getValeurInsert(this, "libelle"));
                        remarques = remarques + " ";
                    }
                    else if (fields[i].getNomColonne().compareToIgnoreCase("designation") == 0)
                    {
                        remarques = remarques + JString.valueOf(CGenUtil.getValeurInsert(this, "designation"));
                        remarques = remarques + " ";
                    }
                    else if (fields[i].getNomColonne().compareToIgnoreCase("val") == 0)
                    {
                        remarques = remarques + JString.valueOf(CGenUtil.getValeurInsert(this, "val"));
                        remarques = remarques + " ";
                    }
                    else if (fields[i].getNomColonne().compareToIgnoreCase("explication") == 0)
                    {
                        remarques = remarques + JString.valueOf(CGenUtil.getValeurInsert(this, "explication"));
                        remarques = remarques + " ";
                    }
                    else if (fields[i].getNomColonne().compareToIgnoreCase("numero") == 0)
                    {
                        remarques = remarques + JString.valueOf(CGenUtil.getValeurInsert(this, "numero"));
                        remarques = remarques + " ";
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return remarques;
        }

        public virtual ResultatEtSomme rechercherPage(string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c, int npp)
        {
            return CGenUtil.rechercherPage(this, colInt, valInt, numPage, apresWhere, nomColSomme, c, npp);
        }

        public virtual ResultatEtSomme rechercherPageGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c, int npp)
        {
            return CGenUtil.rechercherPageGroupe(e, groupe, sommeGroupe, colInt, valInt, numPage, apresWhere, nomColSomme, ordre, c, npp);
        }

        public virtual string rajoutRemarque(Connection c)
        {
            return "";
        }

        public virtual int insertToTableWithHisto(string refUser, Connection c)
        {
            try
            {
                string temps = refUser;
                if (refUser != null && refUser.contains("/"))
                {
                    string[] g = Utilitaire.split(refUser, "/");
                    refUser = g[0];
                }
                MapHistorique histo = new MapHistorique(getNomTable(), "Insertion par " + temps, refUser, getTuppleID(), c);
                histo.setObjet(getClassName());
                int i = insertToTable((ClassMAPTable)histo, c);
                if (getEstIndexable())
                {
                    HistoInsert histoInsert = new HistoInsert(getClassName(), "Insertion par " + temps, refUser, getTuppleID(), c);
                    histoInsert.setRemarque(findRemarque());
                    histoInsert.setRemarque(histoInsert.getRemarque() + " " + rajoutRemarque(c));
                    histoInsert.insertToTable(c);
                }
                return i;
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
        }

        public virtual int updateToTableWithHisto(ClassMAPTable histo, Connection c)
        {
            UtilDB util = new UtilDB();
            try
            {
                histo.insertToTable(c);
                int i = updateToTable(c);
                if (getEstIndexable())
                {
                    string refUser = JString.valueOf(JClass.getDeclaredMethod(histo.GetType(), "getIdUtilisateur").invoke(histo, new object[0]) ?? throw new NullReferenceException());
                    HistoInsert histoInsert = new HistoInsert();
                    histoInsert.setRefObjet(getTuppleID());
                    HistoInsert[] histotable = (HistoInsert[])CGenUtil.rechercher((ClassMAPTable)histoInsert, null, null, c, "");
                    if (histotable == null || histotable.Length == 0)
                    {
                        Console.WriteLine("HISTORIQUE INSERT DE CETTE OBJECT NULL");
                    }
                    else
                    {
                        histotable[0].setRemarque(findRemarque());
                        histotable[0].updateToTable(c);
                    }
                }
                return i;
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw new Exception("ERREUR Modification table 3 " + e.getMessage());
            }
        }

        public virtual int updateToTableWithHisto(ClassMAPTable histo)
        {
            UtilDB util = new UtilDB();
            Connection c = null;
            try
            {
                c = util.GetConn();
                c.setAutoCommit(false);
                histo.insertToTable(c);
                int i = updateToTable(c);
                if (getEstIndexable())
                {
                    string refUser = JString.valueOf(JClass.getDeclaredMethod(histo.GetType(), "getIdUtilisateur").invoke(histo, new object[0]) ?? throw new NullReferenceException());
                    HistoInsert histoInsert = new HistoInsert();
                    histoInsert.setRefObjet(getTuppleID());
                    HistoInsert[] histotable = (HistoInsert[])CGenUtil.rechercher((ClassMAPTable)histoInsert, null, null, c, "");
                    if (histotable == null || histotable.Length == 0)
                    {
                        Console.WriteLine("HISTORIQUE INSERT DE CETTE OBJECT NULL");
                    }
                    else
                    {
                        histotable[0].setRemarque(findRemarque());
                        histotable[0].updateToTable(c);
                    }
                }
                c.commit();
                int j = 1;
                return j;
            }
            catch (Exception e)
            {
                if (c != null)
                {
                    try
                    {
                        c.rollback();
                    }
                    catch (SQLException e1)
                    {
                        e1.printStackTrace();
                    }
                }
                throw new ErreurDAO(JString.valueOf(JString.valueOf((new StringBuilder("ERREUR UPDATE_TABLE ")).append(getNomTable()).append(" ").append(e.getMessage()))));
            }
            finally
            {
                try
                {
                    if (c != null)
                    {
                        c.close();
                    }
                    util.close_connection();
                }
                catch (Exception) { }
            }
        }

        public virtual int insertToTable(ClassMAPTable histo, Connection c)
        {
            try
            {
                int i = insertToTable(c);
                return histo.insertToTable(c);
            }
            catch (Exception)
            {
                if (c != null) c.rollback();
                throw;
            }
        }

        public virtual int insertToTable(ClassMAPTable histo)
        {
            UtilDB util = new UtilDB();
            Connection c = null;
            try
            {
                c = util.GetConn();
                c.setAutoCommit(false);
                int i = insertToTable(histo, c);
                c.commit();
                return i;
            }
            catch (Exception e)
            {
                if (c != null)
                {
                    try
                    {
                        c.rollback();
                    }
                    catch (SQLException e1)
                    {
                        e1.printStackTrace();
                        throw new Exception(e.getMessage());
                    }
                }
                throw new Exception("ERREUR INSERT_TABLE ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
            }
            finally
            {
                try
                {
                    if (c != null)
                    {
                        c.close();
                    }
                    util.close_connection();
                }
                catch (Exception) { }
            }
        }

        public virtual int insertToTable()
        {
            UtilDB util = new UtilDB();
            Connection c = null;
            int retour = 0;
            try
            {
                c = util.GetConn();
                c.setAutoCommit(false);
                retour = insertToTable(c);
                c.commit();
                int i = retour;
                return i;
            }
            catch (Exception)
            {
                if (c != null)
                {
                    try
                    {
                        c.rollback();
                    }
                    catch (SQLException e1)
                    {
                        e1.printStackTrace();
                    }
                }
                throw;
            }
            finally
            {
                try
                {
                    if (c != null)
                    {
                        c.close();
                    }
                    util.close_connection();
                }
                catch (Exception) { }
            }
        }

        public virtual int insertToTableWithId(Connection cDb)
        {
            string tableName = getNomTable();
            PreparedStatement stmt = null;
            FieldInfo fld = null;
            string sqlQry = "INSERT INTO " + tableName + " ( ";
            string sqlTmp = " ) VALUES ( ";
            if (this is ClassEtat)
            {
                ClassEtat temp = (ClassEtat)this;
                if (temp.getIduser() == null || temp.getIduser().compareTo("") == 0)
                {
                    temp.setIduser("0");
                }
            }
            if (this is ClassUser)
            {
                ClassUser temp = (ClassUser)this;
                if (temp.getIduser() == null || temp.getIduser().compareTo("") == 0)
                {
                    temp.setIduser("0");
                }
            }
            try
            {
                FieldInfo[] fieldlist = ListeColonneTable.getChampBase(this, cDb);
                for (int i = 0; i < fieldlist.Length; i++)
                {
                    fld = fieldlist[i];
                    sqlQry = sqlQry + fld.getName() + " ";
                    if (fld.getName().compareToIgnoreCase(getAttributIDName()) == 0)
                    {
                        sqlTmp = sqlTmp + "'" + JString.valueOf(getValInsert(getAttributIDName())) + "'";
                    }
                    else
                    {
                        sqlTmp = sqlTmp + "? ";
                    }
                    if (i + 1 < fieldlist.Length)
                    {
                        sqlQry = sqlQry + ", ";
                        sqlTmp = sqlTmp + ", ";
                    }
                }
                sqlQry = sqlQry + sqlTmp + " ) ";
                stmt = cDb.prepareStatement(sqlQry);
                int indicePrepared = 0;
                for (int k = 1; k < fieldlist.Length; k++, indicePrepared++)
                {
                    int it; long lo;
                    fld = fieldlist[k];
                    switch (getTypeMAPField(fld))
                    {
                        case 0:
                            stmt.setBoolean(indicePrepared + 1, (bool)getValField(fld));
                            break;
                        case 1:
                            stmt.setByte(indicePrepared + 1, (byte)(sbyte)getValField(fld));
                            break;
                        case 2:
                            stmt.setShort(indicePrepared + 1, (short)getValField(fld));
                            break;
                        case 3:
                            it = (int)getValField(fld);
                            stmt.setInt(indicePrepared + 1, it);
                            break;
                        case 4:
                            lo = (long)getValField(fld);
                            stmt.setLong(indicePrepared + 1, lo);
                            break;
                        case 5:
                            stmt.setFloat(indicePrepared + 1, (float)getValField(fld));
                            break;
                        case 6:
                            stmt.setDouble(indicePrepared + 1, (double)getValField(fld));
                            break;
                        case 10:
                            if (fld.getName().compareToIgnoreCase(getAttributIDName()) != 0 || getNomSequenceDirecte() == null || getNomSequenceDirecte().compareToIgnoreCase("") == 0)
                            {
                                stmt.setString(indicePrepared + 1, Utilitaire.champNull((string)getValField(fld)).replace("'", "`")); break;
                            }
                            indicePrepared--;
                            break;
                        case 21:
                            stmt.setDate(indicePrepared + 1, (Date)getValField(fld));
                            break;
                        case 33:
                            stmt.setInt(indicePrepared + 1, (int)getValField(fld));
                            break;
                        case 34:
                            stmt.setInt(indicePrepared + 1, (int)getValField(fld));
                            break;
                        case 35:
                            stmt.setTimestamp(indicePrepared + 1, (Timestamp)getValField(fld));
                            break;
                    }
                }
                int retour = stmt.executeUpdate();
                if (retour == 0)
                {
                    throw new Exception("Erreur insertion dans la table ");
                }
                int j = 1;
                return j;
            }
            catch (Exception e)
            {
                try
                {
                    if (cDb != null) cDb.rollback();
                    e.printStackTrace();
                    throw new Exception("Erreur insertion dans la table " + getNomTable() + " " + e.getMessage() + " ref= " + getTuppleID());
                }
                catch (Exception)
                {
                    return 0;
                }
            }
            finally
            {
                try
                {
                    if (stmt != null)
                    {
                        stmt.close();
                    }
                }
                catch (SQLException)
                {
                    Log.setLog(JString.valueOf(JString.valueOf(getClassName())).concat(" - probleme de fermeture d'1 Statement "));
                }
            }
        }

        public virtual int insertIntoTablePaieEdition(string refUser, Connection cDb, string idpersonnel, string idelementpaie, int mois, int annee, Date datedebut, Date datefin, double gain, double retenue)
        {
            PreparedStatement stmt = null;
            try
            {
                string sqlQry = "INSERT INTO PAIE_EDITION(ID, IDPERSONNEL , IDELEMENTPAIE, MOIS, ANNEE, GAIN, RETENUE, DATEDEBUT, DATEFIN) VALUES (";
                string sqlTmp = "'ELP'||seq_paie_edition.nextval";
                sqlTmp = sqlTmp + " , ? , ? , ? , ? , ? , ? , ? , ? ";
                sqlQry = sqlQry + sqlTmp + ")";
                stmt = cDb.prepareStatement(sqlQry);
                stmt.setString(1, idpersonnel);
                stmt.setString(2, idelementpaie);
                stmt.setInt(3, mois);
                stmt.setInt(4, annee);
                stmt.setDouble(5, gain);
                stmt.setDouble(6, retenue);
                stmt.setDate(7, datedebut);
                stmt.setDate(8, datefin);
                int retour = stmt.executeUpdate();
                if (retour == 0)
                {
                    throw new Exception("Erreur insertion dans la table paie_edition");
                }
                return insertPaieEditionIntoHistorique(cDb, refUser);
            }
            catch (Exception)
            {
                try
                {
                    cDb.rollback();
                    throw new Exception("Erreur insertion dans la table paie_edition ref= " + getTuppleID());
                }
                catch (Exception)
                {
                    return 0;
                }
            }
            finally
            {
                try
                {
                    if (stmt != null)
                    {
                        stmt.close();
                    }
                }
                catch (SQLException)
                {
                    Log.setLog("paie_edition - probleme de fermeture d'1 Statement ");
                }
            }
        }

        public virtual object getValeur(string nomChamp)
        {
            return CGenUtil.getValeurFieldByMethod(this, nomChamp);
        }

        public virtual int insertPaieEditionIntoHistorique(Connection cDb, string refUser)
        {
            PreparedStatement stmt = null;
            try
            {
                string temps = refUser;
                if (refUser != null && refUser.contains("/"))
                {
                    string[] g = Utilitaire.split(refUser, "/");
                    refUser = g[0];
                }
                string sqlQry = "INSERT INTO HISTORIQUE(IDHISTORIQUE , DATEHISTORIQUE, HEURE, OBJET, ACTION, IDUTILISATEUR, REFOBJET) VALUES (";
                string sqlTmp = "'ELP'||SEQ_HISTORIQUE.nextval";
                sqlTmp = sqlTmp + " , ? , ? , ? , ? , ? , ? ";
                sqlQry = sqlQry + sqlTmp + ")";
                stmt = cDb.prepareStatement(sqlQry);
                stmt.setDate(1, Utilitaire.dateDuJourSql());
                stmt.setString(2, Utilitaire.heureCourante());
                stmt.setString(3, getClassName());
                stmt.setString(4, "Insertion par " + temps);
                stmt.setString(5, refUser);
                stmt.setString(6, getTuppleID());
                int retour = stmt.executeUpdate();
                if (retour == 0)
                {
                    throw new Exception("Erreur insertion dans la table historique");
                }
                int j = 1;
                return j;
            }
            catch (Exception)
            {
                try
                {
                    if (cDb != null) cDb.rollback();
                    throw new Exception("Erreur insertion dans la table HISTORIQUE ref= " + getTuppleID());
                }
                catch (Exception)
                {
                    return 0;
                }
            }
            finally
            {
                try
                {
                    if (stmt != null)
                    {
                        stmt.close();
                    }
                }
                catch (SQLException)
                {
                    Log.setLog("HISTORIQUE - probleme de fermeture d'1 Statement ");
                }
            }
        }

        public virtual int insertToTable(Connection cDb)
        {
            string tableName = getNomTable();
            PreparedStatement stmt = null, insertHistoSync = null;
            FieldInfo fld = null;
            string sqlQry = "INSERT INTO " + tableName + " ( ";
            string sqlTmp = " ) VALUES ( ";
            if (getTuppleID() == null || getTuppleID().compareToIgnoreCase("") == 0 || getTuppleID().equalsIgnoreCase("null")) construirePK(cDb);
            if (this is ClassEtat || this is ClassUser)
            {
                ClassEtat temp = (ClassEtat)this;
                if (temp.getIduser() == null || temp.getIduser().compareTo("") == 0)
                {
                    temp.setIduser("0");
                }
            }
            try
            {
                FieldInfo[] fieldlist = ListeColonneTable.getChampBase(this, cDb);
                for (int i = 0; i < fieldlist.Length; i++)
                {
                    fld = fieldlist[i];
                    sqlQry = sqlQry + fld.getName() + " ";
                    if (fld.getName().compareToIgnoreCase(getAttributIDName()) == 0 && getNomSequenceDirecte() != null && getNomSequenceDirecte().compareToIgnoreCase("") != 0 && (getTuppleID() == null || getTuppleID().compareToIgnoreCase("") == 0))
                    {
                        sqlTmp = sqlTmp + "'" + getINDICE_PK() + "'||" + getNomSequenceDirecte() + ".nextval";
                    }
                    else
                    {
                        sqlTmp = sqlTmp + "? ";
                    }
                    if (i + 1 < fieldlist.Length)
                    {
                        sqlQry = sqlQry + ", ";
                        sqlTmp = sqlTmp + ", ";
                    }
                }
                string enTete = sqlQry + ") values ( ";
                sqlQry = sqlQry + sqlTmp + " ) ";
                stmt = cDb.prepareStatement(sqlQry);
                int indicePrepared = 0;
                for (int k = 0; k < fieldlist.Length; k++, indicePrepared++)
                {
                    int it; long lo; string val;
                    fld = fieldlist[k];
                    string valStr = "";
                    switch (getTypeMAPField(fld))
                    {
                        case 0:
                            stmt.setBoolean(indicePrepared + 1, (bool)getValField(fld));
                            valStr = "'" + JString.valueOf((bool)getValField(fld)) + "'";
                            break;
                        case 1:
                            stmt.setByte(indicePrepared + 1, (byte)(sbyte)getValField(fld));
                            valStr = "'" + (sbyte)getValField(fld) + "'";
                            break;
                        case 2:
                            stmt.setShort(indicePrepared + 1, (short)getValField(fld));
                            valStr = "" + (short)getValField(fld) + "";
                            break;
                        case 3:
                            it = (int)getValField(fld);
                            stmt.setInt(indicePrepared + 1, it);
                            valStr = "" + it + "";
                            break;
                        case 4:
                            lo = (long)getValField(fld);
                            stmt.setLong(indicePrepared + 1, lo);
                            valStr = "" + lo + "";
                            break;
                        case 5:
                            stmt.setFloat(indicePrepared + 1, (float)getValField(fld));
                            valStr = "" + JString.valueOf((float)getValField(fld)) + "";
                            break;
                        case 6:
                            stmt.setDouble(indicePrepared + 1, (double)getValField(fld));
                            valStr = "" + JString.valueOf((double)getValField(fld)) + "";
                            break;
                        case 10:
                            val = (string)getValField(fld);
                            if (val != null && val.compareTo("") != 0)
                            {
                                val = val.replace("'", "''");
                            }
                            if (fld.getName().compareToIgnoreCase(getAttributIDName()) != 0 || getNomSequenceDirecte() == null || getNomSequenceDirecte().compareToIgnoreCase("") == 0)
                            {
                                stmt.setString(indicePrepared + 1, (string)getValField(fld));
                            }
                            else
                            {
                                indicePrepared--;
                            }
                            valStr = "'" + JString.valueOf(val) + "'";
                            break;
                        case 21:
                            stmt.setDate(indicePrepared + 1, (Date)getValField(fld));
                            if ((Date)getValField(fld) != null)
                            {
                                valStr = "'" + Utilitaire.formatterDatySql((Date)getValField(fld)) + "'"; break;
                            }
                            valStr = "'null'";
                            break;
                        case 33:
                            stmt.setInt(indicePrepared + 1, (int)getValField(fld));
                            valStr = "'" + (int)getValField(fld) + "'";
                            break;
                        case 34:
                            stmt.setInt(indicePrepared + 1, (int)getValField(fld));
                            break;
                        case 35:
                            stmt.setTimestamp(indicePrepared + 1, (Timestamp)getValField(fld));
                            if ((Timestamp)getValField(fld) != null)
                            {
                                valStr = "TO_TIMESTAMP('" + JString.valueOf((Timestamp)getValField(fld)) + "','YYYY-MM-DD HH24:MI:SS:FF')"; break;
                            }
                            valStr = "null";
                            break;
                    }
                    valStr = (valStr.compareToIgnoreCase("'null'") == 0) ? null : valStr;
                    if (k + 1 < fieldlist.Length)
                    {
                        enTete = enTete + JString.valueOf(valStr) + ",";
                    }
                    else
                    {
                        enTete = enTete + JString.valueOf(valStr);
                    }
                }
                if (UtilDB.properties.getProperty("apj.debug") != null && UtilDB.properties.getProperty("apj.debug").equalsIgnoreCase("true"))
                    Console.WriteLine("Requete d'insertion : " + enTete);
                int retour = stmt.executeUpdate();
                if (retour == 0)
                {
                    throw new Exception("Erreur insertion dans la table ");
                }
                enTete = enTete + ")";
                if ((isSynchro() & (retour == 1)) &&
                  tableName.compareTo("REQUETE_A_ENVOYER") != 0 && tableName.compareToIgnoreCase("HISTORIQUE") != 0)
                {
                    string query = "INSERT INTO REQUETE_A_ENVOYER (ID,ACTION,TABLECONCERNE,REQUETE,DATY,HEURE,SERVEUR) VALUES ('RQ'||getSeqRequeteAEnvoyer,?,?,?,?,?,null)";
                    insertHistoSync = cDb.prepareCall(query);
                    insertHistoSync.setString(1, "INSERT");
                    insertHistoSync.setString(2, tableName);
                    insertHistoSync.setString(3, enTete);
                    insertHistoSync.setDate(4, Utilitaire.dateDuJourSql());
                    insertHistoSync.setString(5, Utilitaire.heureCourante());
                    insertHistoSync.executeUpdate();
                }
                int j = 1;
                return j;
            }
            catch (Exception e)
            {
                try
                {
                    e.printStackTrace();
                    if (cDb != null) cDb.rollback();
                    throw new Exception("Erreur insertion dans la table " + getNomTable() + " " + e.getMessage() + " ref= " + getTuppleID());
                }
                catch (Exception)
                {
                    throw;
                }
            }
            finally
            {
                try
                {
                    if (stmt != null)
                    {
                        stmt.close();
                    }
                }
                catch (SQLException)
                {
                    Log.setLog(JString.valueOf(JString.valueOf(getClassName())).concat(" - probleme de fermeture d'1 Statement "));
                }
            }
        }

        public virtual void getInfoFromCursor(ResultSet rs)
        {
            try
            {
                FieldInfo[] fieldlist = getFieldList();
                int typeClass = 0;
                for (int i = 0; i < fieldlist.Length; i++)
                {
                    FieldInfo fld = fieldlist[i];
                    typeClass = getTypeMAPField(fld);
                    switch (getTypeMAPField(fld))
                    {
                        case 0:
                            fld.SetValue(this, rs.getBoolean(fld.getName()));
                            Log.setLog(JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(getClassName())))).append(" - Valeur boolean : ").append((bool)fld.GetValue(this)))));
                            break;
                        case 1:
                            fld.SetValue(this, (sbyte)rs.getByte(fld.getName()));
                            Log.setLog(JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(getClassName())))).append(" - Valeur byte : ").append((int)(sbyte)fld.GetValue(this)))));
                            break;
                        case 2:
                            fld.SetValue(this, rs.getShort(fld.getName()));
                            Log.setLog(JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(getClassName())))).append(" - Valeur Short : ").append((int)(short)fld.GetValue(this)))));
                            break;
                        case 3:
                            fld.SetValue(this, rs.getInt(fld.getName()));
                            Log.setLog(JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(getClassName())))).append(" - Valeur int : ").append((int)fld.GetValue(this)))));
                            break;
                        case 4:
                            fld.SetValue(this, rs.getLong(fld.getName()));
                            Log.setLog(JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(getClassName())))).append(" - Valeur long : ").append((long)fld.GetValue(this)))));
                            break;
                        case 5:
                            fld.SetValue(this, rs.getFloat(fld.getName()));
                            Log.setLog(JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(getClassName())))).append(" - Valeur Float : ").append((float)fld.GetValue(this)))));
                            break;
                        case 6:
                            fld.SetValue(this, rs.getDouble(fld.getName()));
                            Log.setLog(JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(getClassName())))).append(" - Valeur double : ").append((double)fld.GetValue(this)))));
                            break;
                        case 10:
                            Log.setLog(JString.valueOf(JString.valueOf(getClassName())).concat(" - TYPE STRING "));
                            fld.set(this, rs.getString(fld.getName()));
                            Log.setLog(JString.valueOf(JString.valueOf((new StringBuilder(JString.valueOf(JString.valueOf(getClassName())))).append(" - Valeur String : ").append((string)fld.get(this)))));
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                throw new ClassMAPTableException(e.getMessage());
            }
        }

        public static int getMaxColonneFactFin(string daty)
        {
            UtilDB util = new UtilDB();
            Connection c = null;
            PreparedStatement cs = null;
            ResultSet rs = null;
            try
            {
                string an = Utilitaire.getAnnee(daty);
                c = null;
                c = util.GetConn();
                cs = c.prepareStatement(JString.valueOf(JString.valueOf((new StringBuilder("select * from  seqFact where daty<='31/12/")).append(an).append("' and daty>='01/01/").append(an).append("'"))));
                rs = cs.executeQuery();
                int i = 0;
                if (rs.next())
                {
                    i++;
                }
                if (i == 0)
                {
                    int k = 0;
                    return k;
                }
                int l = Integer.parseInt(rs.getString(1));
                return l;
            }
            catch (SQLException)
            {
                int j = 0;
                return j;
            }
            finally
            {
                try
                {
                    if (rs != null)
                    {
                        rs.close();
                    }
                    if (cs != null)
                    {
                        cs.close();
                    }
                    if (c != null)
                    {
                        c.close();
                    }
                    util.close_connection();
                }
                catch (SQLException) { }
            }
        }

        public static int getMaxColonneFactFinEntite(string daty, string entite)
        {
            UtilDB util = new UtilDB();
            Connection c = null;
            PreparedStatement cs = null;
            ResultSet rs = null;
            try
            {
                string an = Utilitaire.getAnnee(daty);
                c = null;
                c = util.GetConn();
                cs = c.prepareStatement(JString.valueOf(JString.valueOf((new StringBuilder("select * from  seqFact where entite='" + entite + "' and daty<='31/12/")).append(an).append("' and daty>='01/01/").append(an).append("'"))));
                rs = cs.executeQuery();
                int i = 0;
                if (rs.next())
                {
                    i++;
                }
                if (i == 0)
                {
                    int k = 0;
                    return k;
                }
                int l = Integer.parseInt(rs.getString(1));
                return l;
            }
            catch (SQLException)
            {
                int j = 0;
                return j;
            }
            finally
            {
                try
                {
                    if (rs != null)
                    {
                        rs.close();
                    }
                    if (cs != null)
                    {
                        cs.close();
                    }
                    if (c != null)
                    {
                        c.close();
                    }
                }
                catch (SQLException) { }
            }
        }

        public virtual int compareTo(ClassMAPTable c, string nomChamp)
        {
            object valeurArgument = CGenUtil.getValeurFieldByMethod(c, nomChamp);
            object valeur = CGenUtil.getValeurFieldByMethod(this, nomChamp);
            if (valeur == null && valeurArgument == null) return 0;
            if (valeur != null && valeurArgument == null) return 1;
            if (valeur == null && valeurArgument != null) return -1;
            if (valeur is string)
            {
                return ((string)valeur).compareToIgnoreCase((string)valeurArgument);
            }
            if (JNumbers.isNumber(valeur))
            {
                double valDouble = JNumbers.doubleValue(valeur);
                double valDoubleArg = JNumbers.doubleValue(valeurArgument);
                return JCast.toInt(valDouble - valDoubleArg);
            }
            if (valeur is Date)
            {
                return Utilitaire.compareDaty((Date)valeur, (Date)valeurArgument);
            }
            return 0;
        }

        public virtual int getNombreChamp()
        {
            return this.nombreChamp;
        }

        public virtual void preparePk(string indicePK, string fonct)
        {
            setIndicePk(indicePK);
            setNomProcedureSequence(fonct);
        }

        public virtual void genererPKInterne()
        {
            string nomMethode = "set" + Utilitaire.convertDebutMajuscule(getAttributIDName());
            string[] args = { makePK() };
            Type[] paramT = { typeof(string) };
            JClass.getMethod(GetType(), nomMethode, paramT).invoke(this, (object[])args);
        }

        public virtual void setValChamp(string nomChamp, object valeur)
        {
            FieldInfo f = getFieldByName(nomChamp);
            string nomMethode = "set" + Utilitaire.convertDebutMajuscule(nomChamp);
            object[] args = { valeur };
            Type[] paramT = { f.getType() };
            if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0)
            {
                if (valeur == null)
                {
                    args[0] = null;
                }
                else
                {
                    string val = JString.valueOf(valeur);
                    if (val.equalsIgnoreCase("null") || val.trim().isEmpty())
                    {
                        args[0] = null;
                    }
                    else
                    {
                        args[0] = val;
                    }
                }
            }
            else if (f.getType().getName().compareToIgnoreCase("java.sql.Date") == 0 && valeur != null)
            {
                args[0] = Date.valueOf(JString.valueOf(valeur));
            }
            else if (f.getType().getName().compareToIgnoreCase("double") == 0 && valeur is string)
            {
                args[0] = Utilitaire.stringToDouble(JString.valueOf(valeur));
            }
            else if (f.getType().getName().compareToIgnoreCase("int") == 0 && valeur is string)
            {
                if (valeur == null || JString.valueOf(valeur).compareToIgnoreCase("") == 0)
                {
                    args[0] = 0;
                }
                else
                {
                    args[0] = Integer.parseInt(JString.valueOf(valeur));
                }
            }
            else if (f.getType().getName().compareToIgnoreCase("float") == 0 && valeur is string)
            {
                args[0] = Utilitaire.stringToFloat(JString.valueOf(valeur));
            }
            else if (f.getType().getName().compareToIgnoreCase("java.sql.Timestamp") == 0 && valeur is string)
            {
                args[0] = Utilitaire.convertStringToTimestampHour(JString.valueOf(valeur), ":");
            }
            JClass.getMethod(GetType(), nomMethode, paramT).invoke(this, args);
        }

        public virtual void setValChamp(FieldInfo f, object valeur)
        {
            string nomMethode = "set" + Utilitaire.convertDebutMajuscule(f.getName());
            object[] args = { valeur };
            Type[] paramT = { f.getType() };
            if (f.getType().getName().compareToIgnoreCase("java.lang.String") == 0) { }
            if (f.getType().getName().compareToIgnoreCase("java.sql.Date") == 0 && valeur is string)
            {
                if (valeur != null && !((string)valeur).equalsIgnoreCase("null"))
                {
                    args[0] = Utilitaire.stringToDate("yyyy-MM-dd", JString.valueOf(valeur));
                }
                else
                {
                    args[0] = null;
                }
            }
            if (f.getType().getName().compareToIgnoreCase("double") == 0 && valeur == null)
            {
                args[0] = 0.0D;
            }
            if (f.getType().getName().compareToIgnoreCase("double") == 0 && valeur is string)
            {
                if (valeur == null || JString.valueOf(valeur).compareToIgnoreCase("") == 0)
                {
                    args[0] = 0.0D;
                }
                else
                {
                    args[0] = Utilitaire.stringToDouble(JString.valueOf(valeur));
                }
            }
            if (f.getType().getName().compareToIgnoreCase("int") == 0 && valeur == null)
            {
                args[0] = 0;
            }
            if (f.getType().getName().compareToIgnoreCase("int") == 0 && valeur is string)
            {
                if (valeur == null || JString.valueOf(valeur).compareToIgnoreCase("") == 0)
                {
                    args[0] = 0;
                }
                else
                {
                    args[0] = Integer.parseInt(JString.valueOf(valeur));
                }
            }
            if (f.getType().getName().compareToIgnoreCase("float") == 0 && valeur == null)
            {
                args[0] = 0.0F;
            }
            if (f.getType().getName().compareToIgnoreCase("float") == 0 && valeur is string)
            {
                args[0] = Utilitaire.stringToFloat(JString.valueOf(valeur));
            }
            if (f.getType().getName().compareToIgnoreCase("java.sql.Timestamp") == 0 && valeur is string)
            {
                args[0] = Utilitaire.convertStringToTimestampHour(JString.valueOf(valeur), ":");
            }
            JClass.getMethod(GetType(), nomMethode, paramT).invoke(this, args);
        }

        public virtual FieldInfo getFieldByName(string name)
        {
            FieldInfo[] t = getFieldList();
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i].getName().compareTo(name) == 0)
                {
                    return t[i];
                }
            }
            return null;
        }

        public virtual object getValField(FieldInfo f)
        {
            try
            {
                string nomMethode = "get" + Utilitaire.convertDebutMajuscule(f.getName());
                object o = JClass.getMethod(GetType(), nomMethode).invoke(this);
                return o;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                return null;
            }
        }

        public virtual string getValInsert(string nomCol)
        {
            string o = null;
            try
            {
                string nomMethode = "get" + Utilitaire.convertDebutMajuscule(nomCol);
                if (JClass.getMethod(GetType(), nomMethode).invoke(this) != null)
                {
                    o = JString.valueOf(JClass.getMethod(GetType(), nomMethode).invoke(this));
                }
                return o;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                return null;
            }
        }

        public virtual object getValeur(int numColonne)
        {
            try
            {
                object o = getValField(getFieldList()[numColonne]);
                return o;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public virtual void setNomTableSelect(string nomTableSelect)
        {
            this.nomTableSelect = nomTableSelect;
        }

        public virtual string getNomTableSelect()
        {
            // Java : comparaison de reference avec "" (litteral)
            if (this.nomTableSelect == null || object.ReferenceEquals(this.nomTableSelect, ""))
            {
                return getNomTable();
            }
            return this.nomTableSelect;
        }

        public virtual string getNomProcedureSequence()
        {
            return this.nomProcedureSequence;
        }

        public virtual int getLonguerClePrimaire()
        {
            return this.longuerClePrimaire;
        }

        public virtual string getINDICE_PK()
        {
            return this.INDICE_PK;
        }

        public virtual void setINDICE_PK(string INDICE_PK)
        {
            this.INDICE_PK = INDICE_PK;
        }

        public virtual void setMode(string mode)
        {
            this.mode = mode;
        }

        public virtual string getMode()
        {
            return this.mode;
        }

        public virtual void setTYPE_CLASS_MAP_DOUBLE(int type) { }
        public virtual void setTYPE_CLASS_MAP_FLOAT(int type) { }
        public virtual void setTYPE_CLASS_MAP_BOOLEAN(int type) { }
        public virtual void setTYPE_CLASS_MAP_BYTE(int type) { }
        public virtual void setTYPE_CLASS_MAP_SHORT(int type) { }
        public virtual void setTYPE_CLASS_MAP_INT(int type) { }
        public virtual void setTYPE_CLASS_MAP_LONG(int type) { }

        public ClassMAPTable()
        {
            this.mode = "modif";
            this.columnlibelle = null;
            this.groupee = false;
            this.estHistorise = false;
            this.memo = "";
            this.INDICE_PK = "EX";
            this.nomProcedureSequence = "GetSeqExecutions";
            this.longuerClePrimaire = 6;
            setNombreChamp();
        }

        public virtual string getColumnlibelle()
        {
            return this.columnlibelle;
        }

        public virtual void setColumnlibelle(string columnlibelle)
        {
            this.columnlibelle = columnlibelle;
        }

        public virtual string getIdLibelle()
        {
            return getTuppleID();
        }

        public virtual List<object> getChamp()
        {
            return this.champ;
        }

        public virtual void setChamp(List<object> champ)
        {
            this.champ = champ;
        }

        public virtual string getMemo()
        {
            return this.memo;
        }

        public virtual void setMemo(string memo)
        {
            this.memo = memo;
        }

        public virtual bool getEstHistorise()
        {
            return this.estHistorise;
        }

        public virtual void setEstHistorise(bool estHistorise)
        {
            this.estHistorise = estHistorise;
        }

        public virtual string getNomSequenceDirecte()
        {
            return this.nomSequenceDirecte;
        }

        public virtual void setNomSequenceDirecte(string nomSequenceDirecte)
        {
            this.nomSequenceDirecte = nomSequenceDirecte;
        }

        public virtual void setNomSequenceDirecte(string nomSequenceDirecte, string indicePK)
        {
            setNomSequenceDirecte(nomSequenceDirecte);
            setIndicePk(indicePK);
        }

        public virtual int getNombrepargroupe()
        {
            return this.nombrepargroupe;
        }

        public virtual void setNombrepargroupe(int nombrepargroupe)
        {
            this.nombrepargroupe = nombrepargroupe;
        }

        public virtual Type getCls()
        {
            return this.cls;
        }

        public virtual void setCls(Type cls)
        {
            this.cls = cls;
        }

        public virtual bool getGroupee()
        {
            return this.groupee;
        }

        public virtual void setGroupee(bool groupee)
        {
            this.groupee = groupee;
        }

        public virtual void controlerDelete(Connection c) { }

        public virtual string[] getMotCles()
        {
            string[] t = new string[1];
            t[0] = getAttributIDName();
            return t;
        }

        public virtual string[] getValMotCles()
        {
            return getMotCles();
        }

        public virtual string toJson()
        {
            string retour = "{";
            Champ[] listeChamp = ListeColonneTable.getFromListe(this, (Connection)null);
            for (int i = 0; i < listeChamp.Length; i++)
            {
                retour = retour + "\"" + listeChamp[i].getNomColonne() + "\":\"" + JString.valueOf(CGenUtil.getValeurFieldByMethod(this, listeChamp[i].getNomColonne())) + "\"";
                if (i < listeChamp.Length - 1)
                {
                    retour = retour + ",";
                }
            }
            retour = retour + "}";
            return retour;
        }

        public static string toJsonStandard(ClassMAPTable[] mapTables)
        {
            StringBuilder retour = new StringBuilder("[");
            for (int i = 0; i < mapTables.Length; i++)
            {
                retour.append(mapTables[i].toJson());
                if (i < mapTables.Length - 1)
                {
                    retour.append(",");
                }
            }
            retour.append("]");
            return retour.toString();
        }

        public static string toJson(ClassMAPTable[] mapTables)
        {
            StringBuilder retour = new StringBuilder("[");
            for (int i = 0; i < mapTables.Length; i++)
            {
                retour.append("\"").append(mapTables[i].toJson());
                if (i < mapTables.Length - 1)
                {
                    retour.append(",");
                }
            }
            retour.append("]");
            return retour.toString();
        }

        public virtual void controleAnnule(Connection c) { }

        public virtual string getAttrMere()
        {
            return this.attrMere;
        }

        public virtual void setAttrMere(string attrMere)
        {
            this.attrMere = attrMere;
        }

        public virtual string getClassMere()
        {
            return this.classMere;
        }

        public virtual void setClassMere(string classMere)
        {
            this.classMere = classMere;
        }

        public virtual string getSQLinsert(Connection cDb)
        {
            string ret = null;
            setMode("modif");
            string tableName = getNomTable();
            FieldInfo fld = null;
            if (getTuppleID() == null)
            {
                construirePK(cDb);
            }
            string sqlQry = "INSERT INTO " + tableName + " ( ";
            string sqlTmp = " ) VALUES ( ";
            if (getTuppleID() == null || getTuppleID().compareToIgnoreCase("") == 0 || getTuppleID().compareToIgnoreCase("null") == 0)
            {
                construirePK(cDb);
            }
            try
            {
                FieldInfo[] fieldlist = ListeColonneTable.getChampBase(this, cDb);
                for (int i = 0; i < fieldlist.Length; i++)
                {
                    int it; long lo;
                    fld = fieldlist[i];
                    sqlQry = sqlQry + fld.getName() + " ";
                    switch (getTypeMAPField(fld))
                    {
                        case 0:
                            sqlTmp = sqlTmp + JString.valueOf((bool)getValField(fld)) + " ";
                            break;
                        case 1:
                            sqlTmp = sqlTmp + (sbyte)getValField(fld) + " ";
                            break;
                        case 2:
                            sqlTmp = sqlTmp + (short)getValField(fld) + " ";
                            break;
                        case 3:
                            it = (int)getValField(fld);
                            sqlTmp = sqlTmp + JString.valueOf(it) + " ";
                            break;
                        case 4:
                            lo = (long)getValField(fld);
                            sqlTmp = sqlTmp + JString.valueOf(lo) + " ";
                            break;
                        case 5:
                            sqlTmp = sqlTmp + JString.valueOf((float)getValField(fld)) + " ";
                            break;
                        case 6:
                            sqlTmp = sqlTmp + JString.valueOf((double)getValField(fld)) + " ";
                            break;
                        case 10:
                            sqlTmp = sqlTmp + "'" + (((string)getValField(fld) == null) ? "" : (string)getValField(fld)) + "' ";
                            break;
                        case 21:
                            sqlTmp = sqlTmp + "to_date('" + ((Date)getValField(fld)).toString() + "','yyyy-mm-dd') ";
                            break;
                        case 22:
                            sqlTmp = sqlTmp + "to_date('" + ((Time)getValField(fld)).toString() + "','hh24-mi-ss') ";
                            break;
                        case 35:
                            sqlTmp = sqlTmp + "to_timestamp('" + ((Timestamp)getValField(fld)).toString() + "','yyyy-mm-dd hh24:mi:ss.ff') ";
                            break;
                    }
                    if (i + 1 < fieldlist.Length)
                    {
                        sqlQry = sqlQry + ", ";
                        sqlTmp = sqlTmp + ", ";
                    }
                }
                sqlQry = sqlQry + sqlTmp + " ) ";
                ret = sqlQry;
            }
            catch (SQLException)
            {
                throw;
            }
            catch (Exception e)
            {
                try
                {
                    cDb.rollback();
                    e.printStackTrace();
                    throw new ErreurDAO(JString.valueOf(JString.valueOf((new StringBuilder("Erreur insertiooooooooooooooooooon dans la table ")).append(getNomTable()).append(" ").append(e.getMessage()).append(" ref= ").append(getTuppleID()))));
                }
                catch (Exception ex)
                {
                    ex.printStackTrace();
                }
            }
            return ret;
        }

        public virtual void executeBatchDirecte(string[] req, Statement st, string table, Connection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                    c.setAutoCommit(false);
                }
                string action = "";
                if (req.Length != 0) action = req[0].split(" ")[0];
                for (int i = 0; i < req.Length; i++)
                {
                    req[i].replace("'", "''");
                    st.addBatch(req[i]);
                    st.addBatch(sqlAenvoyer(action, req[i], table));
                }
                st.executeBatch();
                if (c != null && estOuvert == true) c.commit();
            }
            catch (Exception)
            {
                if (c != null && estOuvert == true) c.rollback();
                throw;
            }
            finally
            {
                if (c != null && estOuvert == true) c.close();
            }
        }

        public virtual string sqlAenvoyer(string action, string requete, string table)
        {
            string sql = null;
            if (isSynchro())
            {
                sql = "INSERT INTO REQUETE_A_ENVOYER (ID,ACTION,TABLECONCERNE,REQUETE,DATY,HEURE) VALUES ('RAE00'||getSeqRequeteAEnvoyer,'%s','%s','%s',%s,'%s')";
                sql = JString.format(sql, new object[] { action, table, requete.replace("'", "`"), "sysdate", Utilitaire.heureCouranteHMS() });
            }
            return sql;
        }

        public virtual int insertUpdateWithHisto(string refuser, string nomcolonne, Connection c)
        {
            int retour = 0, verif = 0;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    c.setAutoCommit(false);
                    verif = 1;
                }
                ClassMAPTable obj = (ClassMAPTable)JClass.forName(getClassName()).newInstance();
                obj.setNomTable(getNomTable());
                if (nomcolonne == null || nomcolonne.compareToIgnoreCase("") == 0)
                {
                    nomcolonne = getAttributIDName();
                }
                object valeurcol = CGenUtil.getValeurFieldByMethod(this, nomcolonne);
                ClassMAPTable[] ls = (ClassMAPTable[])CGenUtil.rechercher(obj, null, null, c, " and " + nomcolonne + "='" + JString.valueOf(valeurcol) + "'");
                if (ls == null || ls.Length == 0)
                {
                    if (getTuppleID() == null || getTuppleID().compareToIgnoreCase("") == 0)
                    {
                        construirePK(c);
                    }
                    retour = insertToTableWithHisto(refuser, c);
                }
                else
                {
                    retour = updateToTableWithHisto(refuser, c);
                }
                if (verif == 1)
                {
                    c.commit();
                }
            }
            catch (Exception e)
            {
                if (c != null)
                {
                    c.rollback();
                }
                e.printStackTrace();
                throw new Exception("Erreur insertion update dans la table " + getNomTable() + " " + e.getMessage() + " ref= " + getTuppleID());
            }
            finally
            {
                if (c != null && verif == 1)
                {
                    c.close();
                }
            }
            return retour;
        }

        public virtual void testDelete(Connection c)
        {
            try
            {
                if (this is ClassEtat)
                {
                    string id = getValInsert("id");
                    if (Utilitaire.stringToInt(getValInsert("etat")) >= ConstanteEtat.getEtatValider())
                    {
                        throw new Exception("IMPOSSIBLE DE SUPPRIMER. OBJET DEJA VISER");
                    }
                }
                if (getAttrMere() != null && getClassMere() != null)
                {
                    ClassMAPTable crt = (ClassMAPTable)JClass.forName(getClassMere()).newInstance();
                    crt.setTuppleId(getValInsert(getAttrMere()));
                    ClassMAPTable[] listeMere = (ClassMAPTable[])CGenUtil.rechercher(crt, null, null, c, "");
                    if (listeMere.Length > 0)
                    {
                        listeMere[0].testDelete(c);
                    }
                }
            }
            catch (Exception e)
            {
                e.printStackTrace();
                throw;
            }
        }

        public virtual void controleVisa(Connection c) { }

        public virtual MapUtilisateur[] getAll(Connection c)
        {
            int verif = 0;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    verif = 1;
                }
                MapUtilisateur[] utilisateurs = (MapUtilisateur[])CGenUtil.rechercher((ClassMAPTable)new MapUtilisateur(), (string[])null, (string[])null, "");
                return utilisateurs;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (c != null && verif == 1)
                {
                    c.close();
                }
            }
        }

        public static int getMaxColonneFactFinEntiteProforma(string daty, string entite)
        {
            UtilDB util = new UtilDB();
            Connection c = null;
            PreparedStatement cs = null;
            ResultSet rs = null;
            try
            {
                string an = Utilitaire.getAnnee(daty);
                c = null;
                c = util.GetConn();
                cs = c.prepareStatement(JString.valueOf(JString.valueOf((new StringBuilder("select * from  seqFactProforma where entite='" + entite + "' and daty<='31/12/")).append(an).append("' and daty>='01/01/").append(an).append("'"))));
                rs = cs.executeQuery();
                int i = 0;
                if (rs.next())
                {
                    i++;
                }
                if (i == 0)
                {
                    int k = 0;
                    return k;
                }
                int l = Integer.parseInt(rs.getString(1));
                return l;
            }
            catch (SQLException)
            {
                int j = 0;
                return j;
            }
            finally
            {
                try
                {
                    if (rs != null)
                    {
                        rs.close();
                    }
                    if (cs != null)
                    {
                        cs.close();
                    }
                    if (c != null)
                    {
                        c.close();
                    }
                    util.close_connection();
                }
                catch (SQLException) { }
            }
        }

        public static int getMaxColonneFactFinEntiteProforma(string daty, string entite, Connection c)
        {
            PreparedStatement cs = null;
            ResultSet rs = null;
            try
            {
                string an = Utilitaire.getAnnee(daty);
                cs = c.prepareStatement(JString.valueOf(JString.valueOf((new StringBuilder("select * from  seqFactProforma where entite='" + entite + "' and daty<='31/12/")).append(an).append("' and daty>='01/01/").append(an).append("'"))));
                rs = cs.executeQuery();
                int i = 0;
                if (rs.next())
                {
                    i++;
                }
                if (i == 0)
                {
                    int k = 0;
                    return k;
                }
                int l = Integer.parseInt(rs.getString(1));
                return l;
            }
            catch (SQLException)
            {
                int j = 0;
                return j;
            }
            finally
            {
                try
                {
                    if (rs != null)
                    {
                        rs.close();
                    }
                    if (cs != null)
                    {
                        cs.close();
                    }
                }
                catch (SQLException) { }
            }
        }

        public static int getMaxColonneFactFinEntite(string daty, string entite, Connection c)
        {
            PreparedStatement cs = null;
            ResultSet rs = null;
            try
            {
                string an = Utilitaire.getAnnee(daty);
                cs = c.prepareStatement(JString.valueOf(JString.valueOf((new StringBuilder("select * from  seqFact where entite='" + entite + "' and daty<='31/12/")).append(an).append("' and daty>='01/01/").append(an).append("'"))));
                rs = cs.executeQuery();
                int i = 0;
                if (rs.next())
                {
                    i++;
                }
                if (i == 0)
                {
                    int k = 0;
                    return k;
                }
                int l = Integer.parseInt(rs.getString(1));
                return l;
            }
            catch (SQLException)
            {
                int j = 0;
                return j;
            }
            finally
            {
                try
                {
                    if (rs != null)
                    {
                        rs.close();
                    }
                    if (cs != null)
                    {
                        cs.close();
                    }
                }
                catch (SQLException) { }
            }
        }

        public virtual string makePKCFinEntite(string daty, string entite, Connection c)
        {
            int maxSeq = getMaxColonneFactFinEntite(daty, entite, c) + 1;
            string nombre = Utilitaire.completerInt(this.longuerClePrimaire, maxSeq);
            return JString.valueOf(this.INDICE_PK) + JString.valueOf(nombre);
        }

        public virtual string makePKCFinEntiteProforma(string daty, string entite)
        {
            int maxSeq = getMaxColonneFactFinEntiteProforma(daty, entite) + 1;
            string nombre = Utilitaire.completerInt(this.longuerClePrimaire, maxSeq);
            return JString.valueOf(this.INDICE_PK) + JString.valueOf(nombre);
        }

        public virtual Historique_valeur[] getHistoriqueValeurs(string nomTable, Connection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    estOuvert = true;
                    c = (new UtilDB()).GetConn();
                }
                Historique_valeur historiqueValeur = new Historique_valeur();
                historiqueValeur.setRefhisto(getTuppleID());
                historiqueValeur.setNomTable("HISTORIQUE_VALEUR_LIB");
                if (nomTable != null && nomTable.compareToIgnoreCase("") != 0) historiqueValeur.setNomTable(nomTable);
                Historique_valeur[] retour = (Historique_valeur[])CGenUtil.rechercher((ClassMAPTable)historiqueValeur, null, null, c, " ORDER BY dateHistoriquevaleur ASC");
                return retour;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (c != null && estOuvert == true) c.close();
            }
        }

        public virtual object[] restituerHistorique(string nomTable, Connection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    estOuvert = true;
                    c = (new UtilDB()).GetConn();
                }
                Historique_valeur[] historiqueValeurs = getHistoriqueValeurs(nomTable, c);
                ClassMAPTable[] retour = new ClassMAPTable[historiqueValeurs.Length];
                for (int i = 0; i < historiqueValeurs.Length; i++)
                {
                    retour[i] = historiqueValeurs[i].toClassMAPtable();
                }
                object[] temp = (object[])Array.CreateInstance(GetType(), retour.Length);
                for (int j = 0; j < retour.Length; j++)
                {
                    temp[j] = retour[j];
                }
                return temp;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (c != null && estOuvert == true) c.close();
            }
        }

        public virtual void remplacerChampFormule(ClassMAPTable[] listeConfig)
        {
            FieldInfo[] lc = getFieldList();
            foreach (FieldInfo f in lc)
            {
                string valIns = getValInsert(f.getName());
                if (valIns != null && valIns.contains("[") && valIns.contains("]"))
                {
                    string valeur = UtilitaireFormule.remplacerRubriqueParChiffre(this, valIns, listeConfig);
                    if (valeur != null) CGenUtil.setValChamp(this, f, valeur);
                }
            }
        }

        public virtual void changerDyn(ClassMAPTable o, string colonne, string newValeur, string oldValeur, Connection c)
        {
            try
            {
                ClassMAPTable[] data = (ClassMAPTable[])CGenUtil.rechercherPrecis(o, null, null, c, "");
                Type clazz = o.GetType();
                FieldInfo field = clazz.getDeclaredField(colonne);
                data[0].setNomTable(o.getNomTable());
                CGenUtil.setValChamp(data[0], field, newValeur);
                data[0].updateToTable(c);
            }
            catch (Exception e)
            {
                throw new Exception("Erreur lors de l'action : " + e.getMessage());
            }
        }

        public virtual void changerDyn(ClassMAPTable o, string colonne, string newValeur, string oldValeur)
        {
            Connection c = null;
            try
            {
                c = (new UtilDB()).GetConn();
                changerDyn(o, colonne, newValeur, oldValeur, c);
            }
            catch (Exception e)
            {
                c.rollback();
                throw new Exception("Erreur lors de l'action : " + e.getMessage());
            }
            finally
            {
                c.close();
            }
        }

        public virtual void creerNotification(string u, Connection c)
        {
            Notification notif = new Notification();
            notif.setMessage(getMessageNotif());
            MapUtilisateur[] users = (MapUtilisateur[])CGenUtil.rechercher((ClassMAPTable)new MapUtilisateur(), null, null, c, (getNotifAWhere() == null) ? "" : getNotifAWhere());
            notif.creerNotificationMultiple(u, users, c);
        }

        public virtual void fichierUploadInsert(string u, Connection c)
        {
            try
            {
                string fichierUploadInsertData = getFichierUploadInsertData();
                string fichierUploadInsertName = getFichierUploadInsertName();
                if (fichierUploadInsertData != null && !fichierUploadInsertData.trim().isEmpty())
                {
                    string extension = "";
                    int posPoint = fichierUploadInsertName.lastIndexOf('.');
                    if (posPoint > 0)
                    {
                        extension = fichierUploadInsertName.substring(posPoint + 1);
                    }
                    string nomFichierFinal = fichierUploadInsertName.substring(0, (posPoint > 0) ? posPoint : fichierUploadInsertName.length()) + "-" + Utilitaire.heureCourante() + Utilitaire.dateDuJour() + "." + extension;
                    nomFichierFinal = nomFichierFinal.replace(":", "").replace("/", "-").replace(" ", "");
                    string baseDir = JSystem.getProperty("jboss.server.base.dir");
                    if (baseDir == null)
                    {
                        baseDir = JSystem.getProperty("catalina.base");
                    }
                    string path = JString.valueOf(baseDir) + UtilDB.properties.getProperty("apj.upload.path");
                    string dossierUpload = path + JFile.separator + "async" + JFile.separator + getNomTable();
                    JFile dirFile = new JFile(dossierUpload);
                    if (!dirFile.exists())
                    {
                        dirFile.mkdirs();
                    }
                    string cheminComplet = dossierUpload + JFile.separator + nomFichierFinal;
                    byte[] contenuFichier = Convert.FromBase64String(fichierUploadInsertData);
                    FileStream fos = new FileStream(cheminComplet, FileMode.Create);
                    fos.Write(contenuFichier, 0, contenuFichier.Length);
                    fos.Close();
                    UploadPj fichier = new UploadPj("ATTACHER_FICHIER", "GETSEQ_ATTACHER_FICHIER", "FLE", "", nomFichierFinal, getTuppleID());
                    fichier.construirePK(c);
                    fichier.insertToTableWithHisto(u, c);
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine("Erreur lors de l’enregistrement du fichier uploadé : " + e.getMessage());
            }
        }

        public abstract string getTuppleID();

        public abstract string getAttributIDName();
    }
}
