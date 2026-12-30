// Document officiel d'une commune et son bouton Imprimer : en-tete, titre, numero, contenu, signatures. Meme presentation que
// les actes : la classe .acte-document de assets/css/commune.css n'imprime que le document.
//   <apj-impression titre="FACTURE" [numero]="f.numero" [id_commune]="f.id_commune" [signatures]="['Le client']"> ... </apj-impression>

import { Component, input } from '@angular/core';
import { apj, charger } from '../../apj';
import { EnteteCommune } from './entete-commune';

@Component({ selector: 'apj-impression', imports: [EnteteCommune], templateUrl: './impression.html' })
export class Impression {
  readonly titre = input.required<string>();
  readonly numero = input.required<string>();
  readonly id_commune = input.required<string>();
  /** titres des signatures, de gauche a droite */
  readonly signatures = input.required<string[]>();
  /** texte en travers d'un document non definitif : BROUILLON, ANNULÉ */
  readonly filigrane = input<string | null>();

  protected readonly commune = charger(async () => (await apj.objet('commune.Commune', this.id_commune())).objet);

  protected imprimer(): void {
    window.print();
  }
}
