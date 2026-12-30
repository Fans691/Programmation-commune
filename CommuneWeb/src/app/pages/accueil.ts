// accueil : page d'arrivee apres la connexion (ancien accueil.jsp).

import { Component } from '@angular/core';
import { session } from '../apj';

@Component({ templateUrl: './accueil.html', host: { class: 'content-wrapper' } })
export class Accueil {
  protected readonly utilisateur = session.utilisateur;
}
