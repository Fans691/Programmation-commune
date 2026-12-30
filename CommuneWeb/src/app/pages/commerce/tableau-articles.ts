// Onglet « Articles » d'un document : article, quantite, prix, TVA, montant, puis les colonnes de suivi.
//   onglet('articles', 'Articles', contenu(TableauArticles, async (id) => ({ lignes: await apj.tout(...), suivi: { quantite_livree: 'Livré' } })))

import { Component, computed, input } from '@angular/core';
import { BLOCS, Ligne, Messages, somme } from '../../apj';
import { quantite } from './commun';

@Component({ imports: [BLOCS], templateUrl: './tableau-articles.html', host: { class: 'box-body' } })
export class TableauArticles {
  readonly lignes = input.required<Ligne[]>();
  /** colonnes de suivi : { quantite_livree: 'Livré', quantite_avoir: 'Repris (avoir)' } */
  readonly suivi = input<Record<string, string>>({});
  /** message au-dessus du tableau */
  readonly message = input<Messages>();

  protected readonly colonnesSuivi = computed(() => Object.entries(this.suivi()).map(([champ, libelle]) => ({ champ, libelle })));
  protected readonly totaux = computed(() => [
    { libelle: 'Total HT', montant: somme(this.lignes(), 'montant_ht') },
    { libelle: 'TVA', montant: somme(this.lignes(), 'montant_tva') },
    { libelle: 'Total TTC', montant: somme(this.lignes(), 'montant_ttc') },
  ]);
  protected readonly quantite = quantite;
}
