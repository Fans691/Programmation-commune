// Onglets de la fiche personne : trois listes decrites (filtrees sur la personne) et la famille.

import { Enfant, apj, el, intervalle, lien, ongletListe, situation } from '../../apj';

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

/** Reponse de /api/personne/famille (ActeMariage.historique, pere / mere / conjoint / enfants d'apres les actes). */
interface Famille {
  situation: string;
  /** [id acte, numero, id conjoint, nom conjoint, date, fin, id acte de fin] */
  mariages: string[][];
  liens: {
    lien: string;
    personne: { id: string; nom: string; decede: boolean; date_naissance: string | null } | null;
    acte: { id: string; numero: string } | null;
    remarque: string;
  }[];
}

/** Onglet "Situation matrimoniale et famille" (ActeMariage.historique, liens de famille d'apres les actes). */
export async function PersonneFamille(id: string): Promise<Enfant> {
  const f = await apj.get<Famille>('/api/personne/famille', { id });
  const texteSituation = situation(f.situation) === 'Marie' ? 'Marié' : situation(f.situation);

  // mariages : conjoint, date, acte, fin (divorce prononce : lien vers l'acte de divorce)
  const mariages = f.mariages.map(([id_acte, numero, id_conjoint, conjoint, date, fin, id_acte_fin]) =>
    el(
      'tr',
      el('td', lien('commune/personne-fiche', { id: id_conjoint }, conjoint)),
      el('td', date),
      el('td', lien('acte/acte-fiche', { id: id_acte }, numero)),
      el(
        'td',
        id_acte_fin
          ? lien('acte/acte-fiche', { id: id_acte_fin }, fin.replace('Divorce', 'Divorce prononcé'))
          : fin.replace('Deces', 'Décès'),
      ),
    ),
  );

  const famille = f.liens.map((l) =>
    el(
      'tr',
      el('td', l.lien),
      el(
        'td',
        l.personne
          ? [lien('commune/personne-fiche', { id: l.personne.id }, l.personne.nom), l.personne.decede ? ' (décédé(e))' : '']
          : el('i', l.remarque),
      ),
      el('td', l.personne?.date_naissance ?? ''),
      el('td', l.acte && l.personne && lien('acte/acte-fiche', { id: l.acte.id }, l.acte.numero)),
    ),
  );

  const entete = (...titres: string[]) =>
    el(
      'thead',
      el(
        'tr',
        titres.map((t) => el('th', t)),
      ),
    );
  return el(
    'div.box-body',
    el('h4', 'Situation matrimoniale : ', el('b', texteSituation)),
    el(
      'table.table.table-striped.table-bordered.table-condensed',
      entete('Conjoint(e)', 'Date de célébration', 'Acte de mariage', 'Fin du mariage'),
      el('tbody', mariages.length ? mariages : el('tr', el('td', { colspan: 4 }, el('i', 'Aucun mariage enregistré')))),
    ),
    el('h4', "Famille (d'après les actes)"),
    el(
      'table.table.table-striped.table-bordered.table-condensed',
      entete('Lien', 'Personne', 'Date de naissance', 'Acte'),
      el('tbody', famille),
    ),
  );
}
