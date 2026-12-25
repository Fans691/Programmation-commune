// Factures des clients : liste, saisie, fiche (articles, livraisons, paiements, avoirs, document), livraison et avoir.

import {
  ChampLigne,
  Enfant,
  Ligne,
  ParamsPage,
  apj,
  ariary,
  aujourdhui,
  bouton,
  choix,
  el,
  formulaireLignes,
  intervalle,
  methode,
  nombre,
  onglet,
  ongletListe,
  pageFiche,
  pageListe,
  pageSaisieLignes,
  titre,
  validation,
} from '../../apj';
import {
  ARTICLE_VENDU,
  CLIENT,
  COMMUNE,
  FICHE_CLIENT,
  MONTANT_TTC,
  PRIX,
  VENTE,
  bandeauFacture,
  brouillon,
  montantTtc,
  ongletPaiements,
  pagePaiement,
  pageReglement,
  quantite,
  tableauArticles,
  totaux,
  valide,
} from '../commerce/commun';
import { clientImprime, documentImprime, totauxDocument } from '../commerce/document';

// ===================== liste =====================

/** vente/facture-liste : factures des clients (vue VENTE_FACTURE_LIB), avec leur paiement et leur livraison. */
export const FactureListe = pageListe({
  titre: 'Factures des clients',
  classe: 'vente.FactureLib',
  filtres: { eq_type_facture: 'FACTURE' },
  criteres: {
    numero: 'Numéro',
    nom_client: 'Client',
    date_facture: intervalle('Date du', 'au'),
    situation: choix(
      'Paiement',
      ['', 'Tous'],
      ['Brouillon', 'Brouillon'],
      ['Impayée', 'Impayée'],
      ['Payée en partie', 'Payée en partie'],
      ['Soldée', 'Soldée'],
      ['À rembourser', 'À rembourser'],
    ),
    livraison: choix(
      'Livraison',
      ['', 'Toutes'],
      ['À livrer', 'À livrer'],
      ['En partie', 'En partie'],
      ['Livrée', 'Livrée'],
      ['Sans livraison', 'Sans livraison'],
    ),
    id_commune: COMMUNE,
  },
  colonnes: {
    numero_lib: 'N°',
    date_facture: 'Date',
    nom_client: 'Client',
    montant_ttc: 'Montant TTC',
    montant_reste: 'Reste à payer',
    situation: 'Paiement',
    livraison: 'Livraison',
  },
  liens: { numero_lib: 'vente/facture-fiche', nom_client: FICHE_CLIENT },
  somme: { montant_ttc: 'Total TTC (Ar)', montant_reste: 'Reste à payer (Ar)' },
  ordre: 'date_facture desc, id desc',
  boutons: [bouton('Nouvelle vente', 'vente/facture-saisie')],
});

// ===================== saisie =====================

/** Lignes d'une commande encore a facturer, reprises dans la facture avec leurs prix. */
async function depuisCommande(p: ParamsPage) {
  if (!p['id_commande']) return null;
  const [{ objet: commande }, lignes] = await Promise.all([
    apj.objet('vente.CommandeLib', p['id_commande']),
    apj.tout('vente.CommandeLigneLib', { eq_id_commande: p['id_commande'], ordre: 'id' }),
  ]);
  return {
    entete: { id_commande: commande.id, id_commune: commande.id_commune, id_client: commande.id_client },
    lignes: lignes
      .filter((l) => l.reste_a_facturer > 0)
      .map((l) => ({ ...l, id: '', id_commande_ligne: l.id, quantite: l.reste_a_facturer })),
  };
}

/**
 * vente/facture-saisie : nouvelle vente (?id_client= ou ?id_commande= : reste a facturer d'une commande) et modification
 * d'un brouillon (&acte=update&id=). La colonne « Disponible » donne le stock vendable dans la commune choisie.
 */
export async function FactureSaisie(p: ParamsPage): Promise<Enfant> {
  const modification = p['acte'] === 'update';
  const stock = await apj.tout('stock.EtatStock');
  const disponible = new Map(stock.map((s) => [s.id_commune + '|' + s.id_article, Number(s.disponible)]));

  // article d'une ligne de commande : il ne se change pas
  const article: ChampLigne = { ...ARTICLE_VENDU, fige: (l) => !!l.id_commande_ligne };
  const page = pageSaisieLignes({
    titre: '',
    classe: 'vente.Facture',
    champs: {
      id_commune: COMMUNE,
      id_client: CLIENT,
      date_facture: { libelle: 'Date de la facture', defaut: aujourdhui },
      date_echeance: 'Échéance de paiement (vide = le jour même)',
      remarque: 'Remarque',
    },
    lignes: {
      titre: 'Articles et services vendus',
      classe: 'vente.FactureLigne',
      lecture: 'vente.FactureLigneLib',
      liaison: 'id_facture',
      champs: { id_article: article, ...PRIX },
      calculs: {
        disponible: [
          'Disponible',
          (l, facture) => (Number(l.est_stocke) === 1 ? nombre(disponible.get(facture.id_commune + '|' + l.id_article) ?? 0) : '—'),
        ],
        montant: MONTANT_TTC,
      },
      totaux,
    },
    depart: depuisCommande,
    retour: 'vente/facture-fiche',
  });
  return [
    titre(modification ? "Modification d'une facture" : 'Nouvelle vente', 'vente/facture-liste'),
    el(
      'p',
      'Le client est un habitant d’une des communes. La facture est enregistrée en brouillon : elle se vérifie, puis se valide depuis sa fiche.',
    ),
    await formulaireLignes(page, modification ? p['id'] : undefined, p),
  ];
}

// ===================== fiche =====================

/** Onglet « Articles » : lignes de la facture, ce qui est livre et ce qu'un avoir a repris. */
async function Articles(id: string): Promise<Enfant> {
  const lignes = await apj.tout('vente.FactureLigneLib', { eq_id_facture: id, ordre: 'id' });
  const avoir = lignes[0]?.type_facture === 'AVOIR';
  const suivi: Record<string, string> =
    lignes[0]?.etat === 11 && !avoir ? { quantite_livree: 'Livré', quantite_avoir: 'Repris (avoir)' } : {};
  return el('div.box-body', tableauArticles(lignes, suivi));
}

/** Onglet « Document (impression) » : facture ou avoir. */
async function DocumentFacture(id: string): Promise<Enfant> {
  const [{ objet: f }, lignes] = await Promise.all([
    apj.objet('vente.FactureLib', id),
    apj.tout('vente.FactureLigneLib', { eq_id_facture: id, ordre: 'id' }),
  ]);
  const avoir = f.type_facture === 'AVOIR';
  const suivi: [string, string][] =
    avoir || f.etat !== 11
      ? []
      : [
          ...(f.montant_avoir > 0 ? ([['Avoirs', ariary(f.montant_avoir)]] as [string, string][]) : []),
          ['Payé', ariary(f.montant_paye)],
          ['Reste à payer', ariary(f.montant_reste)],
        ];
  return documentImprime({
    titre: avoir ? 'AVOIR' : 'FACTURE',
    numero: f.numero_lib,
    id_commune: f.id_commune,
    infos: [
      ['Date', f.date_facture],
      ['Échéance', avoir ? null : f.date_echeance],
      ['Commande', f.numero_commande],
      ['Facture corrigée', f.numero_origine],
    ],
    tiers: await clientImprime(f.id_client),
    lignes,
    totaux: [...totauxDocument(lignes), ...suivi],
    arrete: avoir ? 'Arrêté le présent avoir à la somme de' : 'Arrêtée la présente facture à la somme de',
    remarque: f.remarque,
    signatures: ['Le client', 'Pour la commune'],
    filigrane: f.etat === 1 ? 'BROUILLON' : f.etat === 0 ? 'ANNULÉE' : null,
  });
}

/** vente/facture-fiche : ce qui reste a payer et a livrer, actions selon l'etat, onglets. */
export const FactureFiche = pageFiche({
  titre: (f) => (f.numero ? 'Facture ' + f.numero : 'Facture (brouillon)'),
  classe: 'vente.FactureLib',
  retour: 'vente/facture-liste',
  bandeau: (f) =>
    brouillon(f)
      ? el(
          'div.alert.alert-warning',
          'Brouillon de ',
          el('b', ariary(f.montant_ttc)),
          '. « Valider » donne son numéro à la facture et réserve le stock ; « Vente comptant » la valide, livre les articles et encaisse le total en espèces, en une fois.',
        )
      : bandeauFacture(VENTE, f, f.reste_a_livrer > 0),
  champs: {
    nom_client: 'Client',
    nom_commune: 'Commune',
    date_facture: 'Date',
    date_echeance: 'Échéance',
    numero_commande: 'Commande',
    montant_ttc: 'Montant TTC (Ar)',
    montant_avoir: 'Avoirs (Ar)',
    montant_paye: 'Payé (Ar)',
    montant_reste: 'Reste à payer (Ar)',
    situation: 'Paiement',
    livraison: 'Livraison',
    remarque: 'Remarque',
  },
  liens: {
    nom_client: FICHE_CLIENT,
    numero_commande: { page: 'vente/commande-fiche', valeur: 'id_commande' },
  },
  modifier: 'vente/facture-saisie',
  supprimer: { classe: 'vente.Facture', question: 'Supprimer ce brouillon ?' },
  modifiable: brouillon,
  boutons: [
    validation('Valider', 'vente.Facture', 'Valider cette facture ? Elle reçoit son numéro et ne sera plus modifiable.', brouillon),
    methode(
      'Vente comptant',
      'vente.Facture',
      'vendreComptant',
      'Valider la facture, livrer les articles et encaisser le total en espèces dans la caisse de la commune ?',
      brouillon,
    ),
    {
      ...bouton('Créer un avoir', 'vente/avoir-saisie', (f) => ({ id_facture: f.id })),
      style: 'secondary',
      si: (f) => valide(f) && f.reste_avoir > 0,
    },
    { ...bouton('Livrer', 'vente/livraison-saisie', (f) => ({ id_facture: f.id })), si: (f) => f.reste_a_livrer > 0 && valide(f) },
    { ...bouton('Rembourser', 'vente/paiement-saisie', (f) => ({ id_facture: f.id })), si: (f) => f.montant_reste < 0 },
    { ...bouton('Encaisser', 'vente/paiement-saisie', (f) => ({ id_facture: f.id })), si: (f) => f.montant_reste > 0 },
  ],
  onglets: [
    onglet('articles', 'Articles', Articles),
    onglet(
      'livraisons',
      'Livraisons',
      ongletListe({
        classe: 'stock.BonLigneLib',
        filtres: (id) => ({ eq_id_facture_client: id }),
        ordre: 'date_bon, id',
        colonnes: {
          numero: 'Bon',
          type_lib: 'Opération',
          date_bon: 'Date',
          designation: 'Article',
          quantite: 'Quantité',
          etat_lib: 'État',
        },
        liens: { numero: { page: 'stock/bon-fiche', valeur: 'id_bon' } },
        outils: false,
        vide: 'Aucune livraison',
      }),
    ),
    onglet('paiements', 'Paiements', ongletPaiements(VENTE)),
    onglet(
      'avoirs',
      'Avoirs',
      ongletListe({
        classe: 'vente.FactureLib',
        filtres: (id) => ({ eq_id_facture_origine: id }),
        ordre: 'date_facture, id',
        colonnes: { numero: 'N°', date_facture: 'Date', montant_ttc: 'Montant TTC', remarque: 'Motif' },
        liens: { numero: 'vente/avoir-fiche' },
        outils: false,
        vide: 'Aucun avoir',
      }),
    ),
    onglet('document', 'Document (impression)', DocumentFacture),
  ],
});

/** vente/paiement-saisie : encaissement ou remboursement d'une facture (?id_facture=). */
export const PaiementSaisie = (p: ParamsPage) => pagePaiement(VENTE, p);

/** vente/reglement : un versement pour plusieurs factures d'un client (?id=). */
export const Reglement = (p: ParamsPage) => pageReglement(VENTE, p);

// ===================== livraison =====================

const LIVRAISON = pageSaisieLignes({
  titre: '',
  classe: 'vente.Livraison',
  champs: {
    date_bon: { libelle: 'Date de livraison', defaut: aujourdhui },
    remarque: 'Remis à, remarque',
  },
  lignes: {
    titre: 'Articles à livrer',
    classe: 'stock.BonLigne',
    liaison: 'id_bon',
    fixes: true,
    requis: 'quantite',
    champs: {
      designation: { libelle: 'Article', saisie: 'affiche' },
      facture: { libelle: 'Facturé', saisie: 'affiche' },
      quantite_livree: { libelle: 'Déjà livré', saisie: 'affiche' },
      reste: { libelle: 'Reste à livrer', saisie: 'affiche' },
      quantite: { libelle: 'Quantité livrée', largeur: '15%' },
    },
  },
  depart: async (p) => {
    const lignes = await apj.tout('vente.FactureLigneLib', { eq_id_facture: p['id_facture'], ordre: 'id' });
    return {
      entete: { id_facture_client: p['id_facture'] },
      lignes: lignes
        .filter((l) => l.reste_a_livrer > 0)
        .map((l) => ({
          id_article: l.id_article,
          id_facture_ligne: l.id,
          designation: l.designation,
          facture: quantite(l),
          quantite_livree: nombre(l.quantite_livree),
          reste: nombre(l.reste_a_livrer),
          quantite: l.reste_a_livrer,
        })),
    };
  },
  retour: 'stock/bon-fiche',
});

/** vente/livraison-saisie : livraison de tout ou partie d'une facture (?id_facture=). */
export async function LivraisonSaisie(p: ParamsPage): Promise<Enfant> {
  const { objet: f } = await apj.objet('vente.FactureLib', p['id_facture'] ?? '');
  return [
    titre('Livraison de la facture ' + f.numero_lib, 'vente/facture-fiche', { id: f.id }),
    el(
      'div.alert.alert-info',
      'Client : ',
      el('b', f.nom_client),
      '. Diminuez une quantité pour une livraison partielle ; le reste se livrera plus tard.',
    ),
    await formulaireLignes(LIVRAISON, undefined, p),
  ];
}

/** vente/livraison-liste : bons de livraison (vue STOCK_BON_LIB). */
export const LivraisonListe = pageListe({
  titre: 'Livraisons aux clients',
  texte: 'Une livraison se fait depuis la fiche de la facture (bouton « Livrer »).',
  classe: 'stock.BonLib',
  filtres: { eq_type_bon: 'LIVRAISON' },
  criteres: {
    numero: 'Numéro',
    nom_tiers: 'Client',
    numero_origine: 'Facture',
    date_bon: intervalle('Date du', 'au'),
    etat: choix('État', ['', 'Tous'], ['11', 'Validé'], ['0', 'Annulé']),
    id_commune: COMMUNE,
  },
  colonnes: {
    numero: 'N°',
    date_bon: 'Date',
    nom_tiers: 'Client',
    numero_origine: 'Facture',
    nb_article: 'Articles',
    remarque: 'Remarque',
    etat_lib: 'État',
  },
  liens: { numero: 'stock/bon-fiche', numero_origine: { page: 'vente/facture-fiche', valeur: 'id_facture_client' } },
  ordre: 'date_bon desc, id desc',
  boutons: [{ ...bouton('Factures à livrer', 'vente/facture-liste', { crit_livraison: 'À livrer' }), style: 'secondary' }],
});

// ===================== avoir =====================

/** Lignes d'un avoir : ce qui est encore facture, quantite a reprendre a saisir. Aussi utilise par les avoirs des fournisseurs. */
export const LIGNES_AVOIR: Record<string, string | ChampLigne> = {
  designation: { libelle: 'Article', saisie: 'affiche' },
  facture: { libelle: 'Encore facturé', saisie: 'affiche' },
  quantite: { libelle: "Quantité de l'avoir", largeur: '15%' },
};

/** Ligne d'avoir reprise d'une ligne de facture : le prix et les taux de la facture sont gardes. */
export const ligneAvoir = (l: Ligne): Ligne => ({
  id_article: l.id_article,
  id_ligne_origine: l.id,
  designation: l.designation,
  prix_unitaire: l.prix_unitaire,
  remise: l.remise,
  tva: l.tva,
  facture: quantite(l, 'reste_avoir'),
  quantite: l.reste_avoir,
});

const AVOIR = pageSaisieLignes({
  titre: '',
  classe: 'vente.Avoir',
  champs: {
    date_facture: { libelle: "Date de l'avoir", defaut: aujourdhui },
    retour_stock: {
      ...choix('Marchandise déjà livrée', ['1', 'Rendue par le client : elle revient en stock'], ['0', 'Gardée par le client']),
      defaut: '1',
    },
    remarque: 'Motif (obligatoire)',
  },
  lignes: {
    titre: 'Articles repris',
    classe: 'vente.FactureLigne',
    liaison: 'id_facture',
    fixes: true,
    requis: 'quantite',
    champs: LIGNES_AVOIR,
    calculs: { montant: MONTANT_TTC },
    totaux: (lignes) => [["Montant de l'avoir", ariary(lignes.reduce((s, l) => s + montantTtc(l), 0))]],
  },
  depart: async (p) => {
    const lignes = await apj.tout('vente.FactureLigneLib', { eq_id_facture: p['id_facture'], ordre: 'id' });
    return { entete: { id_facture_origine: p['id_facture'] }, lignes: lignes.filter((l) => l.reste_avoir > 0).map(ligneAvoir) };
  },
  question: 'Enregistrer cet avoir ? Il est définitif : il reçoit son numéro et ne se modifie plus.',
  retour: 'vente/avoir-fiche',
});

/** vente/avoir-saisie : avoir sur tout ou partie d'une facture validee (?id_facture=). */
export async function AvoirSaisie(p: ParamsPage): Promise<Enfant> {
  const { objet: f } = await apj.objet('vente.FactureLib', p['id_facture'] ?? '');
  return [
    titre('Avoir sur la facture ' + f.numero, 'vente/facture-fiche', { id: f.id }),
    el(
      'div.alert.alert-info',
      'Client : ',
      el('b', f.nom_client),
      `, reste à payer ${ariary(f.montant_reste)}. L'avoir est définitif : il diminue ce que le client doit ; si la facture est déjà payée, la différence se rembourse ou sert à payer une autre facture.`,
    ),
    await formulaireLignes(AVOIR, undefined, p),
  ];
}

/** vente/avoir-liste : avoirs des clients. */
export const AvoirListe = pageListe({
  titre: 'Avoirs des clients',
  texte: "Un avoir se crée depuis la fiche d'une facture validée (bouton « Créer un avoir »).",
  classe: 'vente.FactureLib',
  filtres: { eq_type_facture: 'AVOIR' },
  criteres: {
    numero: 'Numéro',
    nom_client: 'Client',
    numero_origine: 'Facture',
    date_facture: intervalle('Date du', 'au'),
    id_commune: COMMUNE,
  },
  colonnes: {
    numero: 'N°',
    date_facture: 'Date',
    nom_client: 'Client',
    numero_origine: 'Facture',
    montant_ttc: 'Montant TTC',
    remarque: 'Motif',
  },
  liens: {
    numero: 'vente/avoir-fiche',
    nom_client: FICHE_CLIENT,
    numero_origine: { page: 'vente/facture-fiche', valeur: 'id_facture_origine' },
  },
  somme: { montant_ttc: 'Total TTC (Ar)' },
  ordre: 'date_facture desc, id desc',
});

/** vente/avoir-fiche : un avoir et son document. */
export const AvoirFiche = pageFiche({
  titre: (a) => 'Avoir ' + a.numero,
  classe: 'vente.FactureLib',
  retour: 'vente/avoir-liste',
  champs: {
    nom_client: 'Client',
    nom_commune: 'Commune',
    date_facture: 'Date',
    numero_origine: 'Facture corrigée',
    montant_ttc: 'Montant TTC (Ar)',
    remarque: 'Motif',
  },
  liens: {
    nom_client: FICHE_CLIENT,
    numero_origine: { page: 'vente/facture-fiche', valeur: 'id_facture_origine' },
  },
  boutons: [{ ...bouton('Voir la facture', 'vente/facture-fiche', (a) => ({ id: a.id_facture_origine })), style: 'secondary' }],
  onglets: [onglet('articles', 'Articles repris', Articles), onglet('document', 'Document (impression)', DocumentFacture)],
});
