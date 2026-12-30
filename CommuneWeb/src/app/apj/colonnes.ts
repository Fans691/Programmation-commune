// Colonnes, valeurs et liens des tableaux et des fiches : passage des descriptions (champ -> libelle, champ -> page) a
// ce que les composants affichent.

import { afficher, texte } from './format';
import { ColonnesTableau, Lien, Ligne, Params } from './types';

/** Colonne prete a afficher. */
export interface Colonne {
  nom: string;
  libelle: string;
  lien?: Lien;
}

/** Valeur prete a afficher : son texte, et la page ouverte par un clic (routerLink et queryParams), s'il y en a une. */
export interface ValeurAffichee {
  texte: string;
  lien: { page: string; params: Params } | null;
}

/** Colonnes d'un tableau (champ -> libelle) avec leurs liens. */
export function versColonnes(t: ColonnesTableau): Colonne[] {
  return Object.entries(t.colonnes).map(([nom, libelle]) => ({ nom, libelle: texte(libelle), lien: t.liens?.[nom] }));
}

/**
 * Valeur d'un champ d'une ligne, avec son lien. La valeur passee a la page est celle du champ du lien (valeur), sinon
 * celle du champ par defaut (cle de la ligne) ; pas de lien si elle est vide.
 */
export function versValeur(ligne: Ligne, nom: string, type: string | undefined, lien: Lien | undefined, cle: string): ValeurAffichee {
  return { texte: afficher(ligne[nom], type), lien: versLien(ligne, lien, cle) };
}

function versLien(ligne: Ligne, lien: Lien | undefined, cle: string): ValeurAffichee['lien'] {
  if (!lien) return null;
  const { page, valeur, param = 'id' } = typeof lien === 'string' ? { page: lien } : lien;
  const v = ligne[valeur ?? cle];
  if (v === null || v === undefined || v === '') return null;
  return { page: '/' + (typeof page === 'function' ? page(ligne) : page), params: { [param]: v } };
}
