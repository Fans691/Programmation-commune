// Formulaire dont les champs ne sont pas ceux d'une classe : ils sont envoyes a une methode metier. Affiche par les pages
// pageAction(...) ; dans une page .html : <apj-formulaire-action [description]="VIREMENT" />

import { Component, input, linkedSignal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { charger } from '../charger';
import { naviguer } from '../navigation';
import { Champ, DescriptionAction, Valeurs } from '../types';
import { Champs } from './champs';
import { Envoi, choisirPremiers, preparerChamps, valeursDepart } from './preparation';

@Component({ selector: 'apj-formulaire-action', imports: [FormsModule, Champs], templateUrl: './formulaire-action.html' })
export class FormulaireAction {
  readonly description = input.required<DescriptionAction>();

  protected readonly formulaire = charger(() => this.preparer(this.description()));
  protected readonly valeurs = linkedSignal<Valeurs>(() => ({ ...this.formulaire()?.initiales }));
  protected readonly envoi = new Envoi();

  private async preparer(d: DescriptionAction) {
    const champs = Object.keys(d.champs).map((nom): Champ => ({ nom, type: 'texte' }));
    const rendus = await preparerChamps(champs, d.champs);
    const initiales = valeursDepart(champs, d.champs, {});
    choisirPremiers(rendus, initiales);
    return { rendus, initiales };
  }

  protected envoyer(): Promise<void> {
    return this.envoi.lancer(async () => {
      const { action, apres } = this.description();
      await action(this.valeurs());
      naviguer(apres.page, apres.params);
    });
  }
}
