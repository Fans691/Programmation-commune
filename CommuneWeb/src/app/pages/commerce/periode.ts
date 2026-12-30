// Periode et commune choisies dans une page d'analyse : elles sont dans l'adresse de la page (?du=...&au=...&id_commune=...).

import { Component, input, linkedSignal } from '@angular/core';
import { BLOCS, Params, ParamsPage, apj, aujourdhui, charger, naviguer, pageActuelle } from '../../apj';

export interface Periode {
  du: string;
  au: string;
  id_commune: string;
}

/** Periode de l'adresse ; par defaut du 1er janvier a aujourd'hui, toutes les communes. Un champ vide = sans limite. */
export function periode(p: ParamsPage): Periode {
  return { du: p['du'] ?? '01/01/' + new Date().getFullYear(), au: p['au'] ?? aujourdhui(), id_commune: p['id_commune'] ?? '' };
}

/** Criteres de recherche d'une periode : criteres(periode, 'date_facture') -> { min_date_facture, max_date_facture, eq_id_commune }. */
export function criteres(p: Periode, champDate: string): Params {
  return { ['min_' + champDate]: p.du, ['max_' + champDate]: p.au, eq_id_commune: p.id_commune };
}

/** Filtre d'une page d'analyse : <apj-filtre-periode [periode]="periode()" /> */
@Component({ selector: 'apj-filtre-periode', imports: [BLOCS], templateUrl: './periode.html' })
export class FiltrePeriode {
  readonly periode = input.required<Periode>();

  protected readonly saisie = linkedSignal(() => ({ ...this.periode() }));
  protected readonly communes = charger(() => apj.liste('commune.Commune', 'nom'));

  protected filtrer(): void {
    naviguer(pageActuelle().page, { ...this.saisie() });
  }
}
