// Moteur d'affichage APJ en Angular : tout s'importe d'ici dans les pages.
//   import { apj, bouton, pageListe } from '../../apj';                         page decrite
//   import { BLOCS, apj, charger } from '../../apj';  puis imports: [BLOCS]     composant Angular : blocs de son .html

import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Boite, Cadre } from './blocs/boite';
import { Boutons, Pied } from './blocs/boutons';
import { Details } from './blocs/details';
import { GraphiqueMois } from './blocs/graphique-mois';
import { Messages } from './blocs/messages';
import { Onglets } from './blocs/onglets';
import { Repartition } from './blocs/repartition';
import { Tableau } from './blocs/tableau';
import { Titre } from './blocs/titre';
import { ChampDate } from './formulaire/champ-date';
import { Champs } from './formulaire/champs';
import { Formulaire } from './formulaire/formulaire';
import { FormulaireAction } from './formulaire/formulaire-action';
import { Liste } from './liste/liste';
import { AriaryPipe, NombrePipe, TextePipe } from './pipes';

/** Tout ce qui s'ecrit dans le fichier .html d'une page : blocs du gabarit, routerLink, ngModel, formats. */
export const BLOCS = [
  RouterLink,
  FormsModule,
  Titre,
  Boite,
  Cadre,
  Boutons,
  Pied,
  Messages,
  Details,
  Tableau,
  Onglets,
  Repartition,
  GraphiqueMois,
  Liste,
  Champs,
  ChampDate,
  Formulaire,
  FormulaireAction,
  AriaryPipe,
  NombrePipe,
  TextePipe,
];

export * from './types';
export * from './page';
export * from './format';
export { apj, alerte, erreur, ErreurApi } from './api';
export type { Apj } from './api';
export { charger } from './charger';
export { adresse, brancherRouteur, changerParametres, naviguer, pageActuelle, parametres, recharger } from './navigation';
export { AfficheErreur } from './erreurs';
export { session } from './session';
export { page } from './routes';
export { Envoi, choisirPremiers, enTexte, preparerChamps, valeursDepart } from './formulaire/preparation';
export { grouper, parMois, somme } from './analyse';
export type { Groupe, Repartition, Serie } from './analyse';
