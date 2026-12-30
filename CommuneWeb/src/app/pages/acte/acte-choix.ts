// acte/acte-choix : choix du type d'acte a creer (types actifs ; une seule ligne Demenagement interne / externe).

import { Component, input } from '@angular/core';
import { BLOCS, Ligne, apj, ariary, charger } from '../../apj';

@Component({ imports: [BLOCS], templateUrl: './acte-choix.html', host: { class: 'content-wrapper' } })
export class ActeChoix {
  /** titulaire choisi depuis sa fiche (bouton « Nouvel acte ») */
  readonly id_titulaire = input<string>();

  protected readonly types = charger(async () => {
    const types = await apj.get<Ligne[]>('/api/acte/types');
    const demenagements = types.filter((t) => t.demenagement);
    return types
      .filter((t) => !t.demenagement || t === demenagements[0])
      .map((t) => {
        if (!t.demenagement) return { id: t.id, nom: t.nom, description: t.description, requis: t.nom_type_requis, prix: ariary(t.prix) };
        // une seule ligne : le type (interne / externe) est determine d'apres le logement d'arrivee
        return {
          id: t.id,
          nom: 'Déménagement',
          description:
            "Interne (même commune) ou externe (autre commune ou hors registre) : déterminé automatiquement d'après le logement d'arrivée",
          requis: '',
          prix: demenagements.map((d) => ariary(d.prix)).join(' / '),
        };
      });
  });
}
