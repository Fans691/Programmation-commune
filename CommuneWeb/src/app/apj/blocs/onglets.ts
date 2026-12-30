// Onglets d'une fiche (nav-tabs-custom du gabarit, parametre &tab=code de l'adresse) :
//   ONGLETS = [onglet('famille', 'Famille', PersonneFamille), onglet('actes', 'Actes', ongletListe({ ... }))];
//   <apj-onglets [onglets]="ONGLETS" [id]="personne.id" />

import { NgComponentOutlet } from '@angular/common';
import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DANS_ONGLET, charger } from '../charger';
import { OngletListe } from '../liste/onglet-liste';
import { parametres } from '../navigation';
import { Onglet } from '../types';

@Component({
  selector: 'apj-onglets',
  imports: [RouterLink, NgComponentOutlet],
  templateUrl: './onglets.html',
  host: { class: 'row m-0' },
  providers: [{ provide: DANS_ONGLET, useValue: true }],
})
export class Onglets {
  readonly onglets = input.required<Onglet[]>();
  /** identifiant de la fiche, donne a chaque onglet */
  readonly id = input.required<string>();

  private readonly p = parametres();
  /** onglet choisi dans l'adresse, sinon le premier */
  protected readonly actif = computed(() => this.onglets().find((o) => o.code === this.p()['tab']) ?? this.onglets()[0]);

  /** composant de l'onglet et ses entrees ; l'onglet precedent reste affiche pendant la lecture */
  private readonly affiche = charger(async () => {
    const { code, contenu } = this.actif();
    const id = this.id();
    const cle = code + ' ' + id;
    if ('composant' in contenu) return { cle, composant: contenu.composant, entrees: await contenu.entrees(id) };
    return { cle, composant: OngletListe, entrees: { description: contenu, id } };
  });
  /** liste d'un seul element : un autre onglet ou une autre fiche (track cle) est toujours un nouveau composant */
  protected readonly affiches = computed(() => [this.affiche()].filter((a) => a !== undefined));
}
