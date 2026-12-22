// Feuilles de style du gabarit APJ (memes feuilles que l'ancien elements/css.jsp), ajoutees a la page au demarrage.
// Deux gabarits : les pages du module (module.jsp) et la page de connexion (index.jsp).

import { el } from '../apj/html';

/** Feuilles des pages du module (dans l'ordre du gabarit). */
const MODULE = [
  '/plugins/select2/select2.min.css',
  '/bootstrap/css/bootstrap.min.css',
  '/plugins/ionicons-2.0.1/css/ionicons.min.css',
  '/dist/css/AdminLTE.min.css',
  '/dist/css/skins/_all-skins.min.css',
  '/dist/css/tabs.css',
  '/plugins/iCheck/flat/blue.css',
  '/plugins/datatables/dataTables.bootstrap.css',
  '/plugins/datepicker/datepicker3.css',
  '/plugins/timepicker/bootstrap-timepicker.min.css',
  '/plugins/daterangepicker/daterangepicker-bs3.css',
  '/plugins/bootstrap-wysihtml5/bootstrap3-wysihtml5.min.css',
  '/dist/css/stylecustom.css',
];

/** Feuille commune aux deux gabarits. */
const COMMUNE = '/assets/css/apj-global-style.css';

/** Suite des feuilles du module, puis celles de ce projet (assets/css/commune.css : pages, document officiel). */
const MODULE_FIN = [
  '/assets/css/sidebar.css',
  '/assets/css/dashboard-style.css',
  '/dist/css/messagestyle.css',
  '/dist/css/jquery-ui.css',
  '/dist/css/skins/skin-yellow-light.css',
  '/dist/css/chat.css',
  '/dist/css/jquery.mCustomScrollbar.css',
  '/assets/css/commune.css',
];

/** Page de connexion (ancien index.jsp). */
const CONNEXION = ['/assets/css/refontlogin.css'];

/** Ajoute les feuilles de style a la page et attend leur chargement (pas d'affichage sans style). */
export function chargerFeuilles(): Promise<void> {
  document.documentElement.lang = 'fr';
  document.title = 'Gestion de commune';
  document.head.append(el('meta', { name: 'viewport', content: 'width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no' }));
  const liens: HTMLLinkElement[] = [];
  const ajouter = (href: string, gabarit?: string) => {
    const l = el('link', { href, rel: 'stylesheet', type: 'text/css', 'data-gabarit': gabarit }) as HTMLLinkElement;
    liens.push(l);
    document.head.append(l);
  };
  MODULE.forEach((h) => ajouter(h, 'module'));
  ajouter(COMMUNE);
  MODULE_FIN.forEach((h) => ajouter(h, 'module'));
  CONNEXION.forEach((h) => ajouter(h, 'connexion'));
  // styles de la carte (Leaflet), compiles avec l'application
  ajouter('/app/main.css');
  document.head.append(el('link', { rel: 'icon', type: 'image/png', href: '/assets/img/favicon.png' }));
  return Promise.all(liens.map((l) => new Promise<void>((fin) => ((l.onload = () => fin()), (l.onerror = () => fin()))))).then(
    () => undefined,
  );
}

/** Active les feuilles d'un gabarit : pages du module ou page de connexion (comme index.jsp / module.jsp). */
export function gabarit(nom: 'module' | 'connexion'): void {
  document.querySelectorAll<HTMLLinkElement>('link[data-gabarit]').forEach((l) => (l.disabled = l.dataset['gabarit'] !== nom));
  if (nom === 'connexion') document.body.className = '';
  else if (!document.body.classList.contains('skin-yellow-light')) document.body.className = 'skin-yellow-light sidebar-mini';
}

/** Icone de l'onglet du navigateur. */
export function favicon(href: string): void {
  const l = document.querySelector<HTMLLinkElement>('link[rel="icon"]');
  if (l) l.href = href;
}

/** Charge un script du gabarit une seule fois (ex. Chart.js du budget) : await chargerScript('/dist/js/chart.js'). */
const scripts = new Map<string, Promise<void>>();
export function chargerScript(src: string): Promise<void> {
  let p = scripts.get(src);
  if (!p) {
    p = new Promise<void>((fin) => {
      const s = el('script', { src }) as HTMLScriptElement;
      s.onload = () => fin();
      s.onerror = () => fin();
      document.head.append(s);
    });
    scripts.set(src, p);
  }
  return p;
}
