// Messages encadres, ecrits avec info(...), attention(...), succes(...), danger(...) de page.ts :
//   <apj-messages [messages]="info(`Reste à payer : **${ariary(reste)}**`)" />       **...** = en gras

import { Component, computed, input } from '@angular/core';
import { Message, Messages as ListeMessages } from '../types';

@Component({ selector: 'apj-messages', templateUrl: './messages.html' })
export class Messages {
  readonly messages = input.required<ListeMessages>();

  /** messages a afficher ; chaque ligne est decoupee en morceaux, normaux et en gras */
  protected readonly affiches = computed(() => {
    const m = this.messages();
    const liste = (Array.isArray(m) ? m : [m]).filter((x): x is Message => !!x);
    return liste.map((x) => ({ ...x, lignes: x.texte.split('\n').map(morceaux) }));
  });
}

/** 'Reste **10 Ar** à payer' -> trois morceaux, celui du milieu en gras. */
function morceaux(ligne: string): { texte: string; gras: boolean }[] {
  return ligne.split('**').map((texte, i) => ({ texte, gras: i % 2 === 1 }));
}
