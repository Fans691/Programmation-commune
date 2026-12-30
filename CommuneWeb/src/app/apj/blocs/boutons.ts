// Boutons d'une page, ecrits avec bouton(...), suppression(...), validation(...)... de page.ts :
//   <apj-boutons [boutons]="BOUTONS" />                     cote a cote (sous le titre d'une liste)
//   <apj-pied [boutons]="BOUTONS" [objet]="facture" />      pied d'une fiche : a droite, Supprimer a gauche

import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Bouton, Ligne, Params } from '../types';

/** Bouton pret a afficher : lien vers une page, ou action. */
interface BoutonAffiche {
  libelle: string;
  classe: string;
  marge: string | null;
  page?: string;
  params?: Params;
  action: () => unknown;
}

/** Parametres de la page ouverte par un bouton : fixes, ou calcules depuis l'objet affiche. */
export function parametresBouton(b: Bouton, objet: Ligne): Params | undefined {
  return typeof b.params === 'function' ? b.params(objet) : b.params;
}

function preparer(b: Bouton, objet: Ligne, classe: string, marge: string | null = null): BoutonAffiche {
  return {
    libelle: b.libelle,
    classe,
    marge,
    page: b.page && '/' + b.page,
    params: parametresBouton(b, objet),
    action: () => b.action?.(objet),
  };
}

/** Boutons a afficher : ceux dont la condition (si) est vraie pour l'objet. */
function visibles(boutons: Bouton[] | undefined, objet: Ligne): Bouton[] {
  return (boutons ?? []).filter((b) => !b.si || b.si(objet));
}

/** Boutons cote a cote. */
@Component({ selector: 'apj-boutons', imports: [RouterLink], templateUrl: './boutons.html' })
export class Boutons {
  readonly boutons = input.required<Bouton[] | undefined>();
  /** objet affiche, passe aux conditions, aux parametres et aux actions des boutons */
  readonly objet = input<Ligne>({});

  protected readonly affiches = computed(() =>
    visibles(this.boutons(), this.objet()).map((b) => preparer(b, this.objet(), 'btn btn-' + (b.style ?? 'primary'))),
  );
}

/** Pied d'une fiche (box-footer) : boutons a droite, dans l'ordre donne de gauche a droite ; style danger (Supprimer) a gauche. */
@Component({ selector: 'apj-pied', imports: [RouterLink], templateUrl: './boutons.html', host: { class: 'box-footer' } })
export class Pied {
  readonly boutons = input.required<Bouton[] | undefined>();
  readonly objet = input<Ligne>({});

  protected readonly affiches = computed(() => {
    const boutons = visibles(this.boutons(), this.objet());
    // flottants a droite : le premier ecrit est le plus a droite, d'ou l'ordre inverse
    const droite = boutons.filter((b) => b.style !== 'danger').reverse();
    const gauche = boutons.filter((b) => b.style === 'danger');
    return [
      ...droite.map((b, i) =>
        preparer(b, this.objet(), 'btn btn-' + (b.style ?? 'primary') + ' pull-right', i < droite.length - 1 ? '10px' : null),
      ),
      ...gauche.map((b) => preparer(b, this.objet(), 'btn btn-danger pull-left')),
    ];
  });
}
