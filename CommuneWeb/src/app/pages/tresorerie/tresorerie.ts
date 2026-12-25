// Tresorerie : recettes et depenses, journal, operations diverses, virements et caisses de la commune.

import {
  Enfant,
  Ligne,
  ParamsPage,
  annulation,
  apj,
  ariary,
  aujourdhui,
  bouton,
  cadre,
  choix,
  el,
  formulaireAction,
  graphiqueMois,
  grouper,
  intervalle,
  lien,
  onglet,
  ongletListe,
  pageFiche,
  pageListe,
  pageSaisie,
  parMois,
  repartition,
  somme,
  tableau,
  titre,
  versNombre,
} from '../../apj';
import { chiffres, criteres, filtrePeriode, periode } from '../commerce/analyse';
import { COMMUNE, MODE_PAIEMENT, caisses, valide } from '../commerce/commun';
import { recuImprime } from '../commerce/document';

// ===================== recettes et depenses =====================

/**
 * Recette et depense d'une ligne du journal. Un remboursement diminue les ventes (ou les achats) au lieu de compter comme
 * une depense (ou une recette) ; un avoir utilise d'une facture a l'autre s'annule donc de lui-meme.
 */
function classer(j: Ligne): Ligne {
  const net = Number(j.entree) - Number(j.sortie);
  const recette = j.nature === 'ACTE' || j.nature === 'VENTE' ? net : j.nature === 'AUTRE' ? Number(j.entree) : 0;
  const depense = j.nature === 'ACHAT' ? -net : j.nature === 'AUTRE' ? Number(j.sortie) : 0;
  return { ...j, recette, depense };
}

const NATURES: Record<string, string> = {
  ACTE: 'Actes payés',
  VENTE: 'Ventes encaissées',
  ACHAT: 'Achats payés',
  AUTRE: 'Opérations diverses',
};

/** tresorerie/budget : argent recu (actes, ventes, autres) et depense (achats, autres) sur la periode, solde des caisses. */
export async function Budget(p: ParamsPage): Promise<Enfant> {
  const choixPeriode = periode(p);
  const [journal, soldes] = await Promise.all([
    apj.tout('caisse.Journal', {
      eq_etat: 11,
      ne_nature: 'VIREMENT',
      ...criteres(choixPeriode, 'date_mouvement'),
      ordre: 'date_mouvement desc, id desc',
    }),
    apj.tout('caisse.CaisseLib', { eq_id_commune: choixPeriode.commune, ordre: 'nom_commune, id' }),
  ]);
  const lignes = journal.map(classer);
  const recettes = somme(lignes, 'recette');
  const depenses = somme(lignes, 'depense');
  const { du, au } = choixPeriode;
  const avecMois = lignes.length > 0 || (du !== '' && au !== '');
  const moisRecettes = avecMois ? parMois(lignes, 'date_mouvement', 'recette', du, au) : [];
  const moisDepenses = avecMois ? parMois(lignes, 'date_mouvement', 'depense', du, au) : [];

  const parNature = (titreTableau: string, champ: 'recette' | 'depense', total: number, barre: string) =>
    cadre(
      el('h4', titreTableau),
      repartition({
        colonnes: ['Origine'],
        titreMontant: 'Montant',
        lignes: grouper(
          lignes.filter((l) => l[champ] !== 0),
          (l) => [NATURES[l.nature]],
          champ,
        ),
        total,
        barre,
        largeur: '35%',
        vide: 'Rien sur la période',
      }),
    );

  return [
    titre('Recettes et dépenses de la commune'),
    await filtrePeriode('tresorerie/budget', choixPeriode),
    cadre(
      chiffres(
        ['Recettes', ariary(recettes), 'Actes, ventes et autres entrées'],
        ['Dépenses', ariary(depenses), 'Achats et autres sorties'],
        ['Résultat de la période', ariary(recettes - depenses)],
        ['Argent en caisse', ariary(somme(soldes, 'solde')), 'Solde actuel de toutes les caisses'],
      ),
      el(
        'p.help-block',
        'Argent réellement reçu et payé. Les virements entre caisses ne comptent pas. Détail des actes : ',
        lien('acte/budget', {}, 'recettes des actes'),
        '.',
      ),
    ),
    cadre(
      el('h4', 'Évolution par mois'),
      moisRecettes.length > 0
        ? await graphiqueMois([
            { titre: 'Recettes (Ar)', couleur: '#00a65a', mois: moisRecettes },
            { titre: 'Dépenses (Ar)', couleur: '#dd4b39', mois: moisDepenses },
          ])
        : el('p', el('i', 'Rien sur la période')),
    ),
    parNature('Recettes par origine', 'recette', recettes, 'progress-bar-green'),
    parNature('Dépenses par origine', 'depense', depenses, 'progress-bar-red'),
    cadre(
      el('h4', 'Caisses'),
      tableau(
        {
          colonnes: {
            nom: 'Caisse',
            nom_commune: 'Commune',
            type_lib: 'Type',
            entrees: 'Entrées (Ar)',
            sorties: 'Sorties (Ar)',
            solde: 'Solde (Ar)',
          },
          liens: { nom: 'tresorerie/caisse-fiche' },
        },
        soldes,
        { vide: 'Aucune caisse', condense: true },
      ),
    ),
    cadre(
      el('h4', 'Dernières opérations'),
      tableau(
        {
          colonnes: {
            date_mouvement: 'Date',
            nature_lib: 'Nature',
            libelle: 'Opération',
            nom_commune: 'Commune',
            entree: 'Entrée (Ar)',
            sortie: 'Sortie (Ar)',
          },
        },
        lignes.slice(0, 15),
        { vide: 'Aucune opération', condense: true },
      ),
      lien('tresorerie/journal', {}, 'Voir tout le journal'),
    ),
  ];
}

// ===================== journal =====================

/** tresorerie/journal : toutes les entrees et sorties d'argent (vue TRESORERIE_JOURNAL). */
export const JournalListe = pageListe({
  titre: 'Journal de caisse',
  texte: 'Paiements des ventes et des achats, opérations diverses, virements, et actes payés (dans la caisse de leur commune).',
  classe: 'caisse.Journal',
  criteres: {
    date_mouvement: intervalle('Date du', 'au'),
    nature: choix(
      'Nature',
      ['', 'Toutes'],
      ['ACTE', 'Actes'],
      ['VENTE', 'Ventes'],
      ['ACHAT', 'Achats'],
      ['AUTRE', 'Opérations diverses'],
      ['VIREMENT', 'Virements'],
    ),
    libelle: 'Opération',
    id_caisse: { ...caisses(), libelleVide: 'Toutes' },
    id_commune: COMMUNE,
  },
  colonnes: {
    date_mouvement: 'Date',
    nature_lib: 'Nature',
    libelle: 'Opération',
    nom_caisse: 'Caisse',
    entree: 'Entrée (Ar)',
    sortie: 'Sortie (Ar)',
    etat_lib: 'État',
  },
  liens: { date_mouvement: 'tresorerie/mouvement-fiche' },
  somme: { entree: 'Total des entrées (Ar)', sortie: 'Total des sorties (Ar)' },
  ordre: 'date_mouvement desc, id desc',
  boutons: [
    bouton('Opération diverse', 'tresorerie/operation-saisie'),
    { ...bouton('Virement entre caisses', 'tresorerie/virement-saisie'), style: 'secondary' },
  ],
});

/** tresorerie/mouvement-fiche : une entree ou sortie d'argent, son recu ; elle s'annule en cas d'erreur. */
export const MouvementFiche = pageFiche({
  titre: (m) => (m.sens === 'ENTREE' ? "Entrée d'argent " : "Sortie d'argent ") + m.id,
  classe: 'caisse.Journal',
  retour: 'tresorerie/journal',
  bandeau: (m) => [
    m.etat === 0 && el('div.alert.alert-warning', 'Mouvement annulé : il n’a plus d’effet sur la caisse.'),
    m.id_acte && el('div.alert.alert-info', 'Acte payé : cette recette vient du registre des actes.'),
  ],
  champs: {
    date_mouvement: 'Date',
    libelle: 'Opération',
    nature_lib: 'Nature',
    montant: 'Montant (Ar)',
    mode_lib: 'Mode de paiement',
    reference: 'Référence',
    nom_caisse: 'Caisse',
    nom_commune: 'Commune',
    etat_lib: 'État',
  },
  boutons: [
    annulation(
      'Annuler ce mouvement',
      'caisse.MouvementCaisse',
      'Annuler ce mouvement ? Il reste dans le journal, sans effet. Un virement ou un avoir utilisé est annulé des deux côtés.',
      (m) => valide(m) && !m.id_acte,
    ),
    {
      ...bouton('Voir la facture', 'vente/facture-fiche', (m) => ({ id: m.id_facture_client })),
      style: 'secondary',
      si: (m) => !!m.id_facture_client,
    },
    {
      ...bouton('Voir la facture', 'achat/facture-fiche', (m) => ({ id: m.id_facture_achat })),
      style: 'secondary',
      si: (m) => !!m.id_facture_achat,
    },
    { ...bouton("Voir l'acte", 'acte/acte-fiche', (m) => ({ id: m.id_acte })), style: 'secondary', si: (m) => !!m.id_acte },
  ],
  onglets: [onglet('recu', 'Reçu (impression)', async (id) => recuImprime((await apj.objet('caisse.Journal', id)).objet))],
});

// ===================== saisies =====================

/** tresorerie/operation-saisie : entree ou sortie d'argent sans facture (subvention, don, depense diverse). */
export const OperationSaisie = pageSaisie({
  titre: 'Opération diverse',
  texte: 'Argent reçu ou dépensé sans facture : subvention, don, frais divers. Une vente ou un achat se paie depuis sa facture.',
  classe: 'caisse.MouvementCaisse',
  nomtable: 'CAISSE_MOUVEMENT',
  champs: {
    sens: choix('Opération', ['ENTREE', "Entrée d'argent"], ['SORTIE', "Sortie d'argent"]),
    id_caisse: caisses(),
    montant: 'Montant (Ar)',
    libelle: 'Objet (subvention, don, frais...)',
    date_mouvement: { libelle: 'Date', defaut: aujourdhui },
    mode_paiement: MODE_PAIEMENT,
    reference: 'Référence (n° de chèque, de virement...)',
  },
  caches: ['nature', 'id_facture_client', 'id_facture_achat', 'id_mouvement_lie', 'etat', 'iduser'],
  retour: 'tresorerie/mouvement-fiche',
});

/** tresorerie/virement-saisie : argent passe d'une caisse a une autre (versement a la banque...). */
export async function VirementSaisie(): Promise<Enfant> {
  return [
    titre('Virement entre caisses', 'tresorerie/journal'),
    el(
      'p',
      'Passage d’une caisse à une autre de la même commune (versement des espèces à la banque...). Ce n’est ni une recette ni une dépense.',
    ),
    await formulaireAction({
      champs: {
        id_depart: { ...caisses(), libelle: 'De la caisse' },
        id_arrivee: { ...caisses(), libelle: 'Vers la caisse', estVide: true },
        montant: 'Montant (Ar)',
        date_mouvement: { libelle: 'Date', saisie: 'date', defaut: aujourdhui },
        reference: 'Référence (n° du bordereau...)',
      },
      libelle: 'Enregistrer le virement',
      action: (v) => apj.executer('caisse.MouvementCaisse', 'virer', { ...v, montant: versNombre(v['montant']) }),
      apres: { page: 'tresorerie/journal' },
    }),
  ];
}

// ===================== caisses =====================

/** tresorerie/caisse-liste : caisses et leur solde (vue CAISSE_COMMUNE_LIB). */
export const CaisseListe = pageListe({
  titre: 'Caisses',
  texte: 'Chaque commune a sa propre caisse, créée avec elle, qui reçoit aussi les actes payés.',
  classe: 'caisse.CaisseLib',
  criteres: { nom: 'Caisse', id_commune: COMMUNE, actif_lib: choix('Statut', ['', 'Tous'], ['Active', 'Active'], ['Fermée', 'Fermée']) },
  colonnes: {
    nom: 'Caisse',
    nom_commune: 'Commune',
    type_lib: 'Type',
    entrees: 'Entrées (Ar)',
    sorties: 'Sorties (Ar)',
    solde: 'Solde (Ar)',
    actif_lib: 'Statut',
  },
  liens: { nom: 'tresorerie/caisse-fiche' },
  somme: { solde: 'Argent en caisse (Ar)' },
  ordre: 'nom_commune, id',
  boutons: [bouton('Nouvelle caisse', 'tresorerie/caisse-saisie')],
});

/** tresorerie/caisse-saisie : creation et modification d'une caisse. */
export const CaisseSaisie = pageSaisie({
  titre: 'Nouvelle caisse',
  titreModif: "Modification d'une caisse",
  classe: 'caisse.Caisse',
  nomtable: 'CAISSE_COMMUNE',
  champs: {
    nom: 'Nom de la caisse',
    id_commune: COMMUNE,
    type_caisse: choix('Type', ['ESPECES', 'Espèces'], ['BANQUE', 'Compte bancaire'], ['MOBILE_MONEY', 'Mobile money']),
    solde_initial: "Solde à l'ouverture (Ar)",
    actif: choix('Statut', ['1', 'Active'], ['0', 'Fermée (elle doit être vide)']),
  },
  retour: 'tresorerie/caisse-fiche',
});

/** tresorerie/caisse-fiche : solde et mouvements d'une caisse. */
export const CaisseFiche = pageFiche({
  titre: (c) => c.nom,
  classe: 'caisse.CaisseLib',
  retour: 'tresorerie/caisse-liste',
  bandeau: (c) => el('div.alert', { class: c.solde < 0 ? 'alert-danger' : 'alert-info' }, 'Solde : ', el('b', ariary(c.solde))),
  champs: {
    nom: 'Caisse',
    nom_commune: 'Commune',
    type_lib: 'Type',
    solde_initial: "Solde à l'ouverture (Ar)",
    entrees: 'Entrées (Ar)',
    sorties: 'Sorties (Ar)',
    actif_lib: 'Statut',
  },
  modifier: 'tresorerie/caisse-saisie',
  supprimer: { classe: 'caisse.Caisse', question: 'Supprimer cette caisse ?' },
  onglets: [
    onglet(
      'mouvements',
      'Mouvements',
      ongletListe({
        titre: 'Mouvements de caisse',
        classe: 'caisse.Journal',
        filtres: (id) => ({ eq_id_caisse: id }),
        criteres: { date_mouvement: intervalle('Date du', 'au'), libelle: 'Opération' },
        ordre: 'date_mouvement desc, id desc',
        colonnes: {
          date_mouvement: 'Date',
          nature_lib: 'Nature',
          libelle: 'Opération',
          mode_lib: 'Mode',
          entree: 'Entrée (Ar)',
          sortie: 'Sortie (Ar)',
          etat_lib: 'État',
        },
        liens: { date_mouvement: 'tresorerie/mouvement-fiche' },
        vide: 'Aucun mouvement',
      }),
    ),
  ],
});
