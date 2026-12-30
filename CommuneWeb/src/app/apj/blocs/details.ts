// Details d'un objet : equivalent de affichage.PageConsulte (libelle / valeur de chaque champ, "-" si vide).
//   <apj-details [fiche]="f" [libelles]="LIBELLES" />       f = reponse de apj.objet(...)

import { Component, booleanAttribute, computed, input } from '@angular/core';
import { versValeur } from '../colonnes';
import { texte } from '../format';
import { Fiche, Lien } from '../types';
import { Valeur } from './valeur';

@Component({
  selector: 'apj-details',
  imports: [Valeur],
  templateUrl: './details.html',
  host: { class: 'fiche-details-container' },
})
export class Details {
  readonly fiche = input.required<Fiche>();
  /** champ -> libelle ; un champ sans libelle garde son nom */
  readonly libelles = input<Record<string, string>>();
  /** champs affiches en premier, dans cet ordre ; les autres champs de la classe suivent */
  readonly ordre = input<string[]>();
  /** seulement les champs de ordre */
  readonly seulement = input(false, { transform: booleanAttribute });
  /** champs caches */
  readonly masques = input<string[]>();
  /** champ -> page */
  readonly liens = input<Record<string, Lien>>();

  protected readonly lignes = computed(() => {
    const { objet, champs } = this.fiche();
    const types = new Map(champs.map((c) => [c.nom, c.type]));
    const noms = [...(this.ordre() ?? [])];
    if (!this.seulement()) for (const c of champs) if (!noms.includes(c.nom)) noms.push(c.nom);
    // la cle n'est jamais affichee, comme dans PageConsulte
    return noms
      .filter((n) => n !== 'id' && !this.masques()?.includes(n))
      .map((n) => {
        const valeur = versValeur(objet, n, types.get(n), this.liens()?.[n], n);
        return { nom: n, libelle: texte(this.libelles()?.[n] ?? n), valeur: { ...valeur, texte: valeur.texte || '-' } };
      });
  });
}
