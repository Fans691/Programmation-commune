# CommuneWeb : moteur d'affichage TypeScript de la Gestion de commune

Toutes les pages de la Gestion de commune sont écrites en **TypeScript uniquement** : aucun fichier HTML, aucun gabarit.
Le code TypeScript construit l'affichage (le même HTML et les mêmes classes CSS que les pages JSP du framework APJ).
Les données viennent du back-end C# (`CommuneApp`, framework APJ-CSharp) par les servlets JSON `/api/...` (`CommuneApp/Web/Api/`).

## Compiler et lancer

- Tout en un : `run.bat` à la racine du projet (compile ce dossier, puis le C#, puis ouvre `http://localhost:5080/app/`). **Après une modification (`.ts`, `.cs`, menu) : Ctrl+C, puis relancer `run.bat`** et se reconnecter.
- Front seul : `npm install` (première fois), puis `npm run build` : vérification des types (`tsc`), puis compilation (`build.ts`, esbuild) dans `CommuneApp/wwwroot/app` (versionné : l'application démarre aussi sans Node.js). Node.js 22.18 ou plus.
- Pour une page `.ts` seule, l'application peut rester lancée : `npm run build`, puis recharger la page du navigateur.

## Organisation

- `src/main.ts` : démarrage (feuilles de style, puis affichage de la page de l'adresse à chaque navigation).
- `src/app/routes.ts` : la liste des pages, `page(chemin, titre, contenu)` ; chemin = ancien nom JSP (`commune/personne-fiche`).
- `src/app/apj/` : le moteur, équivalent des classes `affichage` du framework. Tout s'importe depuis `../../apj`.
- `src/app/layout/` : gabarit APJ (feuilles de style, en-tête, menu dynamique, pied de page).
- `src/app/pages/<module>/` : les pages.
- Styles : ceux du gabarit APJ (`CommuneApp/wwwroot/dist`, `assets`) et `CommuneApp/wwwroot/assets/css/commune.css` (document officiel d'un acte, impression).

## Écrire une page

Une page est soit une **description** (liste, saisie, fiche classiques), soit une **fonction** qui reçoit les paramètres de l'adresse (`?id=...`) et renvoie l'affichage.

### 1. Page décrite (le moteur fait tout)

```ts
// pages/commune/commune.ts
export const CommuneListe = pageListe({
  titre: 'Liste des communes',
  classe: 'commune.CommuneLib',
  criteres: { nom: 'Commune' },
  colonnes: { id: 'Id', nom: 'Commune', telephone: 'Téléphone' },
  liens: { id: 'commune/commune-fiche' },
  boutons: [bouton('Nouvelle commune', 'commune/commune-saisie')],
});

// routes.ts
page('commune/commune-liste', 'Communes', CommuneListe),
```

| Fonction | Équivalent du framework | Ce qu'on décrit |
|---|---|---|
| `pageListe({...})` | `PageRecherche` | `titre` (aussi nom du fichier exporté), `texte`, `boutons`, `remarque`, `classe`, `criteres`, `filtres` (critères fixes), `colonnes` (7 au plus), `liens`, `somme`, `ordre` |
| `pageSaisie({...})` | `PageInsert` + `apresTarif` | `titre`, `titreModif`, `classe`, `nomtable`, `champs`, `caches`, `retour` (fiche) ou `apres` (page) |
| `pageSaisieLignes({...})` | `PageInsertMultiple` + `apresMultiple` | document à lignes (facture, bon de commande) : `titre`, `titreModif`, `classe`, `champs` (en-tête), `lignes` (`classe`, `liaison`, `champs`, `calculs`, `totaux`, `fixes`), `depart`, `question`, `retour` |
| `pageFiche({...})` | `PageConsulte` | `titre`, `classe`, `retour`, `libelles` ou `champs` (seulement ceux-là, dans l'ordre), `masques`, `liens`, `bandeau`, `voir`, `resume`, `modifier`, `supprimer`, `modifiable`, `boutons`, `listes`, `onglets` |
| `ongletListe({...})` | liste d'un onglet de fiche | `classe`, `filtres: (id) => ({ eq_id_personne: id })`, `colonnes`, `vide`, `aide`, `outils` |
| `onglet(code, libelle, contenu)` | onglet `&tab=code` | une fonction `(id) => affichage`, ou un `ongletListe(...)` |

Aides : `bouton(libelle, page, params)`, `suppression(classe, question, retour)`, `validation(libelle, classe, question, si)`, `annulation(...)`, `methode(libelle, classe, nomMethode, question, si)` (boutons d'état d'une fiche), `liste(libelle, classe, colonne)` (liste déroulante chargée depuis une classe : en saisie, ou en critère de filtre avec « Tous » en tête et un filtre égal), `choix(libelle, [valeur, libelle]...)` (choix écrits dans le code), `intervalle('Date du', 'au')`. Explications détaillées : `tuto.md`, section 4.3.

### 2. Page écrite en TypeScript

```ts
// pages/commune/personne.ts
export async function PersonneFiche(p: ParamsPage): Promise<Enfant> {
  const f = await apj.get<FichePersonne>('/api/personne/fiche', { id: p['id'] });
  return [
    titre("Fiche d'une personne", 'commune/personne-liste'),
    boite(
      el('div.alert.alert-info', el('b', f.objet.statut), ' — ', f.objet.nom),
      details(f, { libelles: LIBELLES }),
      pied(BOUTONS, f.objet),
    ),
    await onglets(ONGLETS, f.objet.id),
  ];
}
```

- La fonction lit les données (`await apj.objet(...)`, `apj.tout(...)`, `apj.get(...)`) puis renvoie l'affichage.
- Calcul propre au module : méthode `[ApiMethode]` de la classe métier C#, appelée par `await apj.appeler('module.Classe', 'methode', { id })` (lecture) ou `apj.executer(...)` (enregistrement). Rien à écrire dans `CommuneApp/Web/Api`. Guide complet avec un exemple : `tuto.md` à la racine du projet.
- Une erreur de chargement affiche le message (`alert`) et revient à la page précédente, comme les pages JSP : rien à écrire.
- Après une action qui change les données (valider, ajouter...) : `recharger()` réaffiche la page.

### L'outil de base : `el(...)`

```ts
el('h1', 'Liste des communes')                                       // <h1>Liste des communes</h1>
el('div.box-body', el('p', 'Bonjour'), el('b', nom))                 // classes après un point
el('a.btn.btn-primary', { href: '#', onclick: () => valider() }, 'Valider')   // attributs et événements
el('input#nom.form-control', { type: 'text', name: 'nom', value: commune.nom }) // identifiant après #
```

Les enfants sont des textes, des nombres, des éléments ou des tableaux d'enfants. `null`, `undefined` et `false` sont ignorés : une condition s'écrit directement, `actif && el('span', 'Actif')`.

### Les blocs du gabarit APJ

| Bloc | Rôle |
|---|---|
| `titre(texte, retour?)` | titre de page avec flèche de retour |
| `boite(...)`, `boiteCentree(...)` | boîte d'une fiche (box-fiche) |
| `cadre(...)` | cadre autour d'un tableau ou d'un filtre (box) |
| `lien(page, params, ...contenu)` | lien vers une page de l'application |
| `boutons(liste, objet)`, `pied(liste, objet)` | boutons côte à côte ; pied d'une fiche (Supprimer à gauche) |
| `options(liste, valeur, vide?)` | options d'une liste déroulante : `el('select.form-control', { name }, options(...))` |
| `details(fiche, { libelles, ordre, masques, liens })` | détails d'un objet (`PageConsulte`) |
| `tableau({ colonnes, liens }, lignes, { vide, condense })` | tableau simple |
| `await onglets(liste, id)` | onglets d'une fiche (`&tab=`) |
| `await formulaire(pageSaisie, id?, defauts?)` | formulaire complet (`PageInsert` + enregistrement) |
| `await formulaireLignes(pageSaisieLignes, id?, params)` | formulaire d'un document à lignes, dans une page écrite en TypeScript |
| `await formulaireAction({ champs, libelle, action, apres })` | formulaire libre, envoyé à une méthode métier |
| `champs(rendus, valeurs)` | champs seuls (formulaire en plusieurs parties) |
| `grouper`, `parMois`, `somme`, `repartition`, `await graphiqueMois(series)` | pages d'analyse : regroupements, tableau avec barres, graphique par mois |
| `naviguer(page, params)`, `recharger()` | ouvrir une page, réafficher la page |
| `apresAffichage(f)`, `enQuittant(f)` | carte ou graphique : créé une fois la page à l'écran, libéré en la quittant |

## Exports et formats

- Bouton « Exporter » d'une liste : `apj/export.ts` prépare le csv, le xml ou le tableau du pdf (construits avec le DOM) et les envoie à la servlet `/download` du framework.
- `apj/format.ts` : `nombre` (« 28 000 »), `ariary` (« 28 000 Ar »), `texte` (décode les entités HTML des libellés du métier), dates `JJ/MM/AAAA` ↔ ISO (`versIso`, `depuisIso`), `aujourdhui`, `situation`.
