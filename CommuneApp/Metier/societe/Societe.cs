using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using JavaCompat;
using bean;
using utilitaire;
using ClassMAPTable = bean.ClassMAPTable;
using Utilitaire = utilitaire.Utilitaire;
using BeanChamp = bean.Champ;

namespace societe
{
    public class Societe : ClassMAPTable
    {

    public Societe(string d, string no, string reg, string adr, string phone, string fa, string mai, string ger, string ni, string sta, string r, string cap, string b1, string b2, string log, string t, string q, string enti) {
        base.setNomTable("MaSociete");
        setIdSpat(d);
        setNom(no);
        setRegime(reg);
        setAdresse(adr);
        setTelephone(phone);
        setFax(fa);
        setEMail(mai);
        setGerant(ger);
        setNif(ni);
        setNumStat(sta);
        setRc(r);
        setCapital(cap);
        setBanque1(b1);
        setBanque2(b2);
        setLogo(log);
        setTp(t);
        setQuittance(q);
        setEntite(enti);
    }

    public Societe() {
        base.setNomTable("MaSociete");
    }

    public Societe(string no, string reg, string adr, string phone, string fa, string mai, string ger, string ni, string sta, string r, string cap, string b1, string b2, string log, string t, string q, string enti) {
        base.setNomTable("MaSociete");
        setIdSpat(JString.valueOf(Utilitaire.getMaxSeq("getSeqMaSociete")));
        if(no.compareTo("") == 0 || no == null)
            setNom("-");
        else
            setNom(no);
        if(reg.compareTo("") == 0 || reg == null)
            setRegime("-");
        else
            setRegime(reg);
        if(adr.compareTo("") == 0 || adr == null)
            setAdresse("-");
        else
            setAdresse(adr);
        if(phone.compareTo("") == 0 || phone == null)
            setTelephone("-");
        else
            setTelephone(phone);
        if(fa.compareTo("") == 0 || fa == null)
            setFax("-");
        else
            setFax(fa);
        if(mai.compareTo("") == 0 || mai == null)
            setEMail("-");
        else
            setEMail(mai);
        if(ger.compareTo("") == 0 || ger == null)
            setGerant("-");
        else
            setGerant(ger);
        if(ni.compareTo("") == 0 || ni == null)
            setNif("-");
        else
            setNif(ni);
        if(sta.compareTo("") == 0 || sta == null)
            setNumStat("-");
        else
            setNumStat(sta);
        if(r.compareTo("") == 0 || r == null)
            setRc("-");
        else
            setRc(r);
        if(cap.compareTo("") == 0 || cap == null)
            setCapital("-");
        else
            setCapital(cap);
        if(b1.compareTo("") == 0 || b1 == null)
            setBanque1("-");
        else
            setBanque1(b1);
        if(b2.compareTo("") == 0 || b2 == null)
            setBanque2("-");
        else
            setBanque2(b2);
        if(log.compareTo("") == 0 || log == null)
            setLogo("-");
        else
            setLogo(log);
        if(t.compareTo("") == 0 || t == null)
            setTp("-");
        else
            setTp(t);
        if(q.compareTo("") == 0 || q == null)
            setQuittance("-");
        else
            setQuittance(q);
        if(enti.compareTo("") == 0 || enti == null)
            setEntite("BE011");
        else
            setEntite(enti);
    }

    public override string getAttributIDName() {
        return "idSpat";
    }

    public override string getTuppleID() {
        return JString.valueOf(idSpat);
    }

    public virtual void setIdSpat(string idSpat) {
        this.idSpat = idSpat;
    }

    public virtual string getIdSpat() {
        return idSpat;
    }

    public virtual void setNom(string nom) {
        this.nom = nom;
    }

    public virtual string getNom() {
        return nom;
    }

    public virtual void setRegime(string regime) {
        this.regime = regime;
    }

    public virtual string getRegime() {
        return regime;
    }

    public virtual void setAdresse(string adresse) {
        this.adresse = adresse;
    }

    public virtual string getAdresse() {
        return adresse;
    }

    public virtual void setTelephone(string telephone) {
        this.telephone = telephone;
    }

    public virtual string getTelephone() {
        return telephone;
    }

    public virtual void setFax(string fax) {
        this.fax = fax;
    }

    public virtual string getFax() {
        return fax;
    }

    public virtual void setEMail(string eMail) {
        this.eMail = eMail;
    }

    public virtual string getEMail() {
        return eMail;
    }

    public virtual void setGerant(string gerant) {
        this.gerant = gerant;
    }

    public virtual string getGerant() {
        return gerant;
    }

    public virtual void setNif(string nif) {
        this.nif = nif;
    }

    public virtual string getNif() {
        return nif;
    }

    public virtual void setNumStat(string numStat) {
        this.numStat = numStat;
    }

    public virtual string getNumStat() {
        return numStat;
    }

    public virtual void setRc(string rc) {
        this.rc = rc;
    }

    public virtual string getRc() {
        return rc;
    }

    public virtual void setCapital(string capital) {
        this.capital = capital;
    }

    public virtual string getCapital() {
        return capital;
    }

    public virtual void setBanque1(string banque1) {
        this.banque1 = banque1;
    }

    public virtual string getBanque1() {
        return banque1;
    }

    public virtual void setBanque2(string banque2) {
        this.banque2 = banque2;
    }

    public virtual string getBanque2() {
        return banque2;
    }

    public virtual void setLogo(string logo) {
        this.logo = logo;
    }

    public virtual string getLogo() {
        return logo;
    }

    public virtual void setTp(string tp) {
        this.tp = tp;
    }

    public virtual string getTp() {
        return tp;
    }

    public virtual void setQuittance(string quittance) {
        this.quittance = quittance;
    }

    public virtual string getQuittance() {
        return quittance;
    }
    public virtual void setEntite(string entite) {
        this.entite = entite;
    }
    public virtual string getEntite() {
        return entite;
    }

    public virtual string getCf() {
        return cf;
    }

    public virtual void setCf(string cf) {
        this.cf = cf;
    }

    public virtual string getDisponnibilite() {
        return disponnibilite;
    }

    public virtual void setDisponnibilite(string disponnibilite) {
        this.disponnibilite = disponnibilite;
    }

    public virtual string getAdresse_centre() {
        return adresse_centre;
    }

    public virtual void setAdresse_centre(string adresse_centre) {
        this.adresse_centre = adresse_centre;
    }

    public virtual string getCentre_fiscal() {
        return centre_fiscal;
    }

    public virtual void setCentre_fiscal(string centre_fiscal) {
        this.centre_fiscal = centre_fiscal;
    }

    public string idSpat;
    public string nom;
    public string regime;
    public string adresse;
    public string telephone;
    public string fax;
    public string eMail;
    public string gerant;
    public string nif;
    public string numStat;
    public string rc;
    public string capital;
    public string banque1;
    public string banque2;
    public string logo;
    public string tp;
    public string quittance;

    public string entite , disponnibilite, cf , adresse_centre , centre_fiscal;
    public string logoHeader, favicon;

    public virtual string getFavicon() {
        return favicon;
    }

    public virtual void setFavicon(string favicon) {
        this.favicon = favicon;
    }

    public virtual string getLogoHeader() {
        return logoHeader;
    }

    public virtual void setLogoHeader(string logoHeader) {
        this.logoHeader = logoHeader;
    }

    public virtual string geteMail() {
        return eMail;
    }

    public virtual void seteMail(string eMail) {
        this.eMail = eMail;
    }
    }
}
