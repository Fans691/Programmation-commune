// Compilation du moteur d'affichage : src/main.ts -> CommuneApp/wwwroot/app (main.js, main.css, icones de la carte,
// et la page d'accueil du navigateur, qui ne fait que charger main.js : tout l'affichage est construit par TypeScript).
// Lance par "npm run build" (apres la verification des types par tsc) ou par run.bat.

import * as esbuild from 'esbuild';
import { cpSync, mkdirSync, rmSync, writeFileSync } from 'node:fs';

const sortie = '../CommuneApp/wwwroot/app';

rmSync(sortie, { recursive: true, force: true });
mkdirSync(sortie, { recursive: true });

await esbuild.build({
  entryPoints: ['src/main.ts'],
  bundle: true,
  minify: true,
  format: 'iife',
  target: 'es2022',
  outdir: sortie,
  // images de la feuille de style de Leaflet
  loader: { '.png': 'file' },
  assetNames: 'media/[name]',
  legalComments: 'none',
  logLevel: 'info',
});

// icones des marqueurs de la carte (L.Icon.Default, imagePath 'leaflet/')
cpSync('node_modules/leaflet/dist/images', sortie + '/leaflet', { recursive: true });

// document charge par le navigateur pour toutes les adresses /app/... (route de repli de Program.cs)
writeFileSync(
  sortie + '/index.html',
  '<!doctype html><meta charset="utf-8"><base href="/app/"><script src="/app/main.js" defer></script>\n',
);
