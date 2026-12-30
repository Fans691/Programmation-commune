// Onglets de la fiche personne qui sont des listes (filtrees sur la personne). Les deux autres onglets sont des composants :
// personne-famille.ts et personne-factures.ts.

import { intervalle, ongletListe } from '../../apj';

/** Onglet "Historique des logements" (vue ADRESSE_LIB, table ADRESSE). */
export const PersonneLogements = ongletListe({
  classe: 'personne.AdresseLib',
  filtres: (id) => ({ eq_id_personne: id }),
  ordre: 'date_debut nulls first, id',
  colonnes: {
    adresse_logement: 'Logement',
    nom_fokontany: 'Fokontany',
    nom_commune: 'Commune',
    date_debut: 'Du',
    date_fin: 'Au',
    motif_entree: 'Entrée (mouvement)',
    situation: 'Situation',
  },
  liens: { adresse_logement: { page: 'commune/logement-fiche', valeur: 'id_logement' } },
  outils: false,
  vide: 'Aucun logement enregistré',
  aide: "Déduit des mouvements (naissance, arrivée, déménagements, décès). Sans acte d'entrée : habité depuis la naissance.",
});

/** Onglet "Mouvements" (vue MOUVEMENT_LIB). */
export const PersonneMouvements = ongletListe({
  titre: 'Mouvements',
  classe: 'mouvement.MouvementLib',
  filtres: (id) => ({ eq_id_personne: id }),
  ordre: 'date_mouvement, id',
  criteres: { date_mouvement: intervalle('Date du', 'au') },
  colonnes: {
    date_mouvement: 'Date',
    type_mouvement: 'Mouvement',
    adresse_depart: 'Départ',
    adresse_arrivee: 'Arrivée',
    description: 'Description',
    id_acte: 'Acte',
  },
  liens: { id_acte: { page: 'acte/acte-fiche', valeur: 'id_acte' } },
  vide: 'Aucun mouvement',
});

/** Onglet "Actes (demandeur / beneficiaire)" (vue PERSONNE_ACTE_LIB : role de la personne). */
export const PersonneActes = ongletListe({
  titre: 'Actes',
  classe: 'acte.PersonneActeLib',
  filtres: (id) => ({ eq_id_personne: id }),
  ordre: 'date_acte desc, id desc',
  criteres: { date_acte: intervalle('Date du', 'au') },
  colonnes: {
    numero_registre: 'N°',
    nom_type: "Type d'acte",
    role_lib: 'Rôle de la personne',
    date_acte: 'Date',
    nom_demandeur: 'Demandeur',
    nom_titulaire: 'Bénéficiaire',
    etat_lib: 'État',
  },
  liens: { numero_registre: 'acte/acte-fiche' },
  vide: 'Aucun acte',
});
