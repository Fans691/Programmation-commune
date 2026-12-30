// Releve de compte d'un client ou d'un fournisseur (vue TIERS_RELEVE) : factures, avoirs et paiements par date, avec le solde
// apres chaque operation. Onglet : contenu(Releve, (id) => ({ cote: ACHAT, id })).

import { Component, input } from '@angular/core';
import { BLOCS, Ligne, apj, charger } from '../../apj';
import { Cote } from './commun';

@Component({ selector: 'apj-releve', imports: [BLOCS], templateUrl: './releve.html', host: { class: 'box-body' } })
export class Releve {
  readonly cote = input.required<Cote>();
  /** client ou fournisseur */
  readonly id = input.required<string>();

  protected readonly pieces = charger(async (): Promise<Ligne[]> => {
    const { module } = this.cote();
    const lignes = await apj.tout('commerce.Releve', {
      eq_type_tiers: module === 'vente' ? 'CLIENT' : 'FOURNISSEUR',
      eq_id_tiers: this.id(),
      ordre: 'date_piece, rang, id',
    });
    let solde = 0;
    return lignes.map((r) => {
      solde += Number(r.facture) - Number(r.regle);
      return { ...r, solde, page: `/${module}/${r.rang === 2 ? 'avoir-fiche' : 'facture-fiche'}` };
    });
  });
}
