// En-tete d'un document officiel : administration a gauche (Faritra, Distrika, Kaominina), Republique a droite.
//   <apj-entete-commune [commune]="commune" [lignes]="[commune.adresse]" />

import { Component, computed, input } from '@angular/core';
import { Ligne } from '../../apj';

@Component({ selector: 'apj-entete-commune', templateUrl: './entete-commune.html' })
export class EnteteCommune {
  readonly commune = input.required<Ligne>();
  /** lignes sous le nom de la commune (service, adresse, telephone) ; une ligne vide n'est pas imprimee */
  readonly lignes = input<(string | null | undefined)[]>([]);
  protected readonly remplies = computed(() => this.lignes().filter(Boolean));
}
