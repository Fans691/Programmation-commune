// Menu lateral : portage de assets/js/sidebar.js du gabarit (panneau d'icones de niveau 1, panneau des sous-menus,
// accordeons, infobulle, classes sidebar-collapse / submenu-closed du body) et du bouton de bascule d'AdminLTE.
// Les elements sont crees une fois ; les changements d'etat basculent leurs classes (les animations du gabarit jouent).

import { el, remplir } from '../apj/html';
import { adresse, naviguer } from '../apj/routeur';
import { EntreeMenu } from '../apj/types';
import { menu } from './menu';

/** Chemin d'une image de la societe (MaSociete) : "assets/img/logo.png" -> "/assets/img/logo.png". */
export function chemin(s: string): string {
  return /^(https?:|\/)/.test(s) ? s : '/' + s;
}

function tronquer(s: string): string {
  return s && s.length > 10 ? s.substring(0, 10) + '…' : (s ?? '');
}

function cheminVers(items: EntreeMenu[], id: string): EntreeMenu[] | null {
  for (const i of items) {
    if (i.id === id) return [i];
    const sous = cheminVers(i.fils, id);
    if (sous) return [i, ...sous];
  }
  return null;
}

function corps(classe: string, actif: boolean): void {
  document.body.classList.toggle(classe, actif);
}

export class Barre {
  /** aside.main-sidebar */
  readonly element: HTMLElement;
  /** infobulle des icones (placee apres le gabarit) */
  readonly infobulle = el('div.global-sidebar-tooltip.visible');
  private readonly icones = el('div.sidebar-icons-panel');
  private readonly sousMenu = el('div#sidebarSubmenuPanel.sidebar-submenu-panel.hidden');

  /** menu de niveau 1 dont les sous-menus sont affiches */
  private courant: EntreeMenu | null = null;
  private iconeActive: string | null = null;
  /** entree de la page affichee (CURRENT_MENU) */
  private actif: string | null = null;
  private ouverts = new Set<string>();
  private etaitVisible: boolean | null = null;

  constructor(private readonly logo: string) {
    this.element = el('aside.main-sidebar', this.icones, this.sousMenu);
    this.infobulle.remove();
  }

  /** Panneau d'icones (apres le chargement du menu). */
  dessinerIcones(): void {
    remplir(
      this.icones,
      el(
        'div.sidebar-logo-top.mb-5',
        el(
          'a.logo-mini',
          { href: adresse('accueil'), style: 'color: #103a8e;font-weight: 600;', onclick: (ev: MouseEvent) => this.lienAccueil(ev) },
          el('img', { style: 'width: 90%;height: auto;', src: this.logo }),
        ),
      ),
      menu.entrees().map((m, i) => [
        i > 0 && i % 5 === 0 && el('div.sidebar-icon-separator'),
        el(
          'div.sidebar-icon-item',
          {
            'data-id': m.id,
            onclick: () => this.ouvrirIcone(m, false),
            onmouseenter: (ev: MouseEvent) => this.montrerInfobulle(ev, m.libelle),
            onmouseleave: () => this.infobulle.remove(),
          },
          el('span.material-symbols-rounded', m.icone || 'circle'),
          el('span.icon-label', tronquer(m.libelle)),
        ),
      ]),
      el('div.sidebar-logo-bottom', el('img', { src: '/assets/img/logo_A.png', alt: 'logo' })),
    );
    this.majIcones();
  }

  private lienAccueil(ev: MouseEvent): void {
    if (ev.button !== 0 || ev.ctrlKey || ev.metaKey || ev.shiftKey) return;
    ev.preventDefault();
    naviguer('accueil');
  }

  // ---- mise a jour des classes ----

  private majIcones(): void {
    this.icones
      .querySelectorAll<HTMLElement>('.sidebar-icon-item')
      .forEach((e) => e.classList.toggle('active', e.dataset['id'] === this.iconeActive));
  }

  private cacher(cache: boolean): void {
    this.sousMenu.classList.toggle('hidden', cache);
  }

  private majEntrees(): void {
    this.sousMenu.querySelectorAll<HTMLElement>('a.submenu-item').forEach((a) => {
      const id = a.dataset['id'] ?? '';
      a.classList.toggle('active', id === this.actif);
      a.classList.toggle('open', this.ouverts.has(id));
      const enfants = a.nextElementSibling;
      if (enfants?.classList.contains('submenu-children')) enfants.classList.toggle('open', this.ouverts.has(id));
    });
  }

  private changerCourant(m: EntreeMenu | null): void {
    if (m === this.courant) return;
    this.courant = m;
    remplir(
      this.sousMenu,
      m && [
        el('div.submenu-header', el('h2', m.libelle), m.description && el('p', m.description)),
        el('div.submenu-section-label', m.libelle.toUpperCase()),
        m.fils.map((f) => this.entree(f)),
      ],
    );
    this.majEntrees();
  }

  /** Entree du panneau des sous-menus (page, ou accordeon de sous-entrees). */
  private entree(e: EntreeMenu): HTMLElement {
    const href = e.fils.length || !e.route ? '#' : adresse(e.route, e.parametres);
    return el(
      'div',
      el(
        'a.submenu-item',
        { href, 'data-id': e.id, onclick: (ev: MouseEvent) => this.cliquerEntree(ev, e) },
        el('span.material-symbols-rounded', e.icone || 'chevron_right'),
        el('span', e.libelle),
        e.fils.length > 0 && el('span.material-symbols-rounded.submenu-arrow', 'chevron_right'),
      ),
      e.fils.length > 0 &&
        el(
          'div.submenu-children',
          e.fils.map((p) => this.entree(p)),
        ),
    );
  }

  private fermerTout(): void {
    corps('sidebar-collapse', true);
    corps('submenu-closed', true);
  }

  // ---- actions (sidebar.js) ----

  /** clic sur une icone de niveau 1 (onIconClick) */
  private ouvrirIcone(m: EntreeMenu, init: boolean): void {
    this.infobulle.remove();
    this.iconeActive = m.id;
    this.majIcones();
    if (m.fils.length > 0) {
      corps('sidebar-collapse', false);
      corps('submenu-closed', false);
      this.etaitVisible = true;
      this.cacher(false);
      this.changerCourant(m);
    } else {
      this.fermerTout();
      this.etaitVisible = false;
      this.cacher(true);
      this.changerCourant(null);
      if (!init && m.route) naviguer(m.route, m.parametres);
    }
  }

  /** clic sur une entree du panneau des sous-menus (accordeon ou navigation) */
  private cliquerEntree(ev: MouseEvent, e: EntreeMenu): void {
    // Ctrl / Maj + clic sur une page : ouverture dans un nouvel onglet par le navigateur
    if (e.fils.length === 0 && (ev.ctrlKey || ev.metaKey || ev.shiftKey)) return;
    ev.preventDefault();
    if (e.fils.length > 0) {
      if (this.ouverts.has(e.id)) this.ouverts.delete(e.id);
      else this.ouverts.add(e.id);
      this.majEntrees();
      return;
    }
    this.cacher(true);
    this.etaitVisible = false;
    this.fermerTout();
    this.iconeActive = null;
    this.majIcones();
    setTimeout(() => {
      this.changerCourant(null);
      if (e.route) naviguer(e.route, e.parametres);
    }, 310);
  }

  /** a chaque page affichee : ouvre le menu de la page (restoreActiveMenu), sinon ferme tout */
  restaurer(page: string, params: Record<string, string>): void {
    const e = menu.trouver(page, params);
    if (!e) {
      this.actif = null;
      this.iconeActive = null;
      this.majIcones();
      this.majEntrees();
      this.etaitVisible = false;
      this.cacher(true);
      this.fermerTout();
      return;
    }
    this.actif = e.id;
    const chaine = cheminVers(menu.entrees(), e.id);
    if (!chaine) return;
    this.ouvrirIcone(chaine[0], true);
    this.ouverts = new Set(chaine.slice(1, -1).map((x) => x.id));
    this.majEntrees();
    setTimeout(() => document.querySelector('.submenu-item.active')?.scrollIntoView({ behavior: 'smooth', block: 'center' }), 50);
  }

  /** bouton de bascule de l'en-tete (pushMenu d'AdminLTE + syncWithToggle de sidebar.js) */
  basculer(): void {
    const b = document.body.classList;
    if (window.innerWidth > 767) {
      if (b.contains('sidebar-collapse')) {
        corps('sidebar-collapse', false);
        if (this.etaitVisible === true || this.etaitVisible === null) {
          this.cacher(false);
          corps('submenu-closed', false);
        } else {
          this.cacher(true);
          corps('submenu-closed', true);
        }
      } else {
        this.etaitVisible = !this.sousMenu.classList.contains('hidden');
        corps('sidebar-collapse', true);
      }
    } else if (b.contains('sidebar-open')) {
      corps('sidebar-open', false);
      corps('sidebar-collapse', false);
    } else {
      corps('sidebar-open', true);
    }
  }

  /** petit ecran : un clic hors du menu le referme */
  clicDocument(cible: HTMLElement): void {
    if (window.innerWidth <= 768 && !document.body.classList.contains('sidebar-collapse')) {
      if (!cible.closest('.sidebar-submenu-panel') && !cible.closest('.sidebar-icons-panel') && !cible.closest('.sidebar-toggle')) {
        this.fermerTout();
        this.cacher(true);
        this.etaitVisible = false;
        this.iconeActive = null;
        this.majIcones();
      }
    }
  }

  private montrerInfobulle(ev: MouseEvent, texte: string): void {
    const r = (ev.currentTarget as HTMLElement).getBoundingClientRect();
    this.infobulle.textContent = texte;
    this.infobulle.style.top = r.top + r.height / 2 + 'px';
    this.infobulle.style.left = r.right + 12 + 'px';
    document.body.append(this.infobulle);
  }
}
