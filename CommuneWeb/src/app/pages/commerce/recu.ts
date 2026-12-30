// Onglet « Reçu (impression) » d'un mouvement de caisse : recu (entree d'argent) ou piece de caisse (sortie).

import { Component, computed, input } from '@angular/core';
import { BLOCS, Ligne, charger } from '../../apj';
import { enLettres } from './document';
import { Impression } from './impression';

@Component({ imports: [BLOCS, Impression], templateUrl: './recu.html', host: { class: 'box-body' } })
export class RecuImprime {
  readonly mouvement = input.required<Ligne>();

  protected readonly entree = computed(() => this.mouvement().sens === 'ENTREE');
  protected readonly signatures = computed(() => [this.entree() ? 'Le payeur' : 'Le bénéficiaire', 'Pour la commune']);
  protected readonly lettres = charger(() => enLettres(this.mouvement().montant));
}
