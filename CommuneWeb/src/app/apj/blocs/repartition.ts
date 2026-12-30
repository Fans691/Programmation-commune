// Tableau de repartition d'une page d'analyse : libelles, nombre, montant, part du total, barre de progression.
//   <table [apj-repartition]="parType()"></table>       parType = computed(() => ({ colonnes: ['Type'], lignes: grouper(...), ... }))

import { Component, computed, input } from '@angular/core';
import { Repartition as DescriptionRepartition } from '../analyse';
import { AriaryPipe, NombrePipe } from '../pipes';

const PART = new Intl.NumberFormat('fr-FR', { maximumFractionDigits: 1 });

@Component({
  selector: 'table[apj-repartition]',
  imports: [AriaryPipe, NombrePipe],
  templateUrl: './repartition.html',
  host: { class: 'table table-striped table-bordered table-condensed' },
})
export class Repartition {
  readonly repartition = input.required<DescriptionRepartition>({ alias: 'apj-repartition' });

  protected readonly avecPart = computed(() => this.repartition().total !== undefined);
  protected readonly nbColonnes = computed(
    () => this.repartition().colonnes.length + (this.repartition().nb ? 1 : 0) + (this.avecPart() ? 3 : 2),
  );

  protected readonly lignes = computed(() => {
    const { lignes, total = 0 } = this.repartition();
    // montant le plus eleve : barre pleine
    const max = Math.max(0, ...lignes.map((g) => g.montant));
    return lignes.map((g) => ({
      ...g,
      barre: max <= 0 ? 0 : Math.round((Math.max(0, g.montant) / max) * 100),
      part: total <= 0 ? '' : PART.format((g.montant * 100) / total) + ' %',
    }));
  });
}
