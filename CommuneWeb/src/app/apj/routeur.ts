// Navigation entre les pages, comme les pages JSP : adresse /app/<module>/<page>?parametres
// (ancien module.jsp?but=<module>/<page>.jsp&parametres). Les parametres de l'adresse arrivent dans la page.

import { Params } from './types';

/** Parametres de l'adresse de la page (?id=...&acte=update&tab=...), comme request.getParameter. */
export type ParamsPage = Record<string, string>;

const BASE = '/app/';

/** Adresse d'une page : adresse('commune/personne-fiche', { id }) -> /app/commune/personne-fiche?id=... */
export function adresse(page: string, params: Params = {}): string {
  const q = new URLSearchParams();
  for (const [k, v] of Object.entries(params)) if (v !== undefined && v !== null) q.append(k, String(v));
  const s = q.toString();
  return BASE + page + (s ? '?' + s : '');
}

/** Page affichee : 'commune/personne-fiche' ('' = page de connexion). */
export function pageActuelle(): string {
  return location.pathname.startsWith(BASE) ? decodeURI(location.pathname.substring(BASE.length)).replace(/\/$/, '') : '';
}

/** Parametres de l'adresse actuelle. */
export function parametres(): ParamsPage {
  const p: ParamsPage = {};
  new URLSearchParams(location.search).forEach((v, k) => (p[k] = v));
  return p;
}

/** Ouvre une page : naviguer('commune/personne-fiche', { id }). */
export function naviguer(page: string, params?: Params): void {
  aller(adresse(page, params));
}

/** Meme page, parametres changes (null = parametre retire) : changerParametres({ tab: 'acte-suivi' }). */
export function changerParametres(params: Params): void {
  aller(adresseAvec(params));
}

/** Adresse de la page actuelle avec des parametres changes. */
export function adresseAvec(params: Params): string {
  const p: Params = { ...parametres() };
  for (const [k, v] of Object.entries(params)) {
    if (v === null || v === undefined || v === '') delete p[k];
    else p[k] = v;
  }
  return adresse(pageActuelle(), p);
}

/** Remplace l'adresse sans garder la page dans l'historique (redirection). */
export function remplacer(page: string, params?: Params): void {
  history.replaceState(null, '', adresse(page, params));
  afficher();
}

/** Reaffiche la page actuelle (donnees changees : acte valide, participant ajoute...). */
export function recharger(): void {
  afficher();
}

/** Clic sur un lien de l'application : navigation interne ; Ctrl, Maj ou clic du milieu : le navigateur ouvre un onglet. */
export function ouvrirLien(ev: MouseEvent, url: string): void {
  if (ev.button !== 0 || ev.ctrlKey || ev.metaKey || ev.shiftKey || ev.altKey) return;
  ev.preventDefault();
  aller(url);
}

function aller(url: string): void {
  history.pushState(null, '', url);
  afficher();
}

// ===================== affichage de la page (branche par le demarrage, main.ts) =====================

let afficher: () => void = () => undefined;

/** Branche la fonction qui affiche la page de l'adresse, et l'appelle a chaque changement (liens, precedent / suivant). */
export function demarrerNavigation(afficherPage: () => void): void {
  afficher = afficherPage;
  window.addEventListener('popstate', afficherPage);
  afficherPage();
}

// ===================== actions liees a l'affichage d'une page =====================

interface Actions {
  apres: (() => void)[];
  quitter: (() => void)[];
}

let enConstruction: Actions = { apres: [], quitter: [] };
let affichee: Actions = { apres: [], quitter: [] };

/** A faire une fois la page a l'ecran (carte, graphique : il leur faut leur taille reelle). */
export function apresAffichage(f: () => void): void {
  enConstruction.apres.push(f);
}

/** A faire quand on quitte la page (liberer une carte, un graphique). */
export function enQuittant(f: () => void): void {
  enConstruction.quitter.push(f);
}

/** Debut de la construction d'une page : ses actions sont gardees a part. */
export function nouvellePage(): void {
  enConstruction = { apres: [], quitter: [] };
}

/** La page construite est a l'ecran : l'ancienne est quittee, les actions de la nouvelle sont lancees. */
export function pageAffichee(): void {
  for (const f of affichee.quitter) f();
  affichee = enConstruction;
  enConstruction = { apres: [], quitter: [] };
  for (const f of affichee.apres) f();
}
