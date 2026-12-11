using System.Collections.Generic;
using bean;
using historique;
using JavaCompat;
using lc;
using mg.cnaps.configuration;
using mg.cnaps.utilisateur;
using utilisateur;

namespace user
{
    /// <summary>
    /// user.UserEJB : interface de l'EJB utilisateur (projet-standard, arbiochem-ejb/src/java/user/UserEJB.java).
    /// Ne contient que les methodes dont la signature n'utilise que des types du framework ; les methodes qui
    /// renvoient des classes de l'application (Societe, Magasin, Caisse, LogPersonnel...) sont declarees dans la
    /// classe de l'application qui derive de <see cref="UserEJBBean"/>.
    /// </summary>
    public interface UserEJB
    {
        string getLangue();
        void setLangue(string langue);
        IDictionary<string, string> getMapTraduction();
        void setMapTraduction(IDictionary<string, string> mapTraduction);
        string getTraduction(string mot);
        ActionRole[] getActionRole();
        void setActionRole(ActionRole[] actionRoles);
        object[] getData(ClassMAPTable e, string req, Connection c);
        string getHome_page();
        void ejbRemove();
        Configuration[] getListeConfig();
        TypeObjet[] getListeDirection();
        void setListeDirection(TypeObjet[] listeDirection);
        string getHomePageUrl();
        CNAPSUser getCnapsUser();
        ValidationException getValidation();
        void setValidation(ValidationException validation);
        string insertMereLierFilles(ClassMere mere, ClassFille fille, string[] filles, string colonneFille, string colonneMere);
        string insertMereLierFilles(ClassMere mere, ClassFille fille, string[] filles, string colonneFille, string colonneMere, Connection c);
        Direction[] findDirection(string idDir, string libelledir, string descdir, string abbrevDir, string idDirecteur);
        Direction[] findDirection(string idDir, string libelledir, string descdir, string abbrevDir, string idDirecteur, Connection c);
        Configuration[] findConfiguration();
        ResultatEtSomme getDataPageMax(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c);
        ResultatEtSomme getDataPageMax(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c, int npp);
        TypeObjet[] getListeSource();
        void deleteObjetFille(ClassMAPTable o, Connection conn);
        void deleteObjetFille(ClassMAPTable o);
        ResultatEtSomme getDataPageMaxSansRecap(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c, int npp);
        void updateEtat(ClassMAPTable e, int valeurEtat, string id);
        MapUtilisateur getUser();
        object finaliser(ClassMAPTable o, Connection c);
        object finaliser(ClassMAPTable o);
        string createUtilisateurs(string loginuser, string pwduser, string nomuser, string adruser, string teluser, string idrole);
        void testLogin(string user, string pass, string interim, string service);
        string findHomePageServices(string codeService);
        ResultatEtSomme getDataPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c);
        ResultatEtSomme getDataPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, Connection c, int npp);
        ResultatEtSomme getDataPageGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c);
        ResultatEtSomme getDataPageGroupe(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c, int npp);
        object[] getData(ClassMAPTable e, string[] colInt, string[] valInt, Connection c, string apresWhere);
        object createObject(ClassMAPTable o);
        object createObject(ClassMAPTable[] o);
        object createObject(ClassMAPTable o, Connection c);
        object updateObject(ClassMAPTable o);
        object updateObjectSimple(ClassMAPTable o);
        object validerObject(ClassMAPTable o);
        object cloturerObject(ClassMAPTable o);
        object payerObject(ClassMAPTable o);
        void deleteObject(ClassMAPTable o);
        bool isSuperUser();
        void setIdDirection(string idDirection);
        string getIdDirection();
        int testRestriction(string user, string permission, string table, Connection con);
        object updateObject(ClassMAPTable o, Connection c);
        string getAddrIp();
        void setAddrIp(string addrIp);
        void deleteObject(ClassMAPTable o, Connection c);
        ResultatEtSomme getDataPageGroupeMultiple(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c);
        ResultatEtSomme getDataPageGroupeMultiple(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c, int npp);
        ResultatEtSomme getDataPageGroupeMultiple(ClassMAPTable e, string[] groupe, string[] sommeGroupe, string[] colInt, string[] valInt, int numPage, string apresWhere, string[] nomColSomme, string ordre, Connection c, int npp, string count);
        object annulerObject(ClassMAPTable o);
        object annulerObject(ClassMAPTable o, Connection c);
        void updateEtat(ClassMAPTable e, int valeurEtat, string id, Connection c);
        void annulerVisa(ClassMAPTable o);
        void annulerVisa(ClassMAPTable o, Connection c);
        void ajouterMenuUtilisateur(string utilisateur, string menus, string role, string acces);
        object dupliquerObject(ClassMAPTable o, string mapFille, string nomColonneMere);
        object dupliquerObject(ClassMAPTable o, string mapFille, string nomColonneMere, Connection c);
        object createObject(ClassMAPTable o, string action);
        IDictionary<string, string> getMapAutoComplete();
        void setMapAutoComplete(IDictionary<string, string> mapAutoComplete);
        void changeState(ClassMAPTable o, string acte);
        ClassMAPTable[] getDataPage(ClassMAPTable e, string requete, Connection c);
        void deleteUploadedPj(string nomtable, string id);
        object updateObjectMultiple(ClassMAPTable mere, string colonneMere, ClassMAPTable[] fille, Connection c);
        object updateObjectMultiple(ClassMAPTable mere, string colonneMere, ClassMAPTable[] fille);
        object updateObjectMultiple(ClassMAPTable[] o);
        object[] updateObjectMultiple(ClassMAPTable[] o, Connection c);
        object deleteObjectMultiple(ClassMAPTable mere, ClassMAPTable[] fille, Connection c);
        object deleteObjectMultiple(ClassMAPTable mere, ClassMAPTable[] fille);
        void deleteObjectMultiple(ClassMAPTable[] o);
        int validerObjectMultiple(ClassEtat[] o);
        object createObjectMultiple(ClassMAPTable[] o);
        object[] createObjectMultiple(ClassMAPTable[] o, Connection c);
        object createObjectMultiple(ClassMAPTable mere, string colonneMere, ClassMAPTable[] fille);
        void createObjectFilleMultiple(string idMere, string colonneMere, ClassMAPTable[] fille);
        void createTypeObjetMultiple(string nomTable, string proc, string pref, string[] typ, string[] desc);
        string createTypeObjet(string nomTable, string proc, string pref, string typ, string desc, Connection c);
        void validerObjectTous(ClassEtat etat, Connection c);
        void validerObjectTous(ClassEtat etat);
    }
}
