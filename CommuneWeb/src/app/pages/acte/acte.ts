// Registre des actes. Creation : acte-choix.ts et acte-saisie.ts ; fiche : acte-fiche.ts.

import { bouton, intervalle, pageListe } from '../../apj';

/** acte/acte-liste : registre des actes (vue ACTE_CIVIL_LIB), total des montants. */
export const ActeListe = pageListe({
  titre: 'Registre des actes',
  classe: 'acte.ActeCivilLib',
  criteres: {
    date_acte: intervalle('Date du', 'au'),
    nom_type: "Type d'acte",
    nom_titulaire: 'Titulaire',
    nom_demandeur: 'Demandeur',
    nom_commune: 'Commune',
    etat_lib: 'État',
    numero_registre: 'N° (ex. 3/2026)',
  },
  colonnes: {
    numero_registre: 'N°',
    nom_type: 'Type',
    nom_titulaire: 'Titulaire',
    nom_commune: 'Commune',
    date_acte: 'Date',
    montant: 'Montant (Ar)',
    etat_lib: 'État',
  },
  liens: { numero_registre: 'acte/acte-fiche' },
  somme: ['montant'],
  boutons: [bouton('Nouvel acte', 'acte/acte-choix')],
});
