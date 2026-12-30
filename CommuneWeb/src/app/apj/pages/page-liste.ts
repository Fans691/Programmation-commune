// Page decrite par pageListe(...) : titre, texte, boutons, remarque, puis la liste avec recherche.

import { Component, input } from '@angular/core';
import { Boutons } from '../blocs/boutons';
import { Liste } from '../liste/liste';
import { Description, DescriptionListe } from '../types';
import { decrire } from './decrire';

@Component({ imports: [Boutons, Liste], templateUrl: './page-liste.html', host: { class: 'content-wrapper' } })
export class PageListe {
  readonly description = input.required<Description<DescriptionListe>>();
  protected readonly d = decrire(this.description);
}
