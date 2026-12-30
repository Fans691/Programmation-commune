// Onglet "Informations et participants" d'un acte : informations specifiques (getLignes) et autres personnes de l'acte.

import { Component, input } from '@angular/core';
import { BLOCS, Option, apj, charger, recharger } from '../../apj';

/** Reponse de /api/acte/informations : lignes du detail (getLignes), participants, roles possibles. */
interface InformationsActe {
  id: string;
  /** acte cree (non paye) : participants modifiables */
  cree: boolean;
  lignes: string[][];
  participants: { id: string; id_personne: string; nom: string; role: string }[];
  roles: { id: string; nom: string; libelle: string; explication: string }[];
  explications: { libelle: string; explication: string }[];
  accompagnantSeul: boolean;
  personnes: Option[];
}

@Component({ imports: [BLOCS], templateUrl: './acte-informations.html', host: { class: 'box-body' } })
export class ActeInformations {
  readonly id = input.required<string>();

  protected readonly informations = charger(() => apj.get<InformationsActe>('/api/acte/informations', { id: this.id() }));

  protected async ajouter(id_personne: string, id_role: string): Promise<void> {
    await apj.post('/api/acte/participant', { action: 'ajouter', id_acte: this.id(), id_personne, id_role });
    recharger();
  }

  protected async retirer(id: string): Promise<void> {
    await apj.post('/api/acte/participant', { action: 'retirer', id });
    recharger();
  }
}
