// Fenetre du gabarit (modal) avec son fond sombre ; un clic sur le fond ou sur la croix la ferme :
//   @if (ouverte()) { <apj-fenetre (fermer)="ouverte.set(false)">...</apj-fenetre> }

import { Component, input, output } from '@angular/core';

@Component({ selector: 'apj-fenetre', templateUrl: './fenetre.html' })
export class Fenetre {
  /** classe de la fenetre dans le gabarit : « clavier » (filtre, colonnes) ou « modal-dialog-centered » */
  readonly classe = input('clavier');
  readonly fermer = output<void>();

  protected clicFond(ev: MouseEvent): void {
    if (ev.target === ev.currentTarget) this.fermer.emit();
  }
}
