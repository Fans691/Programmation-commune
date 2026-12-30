// Logements et adresses des personnes (table ADRESSE) ; la carte est dans logement-carte.ts.

import { ColonnesTableau, aujourdhui, bouton, intervalle, liste, pageFiche, pageListe, pageSaisie } from '../../apj';

// ===================== logements =====================

/** commune/logement-liste : liste des logements (vue LOGEMENT_LIB). */
export const LogementListe = pageListe({
  titre: 'Liste des logements',
  classe: 'logement.LogementLib',
  criteres: { adresse: 'Adresse', nom_fokontany: 'Fokontany', nom_commune: 'Commune' },
  colonnes: { id: 'Id', adresse: 'Adresse', nom_fokontany: 'Fokontany', nom_commune: 'Commune', nb_personne: 'Habitants' },
  liens: { id: 'commune/logement-fiche' },
  boutons: [bouton('Nouveau logement', 'commune/logement-saisie')],
});

/** commune/logement-saisie : creation (?id_fokontany= : fokontany par defaut) et modification d'un logement. */
export const LogementSaisie = pageSaisie({
  titre: "Saisie d'un logement",
  titreModif: "Modification d'un logement",
  classe: 'logement.Logement',
  nomtable: 'LOGEMENT',
  champs: {
    adresse: 'Adresse',
    id_fokontany: liste('Fokontany', 'fokotany.Fokotany', 'nom'),
    latitude: 'Latitude',
    longitude: 'Longitude',
  },
  retour: 'commune/logement-fiche',
});

/** Habitants d'un logement (vue ADRESSE_LIB) : habitants actuels et historique de la fiche logement. */
const HABITANTS: ColonnesTableau = {
  colonnes: {
    nom_personne: 'Personne',
    date_debut: 'Date de début',
    date_fin: 'Date de fin',
    motif_entree: 'Entrée',
    situation: 'Situation',
  },
  liens: { nom_personne: { page: 'commune/personne-fiche', valeur: 'id_personne' } },
};

/** commune/logement-fiche : fiche d'un logement, habitants actuels et historique (table ADRESSE). */
export const LogementFiche = pageFiche({
  titre: "Fiche d'un logement",
  classe: 'logement.LogementLib',
  retour: 'commune/logement-liste',
  libelles: {
    adresse: 'Adresse',
    latitude: 'Latitude',
    longitude: 'Longitude',
    nom_fokontany: 'Fokontany',
    nom_commune: 'Commune',
    nb_personne: "Nombre d'habitants",
  },
  masques: ['libelle_complet', 'id_fokontany', 'id_commune'],
  voir: [
    bouton('Voir le fokontany', 'commune/fokontany-fiche', (logement) => ({ id: logement.id_fokontany })),
    bouton('Voir sur la carte', 'commune/logement-carte', (logement) => ({ id: logement.id })),
  ],
  modifier: 'commune/logement-saisie',
  supprimer: { classe: 'logement.Logement', question: 'Supprimer ce logement ?' },
  listes: [
    {
      titre: 'Habitants actuels',
      classe: 'personne.AdresseLib',
      ...HABITANTS,
      filtres: (logement) => ({ eq_id_logement: logement.id, null_date_fin: 1 }),
      ordre: 'date_debut nulls first, nom_personne',
      boutons: [
        bouton("Arrivée d'une nouvelle personne", 'acte/acte-saisie', (logement) => ({
          code: 'ARRIVEE',
          id_logement_arrivee: logement.id,
        })),
        {
          ...bouton('Déménagement vers ce logement', 'acte/acte-saisie', (logement) => ({
            code: 'DEMENAGEMENT_INTERNE',
            id_logement_arrivee: logement.id,
          })),
          style: 'default',
        },
        {
          ...bouton('Nouvelle adresse dans ce logement', 'commune/habitation-saisie', (logement) => ({ id_logement: logement.id })),
          style: 'default',
        },
      ],
      vide: 'Aucun habitant',
    },
    {
      titre: 'Historique du logement',
      texte: "Par ordre d'arrivée. Date de fin vide = habite toujours ce logement.",
      classe: 'personne.AdresseLib',
      ...HABITANTS,
      filtres: (logement) => ({ eq_id_logement: logement.id }),
      ordre: 'date_debut nulls first, date_fin nulls last, nom_personne',
      vide: 'Aucun historique',
    },
  ],
});

// ===================== adresses (historique des logements) =====================

/** commune/habitation-liste : historique des logements de toutes les personnes (vue ADRESSE_LIB). */
export const HabitationListe = pageListe({
  titre: 'Historique des logements',
  texte: 'Date de fin vide = la personne habite toujours ce logement.',
  classe: 'personne.AdresseLib',
  criteres: {
    date_debut: intervalle('Début du', 'au'),
    date_fin: intervalle('Fin du', 'au'),
    nom_personne: 'Personne',
    adresse_logement: 'Logement',
    nom_fokontany: 'Fokontany',
    nom_commune: 'Commune',
  },
  colonnes: {
    date_debut: 'Date de début',
    date_fin: 'Date de fin',
    nom_personne: 'Personne',
    adresse_logement: 'Logement',
    nom_fokontany: 'Fokontany',
    nom_commune: 'Commune',
    situation: 'Situation',
  },
  liens: {
    nom_personne: { page: 'commune/personne-fiche', valeur: 'id_personne' },
    adresse_logement: { page: 'commune/logement-fiche', valeur: 'id_logement' },
  },
  boutons: [bouton('Nouvelle adresse', 'commune/habitation-saisie')],
});

/**
 * commune/habitation-saisie : nouvelle adresse saisie a la main (personne.NouvelleAdresse : mouvement NOUVELLE_ADRESSE,
 * l'adresse precedente se termine a la date de debut). ?idpersonne= / ?id_logement= preremplissent le formulaire.
 */
export const HabitationSaisie = pageSaisie({
  titre: "Nouvelle adresse d'une personne",
  texte: "L'adresse actuelle de la personne se termine à la date de début de la nouvelle (date de fin).",
  classe: 'personne.NouvelleAdresse',
  nomtable: 'ADRESSE',
  champs: {
    idpersonne: liste('Personne', 'personne.PersonneLib', 'nom_complet', { criteres: { null_date_deces: 1 } }),
    id_logement: liste('Nouveau logement', 'logement.LogementLib', 'libelle_complet'),
    date_debut: { libelle: 'Date de début', defaut: aujourdhui },
  },
  caches: ['date_fin', 'motif_entree', 'id_acte', 'adresse', 'etat'],
  apres: 'commune/habitation-liste',
});
