// Contenu d'un onglet decrit par ongletListe(...) : liste filtree sur l'identifiant de la fiche, sans pagination.

import { Component, computed, input } from '@angular/core';
import { DescriptionOnglet } from '../types';
import { Liste } from './liste';

@Component({ imports: [Liste], templateUrl: './onglet-liste.html', host: { class: 'box-body' } })
export class OngletListe {
  readonly description = input.required<DescriptionOnglet>();
  /** identifiant de la fiche */
  readonly id = input.required<string>();

  protected readonly filtres = computed(() => this.description().filtres(this.id()));
}
