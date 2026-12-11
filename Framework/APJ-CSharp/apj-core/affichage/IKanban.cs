using JavaCompat;

namespace affichage
{
    public interface IKanban
    {
        string getKanbanCardDataContent(Connection paramConnection);

        string getConditionDateFilter(string paramString1, string paramString2);
    }
}
