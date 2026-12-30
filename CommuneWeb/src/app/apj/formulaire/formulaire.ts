// Formulaire de creation et de modification d'un objet : equivalent de PageInsert + apresTarif.jsp. Affiche par les pages
// pageSaisie(...) ; dans une page .html : <apj-formulaire [description]="IDENTITE" [id]="id()" />

import { Component, input, linkedSignal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { apj } from '../api';
import { charger } from '../charger';
import { naviguer } from '../navigation';
import { DescriptionSaisie, Params, Valeurs } from '../types';
import { Champs } from './champs';
import { Envoi, choisirPremiers, enTexte, preparerChamps, valeursDepart } from './preparation';

@Component({ selector: 'apj-formulaire', imports: [FormsModule, Champs], templateUrl: './formulaire.html' })
export class Formulaire {
  readonly description = input.required<DescriptionSaisie>();
  /** objet a modifier ; vide = creation */
  readonly id = input<string>();
  /** creation : valeurs de l'adresse, reprises par les champs du meme nom */
  readonly adresse = input<Params>({});

  protected readonly formulaire = charger(() => this.preparer(this.description(), this.id(), this.adresse()));
  protected readonly valeurs = linkedSignal<Valeurs>(() => ({ ...this.formulaire()?.initiales }));
  protected readonly envoi = new Envoi();

  private async preparer(d: DescriptionSaisie, id: string | undefined, adresse: Params) {
    const { cle, champs } = await apj.champs(d.classe);
    const rendus = await preparerChamps(champs, d.champs, d.caches, cle);
    let initiales = valeursDepart(champs, d.champs, { ...adresse, ...d.depart });
    if (id) {
      const { objet } = await apj.objet(d.classe, id);
      initiales = Object.fromEntries(champs.map((c) => [c.nom, enTexte(objet[c.nom])]));
    } else choisirPremiers(rendus, initiales);
    return { champs, rendus, initiales };
  }

  protected reinitialiser(): void {
    this.valeurs.set({ ...this.formulaire()?.initiales });
  }

  /** Tous les champs de la classe sont envoyes : un champ cache garde sa valeur. */
  protected enregistrer(): Promise<void> {
    return this.envoi.lancer(async () => {
      const d = this.description();
      const p: Params = { nomtable: d.nomtable || undefined };
      for (const c of this.formulaire()!.champs) p[c.nom] = this.valeurs()[c.nom] ?? '';
      const { id } = await apj.crud(this.id() ? 'update' : 'insert', d.classe, p);
      if (d.retour) naviguer(d.retour, { id });
      else if (typeof d.apres === 'string') naviguer(d.apres);
      else if (d.apres) naviguer(d.apres.page, d.apres.params);
    });
  }
}
