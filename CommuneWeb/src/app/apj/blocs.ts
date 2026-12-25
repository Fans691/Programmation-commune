// Blocs du gabarit APJ, prets a l'emploi dans une page :
//   titre('Fiche d'une commune', 'commune/commune-liste')   titre avec fleche de retour
//   boite(...), boiteCentree(...)                            boite d'une fiche (box-fiche)
//   cadre(...)                                               cadre autour d'un tableau ou d'un filtre (box)
//   lien('commune/personne-fiche', { id }, 'Rakoto')         lien vers une page de l'application
//   boutons(liste, objet), pied(liste, objet)                boutons cote a cote, pied d'une fiche
//   options(liste, valeur, 'Toutes')                         options d'une liste deroulante
//   details(fiche, { libelles })                             details d'un objet (PageConsulte)
//   tableau({ colonnes, liens }, lignes, { vide })           tableau simple

import { cible, lienComplet, versColonnes } from './colonnes';
import { afficher, texte } from './format';
import { Enfant, el } from './html';
import { parametresBouton, supprimer } from './page';
import { adresse, ouvrirLien } from './routeur';
import { Bouton, Fiche, Lien, Ligne, Option, Params, Tableau } from './types';

/** Lien vers une page de l'application, avec ses parametres : lien('acte/acte-fiche', { id: acte.id }, 'Voir l'acte'). */
export function lien(page: string, params: Params, ...contenu: Enfant[]): HTMLElement {
  const url = adresse(page, params);
  return el('a', { href: url, onclick: (ev: MouseEvent) => ouvrirLien(ev, url) }, ...contenu);
}

/** Titre d'une page (h1.box-title des fiches), avec la fleche de retour vers la page retour (et ses parametres). */
export function titre(contenu: Enfant, retour?: string, params: Params = {}): HTMLElement {
  return el('h1.box-title', retour && lien(retour, params, el('i.material-symbols-rounded', { title: 'Retour' }, 'chevron_left')), contenu);
}

/** Boite d'une fiche, pleine largeur (box-fiche du gabarit). */
export function boite(...contenu: Enfant[]): HTMLElement {
  return el('div.row.m-0', el('div.col-md-12.mb-5', interieurBoite(contenu)));
}

/** Boite d'une fiche, centree et moitie de la largeur (fiches PageConsulte). */
export function boiteCentree(...contenu: Enfant[]): HTMLElement {
  return el('div.row.m-0', el('div.col-md-3'), el('div.col-md-6', interieurBoite(contenu)));
}

function interieurBoite(contenu: Enfant[]): HTMLElement {
  return el('div.box-fiche', el('div.box', el('div.box-body', ...contenu)));
}

/** Cadre simple du gabarit (box) autour d'un tableau ou d'un formulaire de filtre. */
export function cadre(...contenu: Enfant[]): HTMLElement {
  return el('div.row.m-0', el('div.col-md-12', el('div.box', el('div.box-body', ...contenu))));
}

/** Un bouton : lien vers une page, action, ou suppression de l'objet. */
function unBouton(b: Bouton, objet: Ligne, classe: string, style?: string): HTMLElement {
  if (b.page) return boutonLien(b, objet, classe, style);
  return el(
    'a',
    {
      href: '#',
      class: classe,
      style,
      onclick: (ev: Event) => {
        ev.preventDefault();
        if (b.supprimer) supprimer(b.supprimer.classe, objet['id'], b.supprimer.question, b.supprimer.retour);
        else b.action?.(objet);
      },
    },
    b.libelle,
  );
}

function boutonLien(b: Bouton, objet: Ligne, classe: string, style?: string): HTMLElement {
  const a = lien(b.page!, parametresBouton(b, objet), b.libelle);
  a.setAttribute('class', classe);
  if (style) a.setAttribute('style', style);
  return a;
}

/** Boutons a afficher : ceux dont la condition (si) est vraie pour l'objet. */
function visibles(liste: Bouton[] | undefined, objet: Ligne): Bouton[] {
  return (liste ?? []).filter((b) => !b.si || b.si(objet));
}

/** Boutons cote a cote (sous le titre d'une liste, au-dessus d'une liste liee), calcules pour l'objet. */
export function boutons(liste: Bouton[] | undefined, objet: Ligne = {}): HTMLElement[] {
  return visibles(liste, objet).map((b) => unBouton(b, objet, 'btn btn-' + (b.style ?? 'primary')));
}

/**
 * Pied d'une fiche (box-footer) : boutons a droite, dans l'ordre donne de gauche a droite ;
 * bouton de style danger (Supprimer) a gauche.
 */
export function pied(liste: Bouton[] | undefined, objet: Ligne): HTMLElement {
  const affiches = visibles(liste, objet);
  // flottants a droite : le premier ecrit est le plus a droite, d'ou l'ordre inverse
  const droite = affiches.filter((b) => b.style !== 'danger').reverse();
  const gauche = affiches.filter((b) => b.style === 'danger');
  return el(
    'div.box-footer',
    droite.map((b, i) =>
      unBouton(b, objet, 'btn btn-' + (b.style ?? 'primary') + ' pull-right', i < droite.length - 1 ? 'margin-left: 10px;' : undefined),
    ),
    gauche.map((b) => unBouton(b, objet, 'btn btn-danger pull-left')),
  );
}

/** Options d'une liste deroulante, avec la valeur choisie et un choix vide facultatif en tete : el('select', options(...)). */
export function options(liste: Option[] | undefined, valeur?: string | null, vide?: string): HTMLElement[] {
  const r: HTMLElement[] = [];
  if (vide !== undefined) r.push(el('option', { value: '', selected: !valeur }, vide));
  for (const o of liste ?? []) r.push(el('option', { value: o.valeur, selected: o.valeur === valeur }, o.libelle));
  return r;
}

/** Choix de details(...) : libelles des champs, champs en premier (ordre), champs caches, liens, seulement l'ordre. */
export interface ChoixDetails {
  libelles?: Record<string, string>;
  ordre?: string[];
  masques?: string[];
  liens?: Record<string, Lien>;
  seulement?: boolean;
}

/**
 * Details d'un objet : equivalent de affichage.PageConsulte (libelle / valeur de chaque champ, "-" si vide).
 * Champs : ceux de ordre d'abord, puis les autres champs de la classe, sauf les masques et la cle.
 */
export function details(fiche: Fiche, choix: ChoixDetails = {}): HTMLElement {
  const { objet, champs } = fiche;
  const types = new Map(champs.map((c) => [c.nom, c.type]));
  const masques = new Set(choix.masques ?? []);
  const noms = [...(choix.ordre ?? [])];
  if (!choix.seulement) for (const c of champs) if (!noms.includes(c.nom)) noms.push(c.nom);
  // la cle n'est jamais affichee, comme dans PageConsulte
  const lignes = noms
    .filter((n) => !masques.has(n) && n !== 'id')
    .map((n) => {
      const v = afficher(objet[n], types.get(n));
      const valeur = v === '' ? '-' : v;
      const c = cible(lienComplet(choix.liens?.[n]), objet, n);
      return el(
        'div.fiche-details',
        { style: 'margin-bottom: 15px;' },
        el('div.left', el('span.fiche-label.Body14pxRegular', texte(choix.libelles?.[n] ?? n))),
        el('div', el('span.h617pxSemibold.fiche-details', c.page ? lien(c.page, c.params ?? {}, valeur) : valeur)),
      );
    });
  return el('div.fiche-details-container', lignes);
}

/** Choix de tableau(...) : texte quand il n'y a aucune ligne, tableau resserre (onglets). */
export interface ChoixTableau {
  vide?: string;
  condense?: boolean;
}

/**
 * Tableau simple (table table-bordered table-striped) : listes liees d'une fiche, tableaux d'un onglet.
 * t = { colonnes: { nom_personne: 'Personne' }, liens: { nom_personne: 'commune/personne-fiche' } }
 */
export function tableau(t: Tableau, lignes: Ligne[], choix: ChoixTableau = {}): HTMLElement {
  const colonnes = versColonnes(t);
  return el(
    choix.condense ? 'table.table.table-striped.table-bordered.table-condensed' : 'table.table.table-bordered.table-striped',
    el(
      'thead',
      el(
        'tr',
        colonnes.map((c) => el('th', c.libelle)),
      ),
    ),
    el(
      'tbody',
      lignes.map((l) =>
        el(
          'tr',
          colonnes.map((c) => {
            const valeur = afficher(l[c.nom]);
            const x = cible(c.lien, l, 'id');
            return el('td', x.page ? lien(x.page, x.params ?? {}, valeur) : valeur);
          }),
        ),
      ),
      lignes.length === 0 && choix.vide && el('tr', el('td', { colspan: colonnes.length }, choix.vide)),
    ),
  );
}
