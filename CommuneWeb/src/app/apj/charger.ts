// Lecture des donnees d'un composant.

import { DestroyRef, InjectionToken, Signal, effect, inject, signal } from '@angular/core';
import { alerte } from './api';
import { lecture, pageQuittee, revenir } from './navigation';

/** Fourni par les onglets : une erreur dans un onglet ne quitte pas la page. */
export const DANS_ONGLET = new InjectionToken<boolean>('DANS_ONGLET');

/**
 * Lit des donnees et les garde dans un signal, undefined tant qu'elles ne sont pas arrivees :
 *
 *   id = input<string>();
 *   fiche = charger(() => apj.objet('commune.CommuneLib', this.id()));
 *
 * et dans le .html : @if (fiche(); as f) { ... }
 *
 * Les donnees sont relues quand un signal lu par la fonction change (id de l'adresse...) et par recharger() ; les
 * anciennes restent affichees en attendant. Dans une fonction async, lire les signaux avant le premier await.
 * Une erreur affiche son message, puis revient a la page precedente si la page n'a rien a afficher : rien a ecrire.
 */
export function charger<T>(lire: () => Promise<T> | T): Signal<T | undefined> {
  const donnees = signal<T | undefined>(undefined);
  const dansOnglet = inject(DANS_ONGLET, { optional: true });
  let derniere = 0; // une reponse plus ancienne que la derniere demande est ignoree

  effect(() => {
    lecture();
    const demande = ++derniere;
    const reponse = (async () => lire())();
    reponse.then(
      (d) => {
        if (demande === derniere) donnees.set(d);
      },
      (e) => {
        if (demande !== derniere || pageQuittee()) return;
        alerte(e);
        if (donnees() === undefined && !dansOnglet) revenir();
      },
    );
  });
  inject(DestroyRef).onDestroy(() => (derniere = -1));
  return donnees.asReadonly();
}
