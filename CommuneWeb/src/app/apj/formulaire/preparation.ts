// Preparation des champs d'un formulaire (comme affichage.PageInsert) : ordre, libelles, listes deroulantes, valeurs.

import { signal } from '@angular/core';
import { apj } from '../api';
import { texte } from '../format';
import { Champ, ChampRendu, ChampSaisie, Option, Params, Valeurs } from '../types';

/** Valeur d'un champ en texte pour le formulaire. */
export function enTexte(v: unknown): string {
  return v === null || v === undefined ? '' : String(v);
}

/** Valeur par defaut d'un champ decrit (fonction appelee a l'ouverture du formulaire, ex. aujourdhui) ; undefined si aucune. */
export function valeurDefaut(c: string | ChampSaisie): string | undefined {
  if (typeof c === 'string') return undefined;
  return typeof c.defaut === 'function' ? c.defaut() : c.defaut;
}

/** Valeurs d'un nouvel objet : celles de la classe, des champs decrits (defaut), puis de l'adresse (?id_commune=...). */
export function valeursDepart(champs: Champ[], decrits: Record<string, string | ChampSaisie>, adresse: Params): Valeurs {
  const valeurs: Valeurs = {};
  for (const c of champs) valeurs[c.nom] = enTexte(c.defaut);
  for (const [nom, c] of Object.entries(decrits)) valeurs[nom] = valeurDefaut(c) ?? valeurs[nom] ?? '';
  for (const c of champs) valeurs[c.nom] = enTexte(adresse[c.nom]) || valeurs[c.nom];
  return valeurs;
}

/**
 * Listes sans choix vide : le navigateur affiche le premier choix, c'est donc aussi la valeur du champ tant qu'on n'en
 * choisit pas un autre (sinon « Choisissez la commune » alors qu'une commune est affichee).
 */
export function choisirPremiers(rendus: ChampRendu[], valeurs: Valeurs): void {
  for (const c of rendus) if (c.saisie === 'liste' && !c.estVide && !valeurs[c.nom]) valeurs[c.nom] = c.options[0]?.valeur ?? '';
}

/**
 * Champs a afficher : ceux qui sont decrits, dans l'ordre donne, puis les autres champs de la classe, sauf la cle et les
 * champs caches. Les listes deroulantes sont chargees.
 */
export function preparerChamps(
  champs: Champ[],
  decrits: Record<string, string | ChampSaisie>,
  caches: string[] = [],
  cle = '',
): Promise<ChampRendu[]> {
  const parNom = new Map(champs.map((c) => [c.nom.toLowerCase(), c]));
  for (const nom of [cle, ...caches]) parNom.delete(nom.toLowerCase());

  const ordre: [Champ, ChampSaisie][] = [];
  for (const [nom, c] of Object.entries(decrits)) {
    const champ = parNom.get(nom.toLowerCase());
    if (champ) ordre.push([champ, typeof c === 'string' ? { libelle: c } : c]);
    parNom.delete(nom.toLowerCase());
  }
  for (const champ of parNom.values()) ordre.push([champ, {}]);
  return Promise.all(ordre.map(([champ, c]) => preparerChamp(champ, c)));
}

async function preparerChamp(champ: Champ, c: ChampSaisie): Promise<ChampRendu> {
  let options: Option[] = [];
  if (c.liste) options = await apj.liste(c.liste.classe, c.liste.libelle, c.liste.criteres ?? {}, c.liste.valeur);
  else if (typeof c.options === 'string') options = await apj.get<Option[]>(c.options);
  else if (c.options) options = c.options;
  return {
    nom: champ.nom,
    libelle: texte(c.libelle ?? champ.nom),
    saisie: c.saisie ?? (c.liste || c.options ? 'liste' : champ.type),
    options: options.map((o) => ({ valeur: o.valeur, libelle: texte(o.libelle) })),
    estVide: !!c.estVide,
    libelleVide: c.libelleVide ?? '',
  };
}

/** Envoi d'un formulaire, un seul a la fois : un double clic n'enregistre pas deux fois. */
export class Envoi {
  readonly enCours = signal(false);

  async lancer(action: () => Promise<void>): Promise<void> {
    if (this.enCours()) return;
    this.enCours.set(true);
    try {
      await action();
    } finally {
      this.enCours.set(false);
    }
  }
}
