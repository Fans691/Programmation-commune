// Gabarit des pages du module (ancien pages/module.jsp) : en-tete, menu dynamique, contenu (#butjsp), pied.
// Les pages s'affichent dans #butjsp, dans un div.content-wrapper, comme les pages JSP.

import { alerte } from '../apj/api';
import { Enfant, el, remplir } from '../apj/html';
import { adresse, naviguer, ouvrirLien } from '../apj/routeur';
import { session } from '../apj/session';
import { Barre, chemin } from './barre';
import { gabarit } from './feuilles';
import { menu } from './menu';

interface Gabarit {
  racine: HTMLElement;
  contenu: HTMLElement;
  barre: Barre;
}

let actuel: Gabarit | null = null;

// icones de l'en-tete (dessins SVG du gabarit)
const ICONE_MENU =
  'M9.05 8.1828V4.84946C9.05 4.73924 8.99722 4.66446 8.89167 4.62513C8.78611 4.58579 8.69444 4.60502 8.61667 4.6828L7.13333 6.16613C7.03333 6.26613 6.98333 6.3828 6.98333 6.51613C6.98333 6.64946 7.03333 6.76613 7.13333 6.86613L8.61667 8.34946C8.69444 8.42724 8.78611 8.44646 8.89167 8.40713C8.99722 8.3678 9.05 8.29302 9.05 8.1828ZM1 12.5161C0.725 12.5161 0.489611 12.4182 0.293833 12.2223C0.0979445 12.0265 0 11.7911 0 11.5161V1.51613C0 1.24113 0.0979445 1.00568 0.293833 0.809795C0.489611 0.614017 0.725 0.516129 1 0.516129H11C11.275 0.516129 11.5104 0.614017 11.7063 0.809795C11.9021 1.00568 12 1.24113 12 1.51613V11.5161C12 11.7911 11.9021 12.0265 11.7063 12.2223C11.5104 12.4182 11.275 12.5161 11 12.5161H1ZM3.45 11.5161V1.51613H1V11.5161H3.45ZM4.45 11.5161H11V1.51613H4.45V11.5161Z';
const ICONE_UTILISATEUR =
  'M5.99984 6C7.47317 6 8.6665 4.80667 8.6665 3.33333C8.6665 1.86 7.47317 0.666666 5.99984 0.666666C4.5265 0.666666 3.33317 1.86 3.33317 3.33333C3.33317 4.80667 4.5265 6 5.99984 6ZM5.99984 7.33333C4.21984 7.33333 0.666504 8.22667 0.666504 10V11.3333H11.3332V10C11.3332 8.22667 7.77984 7.33333 5.99984 7.33333Z';

/** Ouvre le gabarit (une seule fois) : feuilles du module, en-tete, menu dynamique, pied. */
export async function ouvrirGabarit(): Promise<void> {
  if (actuel) return;
  gabarit('module');
  const logo = chemin(session.utilisateur()?.logo || 'assets/img/logo.png');
  const barre = new Barre(logo);
  const contenu = el('div#butjsp');
  const popup = el(
    'div#custom-popup',
    {
      style:
        'position:absolute; top:40px; right:0; min-width:180px; background:#fff; box-shadow:0 8px 24px rgba(0,0,0,0.18); border-radius:10px; z-index:9999; padding:18px 16px; display: none;',
      onclick: (ev: Event) => ev.stopPropagation(),
    },
    el(
      'a.btn.btn-primary',
      { href: '#', style: 'width:100%;box-shadow:0 2px 8px rgba(25,118,210,0.12);border-radius:6px;', onclick: deconnecter },
      'Déconnexion',
    ),
  );
  const accueil = adresse('accueil');
  const racine = el(
    'div.wrapper',
    { style: 'max-width:none !important;padding: 0 !important;' },
    el(
      'header.main-header',
      { style: 'position: fixed; left: 0; right: 0;' },
      el(
        'a.logo.d-none',
        { style: 'background-color:#ffffff; height:50px;', href: accueil, onclick: (ev: MouseEvent) => ouvrirLien(ev, accueil) },
        el('span.logo-mini', { style: 'color: #103a8e;font-weight: 600;' }, el('img', { style: 'width: 3em;', src: logo })),
        el('span.logo-lg', el('img', { style: 'width: auto;height: 25px;', src: logo })),
      ),
      el(
        'nav.navbar.navbar-static-top',
        { style: 'background:#ffffff; height: 10px;', role: 'navigation' },
        el(
          'button.sidebar-toggle',
          {
            style: 'background:none;border:none;cursor:pointer;color:#103a8e',
            role: 'button',
            'aria-label': 'Toggle navigation',
            onclick: () => barre.basculer(),
          },
          el(
            'svg',
            { xmlns: 'http://www.w3.org/2000/svg', width: '18', height: '18', viewBox: '0 0 12 13', fill: 'none' },
            el('path', { d: ICONE_MENU, fill: 'currentColor' }),
          ),
        ),
        el(
          'div.navbar-custom-menu',
          el(
            'ul.nav.navbar-nav',
            el(
              'li.dropdown.user.user-menu',
              { style: 'display: flex; align-items: center; margin: 20px; position: relative;' },
              el(
                'span#user-login-span',
                {
                  style: 'display: flex; align-items: center; cursor: pointer;',
                  onclick: (ev: Event) => {
                    ev.stopPropagation();
                    popup.style.display = 'block';
                  },
                },
                el(
                  'svg',
                  {
                    xmlns: 'http://www.w3.org/2000/svg',
                    width: '16',
                    height: '16',
                    viewBox: '0 0 12 12',
                    fill: 'none',
                    style: 'margin-right: 6px;',
                  },
                  el('path', { d: ICONE_UTILISATEUR, fill: '#1C1F21' }),
                ),
                el('span.hidden-xs', { style: 'color:#103a8e' }, session.utilisateur()?.login ?? ''),
              ),
              popup,
            ),
          ),
        ),
      ),
    ),
    barre.element,
    contenu,
    el('footer.main-footer', el('strong', 'Copyright © 2025 www.bici.mg.'), ' Tous droits réservés.'),
  );
  // un clic ailleurs ferme la fenetre de l'utilisateur (et le menu sur petit ecran)
  racine.addEventListener('click', (ev) => {
    popup.style.display = 'none';
    barre.clicDocument(ev.target as HTMLElement);
  });
  remplir(document.body, racine);
  actuel = { racine, contenu, barre };
  window.addEventListener('resize', ajusterHauteur);
  ajusterHauteur();
  try {
    await menu.charger();
    barre.dessinerIcones();
  } catch (e) {
    alerte(e);
  }
}

/** Affiche une page dans le gabarit : div.content-wrapper dans #butjsp, puis le menu de la page s'ouvre. */
export function afficherDansGabarit(page: Enfant, chemin: string, params: Record<string, string>): void {
  if (!actuel) return;
  remplir(actuel.contenu, el('div.content-wrapper', page));
  actuel.barre.restaurer(chemin, params);
  ajusterHauteur();
}

/** Quitte le gabarit (page de connexion). */
export function fermerGabarit(): void {
  if (!actuel) return;
  window.removeEventListener('resize', ajusterHauteur);
  actuel.racine.remove();
  actuel.barre.infobulle.remove();
  actuel = null;
  menu.vider();
}

/** hauteur minimale des pages = fenetre - en-tete - pied (comme $.AdminLTE.layout.fix() du gabarit) */
function ajusterHauteur(): void {
  const entete = document.querySelector<HTMLElement>('.main-header')?.offsetHeight ?? 0;
  const pied = document.querySelector<HTMLElement>('.main-footer')?.offsetHeight ?? 0;
  document.documentElement.style.setProperty('--apj-hauteur-contenu', Math.max(0, window.innerHeight - entete - pied) + 'px');
}

async function deconnecter(ev: Event): Promise<void> {
  ev.preventDefault();
  await session.deconnecter().catch(() => undefined);
  naviguer('');
}
