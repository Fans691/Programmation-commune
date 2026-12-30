// Calculs des pages d'analyse (budget, ventes, achats, tresorerie) : lignes regroupees par libelle ou par mois. Affiches par
// <table [apj-repartition]="..."> (tableau avec barres) et <apj-graphique-mois [series]="..."> (blocs/).

import { Ligne } from './types';

const MOIS = ['Janv.', 'Févr.', 'Mars', 'Avr.', 'Mai', 'Juin', 'Juil.', 'Août', 'Sept.', 'Oct.', 'Nov.', 'Déc.'];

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

/** Serie d'un graphique : titre, couleur, montants par mois (parMois). */
export interface Serie {
  titre: string;
  couleur: string;
  mois: Groupe[];
}
