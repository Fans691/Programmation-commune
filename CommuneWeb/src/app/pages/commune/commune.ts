// Communes et fokontany : pages decrites, affichees par le moteur (apj/).

import { bouton, liste, pageFiche, pageListe, pageSaisie } from '../../apj';

// ===================== communes =====================

/** commune/commune-liste : liste des communes (vue COMMUNE_LIB). */
export const CommuneListe = pageListe({
  titre: 'Liste des communes',
  classe: 'commune.CommuneLib',
  criteres: { nom: 'Commune' },
  colonnes: { id: 'Id', nom: 'Commune', adresse: 'Adresse de la mairie', telephone: 'Téléphone', nb_fokontany: 'Fokontany' },
  liens: { id: 'commune/commune-fiche' },
  boutons: [bouton('Nouvelle commune', 'commune/commune-saisie')],
});

/** commune/commune-saisie : creation et modification (&acte=update) d'une commune (commune.Commune). */
export const CommuneSaisie = pageSaisie({
  titre: "Saisie d'une commune",
  titreModif: "Modification d'une commune",
  classe: 'commune.Commune',
  nomtable: 'COMMUNE',
  champs: {
    nom: 'Commune',
    district: 'District (Distrika)',
    region: 'Région (Faritra)',
    adresse: 'Adresse de la mairie',
    telephone: 'Téléphone de la mairie',
    officier_etat_civil: "Officier de l'état civil (signataire des actes)",
  },
  retour: 'commune/commune-fiche',
});

/** commune/commune-fiche : fiche d'une commune et ses fokontany. */
export const CommuneFiche = pageFiche({
  titre: "Fiche d'une commune",
  classe: 'commune.CommuneLib',
  retour: 'commune/commune-liste',
  libelles: {
    nom: 'Commune',
    adresse: 'Adresse de la mairie',
    telephone: 'Téléphone de la mairie',
    nb_fokontany: 'Nombre de fokontany',
    region: 'Région (Faritra)',
    district: 'District (Distrika)',
    officier_etat_civil: "Officier de l'état civil",
  },
  modifier: 'commune/commune-saisie',
  supprimer: { classe: 'commune.Commune', question: 'Supprimer cette commune ?' },
  listes: [
    {
      titre: 'Fokontany de la commune',
      classe: 'fokotany.FokotanyLib',
      filtres: (commune) => ({ eq_id_commune: commune.id }),
      ordre: 'nom',
      colonnes: { id: 'Id', nom: 'Fokontany', nb_logement: 'Logements' },
      liens: { id: 'commune/fokontany-fiche' },
      boutons: [bouton('Ajouter un fokontany', 'commune/fokontany-saisie', (commune) => ({ id_commune: commune.id }))],
      vide: 'Aucun fokontany',
    },
  ],
});

// ===================== fokontany =====================

/** commune/fokontany-liste : liste des fokontany (vue FOKONTANY_LIB). */
export const FokontanyListe = pageListe({
  titre: 'Liste des fokontany',
  classe: 'fokotany.FokotanyLib',
  criteres: { nom: 'Fokontany', nom_commune: 'Commune' },
  colonnes: { id: 'Id', nom: 'Fokontany', nom_commune: 'Commune', nb_logement: 'Logements' },
  liens: { id: 'commune/fokontany-fiche' },
  boutons: [bouton('Nouveau fokontany', 'commune/fokontany-saisie')],
});

/** commune/fokontany-saisie : creation (?id_commune= : commune par defaut) et modification d'un fokontany. */
export const FokontanySaisie = pageSaisie({
  titre: "Saisie d'un fokontany",
  titreModif: "Modification d'un fokontany",
  classe: 'fokotany.Fokotany',
  nomtable: 'FOKONTANY',
  champs: {
    nom: 'Fokontany',
    id_commune: liste('Commune', 'commune.Commune', 'nom'),
  },
  retour: 'commune/fokontany-fiche',
});

/** commune/fokontany-fiche : fiche d'un fokontany et ses logements. */
export const FokontanyFiche = pageFiche({
  titre: "Fiche d'un fokontany",
  classe: 'fokotany.FokotanyLib',
  retour: 'commune/fokontany-liste',
  libelles: { nom: 'Fokontany', nom_commune: 'Commune', nb_logement: 'Nombre de logements' },
  masques: ['id_commune'],
  voir: [bouton('Voir la commune', 'commune/commune-fiche', (fokontany) => ({ id: fokontany.id_commune }))],
  modifier: 'commune/fokontany-saisie',
  supprimer: { classe: 'fokotany.Fokotany', question: 'Supprimer ce fokontany ?' },
  listes: [
    {
      titre: 'Logements du fokontany',
      classe: 'logement.LogementLib',
      filtres: (fokontany) => ({ eq_id_fokontany: fokontany.id }),
      ordre: 'adresse',
      colonnes: { id: 'Id', adresse: 'Adresse', nb_personne: 'Habitants' },
      liens: { id: 'commune/logement-fiche' },
      boutons: [bouton('Ajouter un logement', 'commune/logement-saisie', (fokontany) => ({ id_fokontany: fokontany.id }))],
      vide: 'Aucun logement',
    },
  ],
});
