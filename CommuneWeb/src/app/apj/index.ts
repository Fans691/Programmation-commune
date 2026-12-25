// Moteur d'affichage APJ en TypeScript : tout s'importe d'ici dans les pages (import { el, titre, ... } from '../../apj').

export * from './types';
export { apj, alerte, erreur, ErreurApi } from './api';
export type { Apj } from './api';
export { el, remplir, ESPACE_INSECABLE } from './html';
export type { Enfant, Attributs } from './html';
export * from './format';
export * from './page';
export { adresse, naviguer, changerParametres, recharger, parametres, pageActuelle, apresAffichage, enQuittant } from './routeur';
export type { ParamsPage } from './routeur';
export { session } from './session';
export { titre, boite, boiteCentree, cadre, lien, boutons, pied, options, details, tableau } from './blocs';
export { liste as listeRecherche } from './liste';
export { onglets } from './onglets';
export { champs, preparerChamps, formulaire, formulaireAction, enTexte } from './saisie';
export type { Valeurs, FormulaireAction } from './saisie';
export { formulaireLignes } from './lignes';
export { page, construirePage } from './routes';
export type { Page, ContenuPage } from './routes';
export { grouper, parMois, somme, repartition, graphiqueMois } from './analyse';
export type { Groupe, Repartition, Serie } from './analyse';
