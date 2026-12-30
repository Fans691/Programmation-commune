// Onglet « Articles » d'un bon de stock : quantite, entree et sortie du stock.

import { Component, computed, input } from '@angular/core';
import { BLOCS, ColonnesTableau, Ligne, apj, charger } from '../../apj';
import { quantite } from '../commerce/commun';

@Component({ imports: [BLOCS], templateUrl: './bon-articles.html', host: { class: 'box-body' } })
export class ArticlesBon {
  readonly id = input.required<string>();

  protected readonly lignes = charger(async (): Promise<Ligne[]> => {
    const lignes = await apj.tout('stock.BonLigneLib', { eq_id_bon: this.id(), ordre: 'id' });
    return lignes.map((l) => ({ ...l, nombre: quantite(l) }));
  });
  protected readonly avecService = computed(() => this.lignes()?.some((l) => l.est_stocke !== 1));

  protected readonly articles: ColonnesTableau = {
    colonnes: { designation: 'Article', nombre: 'Quantité', entree: 'Entrée en stock', sortie: 'Sortie du stock' },
    liens: { designation: { page: 'stock/article-fiche', valeur: 'id_article' } },
  };
}
