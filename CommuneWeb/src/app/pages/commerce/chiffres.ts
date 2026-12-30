// Tableau des chiffres cles d'une page d'analyse, une colonne par chiffre : <table [apj-chiffres]="chiffres()"></table>

import { Component, input } from '@angular/core';
import { BLOCS, Params } from '../../apj';

export interface Chiffre {
  titre: string;
  valeur: string;
  /** texte sous la valeur */
  detail?: string;
  /** lien sous la valeur */
  lien?: { libelle: string; page: string; params: Params };
}

@Component({
  selector: 'table[apj-chiffres]',
  imports: [BLOCS],
  templateUrl: './chiffres.html',
  host: { class: 'table table-striped table-bordered table-condensed' },
})
export class Chiffres {
  readonly chiffres = input.required<Chiffre[]>({ alias: 'apj-chiffres' });
}
