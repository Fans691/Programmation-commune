using System;
using bean;
using JavaCompat;

namespace historique
{
    public interface Historique : EJBObject
    {
        MapHistorique[] findHistorique(string paramString1, string paramString2, string paramString3, string paramString4, string paramString5, string paramString6);

        MapHistorique[] findHistoriquePage(string paramString1, string paramString2, string paramString3, string paramString4, string paramString5, string paramString6, int paramInt);

        int calculHistoriquePage(string paramString1, string paramString2, string paramString3, string paramString4, string paramString5, string paramString6);

        Objet[] findObjet(string paramString1, string paramString2);

        MapRoles[] findRole(string paramString);

        int deleteUtilisateurs(string paramString1, string paramString2);

        string createHistorique(string paramString1, string paramString2, string paramString3, string paramString4, string paramString5, string paramString6);

        string updateHistorique(string paramString1, string paramString2, string paramString3, string paramString4, string paramString5, string paramString6, string paramString7);

        int deleteHistorique(string paramString1, string paramString2);

        string createHistoriqueEtat(string paramString1, string paramString2, string paramString3, string paramString4);

        string updateHistoriqueEtat(string paramString1, string paramString2, string paramString3, string paramString4, string paramString5);

        int deleteHistoriqueEtat(string paramString1, string paramString2);

        HistoriqueEtat[] findHistoriqueEtat(string paramString1, string paramString2, string paramString3, string paramString4, string paramString5);

        int desactiveUtilisateur(string paramString1, string paramString2);

        int activeUtilisateur(string paramString1, string paramString2);

        MapUtilisateur testeValide(string paramString1, string paramString2);

        int annulerSortie(string paramString);

        int testException();

        int create(ClassMAPTable paramClassMAPTable, MapUtilisateur paramMapUtilisateur);

        int update(ClassMAPTable paramClassMAPTable, MapUtilisateur paramMapUtilisateur);

        int delete(ClassMAPTable paramClassMAPTable, MapUtilisateur paramMapUtilisateur);

        string createUtilisateurs(string paramString1, string paramString2, string paramString3, string paramString4, string paramString5, string paramString6, string paramString7);

        string updateUtilisateurs(string paramString1, string paramString2, string paramString3, string paramString4, string paramString5, string paramString6, string paramString7, string paramString8);

        MapUtilisateur[] findUtilisateurs(string paramString1, string paramString2, string paramString3, string paramString4, string paramString5, string paramString6, string paramString7);
    }
}
