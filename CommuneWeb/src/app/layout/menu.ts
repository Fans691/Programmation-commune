// Menu dynamique de l'utilisateur (MENUDYNAMIQUE + USERMENU, /api/menu). Les liens module.jsp?but=<page>.jsp
// deviennent des pages de l'application <page> (meme nom que l'ancienne page JSP).

import { apj } from '../apj/api';
import { EntreeMenu } from '../apj/types';

/** Pages de l'application : une entree du menu dynamique dont la page n'existe pas est masquee. */
export const PAGES = new Set<string>();

let entrees: EntreeMenu[] = [];
let charge = false;

export const menu = {
  /** entrees de niveau 1 et leurs sous-menus */
  entrees(): EntreeMenu[] {
    return entrees;
  },

  async charger(): Promise<void> {
    if (charge) return;
    entrees = filtrer(await apj.get<EntreeMenu[]>('/api/menu'));
    charge = true;
  },

  vider(): void {
    charge = false;
    entrees = [];
  },

  /** Entree du menu correspondant a une page et ses parametres (celle qui a le plus de parametres en commun). */
  trouver(chemin: string, params: Record<string, string>): EntreeMenu | null {
    let meilleure: EntreeMenu | null = null;
    const parcourir = (items: EntreeMenu[]) => {
      for (const i of items) {
        if (i.route === chemin) {
          const p = i.parametres ?? {};
          const ok = Object.entries(p).every(([k, v]) => params[k] === v);
          if (ok && (!meilleure || Object.keys(p).length > Object.keys(meilleure.parametres ?? {}).length)) meilleure = i;
        }
        parcourir(i.fils);
      }
    };
    parcourir(entrees);
    return meilleure;
  },
};

/** module.jsp?but=commune/commune-liste.jsp&currentMenu=X&code=Y -> { route: 'commune/commune-liste', parametres: { code: 'Y' } } */
export function routeDe(href: string): { route: string; parametres: Record<string, string> } | null {
  const i = href.indexOf('?');
  if (i < 0) return null;
  const q = new URLSearchParams(href.substring(i + 1));
  const but = q.get('but');
  if (!but) return null;
  const parametres: Record<string, string> = {};
  q.forEach((v, k) => {
    if (k !== 'but' && k !== 'currentMenu') parametres[k] = v;
  });
  return { route: but.replace(/\.jsp$/i, '').replace(/^\//, ''), parametres };
}

function filtrer(items: EntreeMenu[]): EntreeMenu[] {
  const r: EntreeMenu[] = [];
  for (const i of items ?? []) {
    const fils = filtrer(i.fils);
    const cible = i.href && i.href !== '#' ? routeDe(i.href) : null;
    const entree: EntreeMenu = { ...i, fils, route: cible?.route ?? null, parametres: cible?.parametres ?? {} };
    if (fils.length > 0 || (entree.route && PAGES.has(entree.route))) r.push(entree);
  }
  return r;
}
