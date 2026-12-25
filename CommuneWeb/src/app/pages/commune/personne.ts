// Population : liste, modification et fiche d'une personne (une personne ne se cree que par un acte).

import {
  Bouton,
  Enfant,
  Fiche,
  Params,
  ParamsPage,
  apj,
  boite,
  bouton,
  boutons,
  choix,
  details,
  el,
  formulaire,
  lien,
  onglet,
  onglets,
  pageListe,
  pageSaisie,
  pied,
  situation,
  suppression,
  titre,
} from '../../apj';
import { VENTE } from '../commerce/commun';
import { PersonneActes, PersonneFactures, PersonneFamille, PersonneLogements, PersonneMouvements } from './personne-onglets';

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

/** Identite d'une personne (personne.Personne, controlerPersonne) ; le logement et le deces ne changent que par des actes. */
const IDENTITE = pageSaisie({
  titre: "Modification d'une personne",
  classe: 'personne.Personne',
  nomtable: 'PERSONNE',
  champs: {
    nom: 'Nom',
    prenom: 'Prénom',
    sexe: choix('Sexe', ['M', 'Masculin'], ['F', 'Féminin'], ['AUTRE', 'Autre']),
    date_naissance: 'Date de naissance',
    lieu_naissance: 'Lieu de naissance',
    numero_cin: 'Numéro CIN (12 chiffres)',
    nationalite: 'Nationalité',
    profession: 'Profession',
    telephone: 'Téléphone',
    adresse: 'Adresse postale',
  },
  caches: ['id_logement', 'date_deces'],
  retour: 'commune/personne-fiche',
});

/** Une personne s'enregistre par un acte : boutons de la page « Nouvelle personne ». */
const ACTES_CREATION: Bouton[] = [
  bouton('Déclarer une naissance', 'acte/acte-saisie', { code: 'NAISSANCE' }),
  bouton('Enregistrer une arrivée', 'acte/acte-saisie', { code: 'ARRIVEE' }),
];

/**
 * commune/personne-saisie : une personne ne se cree que par un acte (message et boutons) ; modification
 * (&acte=update&id=...) de son identite, avec son logement actuel.
 */
export async function PersonneSaisie(p: ParamsPage): Promise<Enfant> {
  if (p['acte'] !== 'update' || !p['id']) {
    return [
      el('h1', 'Nouvelle personne'),
      el(
        'div.alert.alert-info',
        "Une personne s'enregistre uniquement par un acte : ",
        el('b', 'acte de naissance'),
        " (l'enfant est créé) ou ",
        el('b', 'arrivée dans la commune'),
        " (personne venue d'une commune hors registre).",
      ),
      boutons(ACTES_CREATION),
    ];
  }
  const personne = (await apj.objet('personne.PersonneLib', p['id'])).objet;
  // logement actuel : adresse - fokontany (commune), ou aucun
  const logement = personne.adresse_logement
    ? `${personne.adresse_logement} - ${personne.nom_fokontany} (${personne.nom_commune})`
    : 'aucun';
  const deces = personne.date_deces ? ' — décédé(e) le ' + personne.date_deces : '';
  return [
    el('h1', "Modification d'une personne"),
    el(
      'div.alert.alert-info',
      'Logement : ',
      el('b', logement),
      deces,
      el('br'),
      'Le logement change par un acte de déménagement, le décès par un acte de décès.',
    ),
    await formulaire(IDENTITE, p['id']),
  ];
}

/** Reponse de /api/personne/fiche : la personne, son conjoint actuel, sa situation, son age. */
interface FichePersonne extends Fiche {
  conjoint: { id: string; nom: string } | null;
  situation: string;
  age: number;
  decede: boolean;
}

const LIBELLES = {
  nom: 'Nom',
  prenom: 'Prénom',
  sexe: 'Sexe',
  date_naissance: 'Date de naissance',
  lieu_naissance: 'Lieu de naissance',
  numero_cin: 'Numéro CIN',
  nationalite: 'Nationalité',
  profession: 'Profession',
  telephone: 'Téléphone',
  adresse: 'Adresse postale',
  date_deces: 'Date de décès',
  adresse_logement: 'Logement actuel',
  statut: 'Statut',
  nom_fokontany: 'Fokontany',
  nom_commune: 'Commune',
};

/** champs affiches, dans l'ordre (la date de deces seulement si la personne est decedee) */
const ORDRE = [
  'nom',
  'prenom',
  'sexe',
  'date_naissance',
  'lieu_naissance',
  'nationalite',
  'profession',
  'statut',
  'numero_cin',
  'adresse_logement',
  'nom_fokontany',
  'nom_commune',
  'date_deces',
  'telephone',
  'adresse',
];

const ONGLETS = [
  onglet('personne-logements', 'Historique des logements', PersonneLogements),
  onglet('personne-mouvements', 'Mouvements', PersonneMouvements),
  onglet('personne-actes', 'Actes (demandeur / bénéficiaire)', PersonneActes),
  onglet('personne-famille', 'Situation matrimoniale et famille', PersonneFamille),
  onglet(VENTE.ongletFactures, 'Factures et devis', PersonneFactures),
];

/** commune/personne-fiche : fiche d'une personne (statut, identite) et onglets logements, mouvements, actes, famille, factures. */
export async function PersonneFiche(p: ParamsPage): Promise<Enfant> {
  const f = await apj.get<FichePersonne>('/api/personne/fiche', { id: p['id'] });
  const personne = f.objet;
  const vivant = !f.decede;

  // « Declarer une naissance » : la personne et son conjoint actuel (homme = pere, femme = mere)
  let parents: Params | null = null;
  if (f.conjoint && personne.sexe === 'M') parents = { id_pere: personne.id, id_mere: f.conjoint.id };
  if (f.conjoint && personne.sexe === 'F') parents = { id_pere: f.conjoint.id, id_mere: personne.id };
  const loge = !!personne.id_logement;

  // pied de la fiche, de gauche a droite ; Supprimer a gauche
  const pieds: Bouton[] = [
    { ...bouton('Modifier', 'commune/personne-saisie', { acte: 'update', id: personne.id }), style: 'secondary' },
    loge && { ...bouton('Logement', 'commune/logement-fiche', { id: personne.id_logement }), style: 'secondary' },
    loge && { ...bouton('Voir sur la carte', 'commune/logement-carte', { id: personne.id_logement }), style: 'secondary' },
    vivant && parents && bouton('Déclarer une naissance', 'acte/acte-saisie', { code: 'NAISSANCE', ...parents }),
    vivant && bouton('Nouvelle adresse', 'commune/habitation-saisie', { idpersonne: personne.id }),
    vivant && bouton('Nouvel acte', 'acte/acte-choix', { id_titulaire: personne.id }),
    suppression('personne.Personne', 'Supprimer cette personne ?', 'commune/personne-liste'),
  ].filter((b): b is Bouton => !!b);

  // bandeau : statut, situation matrimoniale, puis CIN, logement et age
  const statut = (personne.statut ?? '').replace('Decede', 'Décédé(e)').replace('Resident', 'Résident(e)');
  const resume = [personne.numero_cin ? 'CIN ' + personne.numero_cin : 'sans CIN'];
  if (personne.adresse_logement) resume.push(`${personne.adresse_logement}, ${personne.nom_fokontany} (${personne.nom_commune})`);
  if (f.age >= 0) resume.push(f.age + ' ans');

  return [
    titre("Fiche d'une personne", 'commune/personne-liste'),
    boite(
      el(
        'div.alert.alert-info',
        f.decede
          ? 'Décédé(e) le ' + personne.date_deces
          : [
              el('b', statut),
              ' — ',
              f.conjoint
                ? ['Marié(e) avec ', lien('commune/personne-fiche', { id: f.conjoint.id }, f.conjoint.nom)]
                : situation(f.situation),
            ],
        ' — ' + resume.join(' — '),
      ),
      details(f, { libelles: LIBELLES, ordre: f.decede ? ORDRE : ORDRE.filter((c) => c !== 'date_deces'), seulement: true }),
      pied(pieds, personne),
    ),
    await onglets(ONGLETS, personne.id),
  ];
}
