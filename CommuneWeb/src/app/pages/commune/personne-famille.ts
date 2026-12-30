// Onglet "Situation matrimoniale et famille" de la fiche personne (ActeMariage.historique, liens de famille d'apres les actes).

import { Component, input } from '@angular/core';
import { BLOCS, apj, charger, situation } from '../../apj';

/** Reponse de /api/personne/famille. */
interface Famille {
  situation: string;
  /** [id acte, numero, id conjoint, nom conjoint, date, fin, id acte de fin] */
  mariages: string[][];
  liens: {
    lien: string;
    personne: { id: string; nom: string; decede: boolean; date_naissance: string | null } | null;
    acte: { id: string; numero: string } | null;
    remarque: string;
  }[];
}

@Component({ imports: [BLOCS], templateUrl: './personne-famille.html', host: { class: 'box-body' } })
export class PersonneFamille {
  readonly id = input.required<string>();

  protected readonly famille = charger(async () => {
    const f = await apj.get<Famille>('/api/personne/famille', { id: this.id() });
    return {
      situation: situation(f.situation),
      mariages: f.mariages.map(([id_acte, numero, id_conjoint, conjoint, date, fin, id_acte_fin]) => ({
        id_acte,
        numero,
        id_conjoint,
        conjoint,
        date,
        // divorce prononce : lien vers l'acte de divorce
        fin: id_acte_fin ? fin.replace('Divorce', 'Divorce prononcé') : fin.replace('Deces', 'Décès'),
        id_acte_fin,
      })),
      liens: f.liens,
    };
  });
}
