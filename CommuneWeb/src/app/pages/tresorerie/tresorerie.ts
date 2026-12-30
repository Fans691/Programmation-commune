// Tresorerie : journal, operations diverses, virements et caisses de la commune. Recettes et depenses : budget.ts.

import {
  annulation,
  apj,
  ariary,
  attention,
  aujourdhui,
  bouton,
  choix,
  contenu,
  danger,
  info,
  intervalle,
  onglet,
  ongletListe,
  pageAction,
  pageFiche,
  pageListe,
  pageSaisie,
  versNombre,
} from '../../apj';
import { COMMUNE, caisses, valide } from '../commerce/commun';
import { RecuImprime } from '../commerce/recu';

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
  message: (m) => [
    m.etat === 0 && attention('Mouvement annulé : il n’a plus d’effet sur la caisse.'),
    m.id_acte && info('Acte payé : cette recette vient du registre des actes.'),
  ],
  champs: {
    date_mouvement: 'Date',
    libelle: 'Opération',
    nature_lib: 'Nature',
    montant: 'Montant (Ar)',
    mode_lib: 'Mode de paiement',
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
  onglets: [
    onglet(
      'recu',
      'Reçu (impression)',
      contenu(RecuImprime, async (id) => ({ mouvement: (await apj.objet('caisse.Journal', id)).objet })),
    ),
  ],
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
  },
  caches: ['nature', 'mode_paiement', 'id_facture_client', 'id_facture_achat', 'id_mouvement_lie', 'etat', 'iduser'],
  retour: 'tresorerie/mouvement-fiche',
});

/** tresorerie/virement-saisie : argent passe d'une caisse a une autre (versement a la banque...). */
export const VirementSaisie = pageAction({
  titre: 'Virement entre caisses',
  precedent: { page: 'tresorerie/journal' },
  texte:
    'Passage d’une caisse à une autre de la même commune (versement des espèces à la banque...). Ce n’est ni une recette ni une dépense.',
  champs: {
    id_depart: { ...caisses(), libelle: 'De la caisse' },
    id_arrivee: { ...caisses(), libelle: 'Vers la caisse', estVide: true },
    montant: 'Montant (Ar)',
    date_mouvement: { libelle: 'Date', saisie: 'date', defaut: aujourdhui },
  },
  libelle: 'Enregistrer le virement',
  action: (v) => apj.executer('caisse.MouvementCaisse', 'virer', { ...v, montant: versNombre(v['montant']) }),
  apres: { page: 'tresorerie/journal' },
});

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
  message: (c) => (c.solde < 0 ? danger : info)(`Solde : **${ariary(c.solde)}**`),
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
