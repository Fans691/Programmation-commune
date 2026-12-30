// Valeur d'un tableau ou d'une fiche : son texte, dans un lien si elle ouvre une page. <td [apj-valeur]="valeur"></td>

import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ValeurAffichee } from '../colonnes';

@Component({ selector: '[apj-valeur]', imports: [RouterLink], templateUrl: './valeur.html' })
export class Valeur {
  readonly valeur = input.required<ValeurAffichee>({ alias: 'apj-valeur' });
}
