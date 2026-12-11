using System;
using JavaCompat;
using utilitaire;

namespace bean
{
    public class UnionIntraTable : ClassMAPTable
    {
        internal string id;
        internal string id1;
        internal string id2;
        internal string remarque;
        internal double montantMere = 0.0D;
        internal int etat;
        internal string nomClasse1;
        internal string nomClasse2;
        internal ClassMAPTable[] liste1;
        internal ClassMAPTable[] liste2;

        public virtual ClassMAPTable getObjet1(string nomTable, Connection c, string aW)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                ClassMAPTable crt = (ClassMAPTable)JClass.forName(getNomClasse1()).newInstance();
                crt.setValChamp(crt.getAttributIDName(), getTuppleID());
                if (nomTable != null && nomTable.compareToIgnoreCase("") != 0) crt.setNomTable(nomTable);
                ClassMAPTable[] retour = (ClassMAPTable[])CGenUtil.rechercher(crt, null, null, c, aW);
                if (retour.Length > 0) return retour[0];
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

        public virtual ClassMAPTable getObjet2(string nomTable, Connection c, string aW)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                ClassMAPTable crt = (ClassMAPTable)JClass.forName(getNomClasse2()).newInstance();
                crt.setValChamp(crt.getAttributIDName(), getTuppleID());
                if (nomTable != null && nomTable.compareToIgnoreCase("") != 0) crt.setNomTable(nomTable);
                ClassMAPTable[] retour = (ClassMAPTable[])CGenUtil.rechercher(crt, null, null, c, aW);
                if (retour.Length > 0) return retour[0];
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

        public virtual ClassMAPTable[] getLiaisonMeme1(string nomtable, Connection c, string aW)
        {
            UnionIntraTable[] listeMeme1 = getMemeId1((string)null, c);
            ClassMAPTable crt = (ClassMAPTable)JClass.forName(getNomClasse2()).newInstance();
            if (this.nomTable != null && this.nomTable.compareToIgnoreCase("") != 0) crt.setNomTable(this.nomTable);
            string apresW = Utilitaire.getAWhereIn((ClassMAPTable[])listeMeme1, crt.getAttributIDName(), this.id2) + " " + aW;
            ClassMAPTable[] retour = (ClassMAPTable[])CGenUtil.rechercher(crt, null, null, c, apresW);
            return retour;
        }

        public virtual ClassMAPTable[] getLiaisonMeme2(string nomtable, Connection c, string aW)
        {
            UnionIntraTable[] listeMeme2 = getMemeId2((string)null, c);
            ClassMAPTable crt = (ClassMAPTable)JClass.forName(getNomClasse1()).newInstance();
            if (this.nomTable != null && this.nomTable.compareToIgnoreCase("") != 0) crt.setNomTable(this.nomTable);
            string apresW = Utilitaire.getAWhereIn((ClassMAPTable[])listeMeme2, crt.getAttributIDName(), this.id1) + " " + aW;
            ClassMAPTable[] retour = (ClassMAPTable[])CGenUtil.rechercher(crt, null, null, c, apresW);
            return retour;
        }

        public virtual ClassMAPTable[] getListe1() { return this.liste1; }
        public virtual void setListe1(ClassMAPTable[] liste1) { this.liste1 = liste1; }
        public virtual ClassMAPTable[] getListe2() { return this.liste2; }
        public virtual void setListe2(ClassMAPTable[] liste2) { this.liste2 = liste2; }
        public virtual string getNomClasse1() { return this.nomClasse1; }
        public virtual void setNomClasse1(string nomClasse1) { this.nomClasse1 = nomClasse1; }
        public virtual string getNomClasse2() { return this.nomClasse2; }
        public virtual void setNomClasse2(string nomClasse2) { this.nomClasse2 = nomClasse2; }

        public virtual string getEtatLettre()
        {
            if (this.etat == 0)
                return "cree";
            if (this.etat == 1)
                return "valide";
            return "-";
        }

        public UnionIntraTable() { }

        public UnionIntraTable(string nomTable, string ide, string id1e, string id2e, string remarqueE, double montantE, int eta)
        {
            setNomTable(nomTable);
            setId(ide);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(eta);
        }

        public UnionIntraTable(string nomTable, string id1e, string id2e, string remarqueE, string montantE)
        {
            setNomTable(nomTable);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(0);
            CaractTable ct = (CaractTable)(new CaractTableUtil()).rechercher(2, nomTable)[0];
            setIndicePk(ct.getNomSeq());
            setNomProcedureSequence(ct.getNomProc());
            setId(makePK());
        }

        public UnionIntraTable(string nomTable, string id1e, string id2e, string remarqueE, string montantE, Connection c)
        {
            setNomTable(nomTable);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(0);
            CaractTable ct = (CaractTable)(new CaractTableUtil()).rechercher(2, nomTable, c)[0];
            setIndicePk(ct.getNomSeq());
            setNomProcedureSequence(ct.getNomProc());
            setId(makePK());
        }

        public UnionIntraTable(string nomTable, string id)
        {
            setNomTable(nomTable);
            setId(id);
        }

        public UnionIntraTable(string nomTable, string ide, string id1e, string id2e, string remarqueE, string montantE, string eta)
        {
            setNomTable(nomTable);
            setId(ide);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(Utilitaire.stringToDouble(montantE));
            setEtat(Utilitaire.stringToInt(eta));
        }

        public UnionIntraTable(string ide, string id1e, string id2e, string remarqueE, double montantE, int eta)
        {
            setId(ide);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(eta);
        }

        public UnionIntraTable(string ide, string id1e, string id2e, string remarqueE, double montantE, string eta)
        {
            setId(ide);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(Utilitaire.stringToInt(eta));
        }

        public UnionIntraTable(string nomTable, string nomProcedure, string suff, string id1e, string id2e, string remarqueE, double montantE, int eta)
        {
            setNomTable(nomTable);
            setNomProcedureSequence(nomProcedure);
            setIndicePk(suff);
            this.id = makePK();
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(eta);
        }

        public UnionIntraTable(string nomTable, string nomProcedure, string suff, string id1e, string id2e, string remarqueE, string montantE, string eta)
        {
            setNomTable(nomTable);
            setNomProcedureSequence(nomProcedure);
            setIndicePk(suff);
            this.id = makePK();
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(Utilitaire.stringToDouble(montantE));
            setEtat(Utilitaire.stringToInt(eta));
        }

        public UnionIntraTable(string nomTable, string nomProcedure, string suff, string id1e, string id2e, string remarqueE, double montantE, int eta, Connection c)
        {
            setNomTable(nomTable);
            setNomProcedureSequence(nomProcedure);
            setIndicePk(suff);
            this.id = makePK(c);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(eta);
        }

        public UnionIntraTable(string nomTable, string id1e, string id2e, string remarqueE, string montantE, string seq)
        {
            setNomTable(nomTable);
            setId1(id1e);
            setId2(id2e);
            setRemarque(remarqueE);
            setMontantMere(montantE);
            setEtat(1);
            setIndicePk(seq);
        }

        public override string getAttributIDName()
        {
            return "id";
        }

        public override string getTuppleID()
        {
            return getId();
        }

        public virtual void setId(string id) { this.id = id; }
        public virtual string getId() { return this.id; }
        public virtual void setId1(string id1) { this.id1 = id1; }
        public virtual string getId1() { return this.id1; }
        public virtual void setId2(string id2) { this.id2 = id2; }
        public virtual string getId2() { return this.id2; }
        public virtual void setRemarque(string remarque) { this.remarque = remarque; }
        public virtual string getRemarque() { return this.remarque; }

        public virtual void setMontantMere(double montantMere)
        {
            this.montantMere = montantMere;
        }

        public virtual void setMontantMere(string montantMere)
        {
            if (montantMere != null && montantMere.compareToIgnoreCase("") != 0)
                this.montantMere = Utilitaire.stringToDouble(montantMere);
        }

        public virtual double getMontantMere()
        {
            return this.montantMere;
        }

        public virtual string getMontantMereLettre()
        {
            return Utilitaire.formaterAr(getMontantMere());
        }

        public virtual void setEtat(int etat)
        {
            this.etat = etat;
        }

        public virtual int getEtat()
        {
            return this.etat;
        }

        public virtual bool estIlModifiable()
        {
            if (getEtat() >= 9)
                return false;
            return true;
        }

        public static string updateMontantMere(string nomTable, string id1, string id2, string montant, Connection c)
        {
            Statement st = null;
            try
            {
                UnionIntraTableUtil uti = new UnionIntraTableUtil();
                uti.setNomTable(nomTable);
                UnionIntraTable[] ui = (UnionIntraTable[])uti.rechercher(2, id1);
                if (ui.Length > 0 && !ui[0].estIlModifiable()) throw new Exception("Mappage deja valide");
                string rek = "update " + nomTable + "  set montantMere=" + montant + " where id1='" + id1 + "' and id2='" + id2 + "'";
                st = c.createStatement();
                st.executeUpdate(rek);
                return id1;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
            finally
            {
                if (st != null)
                    st.close();
            }
        }

        public static string updateMontantMere(string nomTable, string id1, string id2, string montant)
        {
            Connection c = null;
            Statement st = null;
            try
            {
                c = (new UtilDB()).GetConn();
                return updateMontantMere(nomTable, id1, id2, montant, c);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
            finally
            {
                if (c != null)
                    c.close();
            }
        }

        public virtual UnionIntraTable[] getMemeId2(string nomTable, Connection c)
        {
            if (getId2() == null) return null;
            return getMemeId2(getId2(), nomTable, c);
        }

        public virtual UnionIntraTable[] getMemeId1(string nomTable, Connection c)
        {
            if (getId1() == null) return null;
            return getMemeId1(getId1(), nomTable, c);
        }

        public static UnionIntraTable[] getMemeId2(string i2, string nomTable, Connection c)
        {
            UnionIntraTable crt = new UnionIntraTable();
            crt.setNomTable(nomTable);
            crt.setId2(i2);
            return (UnionIntraTable[])CGenUtil.rechercher(crt, null, null, c, "");
        }

        public static UnionIntraTable[] getMemeId1(string i1, string nomTable, Connection c)
        {
            UnionIntraTable crt = new UnionIntraTable();
            crt.setNomTable(nomTable);
            crt.setId1(i1);
            return (UnionIntraTable[])CGenUtil.rechercher(crt, null, null, c, "");
        }

        public static string updateMontantMerePrev(string nomTable, string id1, string id2, string montant, Connection c)
        {
            Statement st = null;
            try
            {
                UnionIntraTableUtil uti = new UnionIntraTableUtil();
                uti.setNomTable(nomTable);
                UnionIntraTable[] ui = (UnionIntraTable[])uti.rechercher(2, id1, c);
                string rek = "update " + nomTable + "  set montantMere=" + montant + " where id1='" + id1 + "' and id='" + id2 + "'";
                st = c.createStatement();
                st.executeUpdate(rek);
                return id1;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.getMessage());
            }
            finally
            {
                if (st != null)
                    st.close();
            }
        }
    }
}
