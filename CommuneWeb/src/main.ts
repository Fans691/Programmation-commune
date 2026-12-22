// Demarrage de l'application : feuilles de style du gabarit, puis affichage de la page de l'adresse.
// Chaque changement d'adresse (lien, bouton, precedent / suivant du navigateur) reaffiche la page.

import 'leaflet/dist/leaflet.css';
import { alerte, construirePage, remplir } from './app/apj';
import { demarrerNavigation, nouvellePage, pageActuelle, pageAffichee, parametres, remplacer } from './app/apj/routeur';
import { session } from './app/apj/session';
import { chargerFeuilles, favicon, gabarit } from './app/layout/feuilles';
import { afficherDansGabarit, fermerGabarit, ouvrirGabarit } from './app/layout/gabarit';
import { PAGES } from './app/layout/menu';
import { Connexion } from './app/pages/connexion';
import { PAGES_APPLICATION } from './app/routes';

const pages = new Map(PAGES_APPLICATION.map((p) => [p.chemin, p]));
for (const p of PAGES_APPLICATION) PAGES.add(p.chemin);

/** numero de l'affichage en cours : un affichage plus ancien, encore en chargement, est abandonne */
let numero = 0;
let pagePrecedente = '';

async function afficherPage(): Promise<void> {
  const n = ++numero;
  const chemin = pageActuelle();

  // page de connexion (sans gabarit)
  if (chemin === '') {
    fermerGabarit();
    gabarit('connexion');
    document.title = 'Connexion';
    favicon('/assets/img/favicon-activo.png');
    nouvellePage();
    remplir(document.body, Connexion());
    pageAffichee();
    pagePrecedente = '';
    return;
  }

  const p = pages.get(chemin);
  if (!p) return remplacer('accueil');
  // pages du module : utilisateur connecte obligatoire, sinon page de connexion
  if (!(await session.verifier())) return remplacer('');
  favicon('/assets/img/favicon.png');
  await ouvrirGabarit();

  const params = parametres();
  nouvellePage();
  let contenu;
  try {
    contenu = await construirePage(p, params);
  } catch (e) {
    // comme les pages JSP : message, puis page precedente
    if (n === numero) {
      alerte(e);
      history.back();
    }
    return;
  }
  if (n !== numero) return;
  document.title = p.titre;
  afficherDansGabarit(contenu, chemin, params);
  if (chemin !== pagePrecedente) window.scrollTo(0, 0);
  pagePrecedente = chemin;
  pageAffichee();
}

// la page s'affiche une fois les feuilles de style chargees
chargerFeuilles().then(() => demarrerNavigation(() => void afficherPage()));

/** vrai seulement quand le moteur est compile par "npm run surveiller" (run.bat) ; defini par build.ts */
declare const SURVEILLANCE: boolean;
/** numero de compilation de ce main.js (mode surveiller seulement, ecrit en tete du fichier par build.ts) */
declare const VERSION_COMPILATION: string;

// developpement : la page se recharge seule des que version.txt annonce une compilation plus recente que la sienne
if (SURVEILLANCE) {
  setInterval(async () => {
    try {
      const r = await fetch('/app/version.txt', { cache: 'no-store' });
      const v = r.ok ? (await r.text()).trim() : '';
      if (/^\d+$/.test(v) && v !== VERSION_COMPILATION) location.reload();
    } catch {
      // serveur en cours de redemarrage (dotnet watch) : on reessaie
    }
  }, 1000);
}
