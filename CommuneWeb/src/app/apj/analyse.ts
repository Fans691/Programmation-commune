// Blocs des pages d'analyse (budget, ventes, achats, tresorerie) : lignes regroupees par libelle ou par mois, tableau de
// repartition avec barres, graphique par mois (Chart.js du gabarit).

import { ariary, nombre } from './format';
import { el } from './html';
import { apresAffichage, enQuittant } from './routeur';
import { Ligne } from './types';
import { chargerScript } from '../layout/feuilles';

const MOIS = ['Janv.', 'Févr.', 'Mars', 'Avr.', 'Mai', 'Juin', 'Juil.', 'Août', 'Sept.', 'Oct.', 'Nov.', 'Déc.'];
const PART = new Intl.NumberFormat('fr-FR', { maximumFractionDigits: 1 });

/** Groupe de lignes : libelles (mois, type, client...), nombre de lignes, montant total. */
export interface Groupe {
  libelles: string[];
  nb: number;
  montant: number;
}

/** Tableau de repartition : un groupe par ligne, sa part du total et une barre. */
export interface Repartition {
  /** titres des premieres colonnes */
  colonnes: string[];
  /** titre de la colonne du nombre (« Actes ») ; sans titre, pas de colonne */
  nb?: string;
  /** titre de la colonne du montant (« Entrées ») */
  titreMontant?: string;
  lignes: Groupe[];
  /** total : ajoute la colonne Part (% du total) */
  total?: number;
  /** couleur et largeur de la barre (progress-bar-green, 35%) */
  barre: string;
  largeur: string;
  /** ligne affichee quand il n'y a rien */
  vide?: string;
}

/** Somme d'un champ de toutes les lignes : somme(factures, 'montant_ttc'). */
export function somme(lignes: Ligne[], champ: string): number {
  return lignes.reduce((s, l) => s + Number(l[champ] ?? 0), 0);
}

/**
 * Regroupe les lignes par libelles, du plus gros montant au plus petit : grouper(actes, (a) => [a.nom_type], 'montant').
 * nb = nombre de lignes, ou total du champ quantite s'il est donne : grouper(ventes, (v) => [v.nom_article], 'montant_net', 'quantite_nette').
 */
export function grouper(lignes: Ligne[], libelles: (l: Ligne) => string[], montant: string, quantite?: string): Groupe[] {
  const groupes = new Map<string, Groupe>();
  for (const l of lignes) {
    const textes = libelles(l);
    const cle = textes.join('|');
    let g = groupes.get(cle);
    if (!g) {
      g = { libelles: textes, nb: 0, montant: 0 };
      groupes.set(cle, g);
    }
    g.nb += quantite ? Number(l[quantite] ?? 0) : 1;
    g.montant += Number(l[montant] ?? 0);
  }
  return [...groupes.values()].sort((a, b) => b.montant - a.montant);
}

/**
 * Montants par mois de la periode, du plus ancien au plus recent (36 mois au plus). Bornes vides : premiere et derniere ligne.
 *   parMois(actes, 'date_acte', 'montant', '01/01/2026', '31/12/2026')
 */
export function parMois(lignes: Ligne[], champDate: string, montant: string, du: string, au: string): Groupe[] {
  const dates = lignes.map((l) => moisDe(l[champDate])).filter((m) => m !== null);
  const rang = ([a, m]: [number, number]) => a * 12 + m - 1;
  const rangs = dates.map(rang);
  const debut = moisDe(du);
  const fin = moisDe(au);
  const premier = debut ? rang(debut) : Math.min(...rangs);
  const dernier = Math.min(fin ? rang(fin) : Math.max(...rangs), premier + 35);
  const r: Groupe[] = [];
  for (let n = premier; n <= dernier; n++) {
    const duMois = lignes.filter((l) => {
      const m = moisDe(l[champDate]);
      return m !== null && rang(m) === n;
    });
    r.push({ libelles: [MOIS[n % 12] + ' ' + Math.floor(n / 12)], nb: duMois.length, montant: somme(duMois, montant) });
  }
  return r;
}

/** [annee, mois] d'une date JJ/MM/AAAA, null si la date est vide ou invalide */
function moisDe(d: string | null | undefined): [number, number] | null {
  const m = /^(\d{1,2})\/(\d{1,2})\/(\d{4})$/.exec((d ?? '').trim());
  if (!m) return null;
  const mois = Number(m[2]);
  return mois >= 1 && mois <= 12 ? [Number(m[3]), mois] : null;
}

/** Tableau de repartition : premieres colonnes, nombre, montant, part du total, barre de progression. */
export function repartition(r: Repartition, style?: string): HTMLElement {
  // montant le plus eleve : barre pleine
  const max = Math.max(0, ...r.lignes.map((g) => g.montant));
  const pourcent = (montant: number) => (max <= 0 ? 0 : Math.round((Math.max(0, montant) / max) * 100));
  const avecPart = r.total !== undefined;
  const part = (montant: number) => (!r.total || r.total <= 0 ? '' : PART.format((montant * 100) / r.total) + ' %');
  return el(
    'table.table.table-striped.table-bordered.table-condensed',
    { style },
    el(
      'thead',
      el(
        'tr',
        r.colonnes.map((c) => el('th', c)),
        r.nb && el('th.text-right', r.nb),
        el('th.text-right', r.titreMontant ?? 'Entrées'),
        avecPart && el('th.text-right', 'Part'),
        el('th', { style: 'width: ' + r.largeur + ';' }),
      ),
    ),
    el(
      'tbody',
      r.lignes.map((g) =>
        el(
          'tr',
          g.libelles.map((v) => el('td', v)),
          r.nb && el('td.text-right', nombre(g.nb)),
          el('td.text-right', ariary(g.montant)),
          avecPart && el('td.text-right', part(g.montant)),
          el(
            'td',
            el(
              'div.progress.progress-xs',
              { style: 'margin:4px 0 0 0' },
              el('div.progress-bar', { class: r.barre, style: 'width: ' + pourcent(g.montant) + '%;' }),
            ),
          ),
        ),
      ),
      r.lignes.length === 0 && r.vide && el('tr', el('td', { colspan: r.colonnes.length + (r.nb ? 1 : 0) + (avecPart ? 3 : 2) }, r.vide)),
    ),
  );
}

/** Chart.js du gabarit (/dist/js/chart.js, charge par graphiqueMois). */
declare const Chart: any;

/** Serie d'un graphique : titre, couleur, montants par mois (parMois). */
export interface Serie {
  titre: string;
  couleur: string;
  mois: Groupe[];
}

/** Graphique en barres par mois, une couleur par serie (260 px de haut) : await graphiqueMois([{ titre: 'Entrées (Ar)', ... }]). */
export async function graphiqueMois(series: Serie[]): Promise<HTMLElement> {
  await chargerScript('/dist/js/chart.js');
  const dessin = el('canvas') as HTMLCanvasElement;
  // cree une fois la page a l'ecran (il lui faut sa taille reelle), libere quand on la quitte
  apresAffichage(() => {
    if (typeof Chart === 'undefined') return;
    const chart = new Chart(dessin, {
      type: 'bar',
      data: {
        labels: series[0].mois.map((m) => m.libelles[0]),
        datasets: series.map((s) => ({ label: s.titre, backgroundColor: s.couleur, data: s.mois.map((m) => Math.trunc(m.montant)) })),
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: { legend: { display: series.length > 1 } },
        scales: { y: { beginAtZero: true } },
      },
    });
    enQuittant(() => chart.destroy());
  });
  return el('div', { style: 'position:relative;height:260px' }, dessin);
}
