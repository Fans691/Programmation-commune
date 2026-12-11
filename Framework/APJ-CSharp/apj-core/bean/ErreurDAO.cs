using System;
using JavaCompat;

namespace bean
{
    public class ErreurDAO : Exception
    {
        public ErreurDAO(string msgErreur) : base(msgErreur)
        {
        }

        public ErreurDAO(Connection c, string msgErreur) : base(msgErreur)
        {
            try
            {
                c.rollback();
            }
            catch (Exception e)
            {
                files.Log.log("Erreur annulation dans ErrerDAO.java ".concat(JString.valueOf(JString.valueOf(e.getMessage()))));
            }
        }
    }
}
