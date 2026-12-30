// Onglet « Document (impression) » d'une vente ou d'un achat : devis, facture, avoir, bon de commande, bon de livraison ou de
// reception.  onglet('document', 'Document (impression)', documentImprime(async (id) => ({ titre: 'FACTURE', numero, ... })))

import { Component, computed, input } from '@angular/core';
import { BLOCS, ContenuOnglet, Ligne, apj, ariary, charger, contenu, somme } from '../../apj';
import { quantite } from './commun';
import { Impression } from './impression';

export interface DocumentAImprimer {
  /** FACTURE, BON DE COMMANDE... */
  titre: string;
  numero: string;
  id_commune: string;
  /** lignes sous le titre : [libelle, valeur] ; une valeur vide n'est pas imprimee */
  infos: [string, string | null | undefined][];
  /** client, fournisseur... : titre, puis nom et coordonnees */
  tiers?: { titre: string; lignes: (string | null | undefined)[] };
  lignes: Ligne[];
  /** faux : quantites seulement (bon de livraison, bon de reception) */
  prix?: boolean;
  /** totaux sous le tableau, a la place de HT / TVA / TTC */
  totaux?: [string, string][];
  /** phrase du montant : « Arrêtée la présente facture à la somme de » */
  arrete?: string;
  remarque?: string | null;
  /** titres des signatures, de gauche a droite */
  signatures: string[];
  /** texte en travers du document : BROUILLON, ANNULÉ */
  filigrane?: string | null;
}

@Component({ imports: [BLOCS, Impression], templateUrl: './document.html', host: { class: 'box-body' } })
export class DocumentImprime {
  readonly document = input.required<DocumentAImprimer>();

  protected readonly avecPrix = computed(() => this.document().prix ?? true);
  protected readonly infos = computed(() => this.document().infos.filter(([, valeur]) => valeur));
  protected readonly tiers = computed(() => this.document().tiers?.lignes.filter(Boolean) ?? []);
  protected readonly totaux = computed(() => this.document().totaux ?? totauxDocument(this.document().lignes));
  protected readonly total = computed(() => somme(this.document().lignes, 'montant_ttc'));
  protected readonly lettres = charger(() => (this.document().arrete ? enLettres(this.total()) : undefined));
  protected readonly quantite = quantite;
}

/** Contenu de l'onglet : le document lu d'apres l'identifiant de la fiche. */
export function documentImprime(lire: (id: string) => Promise<DocumentAImprimer>): ContenuOnglet {
  return contenu(DocumentImprime, async (id) => ({ document: await lire(id) }));
}

/** Total HT, TVA et TTC d'un document (seulement le total quand il n'y a pas de TVA). */
export function totauxDocument(lignes: Ligne[]): [string, string][] {
  return somme(lignes, 'montant_tva') > 0
    ? [
        ['Total HT', ariary(somme(lignes, 'montant_ht'))],
        ['TVA', ariary(somme(lignes, 'montant_tva'))],
        ['Total TTC', ariary(somme(lignes, 'montant_ttc'))],
      ]
    : [['Total', ariary(somme(lignes, 'montant_ttc'))]];
}

/** Client d'un document : la personne du registre (nom, adresse actuelle, CIN, telephone). */
export async function clientImprime(id: string): Promise<DocumentAImprimer['tiers']> {
  const { objet: p } = await apj.objet('personne.PersonneLib', id);
  return {
    titre: 'Client',
    lignes: [
      [p.nom, p.prenom].filter(Boolean).join(' '),
      p.adresse_logement && `${p.adresse_logement}, ${p.nom_fokontany} (${p.nom_commune})`,
      p.numero_cin && 'CIN ' + p.numero_cin,
      p.telephone,
    ],
  };
}

/** Montant en toutes lettres : « deux cent mille ariary ». */
export async function enLettres(montant: number): Promise<string> {
  return (await apj.appeler<{ valeur: string }>('commerce.Outils', 'montantEnLettres', { montant })).valeur + ' ariary';
}
