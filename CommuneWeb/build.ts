// Compilation du moteur d'affichage : src/main.ts -> CommuneApp/wwwroot/app (main.js, main.css, icones de la carte,
// et la page d'accueil du navigateur, qui ne fait que charger main.js : tout l'affichage est construit par TypeScript).
// Lance par "npm run build" (apres la verification des types par tsc) ou par run.bat.
//
// "node build.ts surveiller" (npm run surveiller, lance par run.bat) : recompile a chaque modification d'un fichier de src,
// verifie les types en continu (tsc --watch) et ecrit version.txt : la page ouverte dans le navigateur se recharge seule.

import * as esbuild from 'esbuild';
import { spawn } from 'node:child_process';
import { cpSync, mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { dirname } from 'node:path';
import { createInterface } from 'node:readline';

const sortie = '../CommuneApp/wwwroot/app';
const surveiller = process.argv.includes('surveiller');

rmSync(sortie, { recursive: true, force: true });
mkdirSync(sortie, { recursive: true });

// icones des marqueurs de la carte (L.Icon.Default, imagePath 'leaflet/')
cpSync('node_modules/leaflet/dist/images', sortie + '/leaflet', { recursive: true });

// document charge par le navigateur pour toutes les adresses /app/... (route de repli de Program.cs)
writeFileSync(
  sortie + '/index.html',
  '<!doctype html><meta charset="utf-8"><base href="/app/"><script src="/app/main.js" defer></script>\n',
);

const options: esbuild.BuildOptions = {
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
  // SURVEILLANCE (main.ts) : rechargement automatique de la page, seulement en mode surveiller
  define: { SURVEILLANCE: String(surveiller) },
};

if (!surveiller) {
  await esbuild.build(options);
} else {
  // apres chaque compilation reussie : les fichiers sont ecrits ici, main.js commence par son numero de compilation
  // (VERSION_COMPILATION, main.ts) et version.txt recoit le meme numero : la page ouverte le compare au sien
  const version: esbuild.Plugin = {
    name: 'version',
    setup(b) {
      b.onEnd((r) => {
        if (r.errors.length > 0 || !r.outputFiles) return;
        const numero = String(Date.now());
        for (const f of r.outputFiles) {
          mkdirSync(dirname(f.path), { recursive: true });
          writeFileSync(f.path, f.path.endsWith('.js') ? `var VERSION_COMPILATION="${numero}";` + f.text : f.contents);
        }
        writeFileSync(sortie + '/version.txt', numero);
      });
    },
  };
  const contexte = await esbuild.context({ ...options, write: false, plugins: [version] });
  await contexte.watch();

  // verification des types en continu : seules les erreurs sont affichees
  const tsc = spawn(process.execPath, ['node_modules/typescript/bin/tsc', '-p', 'tsconfig.json', '--watch', '--preserveWatchOutput'], {
    stdio: ['ignore', 'pipe', 'inherit'],
  });
  createInterface({ input: tsc.stdout! }).on('line', (ligne) => {
    if (/error|erreur/i.test(ligne) && !/Found 0 errors|0 erreur/i.test(ligne)) console.log('[types] ' + ligne);
  });

  const arreter = () => {
    tsc.kill();
    void contexte.dispose().then(() => process.exit(0));
  };
  process.on('SIGINT', arreter);
  process.on('SIGTERM', arreter);
  console.log("Moteur d'affichage : surveillance de CommuneWeb/src (la page du navigateur se recharge seule).");
}
