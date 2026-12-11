using System;
using bean;
using JavaCompat;

namespace historique
{
    public class Objet : ClassMAPTable
    {
        public string objet;
        public string desce;

        public Objet(string objete, string desc)
        {
            if (objete.compareTo("") == 0 || objete == null)
            {
                setObjet("-");
            }
            else
            {
                setObjet(objete);
            }
            if (desc.compareTo("") == 0 || desc == null)
            {
                setDesc("-");
            }
            else
            {
                setDesc(desc);
            }
        }

        public override string getAttributIDName()
        {
            return "objet";
        }

        public override string getTuppleID()
        {
            return this.objet;
        }

        public virtual void setObjet(string objet)
        {
            this.objet = objet;
        }

        public virtual string getObjet()
        {
            return this.objet;
        }

        public virtual void setDesc(string desc)
        {
            if (desc.compareTo("") == 0 || desc == null)
            {
                this.desce = "-";
            }
            else
            {
                this.desce = desc;
            }
        }

        public virtual string getDesc()
        {
            return this.desce;
        }
    }
}
