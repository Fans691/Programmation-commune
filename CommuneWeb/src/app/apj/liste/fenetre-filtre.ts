// Fenetre « Filtre » d'une liste.

import { Component, input, linkedSignal, output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ChampDate } from '../formulaire/champ-date';
import { ChampFiltre } from './criteres';
import { Fenetre } from './fenetre';

@Component({ selector: 'apj-fenetre-filtre', imports: [FormsModule, ChampDate, Fenetre], templateUrl: './fenetre-filtre.html' })
export class FenetreFiltre {
  readonly champs = input.required<ChampFiltre[]>();
  /** type des champs de la classe : une date se saisit avec le calendrier */
  readonly types = input.required<Record<string, string>>();
  /** criteres deja appliques */
  readonly appliques = input.required<Record<string, string>>();
  readonly filtrer = output<Record<string, string>>();
  readonly fermer = output<void>();

  protected readonly saisie = linkedSignal<Record<string, string>>(() => ({ ...this.vide(), ...this.appliques() }));

  /** Tous les champs vides : aucun filtre. */
  protected vide(): Record<string, string> {
    return Object.fromEntries(this.champs().map((c) => [c.cle, '']));
  }
}
