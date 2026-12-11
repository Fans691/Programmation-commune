// Utilisateur de l'application, place en session sous "u" a la connexion (pages/testLogin.jsp).
// Tout le login est dans le framework (user.UserEJBBean) ; on y ajoute la societe (logo et favicon du gabarit).
using System;
using bean;
using Societe = societe.Societe;

namespace user
{
    [Serializable]
    public class UserEJBBeanProjet : UserEJBBean
    {
        protected Societe maSociete;

        public virtual Societe getMaSociete()
        {
            return maSociete;
        }

        public virtual void setMaSociete(Societe maSociete)
        {
            this.maSociete = maSociete;
        }

        public override void testLogin(string user, string pass, string interim, string service)
        {
            base.testLogin(user, pass, interim, service);
            this.setMaSociete(((Societe[])CGenUtil.rechercher(new Societe(), null, null, ""))[0]);
        }
    }
}
