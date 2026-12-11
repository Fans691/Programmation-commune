using System;
using JavaCompat;
using utilitaire;

namespace bean
{
    public class ObjetCroise
    {
        internal double[][] croise = (double[][])null;
        internal string nomCol;
        internal string nomLigne;
        internal string[] valCol = null;
        internal string[] valLigne = null;
        internal object[] aCroise;
        internal string nomTable;
        internal string nomCentre;
        internal double[] sommeColonne = null;
        internal double[] sommeLigne = null;
        internal double sommeTotal = 0.0D;

        public ObjetCroise(object[] obj, string nomCol, string nomLigne, string centre, string table)
        {
            setACroise(obj);
            setNomCol(nomCol);
            setNomLigne(nomLigne);
            if (nomCol.compareToIgnoreCase(nomLigne) == 0)
                throw new Exception("Colonne et ligne identique");
            setNomTable(table);
            setNomCentre(centre);
            setValColBdd();
            calculCroise();
            calculSommeColonne();
            setValColBdd();
            calculSommeLigne();
            calculSommeTotal();
        }

        public virtual void calculSommeTotal()
        {
            for (int i = 0; i < this.sommeLigne.Length; i++)
            {
                this.sommeTotal += this.sommeLigne[i];
            }
        }

        public virtual void calculSommeLigne()
        {
            this.sommeLigne = new double[this.valLigne.Length];
            for (int i = 0; i < this.valLigne.Length; i++)
            {
                this.sommeLigne[i] = 0.0D;
                for (int k = 0; k < this.valCol.Length; k++)
                {
                    this.sommeLigne[i] = this.sommeLigne[i] + this.croise[i][k];
                }
            }
        }

        public virtual void calculSommeColonne()
        {
            this.sommeColonne = new double[this.valCol.Length];
            for (int i = 0; i < this.valCol.Length; i++)
            {
                this.sommeColonne[i] = 0.0D;
                for (int k = 0; k < this.valLigne.Length; k++)
                {
                    this.sommeColonne[i] = this.sommeColonne[i] + this.croise[k][i];
                }
            }
        }

        public virtual void calculCroise()
        {
            this.croise = new double[this.valLigne.Length][];
            for (int r = 0; r < this.valLigne.Length; r++) this.croise[r] = new double[this.valCol.Length];
            for (int i = 0; i < this.valLigne.Length; i++)
            {
                for (int j = 0; j < this.valCol.Length; j++)
                {
                    this.croise[i][j] = getSommeUnique(this.valLigne[i], this.valCol[j]);
                }
            }
        }

        public virtual string getSortie()
        {
            string resultat = "";
            double retour = 0.0D;
            try
            {
                for (int i = 0; i < this.aCroise.Length; i++)
                {
                    string valColAi = (string)JClass.getMethod(this.aCroise[i].GetType(), "get" + Utilitaire.convertDebutMajuscule(this.nomCol)).invoke(this.aCroise[i]);
                    string valLigneAi = (string)JClass.getMethod(this.aCroise[i].GetType(), "get" + Utilitaire.convertDebutMajuscule(this.nomLigne)).invoke(this.aCroise[i]);
                    resultat = resultat + JString.valueOf((string)JClass.getMethod(this.aCroise[i].GetType(), "get" + Utilitaire.convertDebutMajuscule(this.nomCentre)).invoke(this.aCroise[i]));
                }
                return resultat;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                return resultat;
            }
        }

        public virtual double getSommeUnique(string valLi, string valCo)
        {
            double retour = 0.0D;
            try
            {
                for (int i = 0; i < this.aCroise.Length; i++)
                {
                    string valColAi = (string)JClass.getMethod(this.aCroise[i].GetType(), "get" + Utilitaire.convertDebutMajuscule(this.nomCol)).invoke(this.aCroise[i]);
                    string valLigneAi = (string)JClass.getMethod(this.aCroise[i].GetType(), "get" + Utilitaire.convertDebutMajuscule(this.nomLigne)).invoke(this.aCroise[i]);
                    if (valColAi.compareToIgnoreCase(valCo) == 0 && valLigneAi.compareToIgnoreCase(valLi) == 0)
                    {
                        double temp = (double)JClass.getMethod(this.aCroise[i].GetType(), "get" + Utilitaire.convertDebutMajuscule(this.nomCentre)).invoke(this.aCroise[i]);
                        retour += temp;
                    }
                }
                return retour;
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
                return 0.0D;
            }
        }

        public virtual void setValColBdd()
        {
            try
            {
                this.valCol = Utilitaire.getvalCol(this.nomTable, this.nomCol);
                this.valLigne = Utilitaire.getvalCol(this.nomTable, this.nomLigne);
            }
            catch (Exception ex)
            {
                ex.printStackTrace();
            }
        }

        public virtual object[] getACroise() { return this.aCroise; }
        public virtual double[][] getCroise() { return this.croise; }
        public virtual string getNomCol() { return this.nomCol; }
        public virtual string getNomLigne() { return this.nomLigne; }
        public virtual string[] getValCol() { return this.valCol; }
        public virtual string[] getValLigne() { return this.valLigne; }
        public virtual void setNomLigne(string nomLigne) { this.nomLigne = nomLigne; }
        public virtual void setNomCol(string nomCol) { this.nomCol = nomCol; }
        public virtual void setCroise(double[][] croise) { this.croise = croise; }
        public virtual void setACroise(object[] aCroise) { this.aCroise = aCroise; }
        public virtual string getNomTable() { return this.nomTable; }
        public virtual void setNomTable(string nomTable) { this.nomTable = nomTable; }
        public virtual string getNomCentre() { return this.nomCentre; }
        public virtual void setNomCentre(string nomCentre) { this.nomCentre = nomCentre; }
        public virtual double[] getSommeLigne() { return this.sommeLigne; }
        public virtual double[] getSommeColonne() { return this.sommeColonne; }
        public virtual double getSommeTotal() { return this.sommeTotal; }
    }
}
