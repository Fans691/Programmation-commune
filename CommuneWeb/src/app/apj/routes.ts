// Declaration d'une page de l'application : page(chemin, titre, contenu).

import { Enfant } from './html';
import { afficherPageFiche, afficherPageListe, afficherPageSaisie } from './pages';
import { ParamsPage } from './routeur';
import { PageFiche, PageListe, PageSaisie } from './types';

/** Page ecrite en TypeScript : fonction qui recoit les parametres de l'adresse et renvoie l'affichage. */
export type ContenuPage = (params: ParamsPage) => Promise<Enfant> | Enfant;

/** Page de l'application : chemin (ancien nom JSP), titre de l'onglet du navigateur, contenu. */
export interface Page {
  chemin: string;
  titre: string;
  contenu: ContenuPage | PageListe | PageSaisie | PageFiche;
}

/**
 * Page de l'application : fonction ecrite en TypeScript, ou description (pageListe / pageSaisie / pageFiche)
 * affichee par le moteur.
 *   page('commune/commune-liste', 'Communes', CommuneListe)
 */
export function page(chemin: string, titre: string, contenu: Page['contenu']): Page {
  return { chemin, titre, contenu };
}

/** Affichage d'une page pour les parametres de l'adresse. */
export function construirePage(p: Page, params: ParamsPage): Promise<Enfant> | Enfant {
  const c = p.contenu;
  if (typeof c === 'function') return c(params);
  if (c.genre === 'liste') return afficherPageListe(c);
  if (c.genre === 'saisie') return afficherPageSaisie(c, params);
  return afficherPageFiche(c as PageFiche, params);
}
