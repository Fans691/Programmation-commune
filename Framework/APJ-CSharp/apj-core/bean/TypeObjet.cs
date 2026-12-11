using System;
using JavaCompat;

namespace bean
{
    public class TypeObjet : ClassMAPTable
    {
        public string val;
        public string desce;
        public string id;

        public static TypeObjet[] filtrer(string id, string val, string desce, TypeObjet[] parametre)
        {
            string[] col = { "id", "val", "desce" };
            string[] valeur = { id, val, desce };
            TypeObjet[] paramCompta = (TypeObjet[])AdminGen.find((ClassMAPTable[])parametre, col, valeur);
            return paramCompta;
        }

        public static TypeObjet getById(string id, TypeObjet[] parametre)
        {
            string[] col = { "id" };
            string[] valeur = { id };
            TypeObjet[] retour = (TypeObjet[])AdminGen.find((ClassMAPTable[])parametre, col, valeur);
            if (retour != null) return retour[0];
            return null;
        }

        public TypeObjet(string nomTable, string nomProcedure, string suff, string vale, string desc)
        {
            setNomTable(nomTable);
            setNomProcedureSequence(nomProcedure);
            setIndicePk(suff);
            this.id = makePK();
            this.val = vale;
            setDesce(desc);
        }

        public TypeObjet(string nomTable, string ide, string vale, string desc)
        {
            setNomTable(nomTable);
            this.id = ide;
            this.val = vale;
            setDesce(desc);
        }

        public TypeObjet(string ide, string vale, string desc)
        {
            this.id = ide;
            this.val = vale;
            setDesce(desc);
        }

        public TypeObjet(string nt)
        {
            setNomTable(nt);
        }

        public TypeObjet() { }

        public override string getAttributIDName()
        {
            return "id";
        }

        public override string getTuppleID()
        {
            return this.id;
        }

        public virtual void setVal(string val)
        {
            this.val = val;
        }

        public virtual string getVal()
        {
            return this.val;
        }

        public virtual void setDesce(string desc)
        {
            if (desc == null)
            {
                this.desce = "-";
            }
            else
            {
                this.desce = desc;
            }
        }

        public virtual string getDesce()
        {
            return this.desce;
        }

        public virtual void setId(string id)
        {
            this.id = id;
        }

        public virtual string getId()
        {
            return this.id;
        }

        public override string getValColLibelle()
        {
            return this.val;
        }

        public static TypeObjet[] get(string nom_Table)
        {
            try
            {
                TypeObjet to = new TypeObjet();
                to.setNomTable(nom_Table);
                TypeObjet[] liste = (TypeObjet[])CGenUtil.rechercher(to, (string[])null, (string[])null, "");
                return liste;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                return null;
            }
        }

        public override string[] getMotCles()
        {
            return new string[] { "id", "val", "desce" };
        }

        public override string[] getValMotCles()
        {
            return new string[] { "id", "val", "desce" };
        }
    }
}
