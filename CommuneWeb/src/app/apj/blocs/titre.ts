// Titre d'une page, avec la fleche de retour : <h1 apj-titre retour="commune/commune-liste">Fiche d'une commune</h1>

import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Params } from '../types';

@Component({
  selector: 'h1[apj-titre]',
  imports: [RouterLink],
  templateUrl: './titre.html',
  host: { class: 'box-title' },
})
export class Titre {
  /** page ouverte par la fleche ; sans page, pas de fleche */
  readonly retour = input<string>();
  /** ses parametres : [params]="{ id: facture.id }" */
  readonly params = input<Params>();
}
