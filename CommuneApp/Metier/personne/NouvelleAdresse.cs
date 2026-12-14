using System;
using JavaCompat;
using bean;
using utilitaire;
using CGenUtil = bean.CGenUtil;
using LogementLib = logement.LogementLib;
using Mouvement = mouvement.Mouvement;

namespace personne
{
    // Saisie directe d'une nouvelle adresse (page commune/habitation-saisie) : personne, logement, date de debut.
    // A l'insertion (apresTarif acte=insert -> createObject) :
    //   1. un mouvement NOUVELLE_ADRESSE (ancien logement -> nouveau, a la date de debut) est enregistre ;
    //   2. Adresse.reconstruire (appele par Mouvement.enregistrer) ferme l'adresse precedente
    //      (date de fin = date de debut de la nouvelle) et ouvre la nouvelle (date de fin vide) ;
    //   3. le logement actuel de la personne (PERSONNE.ID_LOGEMENT) = l'adresse restee ouverte.
    // Passer par le mouvement garde l'adresse saisie : les recalculs suivants (autres actes) la retrouvent.
    public class NouvelleAdresse : Adresse
    {
        public NouvelleAdresse() {
            this.setNomTable("ADRESSE");
        }

        public virtual void controlerAdresse(Connection c) {
            if (getIdpersonne() == null || getIdpersonne().isEmpty()) throw new Exception("La personne est obligatoire");
            if (getId_logement() == null || getId_logement().isEmpty()) throw new Exception("Le logement est obligatoire");
            if (getDate_debut() == null) throw new Exception("La date de debut est obligatoire");
            Personne p = Personne.charger(getIdpersonne(), c);
            if (p.estDecede()) throw new Exception(p.getValColLibelle() + " est decede(e) : pas de nouvelle adresse");
            LogementLib.charger(getId_logement(), c);
            if (getId_logement().Equals(p.getId_logement())) throw new Exception(p.getValColLibelle() + " habite deja ce logement");
        }

        public override ClassMAPTable createObject(string u, Connection c) {
            controlerAdresse(c);
            Personne p = Personne.charger(getIdpersonne(), c);
            LogementLib nouveau = LogementLib.charger(getId_logement(), c);
            Mouvement.enregistrer(getIdpersonne(), "NOUVELLE_ADRESSE", getDate_debut(), p.getId_logement(), getId_logement(),
                    null, "Nouvelle adresse : " + nouveau.getLibelle_complet(), u, c);

            // logement actuel = la periode restee ouverte (date de fin vide)
            Adresse[] ouvertes = (Adresse[]) CGenUtil.rechercher(new Adresse(), null, null, c,
                    " and idpersonne = '" + getIdpersonne() + "' and date_fin is null");
            p.setId_logement(ouvertes.Length > 0 ? ouvertes[0].getId_logement() : null);
            p.updateObject(u, c);

            // identifiant de la periode creee (redirection de apresTarif)
            Adresse[] creees = (Adresse[]) CGenUtil.rechercher(new Adresse(), null, null, c,
                    " and idpersonne = '" + getIdpersonne() + "' and id_logement = '" + getId_logement() + "'");
            string jour = Utilitaire.datetostring(getDate_debut());
            foreach (Adresse h in creees) {
                if (h.getDate_debut() != null && Utilitaire.datetostring(h.getDate_debut()) == jour) setId(h.getId());
            }
            return this;
        }
    }
}
