// Fonctions pour ecrire les pages : une page standard est une description (pageListe / pageSaisie / pageFiche) que le
// moteur affiche avec le gabarit APJ ; la route la declare avec page(...) de ../routes.ts.

import { alerte, apj } from './api';
import { naviguer, recharger } from './routeur';
import {
  Bouton,
  ChampSaisie,
  ContenuOnglet,
  Critere,
  Ligne,
  Onglet,
  OngletListe,
  Option,
  PageFiche,
  PageListe,
  PageSaisie,
  PageSaisieLignes,
  Params,
} from './types';

// ===================== pages =====================

/**
 * Page liste avec recherche (PageRecherche).
 *   export const CommuneListe = pageListe({
 *     titre: 'Liste des communes', classe: 'commune.CommuneLib',
 *     criteres: { nom: 'Commune' },
 *     colonnes: { id: 'Id', nom: 'Commune' }, liens: { id: 'commune/commune-fiche' },
 *     boutons: [bouton('Nouvelle commune', 'commune/commune-saisie')],
 *   });
 */
export function pageListe(page: PageListe): PageListe {
  return { ...page, genre: 'liste' };
}

/**
 * Page de saisie (PageInsert + apresTarif) : creation, et modification avec &acte=update&id=...
 * Les parametres de l'adresse qui portent le nom d'un champ le preremplissent (?id_commune=...).
 *   export const CommuneSaisie = pageSaisie({
 *     titre: "Saisie d'une commune", titreModif: "Modification d'une commune",
 *     classe: 'commune.Commune', nomtable: 'COMMUNE',
 *     champs: { nom: 'Commune', district: 'District (Distrika)' },
 *     retour: 'commune/commune-fiche',
 *   });
 */
export function pageSaisie(page: PageSaisie): PageSaisie {
  return { ...page, genre: 'saisie' };
}

/**
 * Page de saisie d'un document a lignes (PageInsertMultiple + apresMultiple) : en-tete, puis tableau de lignes ; tout
 * est enregistre ensemble. Creation, et modification avec &acte=update&id=...
 *   export const DemandeSaisie = pageSaisieLignes({
 *     titre: "Nouvelle demande d'achat", classe: 'achat.Demande',
 *     champs: { id_commune: liste('Commune', 'commune.Commune', 'nom'), objet: 'Objet' },
 *     lignes: {
 *       classe: 'achat.DemandeLigne', liaison: 'id_demande',
 *       champs: { id_article: liste('Article', 'article.ArticleLib', 'nom_complet'), quantite: 'Quantité' },
 *     },
 *     retour: 'achat/demande-fiche',
 *   });
 */
export function pageSaisieLignes(page: PageSaisieLignes): PageSaisieLignes {
  return { ...page, genre: 'saisieLignes' };
}

/**
 * Page fiche (PageConsulte) : l'objet ?id=..., boutons Modifier / Supprimer, listes liees.
 *   export const CommuneFiche = pageFiche({
 *     titre: "Fiche d'une commune", classe: 'commune.CommuneLib', retour: 'commune/commune-liste',
 *     libelles: { nom: 'Commune' },
 *     modifier: 'commune/commune-saisie',
 *     supprimer: { classe: 'commune.Commune', question: 'Supprimer cette commune ?' },
 *   });
 */
export function pageFiche(page: PageFiche): PageFiche {
  return { ...page, genre: 'fiche' };
}

/**
 * Onglet liste d'une fiche, filtre sur l'identifiant de la fiche.
 *   export const PersonneMouvements = ongletListe({
 *     classe: 'mouvement.MouvementLib', filtres: (id) => ({ eq_id_personne: id }),
 *     colonnes: { date_mouvement: 'Date', type_mouvement: 'Mouvement' }, vide: 'Aucun mouvement',
 *   });
 */
export function ongletListe(liste: OngletListe): OngletListe {
  return liste;
}

/**
 * Onglet d'une fiche (&tab=code) : fonction qui recoit l'identifiant de la fiche et renvoie l'affichage, ou ongletListe(...).
 *   onglet('personne-famille', 'Famille', PersonneFamille)
 */
export function onglet(code: string, libelle: string, contenu: ContenuOnglet | OngletListe): Onglet {
  return typeof contenu === 'function' ? { code, libelle, contenu } : { code, libelle, liste: contenu };
}

// ===================== champs, criteres, boutons =====================

/**
 * Liste deroulante chargee depuis une classe (affichage.Liste) : valeur = cle, libelle = colonne.
 *   id_commune: liste('Commune', 'commune.Commune', 'nom')
 *   idpersonne: liste('Personne', 'personne.PersonneLib', 'nom_complet', { criteres: { null_date_deces: 1 } })
 */
export function liste(
  libelle: string,
  classe: string,
  colonne: string,
  options: { vide?: boolean; criteres?: Params; valeur?: string } = {},
): ChampSaisie {
  return { libelle, liste: { classe, libelle: colonne, criteres: options.criteres, valeur: options.valeur }, estVide: options.vide };
}

/**
 * Choix fixes (critere de recherche ou champ de saisie), dans l'ordre donne : [valeur, libelle].
 *   sexe: choix('Sexe', ['', 'Tous'], ['M', 'Masculin'], ['F', 'Féminin'])
 */
export function choix(libelle: string, ...options: [string, string][]): { libelle: string; options: Option[] } {
  return { libelle, options: options.map(([valeur, texte]) => ({ valeur, libelle: texte })) };
}

/** Critere en intervalle, deux champs (du / au) : date_acte: intervalle('Date du', 'au') */
export function intervalle(du: string, au = 'au'): Critere {
  return { libelle: du, intervalle: [du, au] };
}

/**
 * Bouton qui ouvre une page : bouton('Nouvelle commune', 'commune/commune-saisie'),
 * avec parametres fixes ou calcules : bouton('Ajouter un fokontany', 'commune/fokontany-saisie', (commune) => ({ id_commune: commune.id })).
 */
export function bouton(libelle: string, page: string, params?: Bouton['params']): Bouton {
  return { libelle, page, params };
}

/** Bouton Supprimer : confirmation, suppression par le framework (controlerDelete), puis page retour. */
export function suppression(classe: string, question: string, retour: string): Bouton {
  return { libelle: 'Supprimer', style: 'danger', supprimer: { classe, question, retour } };
}

/** Parametres d'un bouton pour l'objet affiche. */
export function parametresBouton(b: Bouton, objet: Ligne): Params {
  return typeof b.params === 'function' ? b.params(objet) : (b.params ?? {});
}

// ===================== actions communes =====================

/** Demande confirmation, lance l'action, puis reaffiche la page ; message metier en cas de refus. */
async function confirmer(question: string, action: () => Promise<unknown>): Promise<void> {
  if (!confirm(question)) return;
  try {
    await action();
    recharger();
  } catch (e) {
    alerte(e);
  }
}

/**
 * Bouton qui valide l'objet affiche (ClassEtat.validerObject), affiche seulement si la condition est vraie :
 *   validation('Approuver', 'achat.Demande', 'Approuver cette demande ?', (demande) => demande.etat === 1)
 */
export function validation(libelle: string, classe: string, question: string, si?: Bouton['si']): Bouton {
  return { libelle, si, action: (objet) => confirmer(question, () => apj.crud('valider', classe, { id: objet.id })) };
}

/** Bouton qui annule l'objet affiche (ClassEtat.annuler) : annulation('Annuler', 'achat.Commande', 'Annuler ce bon ?', condition). */
export function annulation(libelle: string, classe: string, question: string, si?: Bouton['si']): Bouton {
  return { libelle, si, style: 'secondary', action: (objet) => confirmer(question, () => apj.crud('annuler', classe, { id: objet.id })) };
}

/**
 * Bouton qui appelle une methode [ApiMethode] de la classe metier avec l'identifiant de l'objet affiche :
 *   methode('Vente comptant', 'vente.Facture', 'vendreComptant', 'Encaisser et livrer ?', (facture) => facture.etat === 1)
 */
export function methode(libelle: string, classe: string, nom: string, question: string, si?: Bouton['si']): Bouton {
  return { libelle, si, action: (objet) => confirmer(question, () => apj.executer(classe, nom, { id: objet.id })) };
}

/**
 * Suppression (lien "Supprimer" vers apresTarif.jsp?acte=delete) : confirmation, UserEJB.deleteObject
 * (controlerDelete de la classe metier), puis page retour. Message metier en cas de refus.
 */
export async function supprimer(classe: string, id: string | undefined, question: string, retour: string): Promise<void> {
  if (!id || !confirm(question)) return;
  try {
    await apj.crud('delete', classe, { id });
    naviguer(retour);
  } catch (e) {
    alerte(e);
  }
}
