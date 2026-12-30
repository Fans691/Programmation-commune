// Types du moteur d'affichage APJ : donnees lues par l'API, et descriptions des pages (equivalents TypeScript de
// PageRecherche / PageInsert / PageConsulte du framework). Les descriptions s'ecrivent avec les fonctions de ./page.ts.

import type { Type } from '@angular/core';
import type { Apj } from './api';

// ===================== donnees de l'API =====================

/** Une ligne lue par l'API : nom du champ C# (= colonne) -> valeur (dates JJ/MM/AAAA). Ex. commune.nom, acte.montant */
export type Ligne = Record<string, any>;

/** Parametres envoyes a l'API ou a une page (?id=...&acte=update). */
export type Params = Record<string, string | number | boolean | null | undefined>;

/** Parametres de l'adresse de la page, comme request.getParameter : p['id']. */
export type ParamsPage = Record<string, string>;

export type TypeChamp = 'texte' | 'nombre' | 'date';

/** Champ d'une classe du framework (colonne de la table ou de la vue). */
export interface Champ {
  nom: string;
  type: TypeChamp;
  defaut?: string | number | null;
}

/** Structure d'une classe : cle et champs (/api/champs). */
export interface Structure {
  cle: string;
  champs: Champ[];
}

/** Resultat de /api/rechercher (UserEJB.getDataPage). */
export interface Resultat extends Structure {
  lignes: Ligne[];
  total: number;
  page: number;
  npp: number;
  sommes: Record<string, number>;
}

/** Resultat de /api/objet : un objet et les champs de sa classe. */
export interface Fiche extends Structure {
  objet: Ligne;
}

/** Option d'une liste deroulante (affichage.Liste). */
export interface Option {
  valeur: string;
  libelle: string;
}

// ===================== elements d'une page =====================

/**
 * Lien d'une colonne ou d'un champ vers une page, avec ?id=<valeur> :
 * 'commune/commune-fiche' (valeur = cle de la ligne) ou { page: 'commune/personne-fiche', valeur: 'id_personne' }.
 * La page peut dependre de la ligne : { page: (l) => (l.type_facture === 'AVOIR' ? 'vente/avoir-fiche' : 'vente/facture-fiche') }.
 */
export type Lien = string | { page: string | ((ligne: Ligne) => string); valeur?: string; param?: string };

/**
 * Critere de recherche (listeCrt / listeInt de PageRecherche) : ecrit avec intervalle(...), choix(...) (choix fixes,
 * filtre "contient") ou liste(...) (choix lus dans une table, filtre "egal" sur la valeur : eq_champ).
 */
export interface Critere {
  libelle?: string;
  /** deux champs (du / au) : libelles des deux champs */
  intervalle?: [string, string];
  /** liste deroulante a choix fixes, ou adresse d'une servlet qui renvoie les choix */
  options?: Option[] | string;
  /** liste deroulante chargee depuis une classe (affichage.Liste) */
  liste?: SourceListe;
  /** libelle du choix vide en tete d'une liste chargee ("Tous" par defaut) */
  libelleVide?: string;
}

/** Liste deroulante chargee depuis une classe (affichage.Liste) : ecrite avec liste(...) de page.ts. */
export interface SourceListe {
  classe: string;
  libelle: string;
  valeur?: string;
  criteres?: Params;
}

/** Champ d'un formulaire (PageInsert : setLibelle, Liste, setDefaut). */
export interface ChampSaisie {
  libelle?: string;
  /** affiche : valeur en lecture seule (colonne d'un tableau de lignes) */
  saisie?: 'texte' | 'nombre' | 'date' | 'liste' | 'zone' | 'affiche';
  /** choix fixes, ou adresse d'une servlet qui renvoie les choix ('/api/acte/classes') */
  options?: Option[] | string;
  /** liste deroulante chargee depuis une classe */
  liste?: SourceListe;
  /** choix vide en tete de liste (Liste.setEstVide) */
  estVide?: boolean;
  libelleVide?: string;
  /** valeur par defaut, ou fonction appelee a l'ouverture du formulaire (ex. aujourdhui) */
  defaut?: string | (() => string);
}

/** Bouton : lien vers une page, ou action. Ecrit avec bouton(...) / suppression(...) de page.ts, ou en objet. */
export interface Bouton {
  libelle: string;
  /** page ouverte, ex. 'commune/commune-saisie' */
  page?: string;
  /** parametres de la page : fixes, ou calcules depuis l'objet affiche : (commune) => ({ id_commune: commune.id }) */
  params?: Params | ((objet: Ligne) => Params);
  /** action a la place d'un lien (valider, annuler...) */
  action?: (objet: Ligne) => unknown;
  /** primary (par defaut), secondary, default ; danger = suppression, a gauche dans le pied d'une fiche */
  style?: 'primary' | 'secondary' | 'default' | 'danger';
  /** affiche seulement si la condition est vraie */
  si?: (objet: Ligne) => boolean;
}

/** Message encadre en tete d'une page ou d'une fiche ; ecrit avec info(...), attention(...), succes(...), danger(...). */
export interface Message {
  style: 'info' | 'warning' | 'success' | 'danger';
  /** **mots en gras** ; un retour a la ligne commence une nouvelle ligne */
  texte: string;
  /** lien a la fin du message, et ce qu'il fait */
  lien?: string;
  action?: () => unknown;
}

/** Un message, plusieurs, ou aucun : une condition s'ecrit directement, reste > 0 && attention(...). */
export type Messages = Message | null | undefined | false | (Message | null | undefined | false)[];

/** Colonnes d'un tableau : champ -> libelle (7 au plus), et liens des colonnes : champ -> page. */
export interface ColonnesTableau {
  colonnes: Record<string, string>;
  liens?: Record<string, Lien>;
}

/** Liste avec recherche (PageRecherche) : classe lue, colonnes, criteres. */
export interface Recherche extends ColonnesTableau {
  /** classe du framework (namespace.Classe), en general une vue XLib */
  classe: string;
  /** criteres du filtre : champ -> libelle, ou intervalle(...), choix(...), liste(...) */
  criteres?: Record<string, string | Critere>;
  /** colonnes totalisees dans la recapitulation : ['montant'], ou avec leur titre { montant: 'Total (Ar)' } */
  somme?: string[] | Record<string, string>;
  /** tri par defaut, ex. 'date_acte desc, id desc' */
  ordre?: string;
  /** titre du fichier exporte */
  titre?: string;
}

// ===================== descriptions des pages =====================

/** Description d'une page, ou fonction qui la calcule d'apres les parametres de l'adresse (?id_facture=...). */
export type Description<D> = D | ((p: ParamsPage) => D | Promise<D>);

/** Page decrite : renvoyee par pageListe(...), pageSaisie(...), pageFiche(...), et donnee a page(...) dans routes.ts. */
export interface PageDecrite<D = any> {
  genre: 'liste' | 'saisie' | 'saisieLignes' | 'action' | 'fiche';
  description: Description<D>;
}

/** En-tete d'une page de saisie. */
export interface EnTeteSaisie {
  titre: string;
  /** fleche de retour devant le titre : page et parametres */
  precedent?: { page: string; params?: Params };
  /** paragraphe sous le titre */
  texte?: string;
  /** message encadre sous le titre : info(...), attention(...) */
  message?: Messages;
}

/** Page liste (PageRecherche) : titre, boutons, puis liste avec filtre, export, tri et pagination. */
export interface DescriptionListe extends Recherche {
  titre: string;
  /** paragraphe sous le titre */
  texte?: string;
  /** boutons sous le titre (Nouveau...) */
  boutons?: Bouton[];
  /** paragraphe sous les boutons */
  remarque?: string;
  /** criteres fixes, toujours appliques : { eq_type_bon: 'LIVRAISON' } */
  filtres?: Params;
}

/** Page de saisie (PageInsert + apresTarif) : creation, et modification avec &acte=update&id=... */
export interface DescriptionSaisie extends EnTeteSaisie {
  /** titre en modification */
  titreModif?: string;
  /** classe enregistree, ex. 'commune.Commune' */
  classe: string;
  nomtable: string;
  /** champs dans l'ordre : champ -> libelle, ou liste(...), choix(...), { libelle, defaut } ; les autres champs suivent */
  champs: Record<string, string | ChampSaisie>;
  /** champs caches */
  caches?: string[];
  /** valeurs de depart d'une creation, meme pour un champ cache : { id_facture_client: facture.id } */
  depart?: Params;
  /** fiche ouverte apres l'enregistrement, avec ?id=<id> */
  retour?: string;
  /** page ouverte apres l'enregistrement, sans l'id enregistre : 'acte/acte-liste' ou { page, params } */
  apres?: string | { page: string; params: Params };
}

/** Colonne du tableau de lignes d'un document (pageSaisieLignes). */
export interface ChampLigne extends ChampSaisie {
  /** liste : colonnes de l'objet choisi recopiees dans la ligne : { prix_unitaire: 'prix_vente', tva: 'tva' } */
  recopier?: Record<string, string>;
  /** vrai : valeur affichee sans pouvoir la changer (article d'une ligne de commande) */
  fige?: (ligne: Ligne) => boolean;
  /** largeur de la colonne, ex. '30%' */
  largeur?: string;
}

/** Tableau des lignes d'un document : colonnes saisies, colonnes calculees, totaux. */
export interface SaisieLignes {
  /** titre au-dessus du tableau */
  titre?: string;
  /** classe des lignes enregistrees (ClassFille), ex. 'vente.FactureLigne' */
  classe: string;
  /** colonne qui relie la ligne au document, ex. 'id_facture' */
  liaison: string;
  /** classe lue pour modifier un document (vue _LIB, avec les libelles) ; la classe enregistree par defaut */
  lecture?: string;
  /** colonnes, dans l'ordre : champ -> libelle, ou liste(...), { libelle, saisie: 'affiche' }... */
  champs: Record<string, string | ChampLigne>;
  /** colonnes calculees pendant la saisie : { montant: ['Montant', (ligne, entete) => ariary(...)] } */
  calculs?: Record<string, [string, (ligne: Ligne, entete: Ligne) => string]>;
  /** totaux sous le tableau : [libelle, valeur] */
  totaux?: (lignes: Ligne[], entete: Ligne) => [string, string][];
  /** lignes reprises d'un autre document (reception, livraison, avoir) : pas de ligne ajoutee */
  fixes?: boolean;
  /** champ qui fait compter la ligne : vide ou 0, la ligne est ignoree ; premier champ par defaut */
  requis?: string;
}

/** Valeurs de depart d'un nouveau document : en-tete et lignes (ex. ce qui reste a facturer d'une commande). */
export interface Depart {
  entete?: Ligne;
  lignes?: Ligne[];
}

/** Page de saisie d'un document a lignes (PageInsertMultiple + apresMultiple) : en-tete, puis tableau de lignes. */
export interface DescriptionLignes extends EnTeteSaisie {
  titreModif?: string;
  /** classe du document (ClassMere), ex. 'vente.Facture' */
  classe: string;
  /** champs de l'en-tete : comme pageSaisie */
  champs: Record<string, string | ChampSaisie>;
  /** champs de l'en-tete caches ; les champs non decrits sont caches aussi */
  caches?: string[];
  lignes: SaisieLignes;
  /** valeurs de depart d'un nouveau document, d'apres les parametres de la page (?id_commande=...) */
  depart?: (p: ParamsPage) => Promise<Depart | null> | Depart | null;
  /** question posee avant d'enregistrer un document definitif : « Enregistrer cet avoir ? Il est définitif. » */
  question?: string;
  /** fiche ouverte apres l'enregistrement, avec ?id=<id> */
  retour: string;
}

/** Page dont les champs ne sont pas ceux d'une classe : ils sont envoyes a une action (methode metier). */
export interface DescriptionAction extends EnTeteSaisie {
  /** champs, comme pageSaisie : liste(...), choix(...), { libelle, saisie: 'date', defaut } */
  champs: Record<string, string | ChampSaisie>;
  /** libelle du bouton */
  libelle: string;
  /** recoit les valeurs saisies : (v) => apj.executer('caisse.MouvementCaisse', 'virer', v) */
  action: (valeurs: Record<string, string>) => Promise<unknown>;
  /** page ouverte quand l'action a reussi */
  apres: { page: string; params?: Params };
}

/** Liste liee affichee sous une fiche (fokontany d'une commune...). */
export interface ListeLiee extends ColonnesTableau {
  titre: string;
  /** paragraphe sous le titre */
  texte?: string;
  classe: string;
  /** criteres fixes calcules depuis l'objet de la fiche : (commune) => ({ eq_id_commune: commune.id }) */
  filtres: (objet: Ligne) => Params;
  ordre?: string;
  boutons?: Bouton[];
  /** texte quand la liste est vide */
  vide?: string;
}

/** Page fiche (PageConsulte) : un objet, boutons Modifier / Supprimer, listes liees ou onglets. */
export interface DescriptionFiche {
  /** titre fixe, ou calcule depuis l'objet : (facture) => 'Facture ' + facture.numero */
  titre: string | ((objet: Ligne) => string);
  /** classe lue, en general une vue XLib */
  classe: string;
  /** page de retour (fleche du titre, et apres la suppression) */
  retour: string;
  /** libelles des champs ; les autres champs gardent leur nom */
  libelles?: Record<string, string>;
  /** a la place de libelles : seulement ces champs, dans cet ordre (champ -> libelle) */
  champs?: Record<string, string>;
  /** message en tete de la fiche (situation, ce qui reste a faire), calcule depuis l'objet */
  message?: (objet: Ligne) => Messages | Promise<Messages>;
  /** champs caches */
  masques?: string[];
  /** liens sur des champs : champ -> page (valeur = le champ) */
  liens?: Record<string, Lien>;
  /** liens sous la fiche (« Voir la commune »), separes par un point */
  voir?: Bouton[];
  /** resume calcule, affiche sous les details dans un encadre */
  resume?: (objet: Ligne, api: Apj) => Promise<Messages>;
  /** page de modification : bouton Modifier (?acte=update&id=) */
  modifier?: string;
  /** suppression : bouton Supprimer (classe enregistree, question de confirmation) */
  supprimer?: { classe: string; question: string };
  /** boutons Modifier et Supprimer affiches seulement si la condition est vraie (document pas encore valide) */
  modifiable?: (objet: Ligne) => boolean;
  /** autres boutons du pied, de gauche a droite (a droite du bouton Modifier) */
  boutons?: Bouton[];
  listes?: ListeLiee[];
  /** onglets sous la fiche (&tab=code) ; la fiche prend alors toute la largeur */
  onglets?: Onglet[];
}

/** Onglet liste d'une fiche : liste filtree sur l'identifiant de la fiche (sans pagination). */
export interface DescriptionOnglet extends Recherche {
  /** criteres fixes calcules depuis l'identifiant de la fiche : (id) => ({ eq_id_personne: id }) */
  filtres: (id: string) => Params;
  /** texte quand la liste est vide */
  vide?: string;
  /** aide affichee sous la liste quand elle n'est pas vide */
  aide?: string;
  /** barre d'outils (filtre, colonnes, export, mots-cles) ; oui par defaut */
  outils?: boolean;
}

/** Contenu d'un onglet : un composant Angular et ses entrees (input), lues d'apres l'identifiant de la fiche. */
export interface ContenuOnglet {
  composant: Type<unknown>;
  entrees: (id: string) => Record<string, unknown> | Promise<Record<string, unknown>>;
}

/** Onglet d'une fiche (&tab=code). Ecrit avec onglet(...) de page.ts. */
export interface Onglet {
  code: string;
  libelle: string;
  contenu: DescriptionOnglet | ContenuOnglet;
}

// ===================== interne au moteur =====================

/** Champ de formulaire pret a etre affiche : ses choix sont charges. */
export interface ChampRendu {
  nom: string;
  libelle: string;
  saisie: 'texte' | 'nombre' | 'date' | 'liste' | 'zone' | 'affiche';
  options: Option[];
  estVide: boolean;
  libelleVide: string;
}

/** Valeurs d'un formulaire : nom du champ -> valeur (dates au format JJ/MM/AAAA du framework). */
export type Valeurs = Record<string, string>;

export interface Utilisateur {
  id: string;
  login: string;
  nom: string;
  logo: string;
  favicon: string;
}

/** Entree du menu dynamique (MENUDYNAMIQUE, MenuDynamique.renderMenuJson). */
export interface EntreeMenu {
  id: string;
  libelle: string;
  icone: string;
  href: string;
  description: string | null;
  niveau: number;
  fils: EntreeMenu[];
  /** page deduite de href (module.jsp?but=commune/commune-liste.jsp -> commune/commune-liste) */
  route?: string | null;
  parametres?: Record<string, string>;
}
