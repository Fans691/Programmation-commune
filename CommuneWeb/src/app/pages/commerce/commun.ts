// Elements communs aux ventes et aux achats : articles des formulaires, montants, paiement d'une facture.

import {
  ChampLigne,
  Ligne,
  Messages,
  apj,
  ariary,
  attention,
  aujourdhui,
  choix,
  info,
  liste,
  nombre,
  ongletListe,
  pageAction,
  pageSaisie,
  recharger,
  somme,
  succes,
  versNombre,
} from '../../apj';

/** Document cree, pas encore valide : modifiable, supprimable. */
export const brouillon = (document: Ligne) => document.etat === 1;
/** Document valide : definitif. */
export const valide = (document: Ligne) => document.etat === 11;

/** Liste des communes (toute vente, tout achat appartient a une commune). */
export const COMMUNE = liste('Commune', 'commune.Commune', 'nom');

/** Client d'une vente ou d'un devis : une personne du registre qui habite une des communes. */
export const CLIENT = liste('Client', 'personne.PersonneLib', 'nom_complet', { vide: true, criteres: { eq_statut: 'Resident' } });

/** Lien sur le nom du client : sa fiche dans le registre. */
export const FICHE_CLIENT = { page: 'commune/personne-fiche', valeur: 'id_client' };

/** Liste des caisses ouvertes, celle de la commune d'abord : « Caisse Commune Antananarivo (solde 24 000 Ar) ». */
export const caisses = (idCommune?: string) =>
  liste('Caisse', 'caisse.CaisseLib', 'nom_solde', { criteres: { eq_actif: 1, eq_id_commune: idCommune, ordre: 'nom_commune, id' } });

// ===================== articles d'un document =====================

/** Colonne « Article » d'un formulaire : le prix, la TVA et la designation de l'article choisi sont repris dans la ligne. */
export const ARTICLE_VENDU: ChampLigne = {
  ...liste('Article ou service', 'article.ArticleLib', 'nom_complet', { criteres: { eq_actif: 1, ne_usage_article: 'ACHAT' } }),
  recopier: { designation: 'libelle', prix_unitaire: 'prix_vente', tva: 'tva', est_stocke: 'est_stocke' },
  largeur: '26%',
};

export const ARTICLE_ACHETE: ChampLigne = {
  ...liste('Article ou service', 'article.ArticleLib', 'nom_complet', { criteres: { eq_actif: 1, ne_usage_article: 'VENTE' } }),
  recopier: { designation: 'libelle', prix_unitaire: 'prix_achat', tva: 'tva', est_stocke: 'est_stocke' },
  largeur: '26%',
};

/** Colonnes de prix d'un formulaire (devis, facture, bon de commande). */
export const PRIX: Record<string, string | ChampLigne> = {
  designation: { libelle: 'Désignation', largeur: '20%' },
  quantite: { libelle: 'Quantité', defaut: '1', largeur: '9%' },
  prix_unitaire: { libelle: 'Prix unitaire (Ar)', largeur: '12%' },
  remise: { libelle: 'Remise (%)', largeur: '7%' },
  tva: { libelle: 'TVA (%)', largeur: '7%' },
};

/** Montant hors taxe d'une ligne, en ariary entiers : meme calcul que commerce.LigneDocument, qui fait foi a l'enregistrement. */
export function montantHt(l: Ligne): number {
  return Math.round((versNombre(l.quantite) * versNombre(l.prix_unitaire) * (100 - versNombre(l.remise))) / 100);
}

export function montantTtc(l: Ligne): number {
  const ht = montantHt(l);
  return ht + Math.round((ht * versNombre(l.tva)) / 100);
}

/** Colonne calculee « Montant TTC » et totaux d'un formulaire. */
export const MONTANT_TTC: [string, (l: Ligne) => string] = ['Montant TTC', (l) => ariary(montantTtc(l))];

export function totaux(lignes: Ligne[]): [string, string][] {
  const ht = lignes.reduce((s, l) => s + montantHt(l), 0);
  const ttc = lignes.reduce((s, l) => s + montantTtc(l), 0);
  return ttc === ht
    ? [['Total', ariary(ttc)]]
    : [
        ['Total HT', ariary(ht)],
        ['TVA', ariary(ttc - ht)],
        ['Total TTC', ariary(ttc)],
      ];
}

/** Quantite avec son unite : « 10 Pièce ». */
export function quantite(l: Ligne, champ = 'quantite'): string {
  return nombre(l[champ]) + (l.unite ? ' ' + l.unite : '');
}

// ===================== paiement d'une facture =====================

/** Modes de paiement (CAISSE_MOUVEMENT.MODE_PAIEMENT). */
export const MODE_PAIEMENT = choix(
  'Mode de paiement',
  ['ESPECES', 'Espèces'],
  ['CHEQUE', 'Chèque'],
  ['VIREMENT', 'Virement'],
  ['MOBILE_MONEY', 'Mobile money'],
);

/** Ce qui distingue les deux cotes : une vente fait entrer l'argent, un achat le fait sortir. */
export interface Cote {
  /** module des classes et des pages : 'vente' ou 'achat' */
  module: 'vente' | 'achat';
  /** champ du mouvement de caisse qui porte la facture */
  champFacture: string;
  champTiers: string;
  nomTiers: string;
  /** le client (une personne du registre) ou le fournisseur : sa classe, sa fiche, l'onglet de ses factures */
  classeTiers: string;
  ficheTiers: string;
  ongletFactures: string;
  payer: string;
  rembourser: string;
}

export const VENTE: Cote = {
  module: 'vente',
  champFacture: 'id_facture_client',
  champTiers: 'id_client',
  nomTiers: 'nom_client',
  classeTiers: 'personne.PersonneLib',
  ficheTiers: FICHE_CLIENT.page,
  ongletFactures: 'personne-factures',
  payer: 'Encaisser',
  rembourser: 'Rembourser le client',
};

export const ACHAT: Cote = {
  module: 'achat',
  champFacture: 'id_facture_achat',
  champTiers: 'id_fournisseur',
  nomTiers: 'nom_fournisseur',
  classeTiers: 'achat.FournisseurLib',
  ficheTiers: 'achat/fournisseur-fiche',
  ongletFactures: 'factures',
  payer: 'Payer le fournisseur',
  rembourser: 'Remboursement reçu',
};

/** Fiche d'une piece : un avoir n'ouvre pas la page des factures. Lien d'une colonne : { page: fichePiece(VENTE), valeur: 'id_facture' }. */
export const fichePiece = (cote: Cote) => (piece: Ligne) =>
  cote.module + (piece.type_facture === 'AVOIR' ? '/avoir-fiche' : '/facture-fiche');

/** Champs du mouvement de caisse calcules par le metier, jamais saisis. */
const CACHES = ['id_facture_client', 'id_facture_achat', 'id_mouvement_lie', 'sens', 'nature', 'libelle', 'etat', 'iduser'];

/**
 * Page de paiement d'une facture (?id_facture=) : le sens vient de ce qui reste. Reste positif : paiement ; negatif
 * (avoir sur une facture deja payee) : remboursement. Un paiement partiel est possible.
 */
export function pagePaiement(cote: Cote) {
  return pageSaisie(async (p) => {
    const { objet: f } = await apj.objet(cote.module + '.FactureLib', p['id_facture']);
    const reste = Number(f.montant_reste);
    const montant = Math.abs(reste);
    return {
      titre: `${reste < 0 ? cote.rembourser : cote.payer} : facture ${f.numero}`,
      precedent: { page: cote.module + '/facture-fiche', params: { id: f.id } },
      message: info(
        `**${f[cote.nomTiers]}** — facture ${ariary(f.montant_ttc)}, avoirs ${ariary(f.montant_avoir)}, déjà payé ${ariary(f.montant_paye)}. ` +
          `${reste < 0 ? 'À rembourser' : 'Reste à payer'} : **${ariary(montant)}**`,
      ),
      classe: cote.module + '.Paiement',
      nomtable: 'CAISSE_MOUVEMENT',
      champs: {
        id_caisse: caisses(f.id_commune),
        montant: 'Montant (Ar)',
        date_mouvement: { libelle: 'Date', defaut: aujourdhui },
        mode_paiement: { ...MODE_PAIEMENT, defaut: 'ESPECES' },
      },
      caches: CACHES,
      depart: { [cote.champFacture]: f.id, montant },
      apres: { page: cote.module + '/facture-fiche', params: { id: f.id, tab: 'paiements' } },
    };
  });
}

/** Page de reglement de plusieurs factures du meme client ou fournisseur (?id=) : les plus anciennes sont payees d'abord. */
export function pageReglement(cote: Cote) {
  return pageAction(async ({ id }) => {
    const [{ objet: tiers }, dues] = await Promise.all([
      apj.objet(cote.classeTiers, id),
      apj.tout(cote.module + '.FactureLib', {
        ['eq_' + cote.champTiers]: id,
        min_montant_reste: 1,
        ordre: 'date_echeance, date_facture, id',
      }),
    ]);
    const total = somme(dues, 'montant_reste');
    const factures = dues.map((f) => `${f.numero} (${f.nom_commune}) ${ariary(f.montant_reste)}`).join(', ') || 'aucune';
    const fiche = { page: cote.ficheTiers, params: { id, tab: cote.ongletFactures } };
    return {
      titre: `Régler les factures de ${[tiers.nom, tiers.prenom].filter(Boolean).join(' ')}`,
      precedent: fiche,
      message: info(
        `${dues.length} facture(s) à payer, **${ariary(total)}** : ${factures}. ` +
          'Le montant paie les échéances les plus anciennes d’abord, dans la commune de la caisse choisie.',
      ),
      champs: {
        id_caisse: caisses(),
        montant: { libelle: 'Montant (Ar)', defaut: String(total) },
        date_mouvement: { libelle: 'Date', saisie: 'date', defaut: aujourdhui },
        mode_paiement: MODE_PAIEMENT,
      },
      libelle: 'Enregistrer le règlement',
      action: (v) => apj.executer(cote.module + '.Paiement', 'regler', { ...v, montant: versNombre(v['montant']), [cote.champTiers]: id }),
      apres: fiche,
    };
  });
}

/** Onglet « Paiements » d'une facture : paiements, remboursements et avoirs utilises ; un mouvement annule reste affiche. */
export function ongletPaiements(cote: Cote) {
  return ongletListe({
    classe: 'caisse.Journal',
    filtres: (id) => ({ ['eq_' + cote.champFacture]: id }),
    ordre: 'date_mouvement, id',
    colonnes: {
      date_mouvement: 'Date',
      libelle: 'Opération',
      nom_caisse: 'Caisse',
      mode_lib: 'Mode',
      id: 'Référence',
      montant: 'Montant (Ar)',
      etat_lib: 'État',
    },
    liens: { date_mouvement: 'tresorerie/mouvement-fiche' },
    outils: false,
    vide: 'Aucun paiement',
    aide: 'Cliquez sur la date pour ouvrir le mouvement de caisse et, en cas d’erreur, l’annuler.',
  });
}

/**
 * Message en tete d'une facture : ce qui reste a payer ou a rembourser, le retard, et l'avoir disponible du client ou du
 * fournisseur sur ses autres factures de la commune (lien pour l'utiliser).
 */
export async function messageFacture(cote: Cote, f: Ligne, aLivrer = false): Promise<Messages> {
  const reste = Number(f.montant_reste);
  const livraison = aLivrer ? ' Il reste des articles à livrer.' : '';
  if (f.etat === 0) return attention('Facture annulée.');
  if (reste < 0) return attention(`Trop payé après un avoir : **${ariary(-reste)}** à rembourser, ou à utiliser sur une autre facture.`);
  if (reste === 0) return succes('Facture soldée.' + livraison);

  const autres = await apj.tout(cote.module + '.FactureLib', {
    ['eq_' + cote.champTiers]: f[cote.champTiers],
    eq_id_commune: f.id_commune,
    max_montant_reste: -1,
  });
  const avoir = -somme(autres, 'montant_reste');
  const echeance = f.jours_retard > 0 ? `échéance dépassée de **${nombre(f.jours_retard)} jour(s)**` : `échéance le ${f.date_echeance}`;
  return [
    attention(`Reste à payer : **${ariary(reste)}**, ${echeance}.${livraison}`),
    avoir > 0 && {
      ...info(`**${f[cote.nomTiers]}** a un avoir disponible de **${ariary(avoir)}**. `),
      lien: 'Utiliser cet avoir pour payer cette facture',
      action: () => utiliserAvoir(cote, f),
    },
  ];
}

async function utiliserAvoir(cote: Cote, f: Ligne): Promise<void> {
  if (!confirm(`Utiliser l'avoir disponible pour payer la facture ${f.numero} ?`)) return;
  await apj.executer(cote.module + '.Paiement', 'utiliserAvoir', { id: f.id });
  recharger();
}
