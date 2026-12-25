// Pages generiques : elles affichent les descriptions pageListe / pageSaisie / pageFiche (./page.ts) avec le gabarit
// APJ. La route d'une description choisit la bonne fonction (../routes.ts) ; rien a ecrire dans la page.

import { apj } from './api';
import { boite, boiteCentree, boutons, details, lien, pied, tableau, titre } from './blocs';
import { Enfant, el } from './html';
import { formulaireLignes } from './lignes';
import { liste } from './liste';
import { onglets } from './onglets';
import { parametresBouton, suppression } from './page';
import { ParamsPage } from './routeur';
import { formulaire } from './saisie';
import { Bouton, PageFiche, PageListe, PageSaisie, PageSaisieLignes } from './types';

/** Page liste (pageListe) : titre, texte, boutons, remarque, puis la liste avec recherche. */
export async function afficherPageListe(d: PageListe): Promise<Enfant> {
  return [
    el('section.content-header', el('h1', d.titre), d.texte && el('p', d.texte), boutons(d.boutons), d.remarque && el('p', d.remarque)),
    await liste(d, { conteneur: 'section.content', filtres: d.filtres }),
  ];
}

/** Page de saisie (pageSaisie) : creation, ou modification avec &acte=update&id=... */
export async function afficherPageSaisie(d: PageSaisie, p: ParamsPage): Promise<Enfant> {
  const modification = p['acte'] === 'update';
  // creation : les parametres de l'adresse qui portent le nom d'un champ le preremplissent (?id_commune=...)
  const { id, acte, ...defauts } = p;
  return [
    el('h1', (modification && d.titreModif) || d.titre),
    d.texte && el('p', d.texte),
    await formulaire(d, modification ? id : undefined, defauts),
  ];
}

/** Saisie d'un document a lignes (pageSaisieLignes) : creation, ou modification avec &acte=update&id=... */
export async function afficherPageSaisieLignes(d: PageSaisieLignes, p: ParamsPage): Promise<Enfant> {
  const modification = p['acte'] === 'update';
  return [
    el('h1', (modification && d.titreModif) || d.titre),
    d.texte && el('p', d.texte),
    await formulaireLignes(d, modification ? p['id'] : undefined, p),
  ];
}

/**
 * Page fiche (pageFiche) : titre avec retour, bandeau, details de l'objet, liens « Voir ... », resume, pied (Modifier,
 * autres boutons, Supprimer), puis les listes liees et les onglets.
 */
export async function afficherPageFiche(d: PageFiche, p: ParamsPage): Promise<Enfant> {
  const f = await apj.objet(d.classe, p['id'] ?? '');
  const lignes = await Promise.all((d.listes ?? []).map((l) => apj.tout(l.classe, { ...l.filtres(f.objet), ordre: l.ordre })));
  const resume = d.resume ? await d.resume(f.objet, apj) : null;
  const bandeau = await d.bandeau?.(f.objet);

  // pied : Modifier, autres boutons (de gauche a droite), Supprimer
  const pieds: Bouton[] = [];
  const modifiable = d.modifiable?.(f.objet) ?? true;
  if (d.modifier && modifiable)
    pieds.push({ libelle: 'Modifier', page: d.modifier, params: { acte: 'update', id: p['id'] }, style: 'secondary' });
  pieds.push(...(d.boutons ?? []));
  if (d.supprimer && modifiable) pieds.push(suppression(d.supprimer.classe, d.supprimer.question, d.retour));
  // champs : seulement ceux-la, dans l'ordre ; sinon tous les champs de la classe sauf les masques
  const choix = d.champs
    ? { libelles: d.champs, ordre: Object.keys(d.champs), seulement: true }
    : { libelles: d.libelles, masques: d.masques };

  return [
    titre(typeof d.titre === 'function' ? d.titre(f.objet) : d.titre, d.retour),
    (d.onglets ? boite : boiteCentree)(
      bandeau,
      details(f, { ...choix, liens: d.liens }),
      d.voir &&
        el(
          'p',
          d.voir.map((v, i) => [i > 0 && ' · ', lien(v.page ?? '', parametresBouton(v, f.objet), v.libelle)]),
        ),
      resume && el('div.alert.alert-info', resume.texte + ' : ', el('b', resume.valeur)),
      !d.voir && !d.resume && el('br'),
      pied(pieds, f.objet),
      (d.listes ?? []).map((l, i) => [
        i === 0 && el('br'),
        el('h4', l.titre),
        l.texte && el('p', l.texte),
        l.boutons && [boutons(l.boutons, f.objet), el('br'), el('br')],
        tableau(l, lignes[i] ?? [], { vide: l.vide }),
      ]),
    ),
    d.onglets && (await onglets(d.onglets, p['id'] ?? '')),
  ];
}
