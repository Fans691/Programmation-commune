// Composant racine : pose sur la balise body (les styles du gabarit attendent div.wrapper juste sous body).

import { Component, inject } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { brancherRouteur } from './apj';

@Component({
  selector: 'body',
  imports: [RouterOutlet],
  templateUrl: './app.html',
})
export class App {
  constructor() {
    brancherRouteur(inject(Router));
  }
}
