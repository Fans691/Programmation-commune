// Page decrite par pageFiche(...) : titre avec retour, message, details de l'objet, liens « Voir ... », resume, pied
// (Modifier, autres boutons, Supprimer), puis les listes liees et les onglets.

import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { apj } from '../api';
import { Boite } from '../blocs/boite';
import { Boutons, Pied, parametresBouton } from '../blocs/boutons';
import { Details } from '../blocs/details';
import { Messages } from '../blocs/messages';
import { Onglets } from '../blocs/onglets';
import { Tableau } from '../blocs/tableau';
import { Titre } from '../blocs/titre';
import { charger } from '../charger';
import { suppression } from '../page';
import { Bouton, Description, DescriptionFiche, Ligne } from '../types';
import { decrire } from './decrire';

@Component({
  imports: [RouterLink, Titre, Boite, Messages, Details, Boutons, Pied, Tableau, Onglets],
  templateUrl: './page-fiche.html',
  host: { class: 'content-wrapper' },
})
export class PageFiche {
  readonly description = input.required<Description<DescriptionFiche>>();
  /** objet affiche (?id=...) */
  readonly id = input<string>();

  private readonly d = decrire(this.description);
  protected readonly fiche = charger(() => this.lire(this.d(), this.id()));

  private async lire(d: DescriptionFiche | undefined, id = '') {
    if (!d) return undefined;
    const fiche = await apj.objet(d.classe, id);
    const { objet } = fiche;
    const [message, resume, listes] = await Promise.all([
      d.message?.(objet),
      d.resume?.(objet, apj),
      Promise.all((d.listes ?? []).map(async (l) => ({ ...l, lignes: await apj.tout(l.classe, { ...l.filtres(objet), ordre: l.ordre }) }))),
    ]);
    return {
      ...d,
      id,
      fiche,
      titre: typeof d.titre === 'function' ? d.titre(objet) : d.titre,
      message,
      resume,
      listes,
      // champs : seulement ceux-la, dans l'ordre ; sinon tous les champs de la classe sauf les masques
      ordre: d.champs && Object.keys(d.champs),
      voir: d.voir?.map((b) => ({ libelle: b.libelle, page: '/' + b.page, params: parametresBouton(b, objet) })),
      pied: boutonsPied(d, objet, id),
    };
  }
}

/** Pied : Modifier, autres boutons (de gauche a droite), Supprimer. */
function boutonsPied(d: DescriptionFiche, objet: Ligne, id: string): Bouton[] {
  const modifiable = d.modifiable?.(objet) ?? true;
  const boutons: Bouton[] = [];
  if (d.modifier && modifiable) boutons.push({ libelle: 'Modifier', page: d.modifier, params: { acte: 'update', id }, style: 'secondary' });
  boutons.push(...(d.boutons ?? []));
  if (d.supprimer && modifiable) boutons.push(suppression(d.supprimer.classe, d.supprimer.question, d.retour));
  return boutons;
}
