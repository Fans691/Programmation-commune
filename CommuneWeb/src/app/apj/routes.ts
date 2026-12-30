// Declaration d'une page de l'application dans ../routes.ts : page(chemin, titre, contenu).

import { Type } from '@angular/core';
import { Data, Route } from '@angular/router';
import { PageFiche } from './pages/page-fiche';
import { PageListe } from './pages/page-liste';
import { PageSaisie } from './pages/page-saisie';
import { PageDecrite } from './types';

/**
 * Page de l'application : description (pageListe, pageSaisie, pageFiche...) affichee par le moteur, ou composant Angular.
 *   page('commune/commune-liste', 'Communes', CommuneListe)
 *   page('vente/analyse', 'Analyse des ventes', Analyse, { cote: VENTE })     donnees recues par input()
 */
export function page(path: string, title: string, contenu: PageDecrite | Type<unknown>, data?: Data): Route {
  if (typeof contenu === 'function') return { path, title, component: contenu, data };
  const { genre } = contenu;
  return { path, title, component: genre === 'liste' ? PageListe : genre === 'fiche' ? PageFiche : PageSaisie, data: { ...contenu } };
}
