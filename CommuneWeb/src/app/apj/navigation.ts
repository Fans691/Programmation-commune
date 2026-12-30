// Navigation entre les pages : adresse /app/<module>/<page>?parametres (ancien module.jsp?but=<module>/<page>.jsp).
// Dans un fichier .html, un lien s'ecrit avec le routerLink d'Angular ; ici, les memes actions depuis le code.

import { Signal, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
import { Params, ParamsPage } from './types';

let routeur: Router;
let retourDemande = false;

/** Appele une fois au demarrage (app.ts). Un lien vers la page deja affichee relit ses donnees. */
export function brancherRouteur(r: Router): void {
  routeur = r;
  let precedente = '';
  r.events.subscribe((e) => {
    if (!(e instanceof NavigationEnd)) return;
    retourDemande = false;
    if (e.urlAfterRedirects === precedente) recharger();
    precedente = e.urlAfterRedirects;
  });
}

/** Ouvre une page : naviguer('commune/personne-fiche', { id }). */
export function naviguer(page: string, params?: Params): void {
  void routeur.navigate(['/' + page], { queryParams: params });
}

/** Adresse d'une page : adresse('commune/personne-fiche', { id }) -> /app/commune/personne-fiche?id=... */
export function adresse(page: string, params?: Params): string {
  return '/app' + routeur.serializeUrl(routeur.createUrlTree(['/' + page], { queryParams: params }));
}

/** Meme page, parametres changes (vide ou null = parametre retire) : changerParametres({ tab: 'acte-suivi' }). */
export function changerParametres(params: Params): void {
  const queryParams = Object.fromEntries(Object.entries(params).map(([k, v]) => [k, v === '' ? null : v]));
  void routeur.navigate([], { queryParams, queryParamsHandling: 'merge' });
}

/** Parametres de l'adresse, dans un composant : p = parametres(); puis this.p()['id']. Ils suivent l'adresse. */
export function parametres(): Signal<ParamsPage> {
  return toSignal(inject(ActivatedRoute).queryParams, { requireSync: true }) as Signal<ParamsPage>;
}

/** Page affichee et ses parametres : { page: 'commune/personne-fiche', params: { id: 'PRS000001' } }. */
export function pageActuelle(): { page: string; params: ParamsPage } {
  const { root, queryParams } = routeur.parseUrl(routeur.url);
  return { page: root.children['primary']?.segments.map((s) => s.path).join('/') ?? '', params: queryParams };
}

/** Revient a la page precedente. */
export function revenir(): void {
  retourDemande = true;
  history.back();
}

/** Vrai quand la page affichee est deja en train d'etre quittee (revenir). */
export function pageQuittee(): boolean {
  return retourDemande;
}

/** Numero de lecture des donnees : il change a chaque recharger(). */
export const lecture = signal(0);

/** Relit les donnees de la page affichee (acte valide, participant ajoute...). */
export function recharger(): void {
  lecture.update((n) => n + 1);
}
