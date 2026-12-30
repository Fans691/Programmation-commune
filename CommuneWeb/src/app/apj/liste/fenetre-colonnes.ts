// Fenetre « Reorganiser » d'une liste : choix des colonnes affichees (7 au plus) et du tri.

import { Component, input, linkedSignal, output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Fenetre } from './fenetre';

/** Colonnes affichees et tri choisis. */
export interface ChoixColonnes {
  colonnes: string[];
  tri: string;
}

@Component({ selector: 'apj-fenetre-colonnes', imports: [FormsModule, Fenetre], templateUrl: './fenetre-colonnes.html' })
export class FenetreColonnes {
  /** tous les champs de la classe */
  readonly champs = input.required<{ nom: string; libelle: string }[]>();
  /** colonnes affichees et tri actuel, ex. 'date_acte desc, id desc' */
  readonly actuel = input.required<ChoixColonnes>();
  readonly afficher = output<ChoixColonnes>();
  readonly fermer = output<void>();

  protected readonly saisie = linkedSignal(() => this.depart());

  /** 7 colonnes ('' = pas de colonne) et premier critere du tri. */
  protected depart(): { colonnes: string[]; tri: string; sens: string } {
    const { colonnes, tri } = this.actuel();
    const [colonne = '', sens = 'asc'] = tri.split(',')[0].trim().split(/\s+/);
    return {
      colonnes: Array.from({ length: 7 }, (_, i) => colonnes[i] ?? ''),
      tri: colonne,
      sens: sens.toLowerCase() === 'desc' ? 'desc' : 'asc',
    };
  }

  protected valider(): void {
    const { colonnes, tri, sens } = this.saisie();
    this.afficher.emit({ colonnes: colonnes.filter((c) => c !== ''), tri: tri && tri + ' ' + sens });
  }
}
