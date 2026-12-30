// Page de connexion (ancien index.jsp + pages/testLogin.jsp) : /api/connexion ouvre la session du framework, puis l'accueil.

import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Envoi, naviguer, session } from '../apj';
import { favicon, gabarit } from '../layout/feuilles';

@Component({ imports: [FormsModule], templateUrl: './connexion.html', host: { class: 'page' } })
export class Connexion {
  /** mot de passe affiche (bouton oeil) */
  protected readonly visible = signal(false);
  protected readonly envoi = new Envoi();

  constructor() {
    gabarit('connexion');
    favicon('/assets/img/favicon-activo.png');
  }

  protected connecter(identifiant: string, passe: string): Promise<void> {
    return this.envoi.lancer(async () => {
      await session.connecter(identifiant, passe);
      naviguer('accueil');
    });
  }
}
