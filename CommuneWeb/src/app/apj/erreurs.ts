// Erreur d'une action (enregistrer, valider, supprimer...) : le message du metier s'affiche dans une alerte, comme dans les
// pages JSP. Rien a ecrire dans les pages. Une erreur du code lui-meme s'affiche dans la console du navigateur (F12).

import { ErrorHandler, Injectable } from '@angular/core';
import { ErreurApi, alerte } from './api';

@Injectable()
export class AfficheErreur implements ErrorHandler {
  handleError(e: unknown): void {
    if (e instanceof ErreurApi) alerte(e);
    else console.error(e);
  }
}
