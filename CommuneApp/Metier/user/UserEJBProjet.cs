// Methodes de l'interface Java user.UserEJB qui renvoient des classes de l'application : l'interface C# du framework
// ne peut pas les declarer ; les pages les appellent sur l'objet "u" de la session (un UserEJBBeanProjet), comme en Java.
using Societe = societe.Societe;

namespace user
{
    public static class UserEJBProjet
    {
        private static UserEJBBeanProjet Projet(UserEJB u)
        {
            if (u is UserEJBBeanProjet p) return p;
            throw new System.InvalidCastException("L'utilisateur de la session n'est pas un UserEJBBeanProjet");
        }

        public static Societe getMaSociete(this UserEJB u) { return Projet(u).getMaSociete(); }
    }
}
