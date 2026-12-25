// Pages d'analyse : filtre par periode et par commune, analyse des ventes et des achats.

import {
  Enfant,
  ESPACE_INSECABLE,
  Ligne,
  Option,
  Params,
  ParamsPage,
  apj,
  ariary,
  aujourdhui,
  cadre,
  depuisIso,
  el,
  graphiqueMois,
  grouper,
  lien,
  naviguer,
  options,
  parMois,
  repartition,
  somme,
  titre,
  versIso,
} from '../../apj';
import { ACHAT, Cote, VENTE } from './commun';

/** Periode et commune choisies ; par defaut du 1er janvier a aujourd'hui, toutes les communes. */
export interface Periode {
  du: string;
  au: string;
  commune: string;
}

export function periode(p: ParamsPage): Periode {
  return { du: p['du'] ?? '01/01/' + new Date().getFullYear(), au: p['au'] ?? aujourdhui(), commune: p['id_commune'] ?? '' };
}

/** Criteres de recherche d'une periode : criteres(periode, 'date_facture') -> { min_date_facture, max_date_facture, eq_id_commune }. */
export function criteres(p: Periode, champDate: string): Params {
  return { ['min_' + champDate]: p.du, ['max_' + champDate]: p.au, eq_id_commune: p.commune };
}

/** Filtre d'une page d'analyse ; les valeurs vont dans l'adresse de la page. */
export async function filtrePeriode(page: string, p: Periode): Promise<HTMLElement> {
  const communes = await apj.liste('commune.Commune', 'nom');
  const filtrer = (ev: Event) => {
    ev.preventDefault();
    const f = new FormData(ev.target as HTMLFormElement);
    const date = (nom: string) => depuisIso(String(f.get(nom) ?? ''));
    naviguer(page, { du: date('du'), au: date('au'), id_commune: String(f.get('id_commune') ?? '') });
  };
  const date = (libelle: string, nom: string, valeur: string) =>
    el('div.col-md-3', el('label', libelle), el('input.form-control', { type: 'date', name: nom, value: versIso(valeur) }));
  return cadre(
    el(
      'form',
      { onsubmit: filtrer },
      el(
        'div.row.m-0',
        date('Du', 'du', p.du),
        date('Au', 'au', p.au),
        el(
          'div.col-md-4',
          el('label', 'Commune'),
          el('select.form-control', { name: 'id_commune' }, options(communes as Option[], p.commune, 'Toutes')),
        ),
        el('div.col-md-2', el('label', ESPACE_INSECABLE), el('br'), el('button.btn.btn-primary', { type: 'submit' }, 'Filtrer')),
      ),
    ),
  );
}

/** Tableau des chiffres cles : une colonne par chiffre, [titre, valeur, detail facultatif]. */
export function chiffres(...liste: [string, Enfant, Enfant?][]): HTMLElement {
  return el(
    'table.table.table-striped.table-bordered.table-condensed',
    el(
      'thead',
      el(
        'tr',
        liste.map(([t]) => el('th', t)),
      ),
    ),
    el(
      'tbody',
      el(
        'tr',
        liste.map(([, valeur, detail]) =>
          el('td', el('b', { style: 'font-size:18px' }, valeur), detail && el('div.help-block', { style: 'text-transform: none' }, detail)),
        ),
      ),
    ),
  );
}

/** Repartition d'un montant selon un libelle (article, client, categorie...), du plus gros au plus petit. */
function parLibelle(titreColonne: string, lignes: Ligne[], champ: string, quantite?: string): HTMLElement {
  const total = somme(lignes, 'montant_net');
  return cadre(
    el('h4', 'Par ' + titreColonne.toLowerCase()),
    repartition({
      colonnes: [titreColonne],
      nb: quantite ? 'Quantité' : undefined,
      titreMontant: 'Montant TTC',
      lignes: grouper(lignes, (l) => [l[champ] ?? ''], 'montant_net', quantite).slice(0, 15),
      total,
      barre: 'progress-bar-primary',
      largeur: '30%',
      vide: 'Aucune facture sur la période',
    }),
  );
}

/**
 * Analyse des ventes ou des achats : montants factures (avoirs deduits) de la periode, evolution par mois, repartition ;
 * et, toutes dates confondues, ce qui reste a encaisser ou a payer.
 */
async function pageAnalyse(
  cote: Cote,
  p: ParamsPage,
  titrePage: string,
  chiffresPropres: (commune: string) => Promise<[string, Enfant, Enfant?][]>,
): Promise<Enfant> {
  const choix = periode(p);
  const vente = cote.module === 'vente';
  const [lignes, dues, propres] = await Promise.all([
    apj.tout(cote.module + '.FactureLigneLib', { eq_etat: 11, ...criteres(choix, 'date_facture') }),
    apj.tout(cote.module + '.FactureLib', { min_montant_reste: 1, eq_id_commune: choix.commune }),
    chiffresPropres(choix.commune),
  ]);
  const retards = dues.filter((f) => f.jours_retard > 0);
  const factures = new Set(lignes.filter((l) => l.type_facture === 'FACTURE').map((l) => l.id_facture));
  const mois =
    lignes.length > 0 || (choix.du !== '' && choix.au !== '') ? parMois(lignes, 'date_facture', 'montant_net', choix.du, choix.au) : [];
  return [
    titre(titrePage),
    await filtrePeriode(cote.module + '/analyse', choix),
    cadre(
      chiffres(
        [
          vente ? 'Ventes de la période' : 'Achats de la période',
          ariary(somme(lignes, 'montant_net')),
          `${factures.size} facture(s), avoirs déduits`,
        ],
        [vente ? 'Reste à encaisser' : 'Reste à payer', ariary(somme(dues, 'montant_reste')), `${dues.length} facture(s), toutes dates`],
        ['En retard', ariary(somme(retards, 'montant_reste')), `${retards.length} facture(s) dont l'échéance est dépassée`],
        ...propres,
      ),
      el(
        'p.help-block',
        'Montants facturés TTC. Ce qui est réellement encaissé ou payé est dans ',
        lien('tresorerie/budget', {}, 'Recettes et dépenses'),
        '.',
      ),
    ),
    cadre(
      el('h4', 'Évolution par mois'),
      mois.length > 0
        ? await graphiqueMois([{ titre: vente ? 'Ventes (Ar)' : 'Achats (Ar)', couleur: '#3c8dbc', mois }])
        : el('p', el('i', 'Aucune facture sur la période')),
    ),
    parLibelle('Article', lignes, 'nom_article', 'quantite_nette'),
    parLibelle('Catégorie', lignes, 'nom_categorie'),
    parLibelle(vente ? 'Client' : 'Fournisseur', lignes, cote.nomTiers),
  ];
}

/** vente/analyse : ventes par mois, article, categorie et client. */
export const AnalyseVentes = (p: ParamsPage) =>
  pageAnalyse(VENTE, p, 'Analyse des ventes', async (commune) => {
    const aLivrer = await apj.tout('vente.FactureLib', { eq_etat: 11, min_reste_a_livrer: 0.001, eq_id_commune: commune });
    return [['Factures à livrer', String(aLivrer.length), lien('vente/facture-liste', { crit_livraison: 'À livrer' }, 'Voir la liste')]];
  });

/** achat/analyse : achats par mois, article, categorie et fournisseur ; demandes et commandes en cours. */
export const AnalyseAchats = (p: ParamsPage) =>
  pageAnalyse(ACHAT, p, 'Analyse des achats', async (commune) => {
    const [demandes, commandes] = await Promise.all([
      apj.tout('achat.DemandeLib', { eq_etat: 1, eq_id_commune: commune }),
      apj.tout('achat.CommandeLib', { eq_etat: 11, min_reste_a_recevoir: 0.001, eq_id_commune: commune }),
    ]);
    return [
      ['Demandes à approuver', String(demandes.length), ariary(somme(demandes, 'montant_ht')) + ' estimés'],
      ['Commandes à recevoir', String(commandes.length), ariary(somme(commandes, 'montant_ttc'))],
    ];
  });
