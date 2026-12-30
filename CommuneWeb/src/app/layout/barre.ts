// Menu lateral : portage de assets/js/sidebar.js du gabarit (panneau d'icones de niveau 1, panneau des sous-menus,
// accordeons, infobulle, classes sidebar-collapse / submenu-closed du body) et du bouton de bascule d'AdminLTE.

import { NgTemplateOutlet } from '@angular/common';
import { Component, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterLink } from '@angular/router';
import { EntreeMenu, adresse, naviguer, pageActuelle } from '../apj';
import { cheminVers, lireMenu, trouver } from './menu';

/** Classe du body, qui ouvre ou ferme le menu (styles du gabarit). */
function corps(classe: string, active: boolean): void {
  document.body.classList.toggle(classe, active);
}

@Component({
  selector: 'aside[apj-barre]',
  imports: [NgTemplateOutlet, RouterLink],
  templateUrl: './barre.html',
  host: { class: 'main-sidebar' },
})
export class Barre {
  readonly logo = input.required<string>();

  /** entrees de niveau 1 et leurs sous-menus */
  protected readonly menu = signal<EntreeMenu[]>([]);
  /** menu de niveau 1 dont les sous-menus sont affiches */
  protected readonly courant = signal<EntreeMenu | null>(null);
  protected readonly iconeActive = signal<string | null>(null);
  /** entree de la page affichee (CURRENT_MENU) */
  protected readonly actif = signal<string | null>(null);
  /** accordeons ouverts */
  protected readonly ouverts = signal<string[]>([]);
  /** panneau des sous-menus cache */
  protected readonly cache = signal(true);
  private etaitVisible: boolean | null = null;

  /** nom du menu survole, affiche par le gabarit a cote de son icone */
  readonly infobulle = signal<{ texte: string; haut: number; gauche: number } | null>(null);

  constructor() {
    const routeur = inject(Router);
    const pages = new Set(routeur.config.flatMap((r) => r.children ?? []).map((r) => r.path ?? ''));
    void lireMenu(pages).then((menu) => {
      this.menu.set(menu);
      this.restaurer();
    });
    routeur.events.pipe(takeUntilDestroyed()).subscribe((e) => {
      if (e instanceof NavigationEnd) this.restaurer();
    });
  }

  // ---- affichage ----

  protected adresse(e: EntreeMenu): string {
    return e.fils.length || !e.route ? '#' : adresse(e.route, e.parametres);
  }

  protected tronquer(s: string): string {
    return s.length > 10 ? s.substring(0, 10) + '…' : s;
  }

  protected survoler(icone: HTMLElement, texte: string): void {
    const r = icone.getBoundingClientRect();
    this.infobulle.set({ texte, haut: r.top + r.height / 2, gauche: r.right + 12 });
  }

  // ---- actions (sidebar.js) ----

  /** Clic sur une icone de niveau 1 (onIconClick). */
  protected ouvrirIcone(m: EntreeMenu, init = false): void {
    this.infobulle.set(null);
    this.iconeActive.set(m.id);
    if (m.fils.length > 0) {
      corps('sidebar-collapse', false);
      corps('submenu-closed', false);
      this.etaitVisible = true;
      this.cache.set(false);
      this.courant.set(m);
    } else {
      this.fermer();
      this.courant.set(null);
      if (!init && m.route) naviguer(m.route, m.parametres);
    }
  }

  /** Clic sur une entree du panneau des sous-menus (accordeon ou navigation). */
  protected cliquer(ev: MouseEvent, e: EntreeMenu): void {
    // Ctrl / Maj + clic sur une page : ouverture dans un nouvel onglet par le navigateur
    if (e.fils.length === 0 && (ev.ctrlKey || ev.metaKey || ev.shiftKey)) return;
    ev.preventDefault();
    if (e.fils.length > 0) {
      this.ouverts.update((ids) => (ids.includes(e.id) ? ids.filter((id) => id !== e.id) : [...ids, e.id]));
      return;
    }
    this.fermer();
    this.iconeActive.set(null);
    // la page s'ouvre quand le panneau a fini de se fermer
    setTimeout(() => {
      this.courant.set(null);
      if (e.route) naviguer(e.route, e.parametres);
    }, 310);
  }

  private fermer(): void {
    corps('sidebar-collapse', true);
    corps('submenu-closed', true);
    this.etaitVisible = false;
    this.cache.set(true);
  }

  /** A chaque page affichee : ouvre le menu de la page (restoreActiveMenu), sinon ferme tout. */
  private restaurer(): void {
    const menu = this.menu();
    if (menu.length === 0) return;
    const { page, params } = pageActuelle();
    const e = trouver(menu, page, params);
    this.actif.set(e?.id ?? null);
    if (!e) {
      this.iconeActive.set(null);
      this.fermer();
      return;
    }
    const chaine = cheminVers(menu, e.id);
    this.ouvrirIcone(chaine[0], true);
    this.ouverts.set(chaine.slice(1, -1).map((x) => x.id));
    setTimeout(() => document.querySelector('.submenu-item.active')?.scrollIntoView({ behavior: 'smooth', block: 'center' }), 50);
  }

  /** Bouton de bascule de l'en-tete (pushMenu d'AdminLTE + syncWithToggle de sidebar.js). */
  basculer(): void {
    const b = document.body.classList;
    if (window.innerWidth > 767) {
      if (b.contains('sidebar-collapse')) {
        corps('sidebar-collapse', false);
        this.cache.set(this.etaitVisible === false);
        corps('submenu-closed', this.etaitVisible === false);
      } else {
        this.etaitVisible = !this.cache();
        corps('sidebar-collapse', true);
      }
    } else if (b.contains('sidebar-open')) {
      corps('sidebar-open', false);
      corps('sidebar-collapse', false);
    } else {
      corps('sidebar-open', true);
    }
  }

  /** Petit ecran : un clic hors du menu le referme. */
  clicPage(cible: EventTarget | null): void {
    if (window.innerWidth > 768 || document.body.classList.contains('sidebar-collapse')) return;
    if (cible instanceof Element && cible.closest('.main-sidebar, .sidebar-toggle')) return;
    this.fermer();
    this.iconeActive.set(null);
  }
}
