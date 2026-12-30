// Champs d'un formulaire (rendu des champs de PageInsert) : libelle, puis zone de saisie, liste deroulante ou date.
//   <apj-champs [champs]="champs" [valeurs]="valeurs" />      chaque saisie met a jour l'objet valeurs

import { Component, computed, input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ChampRendu, Valeurs } from '../types';
import { ChampDate } from './champ-date';

@Component({ selector: 'apj-champs', imports: [FormsModule, ChampDate], templateUrl: './champs.html', host: { class: 'input-container' } })
export class Champs {
  readonly champs = input.required<ChampRendu[]>();
  readonly valeurs = input.required<Valeurs>();

  /** valeurs enregistrees qui ne sont plus proposees (client devenu inactif...) : elles restent affichees et gardees */
  protected readonly absentes = computed(() => {
    const absentes: Valeurs = {};
    for (const c of this.champs()) {
      const valeur = this.valeurs()[c.nom];
      if (c.saisie === 'liste' && valeur && !c.options.some((o) => o.valeur === valeur)) absentes[c.nom] = valeur;
    }
    return absentes;
  });
}
