// Onglets d'une fiche (nav-tabs-custom du gabarit, parametre &tab=code de l'adresse).

import { alerte } from './api';
import { Enfant, el } from './html';
import { liste } from './liste';
import { adresseAvec, ouvrirLien, parametres } from './routeur';
import { Onglet, OngletListe } from './types';

/**
 * Onglets d'une fiche : affiche l'onglet choisi (&tab=code de l'adresse, sinon le premier) ; son contenu est une
 * fonction qui recoit l'identifiant de la fiche, ou une liste (ongletListe).
 *   await onglets([onglet('personne-mouvements', 'Mouvements', PersonneMouvements), ...], personne.id)
 */
export async function onglets(liste: Onglet[], id: string): Promise<HTMLElement> {
  const tab = parametres()['tab'];
  const actif = liste.find((o) => o.code === tab) ?? liste[0];
  let contenu: Enfant = null;
  try {
    contenu = actif.liste ? await ongletListe(actif.liste, id) : await actif.contenu?.(id);
  } catch (e) {
    alerte(e);
  }
  return el(
    'div.row.m-0',
    el(
      'div.col-md-12',
      el(
        'div.nav-tabs-custom',
        el(
          'ul.nav.nav-tabs',
          liste.map((o) => {
            const url = adresseAvec({ tab: o.code });
            return el(
              'li',
              { class: o === actif ? 'active' : '' },
              el('a', { href: url, onclick: (ev: MouseEvent) => ouvrirLien(ev, url) }, o.libelle),
            );
          }),
        ),
        el('div.tab-content', contenu),
      ),
    ),
  );
}

/** Onglet liste : liste filtree sur l'identifiant de la fiche, sans pagination (ongletListe(...) de page.ts). */
async function ongletListe(o: OngletListe, id: string): Promise<HTMLElement> {
  const boite = el('div.box-body');
  // aide sous la liste, seulement quand elle a des lignes (la liste se recharge quand on la filtre)
  const aide = o.aide ? el('p.help-block', o.aide) : null;
  const montrerAide = (nb: number) => {
    if (aide && nb > 0) boite.append(aide);
    else aide?.remove();
  };
  const l = await liste(o, {
    filtres: o.filtres(id),
    outils: o.outils ?? true,
    vide: o.vide ?? '',
    npp: 50,
    recap: false,
    pagination: false,
    url: false,
    apresChargement: (r) => montrerAide(r.lignes.length),
  });
  boite.prepend(l);
  return boite;
}
