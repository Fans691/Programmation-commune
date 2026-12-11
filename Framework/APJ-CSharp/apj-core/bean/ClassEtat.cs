using System;
using historique;
using JavaCompat;
using user;
using utilisateur;
using utilitaire;
using ConstanteEtat = constante.ConstanteEtat;

namespace bean
{
    public abstract class ClassEtat : ClassUser
    {
        internal int etat = 1;
        internal string[] roleValidation = null;
        private bool isHierarchique = false;

        public virtual bool getIsHierarchique()
        {
            return this.isHierarchique;
        }

        public virtual void setIsHierarchique(bool hierarchique)
        {
            this.isHierarchique = hierarchique;
        }

        public virtual string[] getRoleValidation()
        {
            return this.roleValidation;
        }

        public virtual void setRoleValidation(string[] roleValidation)
        {
            this.roleValidation = roleValidation;
        }

        public virtual int getEtat()
        {
            return this.etat;
        }

        public override int updateObject(string u, Connection c)
        {
            if (getEtat() >= ConstanteEtat.getEtatValider()) throw new Exception("Impossible de modifier un objet deja valide");
            return updateToTableWithHisto(u, c);
        }

        public virtual int updateEtat(string u, Connection c, int eta)
        {
            setEtat(eta);
            return updateToTableWithHisto(u, c);
        }

        public virtual void setEtat(int etat)
        {
            this.etat = etat;
        }

        public virtual string getEtatText(int value)
        {
            return chaineEtat(value);
        }

        public virtual void annulerVisa(string u, Connection c)
        {
            int ouvert = 0;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    c.setAutoCommit(false);
                    ouvert = 1;
                }
                setMode("modif");
                controlerAnnulationVisa(c);
                setEtat(1);
                updateToTableWithHisto(u, c);
                if (c != null && ouvert == 1)
                {
                    c.commit();
                }
            }
            catch (Exception e)
            {
                if (c != null && ouvert == 1)
                {
                    c.rollback();
                }
                e.printStackTrace();
                throw;
            }
            finally
            {
                if (c != null && ouvert == 1)
                {
                    c.close();
                }
            }
        }

        public virtual int updateEtat(int valeurEtat, string id, Connection c)
        {
            Statement cmd = null;
            try
            {
                string req = "update " + getNomTable() + " set etat=" + valeurEtat + " where " + getAttributIDName() + " = '" + id + "'";
                cmd = c.createStatement();
                return cmd.executeUpdate(req);
            }
            catch (Exception)
            {
                if (c != null) c.rollback();
                throw;
            }
            finally
            {
                cmd.close();
            }
        }

        public virtual string chaineEtat(int value)
        {
            if (value == ConstanteEtat.getEtatCreer()) return "<b style='color:lightskyblue' multi-lang>CR&Eacute;&Eacute;(E)</b>";
            if (value == ConstanteEtat.getEtatValider()) return "<b style='color:green' multi-lang>TRAIT&Eacute;(E)</b>";
            if (value == ConstanteEtat.getEtatAnnuler()) return "<b style='color:orange' multi-lang>ANNUL&Eacute;(E)</b>";
            if (value == ConstanteEtat.getEtatCloture()) return "<b style='color:orange' multi-lang>CLOTUR&Eacute;(E)</b>";
            if (value == ConstanteEtat.getEtatPlanifie()) return "<b style='color:lightskyblue' multi-lang>PLANIFI&Eacute;(E)</b>";
            if (value == ConstanteEtat.getEtatInterviewe()) return "<b style='color:lightskyblue' multi-lang>INTERVIEW&Eacute;(E)</b>";
            return "<b style='color:lightskyblue' multi-lang>AUTRE</b>";
        }

        public virtual string chaineEtat()
        {
            if (getEtat() == ConstanteEtat.getEtatCreer()) return "<b style='color:lightskyblue' multi-lang>CR&Eacute;&Eacute;(E)</b>";
            if (getEtat() == ConstanteEtat.getEtatValider()) return "<b style='color:green' multi-lang>TRAIT&Eacute;(E)</b>";
            if (getEtat() == ConstanteEtat.getEtatAnnuler()) return "<b style='color:orange' multi-lang>ANNUL&Eacute;(E)</b>";
            if (getEtat() == ConstanteEtat.getEtatCloture()) return "<b style='color:orange' multi-lang>CLOTUR&Eacute;(E)</b>";
            if (getEtat() == ConstanteEtat.getEtatPlanifie()) return "<b style='color:lightskyblue' multi-lang>PLANIFI&Eacute;(E)</b>";
            if (getEtat() == ConstanteEtat.getEtatInterviewe()) return "<b style='color:lightskyblue' multi-lang>INTERVIEW&Eacute;(E)</b>";
            return "<b style='color:lightskyblue' multi-lang>AUTRE</b>";
        }

        public virtual object validerObject(string u, Connection c)
        {
            setMode("modif");
            controlerUpdate(c);
            if (getMessageNotif() != null && !getMessageNotif().isEmpty()) creerNotification(u, c);
            bool estHierarchique = (getIsHierarchique() || getRoleValidation() != null);
            if (getEtat() > 0 && getEtat() < ConstanteEtat.getEtatValider() && !estHierarchique)
            {
                setEtat(ConstanteEtat.getEtatValider());
            }
            setActionValidation("Validation");
            updateToTableWithHisto(u, c);
            return this;
        }

        public virtual object validerObject(MapUtilisateur u, Connection c)
        {
            return validerObject(u.getTuppleID(), c);
        }

        public virtual void viser(UserEJB user, Connection c)
        {
            RoleValidation rl = new RoleValidation();
            rl.setMapping(GetType().getName());
            RoleValidation[] rltab = null;
            try
            {
                rltab = (RoleValidation[])CGenUtil.rechercher(rl, null, null, null, "");
            }
            catch (Exception e)
            {
                c.rollback();
                Console.Error.WriteLine("(ClassEtat.java:186) : " + e.getMessage());
            }
            if (rltab != null && rltab.Length > 0)
            {
                setIsHierarchique(true);
                int indexe = 0;
                int mitovy = 0;
                for (int i = 0; i < rltab.Length; i++)
                {
                    if (rltab[i].getRole().equalsIgnoreCase(user.getUser().getIdrole()))
                    {
                        mitovy++;
                        indexe = i;
                    }
                }
                if (mitovy == 0) throw new Exception("Cet utilisateur ne peut pas valider cet objet.");
                ClassMAPTable temp = (ClassMAPTable)JClass.forName(GetType().getName()).newInstance();
                temp.setNomTable(getNomTable());
                temp.setTuppleId(getTuppleID());
                ClassEtat obj = (ClassEtat)temp.getById(temp.getTuppleID(), temp.getNomTable(), c);
                if (obj.getEtat() >= rltab[indexe].getValeurEtat()) throw new Exception("Objet deja vise.");
                if (rltab[indexe].getPersonne().equalsIgnoreCase("*"))
                {
                    setEtat(rltab[indexe].getValeurEtat());
                    validerObject(user.getUser(), c);
                    return;
                }
                if (rltab[indexe].getPersonne().contains(user.getUser().getLoginuser()))
                {
                    setEtat(rltab[indexe].getValeurEtat());
                    validerObject(user.getUser(), c);
                    return;
                }
                string[] parts = rltab[indexe].getPersonne().split(";");
                string result = string.Join(" ou ", parts);
                throw new Exception("Seul l'utilisateur " + result + " peut valider cet objet.");
            }
            if (getRoleValidation() != null && (getRoleValidation()).Length > 0)
            {
                string previousRole = Utilitaire.getPreviousRole(getRoleValidation(), user.getUser().getIdrole());
                if ((previousRole == null || previousRole.equalsIgnoreCase("") || previousRole.equalsIgnoreCase("null")) && user.getUser().getIdrole().equalsIgnoreCase(getRoleValidation()[0]))
                {
                    validerObject(user.getUser(), c);
                    return;
                }
                Utilisateur u1 = new Utilisateur();
                u1.setIdrole(previousRole);
                Utilisateur[] allPreviousUser = (Utilisateur[])CGenUtil.rechercher((ClassMAPTable)u1, null, null, c, "");
                MapHistorique h1 = new MapHistorique();
                h1.setRefObjet(getTuppleID());
                MapHistorique[] histo = (MapHistorique[])CGenUtil.rechercher((ClassMAPTable)h1, null, null, c, " and ACTION like '%Validation%' order by DATEHISTORIQUE desc, HEURE desc");
                if (histo.Length > 0)
                {
                    string erreur = "";
                    for (int i = 0; i < allPreviousUser.Length; i++)
                    {
                        if (allPreviousUser[i].getRefuser().equalsIgnoreCase(histo[0].getIdUtilisateur()))
                        {
                            validerObject(user.getUser(), c);
                            return;
                        }
                        erreur = previousRole;
                    }
                    if (!erreur.equalsIgnoreCase(""))
                    {
                        throw new Exception("L'utilisateur avec le rôle " + erreur + " doit encore valider cet objet");
                    }
                }
                else
                {
                    throw new Exception("L'utilisateur avec le rôle " + JString.valueOf(previousRole) + " doit encore valider cet objet");
                }
            }
            else { validerObject(user.getUser(), c); }
        }

        public virtual void viser(UserEJBBean user, Connection c)
        {
            validerObject(user.getUser(), c);
        }

        public virtual void controleAnnuler(Connection c)
        {
            if (getEtat() >= ConstanteEtat.getEtatValider()) throw new Exception("Impossible à annuler, deja valide");
        }

        public virtual void controleAnnulerVisa(Connection c)
        {
            if (getEtat() > ConstanteEtat.getEtatValider()) throw new Exception("Impossible d annuler le Visa, superieur valide");
        }

        public virtual void annulerVisaBatch(string user, Statement st)
        {
            if (getEtat() > ConstanteEtat.getEtatValider()) throw new Exception("Impossible à annuler, superieur valide");
            setMode("modif");
            setEtat(ConstanteEtat.getEtatCreer());
            updateToTableWithHistoBatch(user, st);
        }

        public virtual object validerObjectBatch(string u, Statement st)
        {
            setMode("modif");
            controlerBatch(st);
            setEtat(ConstanteEtat.getEtatValider());
            updateToTableWithHistoBatch(u, st);
            return this;
        }

        public virtual object cloturerObjectBatch(string u, Statement st)
        {
            setMode("modif");
            controlerClotureBatch(st);
            setEtat(ConstanteEtat.getEtatCloture());
            updateToTableWithHistoBatch(u, st);
            return this;
        }

        public virtual int annuler(string user, Connection c)
        {
            controleAnnuler(c);
            setMode("modif");
            setEtat(ConstanteEtat.getEtatAnnuler());
            return updateToTableWithHisto(user, c);
        }

        public virtual int annuler(Connection c)
        {
            if (getEtat() >= ConstanteEtat.getEtatValider()) throw new Exception("Impossible à annuler, deja valide");
            setMode("modif");
            return updateEtat(ConstanteEtat.getEtatAnnuler(), CGenUtil.getValeurInsert(this, "id"), c);
        }

        public virtual object annulerValidation(string u, Connection c)
        {
            annulerVisa(u, c);
            return this;
        }

        public virtual object cloturerObject(string u, Connection c)
        {
            setMode("modif");
            setEtat(ConstanteEtat.getEtatCloture());
            controler(c);
            updateToTableWithHisto(u, c);
            return this;
        }

        public virtual object payerObject(string u, Connection c)
        {
            setMode("modif");
            setEtat(ConstanteEtat.getEtatPayer());
            controler(c);
            updateToTableWithHisto(u, c);
            return this;
        }

        public virtual object payerObjectCarte(string u, Connection c)
        {
            setMode("modif");
            setEtat(21);
            controler(c);
            updateToTableWithHisto(u, c);
            return this;
        }

        public override void controleVisa(Connection c)
        {
            if (getEtat() > ConstanteEtat.getEtatValider()) throw new Exception("Impossible d annuler le Visa, superieur valide");
        }

        public virtual void controlerAnnulationVisa(Connection c) { }

        public virtual void changeState(string acte, string u, Connection con) { }

        public virtual object cloturer(UserEJBBean user, Connection c, int etat)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = (new UtilDB()).GetConn();
                    estOuvert = true;
                }
                int etatClot = 9;
                if (etat >= 0) etatClot = etat;
                if (getEtat() > etat) throw new Exception("Objet non cloturable, deja visé");
                setEtat(etat);
                updateToTableWithHisto(user.getUser().getTuppleID(), c);
                if (estOuvert == true) c.commit();
                return this;
            }
            catch (Exception e)
            {
                c.rollback();
                e.printStackTrace();
            }
            finally
            {
                if (estOuvert == true && c != null) c.close();
            }
            return this;
        }

        public virtual object annulerObject(string u, Connection c)
        {
            setMode("modif");
            controleAnnule(c);
            setEtat(ConstanteEtat.getEtatAnnuler());
            updateToTableWithHisto(u, c);
            return this;
        }
    }
}
