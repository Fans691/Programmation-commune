using System;
using System.Linq;
using bean;
using JavaCompat;

namespace historique
{
    public class Historique_valeur : ClassMAPTable
    {
        private string id;
        private string idhisto;
        private string refhisto;
        private string nom_table;
        private string nom_classe;
        private string val1;
        private string val2;
        private string val3;
        private string val4;
        private string val5;
        private string val6;
        private string val7;
        private string val8;
        private string val9;
        private string val10;
        private string val11;
        private string val12;
        private string val13;
        private string val14;
        private string val15;
        private string val16;
        private string val17;
        private string val18;
        private string val19;
        private string val20;
        private string val21;
        private string val22;
        private string val23;
        private string val24;
        private string val25;
        private string val26;
        private string val27;
        private string val28;
        private string val29;
        private string val30;
        private string val31;
        private string val32;
        private string val33;
        private string val34;
        private string val35;
        private string val36;
        private string val37;
        private string val38;
        private string val39;
        private string val40;
        private string ipuser;

        private string[] getValeursArray()
        {
            return new string[] { this.val1, this.val2, this.val3, this.val4, this.val5, this.val6, this.val7, this.val8, this.val9, this.val10, this.val11, this.val12, this.val13, this.val14, this.val15, this.val16, this.val17, this.val18, this.val19, this.val20, this.val21, this.val22, this.val23, this.val24, this.val25, this.val26, this.val27, this.val28, this.val29, this.val30, this.val31, this.val32, this.val33, this.val34, this.val35, this.val36, this.val37, this.val38, this.val39, this.val40 }
                .Where(v => (v != null && !v.trim().isEmpty()))
                .ToArray();
        }

        public virtual ClassMAPTable toClassMAPtable()
        {
            ClassMAPTable retour = (ClassMAPTable)JClass.forName(getNom_classe()).newInstance();
            Champ[] champs = ListeColonneTable.getFromListe(retour, null);
            string[] valeurs = getValeursArray();
            for (int i = 0; i < champs.Length; i++)
            {
                if (valeurs[i] != null && !valeurs[i].trim().isEmpty())
                {
                    string[] parts = valeurs[i].split(":", 3);
                    string fieldName = parts[0];
                    string fieldValue = (parts.Length > 1) ? parts[1] : null;
                    string fieldLibValue = (parts.Length > 2) ? parts[2] : null;
                    try
                    {
                        if (fieldValue != null && fieldValue.trim().compareToIgnoreCase("null") != 0)
                        {
                            if (fieldLibValue != null)
                            {
                                retour.setValChamp(fieldName, fieldLibValue);
                            }
                            else
                            {
                                retour.setValChamp(fieldName, fieldValue);
                            }
                        }
                        retour.setIdHistoriqueValeur(getTuppleID());
                        retour.setDateHistoriqueValeur(getDateHistoriqueValeur());
                    }
                    catch (Exception e)
                    {
                        Console.Error.WriteLine("Erreur lors de l'affectation du champ " + fieldName + " avec la valeur " + JString.valueOf(fieldValue) + ": " + e.getMessage());
                        e.printStackTrace();
                        throw;
                    }
                }
            }
            return retour;
        }

        public override string getTuppleID()
        {
            return getId();
        }

        public override string getAttributIDName()
        {
            return "id";
        }

        public override void construirePK(Connection c)
        {
            preparePk("VAL", "getSeqhistovaleur");
            setId(makePK(c));
        }

        public Historique_valeur()
        {
            setNomTable("historique_valeur");
        }

        public Historique_valeur(string idhisto, string refhisto, string nom_table, string nom_classe)
        {
            setNomTable("historique_valeur");
            setIdhisto(idhisto);
            setRefhisto(refhisto);
            setNom_table(nom_table);
            setNom_classe(nom_classe);
        }

        public Historique_valeur(string idhisto, string refhisto, string nom_table, string nom_classe, string val, string val1, string val2, string val3, string val4, string val5, string val6, string val7, string val8, string val9, string val10, string val11, string val12, string val13, string val14, string val15, string val16, string val17, string val18, string val19, string val20, string val21, string val22, string val23, string val24, string val25, string val26, string val27, string val28, string val29, string val30, string val31, string val32, string val33, string val34, string val35, string val36, string val37, string val38, string val39, string val40)
        {
            setNomTable("historique_valeur");
            setIdhisto(idhisto);
            setRefhisto(refhisto);
            setNom_table(nom_table);
            setNom_classe(nom_classe);
            setVal1(val1);
            setVal2(val2);
            setVal3(val3);
            setVal4(val4);
            setVal5(val5);
            setVal6(val6);
            setVal7(val7);
            setVal8(val8);
            setVal9(val9);
            setVal10(val10);
            setVal11(val11);
            setVal12(val12);
            setVal13(val13);
            setVal14(val14);
            setVal15(val15);
            setVal16(val16);
            setVal17(val17);
            setVal18(val18);
            setVal19(val19);
            setVal20(val20);
            setVal21(val21);
            setVal22(val22);
            setVal23(val23);
            setVal24(val24);
            setVal25(val25);
            setVal26(val26);
            setVal27(val27);
            setVal28(val28);
            setVal29(val29);
            setVal30(val30);
            setVal31(val31);
            setVal32(val32);
            setVal33(val33);
            setVal34(val34);
            setVal35(val35);
            setVal36(val36);
            setVal37(val37);
            setVal38(val38);
            setVal39(val39);
            setVal40(val40);
        }

        public virtual string getId()
        {
            return this.id;
        }

        public virtual void setId(string id)
        {
            this.id = id;
        }

        public virtual string getIdhisto()
        {
            return this.idhisto;
        }

        public virtual void setIdhisto(string idhisto)
        {
            this.idhisto = idhisto;
        }

        public virtual string getRefhisto()
        {
            return this.refhisto;
        }

        public virtual void setRefhisto(string refhisto)
        {
            this.refhisto = refhisto;
        }

        public virtual string getNom_table()
        {
            return this.nom_table;
        }

        public virtual void setNom_table(string nom_table)
        {
            this.nom_table = nom_table;
        }

        public virtual string getNom_classe()
        {
            return this.nom_classe;
        }

        public virtual void setNom_classe(string nom_classe)
        {
            this.nom_classe = nom_classe;
        }

        public virtual string getVal1()
        {
            return this.val1;
        }

        public virtual void setVal1(string val1)
        {
            this.val1 = val1;
        }

        public virtual string getVal2()
        {
            return this.val2;
        }

        public virtual void setVal2(string val2)
        {
            this.val2 = val2;
        }

        public virtual string getVal3()
        {
            return this.val3;
        }

        public virtual void setVal3(string val3)
        {
            this.val3 = val3;
        }

        public virtual string getVal4()
        {
            return this.val4;
        }

        public virtual void setVal4(string val4)
        {
            this.val4 = val4;
        }

        public virtual string getVal5()
        {
            return this.val5;
        }

        public virtual void setVal5(string val5)
        {
            this.val5 = val5;
        }

        public virtual string getVal6()
        {
            return this.val6;
        }

        public virtual void setVal6(string val6)
        {
            this.val6 = val6;
        }

        public virtual string getVal7()
        {
            return this.val7;
        }

        public virtual void setVal7(string val7)
        {
            this.val7 = val7;
        }

        public virtual string getVal8()
        {
            return this.val8;
        }

        public virtual void setVal8(string val8)
        {
            this.val8 = val8;
        }

        public virtual string getVal9()
        {
            return this.val9;
        }

        public virtual void setVal9(string val9)
        {
            this.val9 = val9;
        }

        public virtual string getVal10()
        {
            return this.val10;
        }

        public virtual void setVal10(string val10)
        {
            this.val10 = val10;
        }

        public virtual string getVal11()
        {
            return this.val11;
        }

        public virtual void setVal11(string val11)
        {
            this.val11 = val11;
        }

        public virtual string getVal12()
        {
            return this.val12;
        }

        public virtual void setVal12(string val12)
        {
            this.val12 = val12;
        }

        public virtual string getVal13()
        {
            return this.val13;
        }

        public virtual void setVal13(string val13)
        {
            this.val13 = val13;
        }

        public virtual string getVal14()
        {
            return this.val14;
        }

        public virtual void setVal14(string val14)
        {
            this.val14 = val14;
        }

        public virtual string getVal15()
        {
            return this.val15;
        }

        public virtual void setVal15(string val15)
        {
            this.val15 = val15;
        }

        public virtual string getVal16()
        {
            return this.val16;
        }

        public virtual void setVal16(string val16)
        {
            this.val16 = val16;
        }

        public virtual string getVal17()
        {
            return this.val17;
        }

        public virtual void setVal17(string val17)
        {
            this.val17 = val17;
        }

        public virtual string getVal18()
        {
            return this.val18;
        }

        public virtual void setVal18(string val18)
        {
            this.val18 = val18;
        }

        public virtual string getVal19()
        {
            return this.val19;
        }

        public virtual void setVal19(string val19)
        {
            this.val19 = val19;
        }

        public virtual string getVal20()
        {
            return this.val20;
        }

        public virtual void setVal20(string val20)
        {
            this.val20 = val20;
        }

        public virtual string getVal21()
        {
            return this.val21;
        }

        public virtual void setVal21(string val21)
        {
            this.val21 = val21;
        }

        public virtual string getVal22()
        {
            return this.val22;
        }

        public virtual void setVal22(string val22)
        {
            this.val22 = val22;
        }

        public virtual string getVal23()
        {
            return this.val23;
        }

        public virtual void setVal23(string val23)
        {
            this.val23 = val23;
        }

        public virtual string getVal24()
        {
            return this.val24;
        }

        public virtual void setVal24(string val24)
        {
            this.val24 = val24;
        }

        public virtual string getVal25()
        {
            return this.val25;
        }

        public virtual void setVal25(string val25)
        {
            this.val25 = val25;
        }

        public virtual string getVal26()
        {
            return this.val26;
        }

        public virtual void setVal26(string val26)
        {
            this.val26 = val26;
        }

        public virtual string getVal27()
        {
            return this.val27;
        }

        public virtual void setVal27(string val27)
        {
            this.val27 = val27;
        }

        public virtual string getVal28()
        {
            return this.val28;
        }

        public virtual void setVal28(string val28)
        {
            this.val28 = val28;
        }

        public virtual string getVal29()
        {
            return this.val29;
        }

        public virtual void setVal29(string val29)
        {
            this.val29 = val29;
        }

        public virtual string getVal30()
        {
            return this.val30;
        }

        public virtual void setVal30(string val30)
        {
            this.val30 = val30;
        }

        public virtual string getVal31()
        {
            return this.val31;
        }

        public virtual void setVal31(string val31)
        {
            this.val31 = val31;
        }

        public virtual string getVal32()
        {
            return this.val32;
        }

        public virtual void setVal32(string val32)
        {
            this.val32 = val32;
        }

        public virtual string getVal33()
        {
            return this.val33;
        }

        public virtual void setVal33(string val33)
        {
            this.val33 = val33;
        }

        public virtual string getVal34()
        {
            return this.val34;
        }

        public virtual void setVal34(string val34)
        {
            this.val34 = val34;
        }

        public virtual string getVal35()
        {
            return this.val35;
        }

        public virtual void setVal35(string val35)
        {
            this.val35 = val35;
        }

        public virtual string getVal36()
        {
            return this.val36;
        }

        public virtual void setVal36(string val36)
        {
            this.val36 = val36;
        }

        public virtual string getVal37()
        {
            return this.val37;
        }

        public virtual void setVal37(string val37)
        {
            this.val37 = val37;
        }

        public virtual string getVal38()
        {
            return this.val38;
        }

        public virtual void setVal38(string val38)
        {
            this.val38 = val38;
        }

        public virtual string getVal39()
        {
            return this.val39;
        }

        public virtual void setVal39(string val39)
        {
            this.val39 = val39;
        }

        public virtual string getVal40()
        {
            return this.val40;
        }

        public virtual void setVal40(string val40)
        {
            this.val40 = val40;
        }

        public virtual string getIpuser()
        {
            return this.ipuser;
        }

        public virtual void setIpuser(string ipuser)
        {
            this.ipuser = ipuser;
        }
    }
}
