// Page decrite par pageSaisie(...), pageSaisieLignes(...) ou pageAction(...) : titre, texte, message, puis le formulaire.
// Creation, ou modification avec &acte=update&id=...

import { Component, computed, input } from '@angular/core';
import { Messages } from '../blocs/messages';
import { Titre } from '../blocs/titre';
import { Formulaire } from '../formulaire/formulaire';
import { FormulaireAction } from '../formulaire/formulaire-action';
import { FormulaireLignes } from '../formulaire/formulaire-lignes';
import { parametres } from '../navigation';
import { Description, PageDecrite } from '../types';
import { decrire } from './decrire';

@Component({
  imports: [Titre, Messages, Formulaire, FormulaireLignes, FormulaireAction],
  templateUrl: './page-saisie.html',
  host: { class: 'content-wrapper' },
})
export class PageSaisie {
  readonly genre = input.required<PageDecrite['genre']>();
  readonly description = input.required<Description<any>>();
  protected readonly d = decrire(this.description);

  protected readonly p = parametres();
  /** objet a modifier ; undefined = creation */
  protected readonly id = computed(() => (this.p()['acte'] === 'update' ? this.p()['id'] : undefined));
  /** creation : les parametres de l'adresse qui portent le nom d'un champ le preremplissent (?id_commune=...) */
  protected readonly adresse = computed(() => {
    const { id, acte, ...autres } = this.p();
    return autres;
  });
}
