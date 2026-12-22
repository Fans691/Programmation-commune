// Logements, carte et adresses des personnes (table ADRESSE).

import * as L from 'leaflet';
import {
  Enfant,
  Ligne,
  ParamsPage,
  Tableau,
  apj,
  apresAffichage,
  aujourdhui,
  bouton,
  el,
  enQuittant,
  intervalle,
  lien,
  liste,
  naviguer,
  options,
  pageFiche,
  pageListe,
  pageSaisie,
} from '../../apj';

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
const HABITANTS: Tableau = {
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

// ===================== carte =====================

/**
 * commune/logement-carte : carte des logements (Leaflet + OpenStreetMap) ; ?id_commune= filtre, ?id= centre sur un
 * logement et ouvre sa bulle. Les logements sans coordonnees (0, 0) ne sont pas places.
 */
export async function LogementCarte(p: ParamsPage): Promise<Enfant> {
  const communes = await apj.liste('commune.Commune', 'nom');
  const logements = await apj.tout('logement.LogementLib', {
    eq_id_commune: p['id_commune'] || undefined,
    ordre: 'nom_commune, nom_fokontany',
  });
  const places = logements.filter((l) => Number(l.latitude) !== 0 || Number(l.longitude) !== 0);
  const zone = el('div#carte', { style: 'width:100%;height:600px;border:1px solid #ccc' });

  // bouton Afficher : la commune choisie passe dans l'adresse de la page
  const afficher = (ev: Event) => {
    ev.preventDefault();
    const commune = String(new FormData(ev.target as HTMLFormElement).get('id_commune') ?? '');
    naviguer('commune/logement-carte', { id_commune: commune || null });
  };

  // la carte se cree une fois la page a l'ecran (Leaflet a besoin de sa taille)
  apresAffichage(() => {
    const carte = creerCarte(zone, places, p['id']);
    enQuittant(() => carte.remove());
  });

  return [
    el('section.content-header', el('h1', 'Carte des logements')),
    el(
      'section.content',
      el(
        'form.form-inline',
        { style: 'margin-bottom:10px', onsubmit: afficher },
        el('select.form-control', { name: 'id_commune' }, options(communes, p['id_commune'], 'Toutes les communes')),
        el('button.btn.btn-primary', { type: 'submit' }, 'Afficher'),
        el('span', { style: 'margin-left:12px' }, places.length + ' logement(s) placé(s) sur ' + logements.length),
      ),
      zone,
    ),
  ];
}

/** Carte OpenStreetMap avec un marqueur par logement ; centree sur le logement focus, sinon sur tous les logements. */
function creerCarte(zone: HTMLElement, logements: Ligne[], focus: string | undefined): L.Map {
  // icones copiees dans /app/leaflet/ a la compilation ; sans imagePath, Leaflet les cherche a cote de sa feuille de style
  L.Icon.Default.mergeOptions({ imagePath: 'leaflet/' });
  const carte = L.map(zone).setView([-18.91, 47.52], 11);
  L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 19, attribution: '&copy; OpenStreetMap' }).addTo(carte);
  const points: L.LatLng[] = [];
  let cible: L.Marker | null = null;
  for (const l of logements) {
    const m = L.marker([Number(l.latitude), Number(l.longitude)]).addTo(carte);
    m.bindPopup(bulle(l));
    points.push(m.getLatLng());
    if (l.id === focus) cible = m;
  }
  if (cible) {
    carte.setView(cible.getLatLng(), 17);
    cible.openPopup();
  } else if (points.length > 0) {
    carte.fitBounds(L.latLngBounds(points), { padding: [30, 30], maxZoom: 16 });
  }
  return carte;
}

/** Bulle d'un logement : adresse, fokontany - commune, habitants, lien vers la fiche. */
function bulle(l: Ligne): HTMLElement {
  return el(
    'div',
    el('b', l.adresse ?? ''),
    el('br'),
    `${l.nom_fokontany ?? ''} - ${l.nom_commune ?? ''}`,
    el('br'),
    `${l.nb_personne ?? 0} habitant(s)`,
    el('br'),
    lien('commune/logement-fiche', { id: l.id }, 'Fiche du logement'),
  );
}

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
