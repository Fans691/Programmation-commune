// Stock : etat par commune, mouvements, bons (livraison, reception, retour, ajustement), entrees, sorties et inventaire.

import {
  Enfant,
  Ligne,
  ParamsPage,
  annulation,
  apj,
  aujourdhui,
  bouton,
  choix,
  el,
  formulaireLignes,
  intervalle,
  liste,
  nombre,
  onglet,
  pageFiche,
  pageListe,
  pageSaisieLignes,
  tableau,
  titre,
} from '../../apj';
import { COMMUNE, quantite, valide } from '../commerce/commun';
import { documentImprime } from '../commerce/document';

/** stock/etat-liste : quantite, reserve et disponible par commune et par article (vue STOCK_ETAT). */
export const EtatListe = pageListe({
  titre: 'État du stock',
  texte: 'Disponible = en stock − vendu et pas encore livré. Calculé depuis les bons de stock.',
  classe: 'stock.EtatStock',
  criteres: {
    nom_article: 'Article',
    nom_categorie: 'Catégorie',
    situation: choix(
      'Situation',
      ['', 'Toutes'],
      ['Suffisant', 'Suffisant'],
      ['Sous le seuil', 'Sous le seuil d’alerte'],
      ['Rupture', 'Rupture'],
    ),
    id_commune: COMMUNE,
  },
  colonnes: {
    nom_article: 'Article',
    nom_commune: 'Commune',
    quantite: 'En stock',
    reserve: 'Vendu à livrer',
    disponible: 'Disponible',
    valeur: 'Valeur (Ar)',
    situation: 'Situation',
  },
  liens: { nom_article: { page: 'stock/article-fiche', valeur: 'id_article' } },
  somme: { valeur: 'Valeur du stock (Ar)' },
  ordre: 'nom_article, nom_commune',
  boutons: [
    bouton('Entrée, sortie, inventaire', 'stock/ajustement-saisie'),
    { ...bouton('Mouvements', 'stock/mouvement-liste'), style: 'secondary' },
  ],
});

/** stock/mouvement-liste : toutes les entrees et sorties de stock (vue STOCK_BON_LIGNE_LIB). */
export const MouvementListe = pageListe({
  titre: 'Mouvements de stock',
  classe: 'stock.BonLigneLib',
  criteres: {
    nom_article: 'Article',
    type_bon: choix(
      'Opération',
      ['', 'Toutes'],
      ['LIVRAISON', 'Livraison'],
      ['RECEPTION', 'Réception'],
      ['RETOUR_CLIENT', 'Retour du client'],
      ['RETOUR_FOURNISSEUR', 'Retour au fournisseur'],
      ['ENTREE_DIVERSE', 'Entrée diverse'],
      ['SORTIE_DIVERSE', 'Sortie diverse'],
      ['INVENTAIRE', 'Inventaire'],
    ),
    date_bon: intervalle('Date du', 'au'),
    nom_tiers: 'Client ou fournisseur',
    id_commune: COMMUNE,
  },
  colonnes: {
    date_bon: 'Date',
    numero: 'Bon',
    type_lib: 'Opération',
    nom_article: 'Article',
    entree: 'Entrée',
    sortie: 'Sortie',
    nom_commune: 'Commune',
  },
  liens: { numero: { page: 'stock/bon-fiche', valeur: 'id_bon' }, nom_article: { page: 'stock/article-fiche', valeur: 'id_article' } },
  ordre: 'date_bon desc, id desc',
  boutons: [bouton('Entrée, sortie, inventaire', 'stock/ajustement-saisie')],
});

// ===================== entree, sortie, inventaire =====================

/**
 * stock/ajustement-saisie : mouvement qui ne vient ni d'une vente ni d'un achat. Inventaire : on saisit la quantite
 * comptee, l'ecart avec le stock calcule est corrige.
 */
export async function AjustementSaisie(p: ParamsPage): Promise<Enfant> {
  const stock = new Map((await apj.tout('stock.EtatStock')).map((s) => [s.id_commune + '|' + s.id_article, Number(s.quantite)]));
  const page = pageSaisieLignes({
    titre: '',
    classe: 'stock.Ajustement',
    champs: {
      type_bon: choix(
        'Opération',
        ['ENTREE_DIVERSE', 'Entrée (don, stock de départ)'],
        ['SORTIE_DIVERSE', 'Sortie (consommation d’un service, perte)'],
        ['INVENTAIRE', 'Inventaire (quantité comptée)'],
      ),
      id_commune: COMMUNE,
      date_bon: { libelle: 'Date', defaut: aujourdhui },
      remarque: 'Motif (obligatoire)',
    },
    lignes: {
      titre: 'Articles',
      classe: 'stock.BonLigne',
      liaison: 'id_bon',
      champs: {
        id_article: {
          ...liste('Article', 'article.ArticleLib', 'nom_complet', { criteres: { eq_actif: 1, eq_est_stocke: 1 } }),
          recopier: { designation: 'libelle', prix_unitaire: 'prix_achat' },
          largeur: '40%',
        },
        quantite: { libelle: 'Quantité (ou quantité comptée)', largeur: '20%' },
        prix_unitaire: { libelle: 'Valeur unitaire (Ar), pour une entrée', largeur: '20%' },
      },
      calculs: { stock: ['En stock', (l, bon) => nombre(stock.get(bon.id_commune + '|' + l.id_article) ?? 0)] },
    },
    retour: 'stock/bon-fiche',
  });
  return [
    titre('Entrée, sortie ou inventaire', 'stock/etat-liste'),
    el('p', "L'opération prend effet dès l'enregistrement. En cas d'erreur, elle s'annule depuis la fiche du bon."),
    await formulaireLignes(page, undefined, p),
  ];
}

// ===================== fiche d'un bon =====================

const TITRES: Record<string, string> = {
  LIVRAISON: 'Bon de livraison',
  RECEPTION: 'Bon de réception',
  RETOUR_CLIENT: 'Retour du client',
  RETOUR_FOURNISSEUR: 'Retour au fournisseur',
  ENTREE_DIVERSE: 'Entrée de stock',
  SORTIE_DIVERSE: 'Sortie de stock',
  INVENTAIRE: 'Inventaire',
};

const SIGNATURES: Record<string, string[]> = {
  LIVRAISON: ['Reçu par le client', 'Pour la commune'],
  RECEPTION: ['Le fournisseur', 'Reçu pour la commune'],
  RETOUR_CLIENT: ['Le client', 'Reçu pour la commune'],
  RETOUR_FOURNISSEUR: ['Reçu par le fournisseur', 'Pour la commune'],
};

const deType =
  (...types: string[]) =>
  (b: Ligne) =>
    valide(b) && types.includes(b.type_bon);

async function Articles(id: string): Promise<Enfant> {
  const lignes = await apj.tout('stock.BonLigneLib', { eq_id_bon: id, ordre: 'id' });
  return el(
    'div.box-body',
    tableau(
      {
        colonnes: { designation: 'Article', nombre: 'Quantité', entree: 'Entrée en stock', sortie: 'Sortie du stock' },
        liens: { designation: { page: 'stock/article-fiche', valeur: 'id_article' } },
      },
      lignes.map((l) => ({ ...l, nombre: quantite(l) })),
      { condense: true },
    ),
    lignes.some((l) => l.est_stocke !== 1) &&
      el('p.help-block', 'Un service n’a pas d’effet sur le stock : le bon atteste que le travail est fait.'),
  );
}

async function DocumentBon(id: string): Promise<Enfant> {
  const [{ objet: b }, lignes] = await Promise.all([
    apj.objet('stock.BonLib', id),
    apj.tout('stock.BonLigneLib', { eq_id_bon: id, ordre: 'id' }),
  ]);
  return documentImprime({
    titre: TITRES[b.type_bon].toUpperCase(),
    numero: b.numero,
    id_commune: b.id_commune,
    infos: [
      ['Date', b.date_bon],
      ['Document', b.numero_origine],
      ['Référence', b.reference],
    ],
    tiers: b.nom_tiers
      ? { titre: ['LIVRAISON', 'RETOUR_CLIENT'].includes(b.type_bon) ? 'Client' : 'Fournisseur', lignes: [b.nom_tiers] }
      : undefined,
    lignes,
    prix: false,
    remarque: b.remarque,
    signatures: SIGNATURES[b.type_bon] ?? ['Pour la commune'],
    filigrane: b.etat === 0 ? 'ANNULÉ' : null,
  });
}

/** stock/bon-fiche : tout bon de stock ; il s'annule s'il ne depend pas d'un avoir ou d'une facture directe. */
export const BonFiche = pageFiche({
  titre: (b) => `${TITRES[b.type_bon]} ${b.numero}`,
  classe: 'stock.BonLib',
  retour: 'stock/mouvement-liste',
  bandeau: (b) => b.etat === 0 && el('div.alert.alert-warning', 'Bon annulé : il n’a plus d’effet sur le stock.'),
  champs: {
    type_lib: 'Opération',
    nom_commune: 'Commune',
    date_bon: 'Date',
    nom_tiers: 'Client ou fournisseur',
    numero_origine: 'Facture ou commande',
    reference: 'Référence',
    remarque: 'Remarque',
    etat_lib: 'État',
  },
  boutons: [
    annulation(
      'Annuler cette livraison',
      'vente.Livraison',
      'Annuler cette livraison ? Les articles reviennent en stock.',
      deType('LIVRAISON'),
    ),
    annulation(
      'Annuler cette réception',
      'achat.Reception',
      'Annuler cette réception ? Les articles sortent du stock.',
      (b) => deType('RECEPTION')(b) && !b.id_facture_achat,
    ),
    annulation(
      'Annuler cette opération',
      'stock.Ajustement',
      'Annuler cette opération ? Son effet sur le stock est retiré.',
      deType('ENTREE_DIVERSE', 'SORTIE_DIVERSE', 'INVENTAIRE'),
    ),
    {
      ...bouton('Voir la facture', 'vente/facture-fiche', (b) => ({ id: b.id_facture_client })),
      style: 'secondary',
      si: (b) => b.type_bon === 'LIVRAISON',
    },
    {
      ...bouton("Voir l'avoir", 'vente/avoir-fiche', (b) => ({ id: b.id_facture_client })),
      style: 'secondary',
      si: (b) => b.type_bon === 'RETOUR_CLIENT',
    },
    {
      ...bouton('Voir le bon de commande', 'achat/commande-fiche', (b) => ({ id: b.id_commande_achat })),
      style: 'secondary',
      si: (b) => !!b.id_commande_achat,
    },
    {
      ...bouton('Voir la facture', 'achat/facture-fiche', (b) => ({ id: b.id_facture_achat })),
      style: 'secondary',
      si: (b) => b.type_bon === 'RECEPTION' && !!b.id_facture_achat,
    },
    {
      ...bouton("Voir l'avoir", 'achat/avoir-fiche', (b) => ({ id: b.id_facture_achat })),
      style: 'secondary',
      si: (b) => b.type_bon === 'RETOUR_FOURNISSEUR',
    },
  ],
  onglets: [onglet('articles', 'Articles', Articles), onglet('document', 'Document (impression)', DocumentBon)],
});
