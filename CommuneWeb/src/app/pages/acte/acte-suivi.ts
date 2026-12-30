// Onglet "Mentions et mouvements" d'un acte : mentions marginales, actes lies (prerequis), mouvements produits.

import { Component, input } from '@angular/core';
import { BLOCS, ColonnesTableau, Ligne, apj, charger } from '../../apj';

interface SuiviActe {
  etat: number;
  id_acte_lie: string;
  mentions: Ligne[];
  lies: Ligne[];
  mouvements: Ligne[];
}

@Component({ imports: [BLOCS], templateUrl: './acte-suivi.html', host: { class: 'box-body' } })
export class ActeSuivi {
  readonly id = input.required<string>();

  protected readonly suivi = charger(async () => {
    const s = await apj.get<SuiviActe>('/api/acte/suivi', { id: this.id() });
    // actes lies, avec le sens du lien
    const lies = s.lies.map((l) => ({ ...l, lien: l.id === s.id_acte_lie ? 'Acte de référence' : 'Fait référence à cet acte' }));
    return { ...s, lies };
  });

  protected readonly lies: ColonnesTableau = {
    colonnes: { numero_registre: 'N°', nom_type: 'Type', nom_titulaire: 'Titulaire', date_acte: 'Date', etat_lib: 'État', lien: 'Lien' },
    liens: { numero_registre: 'acte/acte-fiche' },
  };
  protected readonly mouvements: ColonnesTableau = {
    colonnes: {
      date_mouvement: 'Date',
      type_mouvement: 'Mouvement',
      nom_personne: 'Personne',
      adresse_depart: 'Départ',
      adresse_arrivee: 'Arrivée',
    },
    liens: { nom_personne: { page: 'commune/personne-fiche', valeur: 'id_personne' } },
  };
}
