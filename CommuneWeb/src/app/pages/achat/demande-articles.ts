// Onglet « Articles » d'une demande d'achat : demande, deja commande, reste a commander.

import { Component, input } from '@angular/core';
import { BLOCS, ColonnesTableau, apj, charger } from '../../apj';
import { quantite } from '../commerce/commun';

@Component({ imports: [BLOCS], templateUrl: './demande-articles.html', host: { class: 'box-body' } })
export class ArticlesDemande {
  readonly id = input.required<string>();

  protected readonly lignes = charger(async () => {
    const lignes = await apj.tout('achat.DemandeLigneLib', { eq_id_demande: this.id(), ordre: 'id' });
    return lignes.map((l) => ({ ...l, demande: quantite(l) }));
  });

  protected readonly articles: ColonnesTableau = {
    colonnes: {
      designation: 'Article',
      demande: 'Demandé',
      prix_unitaire: 'Prix estimé (Ar)',
      montant_ht: 'Estimation (Ar)',
      quantite_commandee: 'Commandé',
      reste_a_commander: 'Reste à commander',
    },
  };
}
