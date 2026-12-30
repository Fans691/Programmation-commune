// Description d'une page decrite (pageListe, pageSaisie, pageFiche...), donnee par la route.

import { Signal } from '@angular/core';
import { charger } from '../charger';
import { parametres } from '../navigation';
import { Description, ParamsPage } from '../types';

/** Description a afficher ; si c'est une fonction, elle est appelee avec les parametres de l'adresse. */
export function decrire<D>(description: Signal<Description<D>>): Signal<D | undefined> {
  const p = parametres();
  return charger(() => {
    const d = description();
    return typeof d === 'function' ? (d as (p: ParamsPage) => D | Promise<D>)(p()) : d;
  });
}
