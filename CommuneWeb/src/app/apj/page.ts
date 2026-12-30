// Fonctions pour decrire les pages : une page standard est une description (pageListe / pageSaisie / pageFiche...) que les
// composants Angular du moteur (./pages) affichent avec le gabarit APJ. La route la declare avec page(...) dans ../routes.ts.

import type { InputSignal, Type } from '@angular/core';
import { apj } from './api';
import { naviguer, recharger } from './navigation';
import {
  Bouton,
  ChampSaisie,
  ContenuOnglet,
  Critere,
  Description,
  DescriptionAction,
  DescriptionFiche,
  DescriptionLignes,
  DescriptionListe,
  DescriptionOnglet,
  DescriptionSaisie,
  Message,
  Onglet,
  Option,
  PageDecrite,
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
export function pageListe(description: Description<DescriptionListe>): PageDecrite<DescriptionListe> {
  return { genre: 'liste', description };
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
 * Page qui depend d'un autre objet : la description est calculee d'apres les parametres de l'adresse :
 *   pageSaisie(async (p) => { const facture = ...; return { titre: 'Payer ' + facture.numero, ... }; })
 */
export function pageSaisie(description: Description<DescriptionSaisie>): PageDecrite<DescriptionSaisie> {
  return { genre: 'saisie', description };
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
export function pageSaisieLignes(description: Description<DescriptionLignes>): PageDecrite<DescriptionLignes> {
  return { genre: 'saisieLignes', description };
}

/**
 * Page dont les champs sont envoyes a une methode metier ([ApiMethode]), sans enregistrer une classe :
 *   export const VirementSaisie = pageAction({
 *     titre: 'Virement', champs: { montant: 'Montant (Ar)' }, libelle: 'Virer',
 *     action: (v) => apj.executer('caisse.MouvementCaisse', 'virer', v), apres: { page: 'tresorerie/journal' },
 *   });
 */
export function pageAction(description: Description<DescriptionAction>): PageDecrite<DescriptionAction> {
  return { genre: 'action', description };
}

/**
 * Page fiche (PageConsulte) : l'objet ?id=..., boutons Modifier / Supprimer, listes liees ou onglets.
 *   export const CommuneFiche = pageFiche({
 *     titre: "Fiche d'une commune", classe: 'commune.CommuneLib', retour: 'commune/commune-liste',
 *     libelles: { nom: 'Commune' },
 *     modifier: 'commune/commune-saisie',
 *     supprimer: { classe: 'commune.Commune', question: 'Supprimer cette commune ?' },
 *   });
 */
export function pageFiche(description: Description<DescriptionFiche>): PageDecrite<DescriptionFiche> {
  return { genre: 'fiche', description };
}

// ===================== onglets d'une fiche =====================

/**
 * Onglet d'une fiche (&tab=code) : une liste, un composant Angular qui recoit l'identifiant de la fiche (id = input.required<string>()),
 * ou un composant et ses donnees (contenu).
 *   onglet('mouvements', 'Mouvements', ongletListe({ ... }))
 *   onglet('personne-famille', 'Famille', PersonneFamille)
 */
export function onglet(code: string, libelle: string, affiche: DescriptionOnglet | ContenuOnglet | Type<unknown>): Onglet {
  return { code, libelle, contenu: typeof affiche === 'function' ? { composant: affiche, entrees: (id) => ({ id }) } : affiche };
}

/**
 * Onglet liste d'une fiche, filtre sur l'identifiant de la fiche.
 *   export const PersonneMouvements = ongletListe({
 *     classe: 'mouvement.MouvementLib', filtres: (id) => ({ eq_id_personne: id }),
 *     colonnes: { date_mouvement: 'Date', type_mouvement: 'Mouvement' }, vide: 'Aucun mouvement',
 *   });
 */
export function ongletListe(description: DescriptionOnglet): DescriptionOnglet {
  return description;
}

/** Entrees d'un composant : { lignes?: Ligne[]; ... } d'apres ses input(). */
type Entrees<C> = { [N in keyof C as C[N] extends InputSignal<any> ? N : never]?: C[N] extends InputSignal<infer V> ? V : never };

/**
 * Onglet : un composant deja ecrit, et la lecture de ses entrees.
 *   onglet('articles', 'Articles', contenu(TableauArticles, async (id) => ({ lignes: await apj.tout('...', { eq_id_facture: id }) })))
 */
export function contenu<C>(composant: Type<C>, entrees: (id: string) => Entrees<C> | Promise<Entrees<C>>): ContenuOnglet {
  return { composant, entrees: entrees as ContenuOnglet['entrees'] };
}

// ===================== champs et criteres =====================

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

// ===================== messages =====================

/** Message bleu : info(`Devis de **${ariary(devis.montant_ttc)}**.`) ; **...** = en gras. */
export function info(texte: string): Message {
  return { style: 'info', texte };
}

/** Message orange : ce qui reste a faire, ce qui bloque. */
export function attention(texte: string): Message {
  return { style: 'warning', texte };
}

/** Message vert : tout est fait. */
export function succes(texte: string): Message {
  return { style: 'success', texte };
}

/** Message rouge. */
export function danger(texte: string): Message {
  return { style: 'danger', texte };
}

// ===================== boutons =====================

/**
 * Bouton qui ouvre une page : bouton('Nouvelle commune', 'commune/commune-saisie'),
 * avec parametres fixes ou calcules : bouton('Ajouter un fokontany', 'commune/fokontany-saisie', (commune) => ({ id_commune: commune.id })).
 */
export function bouton(libelle: string, page: string, params?: Bouton['params']): Bouton {
  return { libelle, page, params };
}

/**
 * Bouton Supprimer (lien "Supprimer" vers apresTarif.jsp?acte=delete) : confirmation, suppression par le framework
 * (controlerDelete de la classe metier), puis page retour. Un refus du metier affiche son message.
 */
export function suppression(classe: string, question: string, retour: string): Bouton {
  return {
    libelle: 'Supprimer',
    style: 'danger',
    action: async (objet) => {
      if (!objet['id'] || !confirm(question)) return;
      await apj.crud('delete', classe, { id: objet['id'] });
      naviguer(retour);
    },
  };
}

/** Demande confirmation, lance l'action, puis relit la page ; un refus du metier affiche son message. */
async function confirmer(question: string, action: () => Promise<unknown>): Promise<void> {
  if (!confirm(question)) return;
  await action();
  recharger();
}

/**
 * Bouton qui valide l'objet affiche (ClassEtat.validerObject), affiche seulement si la condition est vraie :
 *   validation('Approuver', 'achat.Demande', 'Approuver cette demande ?', (demande) => demande.etat === 1)
 */
export function validation(libelle: string, classe: string, question: string, si?: Bouton['si']): Bouton {
  return { libelle, si, action: (objet) => confirmer(question, () => apj.crud('valider', classe, { id: objet['id'] })) };
}

/** Bouton qui annule l'objet affiche (ClassEtat.annuler) : annulation('Annuler', 'achat.Commande', 'Annuler ce bon ?', condition). */
export function annulation(libelle: string, classe: string, question: string, si?: Bouton['si']): Bouton {
  return {
    libelle,
    si,
    style: 'secondary',
    action: (objet) => confirmer(question, () => apj.crud('annuler', classe, { id: objet['id'] })),
  };
}

/**
 * Bouton qui appelle une methode [ApiMethode] de la classe metier avec l'identifiant de l'objet affiche :
 *   methode('Vente comptant', 'vente.Facture', 'vendreComptant', 'Encaisser et livrer ?', (facture) => facture.etat === 1)
 */
export function methode(libelle: string, classe: string, nom: string, question: string, si?: Bouton['si']): Bouton {
  return { libelle, si, action: (objet) => confirmer(question, () => apj.executer(classe, nom, { id: objet['id'] })) };
}
