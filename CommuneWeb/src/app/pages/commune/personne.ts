// Population : liste des personnes (une personne ne se cree que par un acte). Modification : personne-saisie.ts ; fiche :
// personne-fiche.ts.

import { bouton, choix, pageListe } from '../../apj';

/** commune/personne-liste : population (vue PERSONNE_LIB : statut, situation matrimoniale). */
export const PersonneListe = pageListe({
  titre: 'Liste des personnes',
  remarque: "Une personne s'enregistre par un acte (naissance ou arrivée dans la commune).",
  classe: 'personne.PersonneLib',
  criteres: {
    nom: 'Nom',
    prenom: 'Prénom',
    vie: choix('Statut (vivant / décédé)', ['', 'Tous'], ['Vivant', 'Vivant'], ['Decede', 'Décédé']),
    sexe: choix('Sexe', ['', 'Tous'], ['M', 'Masculin'], ['F', 'Féminin']),
    numero_cin: 'CIN',
    // filtre en LIKE : "Marie" couvre Marie et Mariee
    situation_matrimoniale: choix(
      'Situation matrimoniale',
      ['', 'Toutes'],
      ['Celibataire', 'Célibataire'],
      ['Marie', 'Marié(e)'],
      ['Divorce', 'Divorcé(e)'],
      ['Veuf', 'Veuf'],
      ['Veuve', 'Veuve'],
    ),
    nom_fokontany: 'Fokontany',
    nom_commune: 'Commune',
  },
  colonnes: {
    nom: 'Nom',
    prenom: 'Prénom',
    vie: 'Statut',
    date_naissance: 'Naissance',
    numero_cin: 'CIN',
    situation_matrimoniale: 'Situation',
    nom_fokontany: 'Fokontany',
  },
  liens: { nom: 'commune/personne-fiche' },
  boutons: [
    bouton('Déclarer une naissance', 'acte/acte-saisie', { code: 'NAISSANCE' }),
    bouton('Enregistrer une arrivée', 'acte/acte-saisie', { code: 'ARRIVEE' }),
  ],
});
