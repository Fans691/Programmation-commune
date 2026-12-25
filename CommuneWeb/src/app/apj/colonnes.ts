// Colonnes et liens des tableaux (apj-liste, apj-tableau, apj-fiche) : passage des descriptions (champ -> libelle,
// champ -> page) aux colonnes affichees.

import { Lien, Ligne, Params, Tableau } from './types';
import { texte } from './format';

/** Lien complet : page, champ dont la valeur est passee, nom du parametre. */
export interface LienComplet {
  page: string | ((ligne: Ligne) => string);
  valeur?: string;
  param?: string;
}

/** Colonne prete a afficher. */
export interface Colonne {
  nom: string;
  libelle: string;
  lien?: LienComplet;
}

/** 'commune/commune-fiche' -> { page: 'commune/commune-fiche' } */
export function lienComplet(l: Lien | undefined): LienComplet | undefined {
  if (l === undefined) return undefined;
  return typeof l === 'string' ? { page: l } : l;
}

/** Colonnes d'un tableau (champ -> libelle) avec leurs liens. */
export function versColonnes(t: Tableau): Colonne[] {
  return Object.entries(t.colonnes).map(([nom, libelle]) => ({ nom, libelle: texte(libelle), lien: lienComplet(t.liens?.[nom]) }));
}

/**
 * Page et parametres d'un lien pour une ligne : la valeur passee est celle du champ du lien (valeur), sinon celle du
 * champ par defaut (cle de la ligne). Rien si la valeur est vide (le texte s'affiche sans lien).
 */
export function cible(l: LienComplet | undefined, ligne: Ligne, defaut: string): { page?: string; params?: Params } {
  if (!l) return {};
  const v = ligne[l.valeur ?? defaut];
  if (v === null || v === undefined || v === '') return {};
  return { page: typeof l.page === 'function' ? l.page(ligne) : l.page, params: { [l.param ?? 'id']: v } };
}
