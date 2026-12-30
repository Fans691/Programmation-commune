// Tableau simple : listes liees d'une fiche, tableaux d'un onglet.
//   FACTURES = { colonnes: { numero: 'N°', montant: 'Montant' }, liens: { numero: 'vente/facture-fiche' } };
//   <table [apj-tableau]="FACTURES" [lignes]="factures" vide="Aucune facture" condense></table>

import { Component, booleanAttribute, computed, input } from '@angular/core';
import { versColonnes, versValeur } from '../colonnes';
import { ColonnesTableau, Ligne } from '../types';
import { Valeur } from './valeur';

@Component({
  selector: 'table[apj-tableau]',
  imports: [Valeur],
  templateUrl: './tableau.html',
  host: { class: 'table table-bordered table-striped', '[class.table-condensed]': 'condense()' },
})
export class Tableau {
  /** colonnes (champ -> libelle) et liens des colonnes */
  readonly tableau = input.required<ColonnesTableau>({ alias: 'apj-tableau' });
  readonly lignes = input.required<Ligne[]>();
  /** texte quand il n'y a aucune ligne */
  readonly vide = input<string>();
  /** tableau resserre (onglets) */
  readonly condense = input(false, { transform: booleanAttribute });

  protected readonly colonnes = computed(() => versColonnes(this.tableau()));
  protected readonly rangees = computed(() =>
    this.lignes().map((l) => this.colonnes().map((c) => versValeur(l, c.nom, undefined, c.lien, 'id'))),
  );
}
