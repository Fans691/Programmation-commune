// Boites du gabarit : <apj-boite> autour d'une fiche, <apj-cadre> autour d'un tableau ou d'un filtre.

import { Component, booleanAttribute, input } from '@angular/core';

/** Boite d'une fiche (box-fiche), pleine largeur ; <apj-boite centree> : moitie de la largeur, au centre. */
@Component({ selector: 'apj-boite', templateUrl: './boite.html', host: { class: 'row m-0' } })
export class Boite {
  readonly centree = input(false, { transform: booleanAttribute });
}

/** Cadre simple (box) autour d'un tableau ou d'un formulaire de filtre. */
@Component({ selector: 'apj-cadre', templateUrl: './cadre.html', host: { class: 'row m-0' } })
export class Cadre {}
