using System;
using JavaCompat;
using utilitaire;

namespace bean
{
    public abstract class ClassFille : ClassEtat
    {
        private string liaisonMere;
        private ClassMere mere;
        internal static string nomClasseMere;

        public override object validerObjectBatch(string u, Statement st)
        {
            return null;
        }

        public override object validerObject(string u, Connection c)
        {
            return null;
        }

        public virtual string getNomClasseMere()
        {
            return nomClasseMere;
        }

        public virtual void setNomClasseMere(string nomClasseMer)
        {
            nomClasseMere = nomClasseMer;
        }

        public override bool getEstIndexable()
        {
            return false;
        }

        public virtual string getLiaisonMere()
        {
            return this.liaisonMere;
        }

        public virtual void setLiaisonMere(string liaisonMere)
        {
            this.liaisonMere = liaisonMere;
        }

        public virtual ClassMere getMere()
        {
            return this.mere;
        }

        public virtual ClassMere findMere(string nomTable, Connection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                ClassMere crt = (ClassMere)JClass.forName(getNomClasseMere()).newInstance();
                if (nomTable != null && nomTable.compareToIgnoreCase("") != 0) crt.setNomTable(nomTable);
                crt.setValChamp(getAttributIDName(), getValInsert(getLiaisonMere()));
                ClassMere[] valiny = (ClassMere[])CGenUtil.rechercher(crt, null, null, c, "");
                if (valiny.Length > 0)
                {
                    setMere(valiny[0]);
                    return valiny[0];
                }
                return null;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (estOuvert == true && c != null) c.close();
            }
        }

        public override void controlerDelete(Connection c)
        {
            controlerUpdate(c);
        }

        public override void controlerUpdate(Connection c)
        {
            ClassMere m = findMere((string)null, c);
            if (m.getEtat() >= constante.ConstanteEtat.getEtatValider()) throw new Exception("Objet mere deja valide");
        }

        public virtual void setMere(ClassMere mere)
        {
            this.mere = mere;
        }
    }
}
