// Elements communs aux ventes et aux achats : articles des formulaires, montants, tableau des articles d'un document,
// paiement d'une facture.

import {
  ChampLigne,
  Enfant,
  Ligne,
  PageSaisie,
  ParamsPage,
  alerte,
  apj,
  ariary,
  aujourdhui,
  choix,
  el,
  formulaire,
  formulaireAction,
  liste,
  nombre,
  ongletListe,
  pageSaisie,
  recharger,
  titre,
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

/**
 * Tableau des articles d'un document (onglet « Articles ») : article, quantite, prix, TVA, montant, puis les colonnes de
 * suivi : { quantite_livree: 'Livré', quantite_avoir: 'Repris (avoir)' }.
 */
export function tableauArticles(lignes: Ligne[], suivi: Record<string, string> = {}): HTMLElement {
  const total = (champ: string) => ariary(lignes.reduce((s, l) => s + Number(l[champ] ?? 0), 0));
  const colonnesSuivi = Object.entries(suivi);
  return el(
    'table.table.table-striped.table-bordered.table-condensed',
    el(
      'thead',
      el(
        'tr',
        el('th', 'Article'),
        ['Quantité', 'Prix unitaire', 'TVA', 'Montant TTC', ...colonnesSuivi.map(([, libelle]) => libelle)].map((t) =>
          el('th.text-right', t),
        ),
      ),
    ),
    el(
      'tbody',
      lignes.map((l) =>
        el(
          'tr',
          el('td', l.designation, el('small.text-muted', ' ' + l.code_article)),
          el('td.text-right', quantite(l)),
          el('td.text-right', ariary(l.prix_unitaire), l.remise > 0 && el('small.text-muted', ' −' + nombre(l.remise) + ' %')),
          el('td.text-right', nombre(l.tva) + ' %'),
          el('td.text-right', ariary(l.montant_ttc)),
          colonnesSuivi.map(([champ]) => el('td.text-right', nombre(l[champ]))),
        ),
      ),
    ),
    el(
      'tfoot',
      [
        ['Total HT', 'montant_ht'],
        ['TVA', 'montant_tva'],
        ['Total TTC', 'montant_ttc'],
      ].map(([libelle, champ]) =>
        el(
          'tr',
          el('th.text-right', { colspan: 4 }, libelle),
          el('th.text-right', total(champ)),
          colonnesSuivi.length > 0 && el('th', { colspan: colonnesSuivi.length }),
        ),
      ),
    ),
  );
}

// ===================== paiement d'une facture =====================

/** Modes de paiement (CAISSE_MOUVEMENT.MODE_PAIEMENT) ; la reference est obligatoire sauf en especes. */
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

const description = (cote: Cote, facture: Ligne): PageSaisie =>
  pageSaisie({
    titre: cote.payer,
    classe: cote.module + '.Paiement',
    nomtable: 'CAISSE_MOUVEMENT',
    champs: {
      id_caisse: caisses(facture.id_commune),
      montant: 'Montant (Ar)',
      date_mouvement: { libelle: 'Date', defaut: aujourdhui },
      mode_paiement: { ...MODE_PAIEMENT, defaut: 'ESPECES' },
      reference: 'Référence (n° de chèque, de virement...)',
    },
    caches: CACHES,
    apres: { page: cote.module + '/facture-fiche', params: { id: facture.id, tab: 'paiements' } },
  });

/**
 * Page de paiement d'une facture (?id_facture=) : le sens vient de ce qui reste. Reste positif : paiement ; negatif
 * (avoir sur une facture deja payee) : remboursement. Un paiement partiel est possible.
 */
export async function pagePaiement(cote: Cote, p: ParamsPage): Promise<Enfant> {
  const f = (await apj.objet(cote.module + '.FactureLib', p['id_facture'] ?? '')).objet;
  const reste = Number(f.montant_reste);
  return [
    titre(`${reste < 0 ? cote.rembourser : cote.payer} : facture ${f.numero}`, cote.module + '/facture-fiche', { id: f.id }),
    el(
      'div.alert.alert-info',
      el('b', f[cote.nomTiers]),
      ` — facture ${ariary(f.montant_ttc)}, avoirs ${ariary(f.montant_avoir)}, déjà payé ${ariary(f.montant_paye)}. `,
      reste < 0 ? 'À rembourser : ' : 'Reste à payer : ',
      el('b', ariary(Math.abs(reste))),
    ),
    await formulaire(description(cote, f), undefined, { [cote.champFacture]: f.id, montant: Math.abs(reste) }),
  ];
}

/** Page de reglement de plusieurs factures du meme client ou fournisseur (?id=) : les plus anciennes sont payees d'abord. */
export async function pageReglement(cote: Cote, p: ParamsPage): Promise<Enfant> {
  const id = p['id'] ?? '';
  const [{ objet: t }, dues] = await Promise.all([
    apj.objet(cote.classeTiers, id),
    apj.tout(cote.module + '.FactureLib', {
      ['eq_' + cote.champTiers]: id,
      min_montant_reste: 1,
      ordre: 'date_echeance, date_facture, id',
    }),
  ]);
  return [
    titre(`Régler les factures de ${[t.nom, t.prenom].filter(Boolean).join(' ')}`, cote.ficheTiers, { id, tab: cote.ongletFactures }),
    el(
      'div.alert.alert-info',
      `${dues.length} facture(s) à payer, `,
      el('b', ariary(dues.reduce((s, f) => s + Number(f.montant_reste), 0))),
      ' : ',
      dues.map((f) => `${f.numero} (${f.nom_commune}) ${ariary(f.montant_reste)}`).join(', ') || 'aucune',
      '. Le montant paie les échéances les plus anciennes d’abord, dans la commune de la caisse choisie.',
    ),
    await formulaireAction({
      champs: {
        id_caisse: caisses(),
        montant: { libelle: 'Montant (Ar)', defaut: String(dues.reduce((s, f) => s + Number(f.montant_reste), 0)) },
        date_mouvement: { libelle: 'Date', saisie: 'date', defaut: aujourdhui },
        mode_paiement: MODE_PAIEMENT,
        reference: 'Référence (n° de chèque, de virement...)',
      },
      libelle: 'Enregistrer le règlement',
      action: (v) => apj.executer(cote.module + '.Paiement', 'regler', { ...v, montant: versNombre(v['montant']), [cote.champTiers]: id }),
      apres: { page: cote.ficheTiers, params: { id, tab: cote.ongletFactures } },
    }),
  ];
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
      reference: 'Référence',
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
 * fournisseur sur ses autres factures de la commune (bouton pour l'utiliser).
 */
export async function bandeauFacture(cote: Cote, f: Ligne, aLivrer = false): Promise<Enfant> {
  const reste = Number(f.montant_reste);
  if (f.etat === 0) return el('div.alert.alert-warning', 'Facture annulée.');
  if (reste < 0) {
    return el(
      'div.alert.alert-warning',
      'Trop payé après un avoir : ',
      el('b', ariary(-reste)),
      ' à rembourser, ou à utiliser sur une autre facture.',
    );
  }
  if (reste === 0) return el('div.alert.alert-success', 'Facture soldée.', aLivrer && ' Il reste des articles à livrer.');
  const autres = await apj.tout(cote.module + '.FactureLib', {
    ['eq_' + cote.champTiers]: f[cote.champTiers],
    eq_id_commune: f.id_commune,
    max_montant_reste: -1,
  });
  const avoir = autres.reduce((s, x) => s - Number(x.montant_reste), 0);
  const utiliser = async (ev: Event) => {
    ev.preventDefault();
    if (!confirm(`Utiliser l'avoir disponible pour payer la facture ${f.numero} ?`)) return;
    try {
      await apj.executer(cote.module + '.Paiement', 'utiliserAvoir', { id: f.id });
      recharger();
    } catch (e) {
      alerte(e);
    }
  };
  return [
    el(
      'div.alert.alert-warning',
      'Reste à payer : ',
      el('b', ariary(reste)),
      f.jours_retard > 0 ? [', échéance dépassée de ', el('b', nombre(f.jours_retard) + ' jour(s)')] : `, échéance le ${f.date_echeance}`,
      '.',
      aLivrer && ' Il reste des articles à livrer.',
    ),
    avoir > 0 &&
      el(
        'div.alert.alert-info',
        el('b', f[cote.nomTiers]),
        ' a un avoir disponible de ',
        el('b', ariary(avoir)),
        '. ',
        el('a', { href: '#', onclick: utiliser }, 'Utiliser cet avoir pour payer cette facture'),
      ),
  ];
}
