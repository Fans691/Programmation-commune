# CommuneWeb : affichage Angular de la Gestion de commune

Toutes les pages de la Gestion de commune sont affichées par **Angular** (version 22, TypeScript).
Les données viennent du back-end C# (`CommuneApp`, framework APJ-CSharp) par les servlets JSON `/api/...` (`CommuneApp/Web/Api/`).
Le HTML et les classes CSS sont ceux du gabarit APJ : l'affichage est le même que celui des anciennes pages JSP.

## Compiler et lancer

- Tout en un : `run.bat` à la racine du projet (compile ce dossier, puis le C#, puis ouvre `http://localhost:5080/app/`). **Après une modification (`.ts`, `.html`, `.cs`, menu) : Ctrl+C, puis relancer `run.bat`** et se reconnecter.
- Front seul : `npm install` (première fois), puis `npm run build` (`ng build`) : vérifie les types et les fichiers `.html`, puis compile dans `CommuneApp/wwwroot/app` (versionné : l'application démarre aussi sans Node.js). Node.js 24 (ou 22.22.3 et plus).
- Pour une page seule, l'application peut rester lancée : `npm run build`, puis recharger la page du navigateur.

## Organisation

| Dossier ou fichier | Contenu |
|---|---|
| `src/app/pages/<module>/` | **vos pages** |
| `src/app/routes.ts` | la liste des pages : `page(chemin, titre, contenu)` ; chemin = ancien nom JSP (`commune/personne-fiche`) |
| `src/app/apj/` | le moteur, équivalent des classes `affichage` du framework. Tout s'importe depuis `../../apj` |
| `src/app/layout/` | gabarit APJ : en-tête, menu dynamique, pied de page |
| `src/main.ts`, `src/app/app.ts`, `src/app/app.config.ts` | démarrage d'Angular |
| `src/index.html` | feuilles de style du gabarit (`CommuneApp/wwwroot`) |

## Écrire une page

Il y a deux sortes de pages :

1. **la page décrite** (liste, saisie, fiche classiques) : quelques lignes de TypeScript, aucun HTML, le moteur fait tout ;
2. **la page Angular** : un composant, avec un fichier `.ts` (les données, les actions) et un fichier `.html` (ce qu'on voit).

### 1. Page décrite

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
| `pageSaisie({...})` | `PageInsert` + `apresTarif` | `titre`, `titreModif`, `texte`, `message`, `classe`, `nomtable`, `champs`, `caches`, `depart`, `retour` (fiche) ou `apres` (page) |
| `pageSaisieLignes({...})` | `PageInsertMultiple` + `apresMultiple` | document à lignes (facture, bon de commande) : `titre`, `titreModif`, `classe`, `champs` (en-tête), `lignes` (`classe`, `liaison`, `champs`, `calculs`, `totaux`, `fixes`), `depart`, `question`, `retour` |
| `pageAction({...})` | — | champs envoyés à une méthode `[ApiMethode]` : `titre`, `champs`, `libelle` (du bouton), `action`, `apres` |
| `pageFiche({...})` | `PageConsulte` | `titre`, `classe`, `retour`, `libelles` ou `champs` (seulement ceux-là, dans l'ordre), `masques`, `liens`, `message`, `voir`, `resume`, `modifier`, `supprimer`, `modifiable`, `boutons`, `listes`, `onglets` |
| `ongletListe({...})` | liste d'un onglet de fiche | `classe`, `filtres: (id) => ({ eq_id_personne: id })`, `colonnes`, `vide`, `aide`, `outils` |
| `onglet(code, libelle, contenu)` | onglet `&tab=code` | un `ongletListe(...)`, un composant Angular, ou `contenu(Composant, (id) => entrées)` |

Une description qui dépend de l'adresse est une fonction : `pageSaisie(async (p) => { const f = await apj.objet('vente.FactureLib', p['id_facture']); return { titre: ..., champs: ... }; })`.

Aides : `bouton(libelle, page, params)`, `suppression(classe, question, retour)`, `validation(libelle, classe, question, si)`, `annulation(...)`, `methode(libelle, classe, nomMethode, question, si)` (boutons d'état d'une fiche), `liste(libelle, classe, colonne)` (liste déroulante lue dans une table), `choix(libelle, [valeur, libelle]...)` (choix écrits dans le code), `intervalle('Date du', 'au')`, messages `info(...)`, `attention(...)`, `succes(...)`, `danger(...)` (`**gras**`). Explications détaillées : `tuto.md`, section 4.

### 2. Page Angular

Deux fichiers du même nom :

```ts
// pages/commune/personne-fiche.ts : les données et les actions
@Component({ imports: [BLOCS], templateUrl: './personne-fiche.html', host: { class: 'content-wrapper' } })
export class PersonneFiche {
  readonly id = input<string>();                                             // ?id=... de l'adresse
  protected readonly fiche = charger(() => apj.objet('personne.PersonneLib', this.id()));
  protected readonly libelles = { nom: 'Nom', prenom: 'Prénom' };
  protected readonly boutons = [bouton('Modifier', 'commune/personne-saisie', (p) => ({ acte: 'update', id: p.id }))];
}
```

```html
<!-- pages/commune/personne-fiche.html : ce qu'on voit -->
@if (fiche(); as f) {
  <h1 apj-titre retour="commune/personne-liste">Fiche d'une personne</h1>
  <apj-boite>
    <div class="alert alert-info"><b>{{ f.objet.statut }}</b> — {{ f.objet.nom }}</div>
    <apj-details [fiche]="f" [libelles]="libelles" />
    <apj-pied [boutons]="boutons" [objet]="f.objet" />
  </apj-boite>
}
```

- `imports: [BLOCS]` donne au fichier `.html` tous les blocs du tableau ci-dessous, `routerLink`, `ngModel` et les formats.
- `host: { class: 'content-wrapper' }` pour une page, `host: { class: 'box-body' }` pour un onglet de fiche.
- `input<string>()` reçoit le paramètre de l'adresse qui porte le même nom (`id` ← `?id=PRS000001`) ; un onglet reçoit l'identifiant de la fiche : `readonly id = input.required<string>()`.
- `charger(() => ...)` lit les données. La page s'affiche quand elles sont arrivées (`@if (fiche(); as f)`), et elles sont relues quand l'adresse change ou après `recharger()`. En cas d'erreur, le message s'affiche et on revient à la page précédente : rien à écrire.
- Un bouton qui enregistre : `await apj.crud(...)` ou `await apj.executer(...)`, puis `recharger()`. Un refus du métier s'affiche dans une alerte : pas de `try / catch`.

### Ce qu'il faut savoir d'Angular (tout est là)

| Dans le fichier `.html` | Effet |
|---|---|
| `{{ f.objet.nom }}` | affiche une valeur |
| `{{ montant \| ariary }}`, `{{ n \| nombre }}`, `{{ libelle \| texte }}` | formats : « 28 000 Ar », « 28 000 », entités `&eacute;` décodées |
| `@if (condition) { ... } @else { ... }` | affiche selon une condition |
| `@for (l of lignes; track l.id) { ... } @empty { ... }` | répète pour chaque ligne |
| `[boutons]="boutons"` | donne une valeur (variable, calcul) à un bloc ou à un attribut |
| `retour="commune/personne-liste"` | donne un texte fixe |
| `(click)="payer()"` | lance une action |
| `[(ngModel)]="valeurs.nom"` | relie un champ de saisie à une variable, dans les deux sens |
| `<a routerLink="/commune/personne-fiche" [queryParams]="{ id: p.id }">` | lien vers une page de l'application |

| Dans le fichier `.ts` | Effet |
|---|---|
| `x = input<string>()` | valeur reçue ; se lit `x()` |
| `x = signal(0)` | valeur qui change à l'écran ; se lit `x()`, se modifie `x.set(1)` |
| `x = computed(() => ...)` | valeur calculée, toujours à jour ; se lit `x()` |

### Les blocs du gabarit APJ

| Bloc | Rôle |
|---|---|
| `<h1 apj-titre retour="page">Titre</h1>` | titre de page avec flèche de retour (`[params]` : ses paramètres) |
| `<apj-boite>` (`centree`), `<apj-cadre>` | boîte d'une fiche (box-fiche) ; cadre autour d'un tableau ou d'un filtre (box) |
| `<apj-messages [messages]="...">` | messages encadrés écrits avec `info(...)`, `attention(...)`, `succes(...)`, `danger(...)` |
| `<apj-details [fiche] [libelles] [ordre] [masques] [liens] seulement>` | détails d'un objet (`PageConsulte`) |
| `<table [apj-tableau]="{ colonnes, liens }" [lignes] vide="..." condense>` | tableau simple |
| `<apj-boutons [boutons] [objet]>`, `<apj-pied [boutons] [objet]>` | boutons côte à côte ; pied d'une fiche (Supprimer à gauche) |
| `<apj-onglets [onglets] [id]>` | onglets d'une fiche (`&tab=`) |
| `<apj-liste [description] [filtres] [url]>` | liste avec filtre, tri et export (`PageRecherche`) |
| `<apj-formulaire [description] [id]>` | formulaire d'une `pageSaisie`, enregistrement compris |
| `<apj-formulaire-action [description]>` | formulaire d'une `pageAction` |
| `<apj-champs [champs] [valeurs]>` | champs seuls (formulaire en plusieurs parties) |
| `<table [apj-repartition]="...">`, `<apj-graphique-mois [series]>` | pages d'analyse : répartition avec barres, graphique par mois (fonctions `grouper`, `parMois`, `somme`) |

### Fonctions utiles dans le `.ts`

`apj.objet`, `apj.tout`, `apj.rechercher`, `apj.liste`, `apj.crud`, `apj.appeler` et `apj.executer` (méthodes `[ApiMethode]` de la classe métier), `apj.get` / `apj.post` (servlet) ; `naviguer(page, params)`, `recharger()`, `parametres()` (tous les paramètres de l'adresse) ; `new Envoi()` (un double clic n'enregistre pas deux fois).

Exemples à lire : `pages/commune/commune.ts` (pages décrites), `pages/commune/personne-fiche.ts` + `.html` (fiche), `pages/commune/personne-famille.ts` + `.html` (onglet), `pages/acte/acte-choix.ts` + `.html` (tableau), `pages/tresorerie/budget.ts` + `.html` (analyse).

## Exports, formats, mise en forme

- Bouton « Exporter » d'une liste : `apj/export.ts` prépare le csv, le xml ou le tableau du pdf et les envoie à la servlet `/download` du framework.
- `apj/format.ts` : `nombre` (« 28 000 »), `ariary` (« 28 000 Ar »), `texte` (décode les entités HTML des libellés du métier), dates `JJ/MM/AAAA` ↔ ISO (`versIso`, `depuisIso`), `aujourdhui`, `situation`.
- Un champ `<input type="date" [(ngModel)]="...">` échange toujours une date `JJ/MM/AAAA`, le format du framework.
- Mise en forme du code : `npx prettier --write "src/**/*.{ts,html}"`.
- Styles : ceux du gabarit APJ et `CommuneApp/wwwroot/assets/css/commune.css` (balises des composants, documents imprimés).
