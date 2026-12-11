using System;
using System.Collections.Generic;
using JavaCompat;
using utilitaire;
using ConstanteEtat = constante.ConstanteEtat;

namespace bean
{
    public abstract class ClassMere : ClassEtat
    {
        private ClassFille[] fille;
        private string liaisonFille;
        internal string nomClasseFille;

        public virtual void ajouterFille(ClassFille[] filleNouveau)
        {
            List<ClassFille> liste = new List<ClassFille>();
            if (getFille() != null) liste = new List<ClassFille>(JCollections.asList(getFille()));
            liste.addAll(JCollections.asList(filleNouveau));
            this.fille = (ClassFille[])Array.CreateInstance(filleNouveau[0].GetType(), liste.size());
            liste.toArray(this.fille);
        }

        public virtual void ajouterFille(ClassFille filleNouveau)
        {
            List<ClassFille> liste = new List<ClassFille>();
            if (getFille() != null) liste = new List<ClassFille>(JCollections.asList(getFille()));
            filleNouveau.setMere(this);
            liste.add(filleNouveau);
            this.fille = (ClassFille[])Array.CreateInstance(filleNouveau.GetType(), liste.size());
            liste.toArray(this.fille);
        }

        public virtual string getNomClasseFille()
        {
            return this.nomClasseFille;
        }

        public virtual void setNomClasseFille(string nomClasseFill)
        {
            this.nomClasseFille = nomClasseFill;
        }

        public virtual ClassFille[] getFille()
        {
            return this.fille;
        }

        public virtual void setFille(ClassFille[] fillee)
        {
            this.fille = null;
            foreach (ClassFille f in fillee)
            {
                if (f != null)
                {
                    f.setMere(this);
                    ajouterFille(f);
                }
            }
        }

        public virtual void setFille(List<ClassFille> fille)
        {
            ClassFille[] lf = new ClassFille[fille.size()];
            setFille(fille.toArray(lf));
        }

        public virtual string getLiaisonFille()
        {
            return this.liaisonFille;
        }

        public virtual void setLiaisonFille(string liaisonFille)
        {
            this.liaisonFille = liaisonFille;
        }

        public override ClassMAPTable createObject(string u, Connection c)
        {
            ClassMAPTable ret = base.createObject(u, c);
            if (this.fille == null) return ret;
            Statement st = c.createStatement();
            try
            {
                createObjectFilleBatch(u, st);
                st.executeBatch();
                return ret;
            }
            catch (SQLException e)
            {
                Console.Error.WriteLine("Erreur principale : " + e.getMessage());
                SQLException nextE = e.getNextException();
                while (nextE != null)
                {
                    Console.Error.WriteLine("Vraie cause : " + nextE.getMessage());
                    nextE = nextE.getNextException();
                }
                throw;
            }
        }

        public override ClassMAPTable createObjectBatch(string u, Statement st)
        {
            construirePK(st.getConnection());
            ClassMAPTable ret = base.createObjectBatch(u, st);
            if (this.fille == null) return ret;
            createObjectFilleBatch(u, st);
            return ret;
        }

        public virtual ClassMAPTable createObjectBatchConnection(string u, Connection c)
        {
            ClassMAPTable ret = base.createObject(u, c);
            Statement st = c.createStatement();
            if (this.fille == null) return ret;
            createObjectFilleBatch(u, st);
            st.executeBatch();
            return ret;
        }

        public virtual void createObjectFille(string u, Connection c)
        {
            foreach (ClassFille f in getFille())
            {
                string idMereF = f.getValInsert(getLiaisonFille());
                if (idMereF == null || getTuppleID().compareToIgnoreCase(idMereF) != 0) f.setValChamp(getLiaisonFille(), getTuppleID());
                f.createObject(u, c);
            }
        }

        public virtual void createObjectFilleBatch(string u, Statement st)
        {
            foreach (ClassFille f in getFille())
            {
                string idMereF = f.getValInsert(getLiaisonFille());
                if (idMereF == null || getTuppleID().compareToIgnoreCase(idMereF) != 0) f.setValChamp(getLiaisonFille(), getTuppleID());
                f.createObjectBatch(u, st);
            }
        }

        public override object validerObjectBatch(string u, Statement st)
        {
            validerObjectFilleBatch(u, st);
            return base.validerObject(u, st.getConnection());
        }

        public override object validerObject(string u, Connection c)
        {
            validerObjectFille(u, c);
            return base.validerObject(u, c);
        }

        public virtual void validerObjectFille(string u, Connection c)
        {
            if (getFille() == null || (getFille()).Length == 0)
                return;
            foreach (ClassFille f in getFille())
            {
                f.validerObject(u, c);
            }
        }

        public virtual void validerObjectFilleBatch(string u, Statement st)
        {
            foreach (ClassFille f in getFille())
            {
                f.validerObjectBatch(u, st);
            }
        }

        public virtual ClassMAPTable createObjectMultiple(string u, Connection c)
        {
            ClassMAPTable ret = base.createObject(u, c);
            if (this.fille == null) return ret;
            createObjectFilleMultiple(u, c);
            return ret;
        }

        public virtual void createObjectFilleMultiple(string u, Connection c)
        {
            foreach (ClassFille f in getFille())
            {
                string idMereF = f.getValInsert(getLiaisonFille());
                if (idMereF == null || getTuppleID().compareToIgnoreCase(idMereF) != 0) f.setValChamp(getLiaisonFille(), getTuppleID());
                f.createObject(u, c);
            }
        }

        public virtual ClassFille[] getFille(string nomTable, Connection c, string apresWhere)
        {
            ClassMAPTable filleOrigine = (ClassMAPTable)JClass.forName(getNomClasseFille()).newInstance();
            string nomTableOrigine = filleOrigine.getNomTable();
            if (getFille() != null && (getFille()).Length > 0 && (nomTable == null || nomTable.compareToIgnoreCase("") == 0 || nomTable.compareToIgnoreCase(nomTableOrigine) == 0) && (apresWhere == null || apresWhere.compareToIgnoreCase("") == 0))
            {
                return getFille();
            }
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                ClassFille crt = (ClassFille)JClass.forName(getNomClasseFille()).newInstance();
                crt.setValChamp(getLiaisonFille(), getTuppleID());
                if (nomTable != null && nomTable.compareToIgnoreCase("") != 0) crt.setNomTableSelect(nomTable);
                ClassFille[] retour = (ClassFille[])CGenUtil.rechercher(crt, null, null, c, apresWhere);
                setFille(retour);
                return retour;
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

        public virtual ClassMere getMereFille(string nomTableMere, string ntFille, Connection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                ClassMere crtMere = (ClassMere)JClass.forName(GetType().getName()).newInstance();
                crtMere.setTuppleId(getTuppleID());
                if (nomTableMere != null && nomTableMere.compareToIgnoreCase("") != 0) crtMere.setNomTable(nomTableMere);
                ClassMere[] listeMere = (ClassMere[])CGenUtil.rechercher(crtMere, null, null, c, "");
                if (listeMere.Length == 0) throw new Exception("Objet mere non existant");
                ClassMere obj = listeMere[0];
                ClassFille[] lf = obj.getFille(ntFille, c, "");
                obj.setFille(lf);
                return obj;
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

        public virtual void afficher()
        {
            Console.WriteLine("MERE ==== " + toJson());
            for (int i = 0; i < (getFille()).Length; i++)
            {
                Console.WriteLine("-------- FILLEEEEEE " + getFille()[i].toJson());
            }
        }

        public override ClassMAPTable dupliquer(string user, Connection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                    c.setAutoCommit(false);
                }
                ClassMere cm = (ClassMere)base.dupliquer(user, c);
                cm.setEtat(ConstanteEtat.getEtatCreer());
                cm.insertToTableWithHisto(user, c);
                if (getFille() == null) setFille(getFille((string)null, c, ""));
                cm.setFille(dupliquerFille(user, cm.getTuppleID(), c));
                if (estOuvert == true) c.commit();
                return cm;
            }
            catch (Exception)
            {
                c.rollback();
                throw;
            }
            finally
            {
                if (estOuvert == true && c != null) c.close();
            }
        }

        public virtual ClassFille[] dupliquerFille(string user, string idMere, Connection c)
        {
            ClassFille[] retour = new ClassFille[(getFille()).Length];
            int i = 0;
            foreach (ClassFille f in getFille())
            {
                ClassFille dupl = (ClassFille)f.dupliquer(user, c);
                dupl.setValChamp(getLiaisonFille(), idMere);
                dupl.insertToTableWithHisto(user, c);
                retour[i] = dupl;
                i++;
            }
            return retour;
        }

        public virtual ClassMere[] scinder(string nomAttributFille)
        {
            ClassFille[] listeFille = (ClassFille[])AdminGen.trier((ClassMAPTable[])getFille(), new string[] { nomAttributFille }, new string[] { "ASC" });
            return null;
        }

        public virtual ClassMere fusionner(string[] hoFusion, Connection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                ClassMAPTable fille = (ClassMAPTable)JClass.forName(getNomClasseFille()).newInstance();
                for (int i = 0; i < hoFusion.Length; i++)
                {
                    if (!hoFusion[i].equalsIgnoreCase(getTuppleID()))
                    {
                        fille.setValChamp(getLiaisonFille(), hoFusion[i]);
                        ClassFille[] filles = (ClassFille[])CGenUtil.rechercher(fille, null, null, c, "");
                        for (int il = 0; il < filles.Length; il++)
                        {
                            filles[il].setValChamp(getLiaisonFille(), getTuppleID());
                            filles[il].updateToTable(c);
                        }
                        ClassMere me = (ClassMere)JClass.forName(getClassName()).newInstance();
                        me.setTuppleId(hoFusion[i]);
                        ClassMere[] meres = (ClassMere[])CGenUtil.rechercher(me, null, null, c, "");
                        meres[0].setValChamp("etat", (object)ConstanteEtat.getEtatAnnuler());
                        meres[0].updateToTable(c);
                    }
                }
                setFille(getFille(fille.getNomTable(), c, ""));
                return this;
            }
            catch (Exception e)
            {
                c.rollback();
                e.printStackTrace();
                throw;
            }
            finally
            {
                if (estOuvert == true && c != null) c.close();
            }
        }

        public virtual ClassMere fusionnerObjet(string[] hoFusion, Connection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                ClassMAPTable fille = (ClassMAPTable)JClass.forName(getNomClasseFille()).newInstance();
                List<ClassFille> filleList = new List<ClassFille>();
                for (int i = 0; i < hoFusion.Length; i++)
                {
                    if (!hoFusion[i].equalsIgnoreCase(getTuppleID()))
                    {
                        fille.setValChamp(getLiaisonFille(), hoFusion[i]);
                        ClassFille[] filles = (ClassFille[])CGenUtil.rechercher(fille, null, null, c, "");
                        for (int il = 0; il < filles.Length; il++)
                        {
                            filles[il].setValChamp(getLiaisonFille(), getTuppleID());
                            filleList.add(filles[il]);
                        }
                    }
                }
                ClassFille[] fillesTemp = getFille(fille.getNomTable(), c, "");
                filleList.addAll(JCollections.asList(fillesTemp));
                fillesTemp = filleList.toArray(new ClassFille[0]);
                setFille(fillesTemp);
                return this;
            }
            catch (Exception e)
            {
                c.rollback();
                e.printStackTrace();
                throw;
            }
            finally
            {
                if (estOuvert == true && c != null) c.close();
            }
        }

        public virtual void deleteFille(ClassMAPTable[] fille, string user, Connection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                if (getEtat() >= ConstanteEtat.getEtatValider()) throw new Exception("Objet deja viser non modifiable");
                for (int i = 0; i < fille.Length; i++)
                {
                    fille[i].deleteToTableWithHisto(user, c);
                }
            }
            catch (Exception)
            {
                c.rollback();
                throw;
            }
            finally
            {
                if (estOuvert == true && c != null) c.close();
            }
        }
    }
}
