// Configuration de l'application : routes, et message affiche pour toute erreur.

import { ApplicationConfig, ErrorHandler, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withComponentInputBinding, withRouterConfig } from '@angular/router';
import { AfficheErreur } from './apj';
import { routes } from './routes';

export const appConfig: ApplicationConfig = {
  providers: [
    // une erreur du metier dans une action (enregistrer, valider...) : son message s'affiche, rien a ecrire dans la page
    provideBrowserGlobalErrorListeners(),
    { provide: ErrorHandler, useClass: AfficheErreur },
    // withComponentInputBinding : ?id=... de l'adresse arrive dans « id = input<string>() » de la page
    provideRouter(routes, withComponentInputBinding(), withRouterConfig({ onSameUrlNavigation: 'reload' })),
  ],
};
