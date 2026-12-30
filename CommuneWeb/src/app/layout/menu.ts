// Menu dynamique de l'utilisateur (MENUDYNAMIQUE + USERMENU, /api/menu). Les liens module.jsp?but=<page>.jsp
// deviennent des pages de l'application <page> (meme nom que l'ancienne page JSP).

import { EntreeMenu, ParamsPage, apj } from '../apj';

/** Menu de l'utilisateur ; une entree dont la page n'existe pas dans l'application (routes.ts) est masquee. */
export async function lireMenu(pages: Set<string>): Promise<EntreeMenu[]> {
  return filtrer(await apj.get<EntreeMenu[]>('/api/menu'), pages);
}

function filtrer(entrees: EntreeMenu[], pages: Set<string>): EntreeMenu[] {
  const r: EntreeMenu[] = [];
  for (const e of entrees ?? []) {
    const fils = filtrer(e.fils, pages);
    const entree: EntreeMenu = { ...e, fils, ...routeDe(e.href) };
    if (fils.length > 0 || (entree.route && pages.has(entree.route))) r.push(entree);
  }
  return r;
}

/** module.jsp?but=commune/commune-liste.jsp&currentMenu=X&code=Y -> { route: 'commune/commune-liste', parametres: { code: 'Y' } } */
function routeDe(href: string | null): { route: string | null; parametres: Record<string, string> } {
  const { but, currentMenu, ...parametres } = Object.fromEntries(new URLSearchParams(href?.split('?')[1] ?? ''));
  return but ? { route: but.replace(/\.jsp$/i, '').replace(/^\//, ''), parametres } : { route: null, parametres: {} };
}

/** Entree du menu d'une page et de ses parametres : celle qui a le plus de parametres en commun. */
export function trouver(entrees: EntreeMenu[], page: string, params: ParamsPage): EntreeMenu | null {
  let meilleure: EntreeMenu | null = null;
  const nb = (e: EntreeMenu | null) => Object.keys(e?.parametres ?? {}).length;
  const parcourir = (liste: EntreeMenu[]) => {
    for (const e of liste) {
      const correspond = e.route === page && Object.entries(e.parametres ?? {}).every(([k, v]) => params[k] === v);
      if (correspond && (!meilleure || nb(e) > nb(meilleure))) meilleure = e;
      parcourir(e.fils);
    }
  };
  parcourir(entrees);
  return meilleure;
}

/** Entrees a ouvrir pour atteindre une entree, du menu de niveau 1 jusqu'a elle. */
export function cheminVers(entrees: EntreeMenu[], id: string): EntreeMenu[] {
  for (const e of entrees) {
    if (e.id === id) return [e];
    const suite = cheminVers(e.fils, id);
    if (suite.length > 0) return [e, ...suite];
  }
  return [];
}
