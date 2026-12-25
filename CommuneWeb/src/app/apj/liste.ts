// Liste avec recherche : equivalent de affichage.PageRecherche (formulaire de filtre, colonnes a afficher, export,
// recherche par mots-cles, recapitulation, tableau avec liens et tri, pagination). Les donnees viennent de
// /api/rechercher (UserEJB.getDataPage du framework). Affichee par les pages pageListe(...) et les onglets ongletListe(...).

import { alerte, apj } from './api';
import { lien } from './blocs';
import { Colonne, cible, versColonnes } from './colonnes';
import { contenuCsv, contenuTableau, contenuXml } from './export';
import { afficher, depuisIso, nombre, texte, versIso } from './format';
import { Enfant, el, remplir } from './html';
import { changerParametres, parametres } from './routeur';
import { Ligne, Option, Params, Recherche, Resultat } from './types';

/** Choix d'affichage d'une liste (setAWhere, setNpp... de PageRecherche). */
export interface ChoixListe {
  /** element qui contient la liste : 'section.content' (page) ou 'div' (onglet) */
  conteneur?: string;
  /** filtre fixe (setAWhere) : eq_champ, ne_champ, null_champ */
  filtres?: Params;
  /** nombre par page (setNpp) ; 0 = valeur du framework */
  npp?: number;
  recap?: boolean;
  pagination?: boolean;
  /** barre d'outils : filtre, colonnes, export, mots-cles */
  outils?: boolean;
  /** criteres dans l'adresse de la page (liste principale) ; false dans un onglet */
  url?: boolean;
  /** message quand il n'y a aucune ligne (onglets : "Aucun acte") */
  vide?: string;
  /** appele apres chaque chargement (nombre de lignes...) */
  apresChargement?: (r: Resultat) => void;
}

/** Critere du formulaire de filtre, pret a afficher (cle = parametre envoye : crit_nom, ou eq_nom pour une liste chargee). */
interface CritereRendu {
  nom: string;
  libelle: string;
  cle: string;
  intervalle?: [string, string];
  options?: Option[];
}

/** Etat de la liste : criteres appliques, page, nombre par page, tri, colonnes choisies, mots-cles. */
interface Etat {
  appliques: Record<string, string>;
  page: number;
  npp: number;
  tri: string;
  choix: string[] | null;
  motscles: string;
}

const PREFIXES = ['crit_', 'min_', 'max_', 'eq_'];

/** Liste avec recherche, chargee : await liste(description, { filtres, url: false }). */
export async function liste(description: Recherche, choix: ChoixListe = {}): Promise<HTMLElement> {
  const l = new ListeApj(description, choix);
  await l.charger();
  return l.element;
}

class ListeApj {
  readonly element: HTMLElement;
  private readonly url: boolean;
  private readonly outils: boolean;
  private readonly colonnes: Colonne[];
  private criteres: CritereRendu[] = [];
  /** colonnes totalisees : champ -> titre dans la recapitulation */
  private readonly somme: [string, string][];
  private etat: Etat;
  private resultat: Resultat | null = null;
  // saisies en cours dans les fenetres (filtre, colonnes, export)
  private saisie: Record<string, string> = {};
  private modal: '' | 'filtre' | 'colonnes' | 'export' = '';
  private etendu = false;
  private choixSaisie: string[] = [];
  private triSaisie: [string, string] = ['', 'asc'];
  private exportChoisi = { ext: 'csv', donnee: '0', paysage: false };

  constructor(
    private readonly description: Recherche,
    private readonly choix: ChoixListe,
  ) {
    this.element = el(choix.conteneur ?? 'div');
    this.url = choix.url ?? true;
    this.outils = choix.outils ?? true;
    this.colonnes = versColonnes(description);
    const somme = description.somme ?? [];
    this.somme = Array.isArray(somme) ? somme.map((s) => [s, 'Somme de ' + s]) : Object.entries(somme);
    this.etat = this.url ? this.lireAdresse() : { appliques: {}, page: 1, npp: 0, tri: '', choix: null, motscles: '' };
    this.saisie = { ...this.etat.appliques };
  }

  // ---- etat <-> adresse de la page ----

  private lireAdresse(): Etat {
    const q = parametres();
    const appliques: Record<string, string> = {};
    for (const [k, v] of Object.entries(q)) if (PREFIXES.some((p) => k.startsWith(p))) appliques[k] = v;
    return {
      appliques,
      page: Number(q['page']) || 1,
      npp: Number(q['npp']) || 0,
      tri: q['ordre'] ?? '',
      choix: q['col'] ? q['col'].split(',') : null,
      motscles: q['motscles'] ?? '',
    };
  }

  /** Nouvel etat : dans l'adresse de la page (la page est reaffichee), ou rechargement de la liste (onglet). */
  private appliquer(nouveau: Partial<Etat>): void {
    if (this.url) {
      const q: Params = {};
      if (nouveau.appliques) {
        for (const k of Object.keys(this.etat.appliques)) q[k] = null;
        for (const [k, v] of Object.entries(nouveau.appliques)) q[k] = v === '' ? null : v;
      }
      if (nouveau.page !== undefined) q['page'] = nouveau.page > 1 ? nouveau.page : null;
      if (nouveau.npp !== undefined) q['npp'] = nouveau.npp || null;
      if (nouveau.tri !== undefined) q['ordre'] = nouveau.tri || null;
      if (nouveau.choix !== undefined) q['col'] = nouveau.choix && nouveau.choix.length ? nouveau.choix.join(',') : null;
      if (nouveau.motscles !== undefined) q['motscles'] = nouveau.motscles || null;
      changerParametres(q);
      return;
    }
    this.etat = { ...this.etat, ...nouveau };
    this.charger().catch(alerte);
  }

  private parametresRecherche(): Params {
    return {
      ...this.choix.filtres,
      ...this.etat.appliques,
      ordre: this.etat.tri || this.description.ordre || undefined,
      somme: this.somme.length ? this.somme.map(([champ]) => champ).join(',') : undefined,
      motscles: this.etat.motscles || undefined,
    };
  }

  /**
   * Criteres du filtre ; les listes chargees depuis une classe (liste(...)) ou une servlet sont lues une fois,
   * avec un choix vide en tete (pas de filtre).
   */
  private async chargerCriteres(): Promise<void> {
    this.criteres = await Promise.all(
      Object.entries(this.description.criteres ?? {}).map(async ([nom, c]): Promise<CritereRendu> => {
        if (typeof c === 'string') return { nom, libelle: texte(c), cle: 'crit_' + nom };
        const libelle = texte(c.libelle ?? nom);
        if (c.intervalle) return { nom, libelle, cle: 'crit_' + nom, intervalle: c.intervalle };
        if (c.liste || typeof c.options === 'string') {
          const lus = c.liste
            ? await apj.liste(c.liste.classe, c.liste.libelle, c.liste.criteres ?? {}, c.liste.valeur)
            : await apj.get<Option[]>(c.options as string);
          const options = [
            { valeur: '', libelle: c.libelleVide ?? 'Tous' },
            ...lus.map((o) => ({ valeur: o.valeur, libelle: texte(o.libelle) })),
          ];
          return { nom, libelle, cle: 'eq_' + nom, options };
        }
        return { nom, libelle, cle: 'crit_' + nom, options: c.options };
      }),
    );
  }

  /** Charge la page de resultats (/api/rechercher) et affiche la liste. */
  async charger(): Promise<void> {
    if (this.criteres.length === 0 && this.description.criteres) await this.chargerCriteres();
    this.resultat = await apj.rechercher(this.description.classe, {
      ...this.parametresRecherche(),
      page: this.etat.page,
      npp: this.etat.npp || this.choix.npp || 0,
    });
    this.choix.apresChargement?.(this.resultat);
    this.dessiner();
  }

  // ---- donnees calculees ----

  private types(): Record<string, string> {
    const t: Record<string, string> = {};
    for (const c of this.resultat?.champs ?? []) t[c.nom] = c.type;
    return t;
  }

  private affichees(): Colonne[] {
    const c = this.etat.choix;
    if (!c || c.length === 0) return this.colonnes;
    return c.map((n) => this.colonnes.find((x) => x.nom === n) ?? { nom: n, libelle: n });
  }

  private nbPages(): number {
    const r = this.resultat;
    if (!r || r.npp <= 0) return 1;
    return Math.max(1, Math.ceil(r.total / r.npp));
  }

  /** tous les champs de la classe (choix des colonnes et du tri) */
  private tousChamps(): { nom: string; libelle: string }[] {
    return (this.resultat?.champs ?? []).map((c) => ({ nom: c.nom, libelle: this.libelleDe(c.nom) }));
  }

  private libelleDe(nom: string): string {
    return (this.colonnes.find((x) => x.nom === nom) ?? this.criteres.find((x) => x.nom === nom))?.libelle ?? nom;
  }

  // ---- actions ----

  private ouvrir(m: 'filtre' | 'colonnes' | 'export'): void {
    if (m === 'colonnes') {
      const actuelles = this.affichees().map((c) => c.nom);
      this.choixSaisie = Array.from({ length: 7 }, (_, i) => actuelles[i] ?? '');
      const t = (this.etat.tri || this.description.ordre || '').split(',')[0].trim().split(/\s+/);
      this.triSaisie = [t[0] ?? '', (t[1] ?? 'asc').toLowerCase() === 'desc' ? 'desc' : 'asc'];
    }
    this.modal = m;
    this.dessiner();
  }

  private fermer(): void {
    this.modal = '';
    this.dessiner();
  }

  /** clic sur le fond sombre d'une fenetre : elle se ferme */
  private fermerSiFond(ev: MouseEvent): void {
    if ((ev.target as HTMLElement).classList.contains('modal')) this.fermer();
  }

  private filtrer(ev?: Event): void {
    ev?.preventDefault();
    this.modal = '';
    this.appliquer({ appliques: { ...this.saisie }, page: 1 });
  }

  private rechercherMotsCles(champ: HTMLInputElement): void {
    this.appliquer({ motscles: champ.value.trim(), page: 1 });
  }

  private afficherColonnes(): void {
    this.modal = '';
    const c = this.choixSaisie.filter((x) => x !== '');
    const [col, sens] = this.triSaisie;
    this.appliquer({ choix: c.length ? c : null, tri: col ? col + ' ' + sens : '', page: 1 });
  }

  private trier(nom: string): void {
    const t = (this.etat.tri || '').trim().split(/\s+/);
    const sens = t[0] === nom && (t[1] ?? 'asc').toLowerCase() === 'asc' ? 'desc' : 'asc';
    this.appliquer({ tri: nom + ' ' + sens, page: 1 });
  }

  private allerPage(p: number): void {
    if (p < 1 || p > this.nbPages() || p === this.etat.page) return;
    this.appliquer({ page: p });
  }

  // ---- affichage ----

  private dessiner(): void {
    remplir(
      this.element,
      el('form', { onsubmit: (ev: Event) => this.filtrer(ev) }, this.outils && this.barreOutils()),
      this.outils && this.fenetreExport(),
      this.modal && el('div.modal-backdrop.fade.in'),
      this.recapitulation(),
      this.resultats(),
    );
  }

  /** Fenetre du gabarit (modal) : affichee quand c'est la fenetre ouverte. */
  private fenetre(nom: string, dialogue: string, ...contenu: Enfant[]): HTMLElement {
    return el(
      'div.modal.fade',
      {
        class: this.modal === nom ? 'in' : '',
        style: 'display: ' + (this.modal === nom ? 'block' : 'none') + ';',
        tabindex: '-1',
        role: 'dialog',
        onclick: (ev: MouseEvent) => this.fermerSiFond(ev),
      },
      el(dialogue, { role: 'document' }, ...contenu),
    );
  }

  private boutonFermer(): HTMLElement {
    return el('button.btn-exit', { type: 'button', onclick: () => this.fermer() }, el('i.material-symbols-rounded', 'close'));
  }

  private barreOutils(): Enfant[] {
    return [
      el(
        'div.d-flex.gap-2.w-100',
        { style: 'justify-content:space-between;flex-wrap:wrap' },
        el(
          'div.d-flex',
          this.criteres.length > 0 && [
            this.fenetreFiltre(),
            el(
              'button.btn-secondary.btn-bg-white.btn.btn-small.btn-filtre',
              { type: 'button', onclick: () => this.ouvrir('filtre') },
              el('i.material-symbols-rounded', 'filter_alt'),
              ' Filtre ',
              el('span.filtre-nb', Object.values(this.etat.appliques).filter((v) => v !== '').length),
            ),
            el('span.separator'),
          ],
          el(
            'button.btn-secondary.btn-bg-white.btn.btn-small',
            { type: 'button', onclick: () => this.ouvrir('colonnes') },
            el('i.material-symbols-rounded', 'view_column'),
            ' Réorganiser',
          ),
          this.fenetreColonnes(),
        ),
        el(
          'div.d-flex.gap-2',
          { style: 'flex-wrap:wrap' },
          el(
            'button.btn-secondary.btn-bg-white.btn.btn-small.filtre-btn',
            { type: 'button', onclick: () => this.ouvrir('export') },
            el('i.material-symbols-rounded', 'file_export'),
            ' Exporter',
          ),
        ),
      ),
      el('br'),
      this.motsCles(),
    ];
  }

  private motsCles(): HTMLElement {
    const champ = el('input#motsclesss.form-control', {
      style: 'height: 100%; margin-right: 8px;',
      type: 'text',
      value: this.etat.motscles,
      onkeydown: (ev: KeyboardEvent) => {
        if (ev.key === 'Enter') {
          ev.preventDefault();
          this.rechercherMotsCles(champ);
        }
      },
    }) as HTMLInputElement;
    return el(
      'div.mots-cless',
      el('div.label-motsclesss', el('label.input-label', { for: 'motsclesss' }, 'Recherche par mots-clés')),
      el(
        'div.input-motsclesss',
        { style: 'display: -webkit-inline-box' },
        champ,
        el(
          'button.btn.btn-secondary.btn-small.btn-bg-white',
          { type: 'button', onclick: () => this.rechercherMotsCles(champ) },
          el('i.material-symbols-rounded', 'search'),
        ),
      ),
    );
  }

  // ---- fenetre du filtre ----

  private fenetreFiltre(): HTMLElement {
    return this.fenetre(
      'filtre',
      'div.modal-dialog.clavier',
      el(
        'div.modal-content',
        el(
          'div.modal-body',
          el(
            'div#pagerecherche.box.cardsearch',
            el(
              'div.box-body',
              el('h3.h520pxSemibold.m-0', 'Filtre'),
              el(
                'div.input-container',
                this.criteres.map((c) => this.champCritere(c)),
              ),
            ),
            el(
              'div.box-footer.borderless',
              el('input.btn.btn-primary.pull-right', { value: 'Filtrer', style: 'min-width:92px', type: 'submit' }),
              el(
                'button.btn.btn-secondary.pull-right',
                {
                  style: 'margin-right:8px',
                  type: 'button',
                  onclick: () => {
                    this.saisie = {};
                    this.dessiner();
                  },
                },
                'Réinitialiser',
              ),
            ),
          ),
          this.boutonFermer(),
        ),
      ),
    );
  }

  /** Champ d'un critere : du / au (intervalle), liste deroulante, ou texte / date. */
  private champCritere(c: CritereRendu): Enfant {
    const date = this.types()[c.nom] === 'date';
    const saisir = (cle: string) => (ev: Event) => {
      const v = (ev.target as HTMLInputElement).value;
      this.saisie[cle] = date ? depuisIso(v) : v;
    };
    const champTexte = (cle: string, libelle: string, classe: string) =>
      el(
        classe,
        el('label.input-label', { for: cle }, libelle),
        el('input.form-control', {
          type: date ? 'date' : 'text',
          id: cle,
          value: date ? versIso(this.saisie[cle]) : (this.saisie[cle] ?? ''),
          oninput: saisir(cle),
        }),
      );
    if (c.intervalle)
      return [
        champTexte('min_' + c.nom, c.intervalle[0], 'div.form-input.w-25'),
        champTexte('max_' + c.nom, c.intervalle[1], 'div.form-input.w-25'),
      ];
    const cle = c.cle;
    if (c.options) {
      return el(
        'div.form-input',
        el('label.input-label', { for: cle }, c.libelle),
        el(
          'select.form-control',
          { id: cle, onchange: (ev: Event) => (this.saisie[cle] = (ev.target as HTMLSelectElement).value) },
          c.options.map((o) => el('option', { value: o.valeur, selected: o.valeur === (this.saisie[cle] ?? '') }, o.libelle)),
        ),
      );
    }
    return champTexte(cle, c.libelle, 'div.form-input');
  }

  // ---- fenetre des colonnes et du tri ----

  private fenetreColonnes(): HTMLElement {
    const champs = this.tousChamps();
    const choixChamp = (choisi: string, surChoix: (v: string) => void, id: string) =>
      el(
        'select.form-control',
        { id, onchange: (ev: Event) => surChoix((ev.target as HTMLSelectElement).value) },
        el('option', { value: '', selected: choisi === '' }, '-'),
        champs.map((ch) => el('option', { value: ch.nom, selected: ch.nom === choisi }, ch.libelle)),
      );
    return this.fenetre(
      'colonnes',
      'div.modal-dialog.clavier',
      el(
        'div.modal-content',
        el(
          'div.modal-body',
          el(
            'div#pagerecherche.box',
            el(
              'div.box-body',
              el(
                'div.tableauaffiche',
                el('h3.h520pxSemibold.m-0', 'Choix des colonnes à afficher'),
                el(
                  'div.input-container',
                  this.choixSaisie.map((c, i) =>
                    el(
                      'div.form-input',
                      el('label.input-label', { for: 'colAffiche' + (i + 1) }, 'Colonne ' + (i + 1)),
                      choixChamp(c, (v) => (this.choixSaisie[i] = v), 'colAffiche' + (i + 1)),
                    ),
                  ),
                ),
              ),
              el(
                'div.triecolonne',
                el('h3.box-title.h520pxSemibold.m-0', el('span', 'Tri')),
                el(
                  'div.input-container',
                  el(
                    'div.form-input',
                    el('label', { for: 'colonne' }, 'Colonne'),
                    choixChamp(this.triSaisie[0], (v) => (this.triSaisie[0] = v), 'colonne'),
                  ),
                  el(
                    'div.form-input',
                    el('label', { for: 'ordre' }, 'Ordre'),
                    el(
                      'select#ordre.form-control',
                      { onchange: (ev: Event) => (this.triSaisie[1] = (ev.target as HTMLSelectElement).value) },
                      el('option', { value: 'asc', selected: this.triSaisie[1] === 'asc' }, 'Croissant'),
                      el('option', { value: 'desc', selected: this.triSaisie[1] === 'desc' }, 'Décroissant'),
                    ),
                  ),
                ),
              ),
              el(
                'div.box-footer.borderless',
                el('input.btn.btn-primary.pull-right', { value: 'Afficher', type: 'button', onclick: () => this.afficherColonnes() }),
                el(
                  'button.btn.btn-secondary.pull-right',
                  { style: 'margin-right:8px', type: 'button', onclick: () => this.ouvrir('colonnes') },
                  'Réinitialiser',
                ),
              ),
            ),
          ),
          this.boutonFermer(),
        ),
      ),
    );
  }

  // ---- fenetre de l'export (servlet /download du framework) ----

  private fenetreExport(): HTMLElement {
    const e = this.exportChoisi;
    const coche = () => el('div.checkbox', el('span.checkmark', el('i.material-symbols-rounded', 'check')));
    const format = (ext: string, image: string, nom: string, explication: string) =>
      el(
        'label.toggle-button-export.export-card.col-md-4',
        el('input', {
          type: 'radio',
          name: 'ext',
          value: ext,
          checked: e.ext === ext,
          onchange: () => {
            e.ext = ext;
            this.dessiner();
          },
        }),
        coche(),
        el(
          'div.d-flex',
          el('img', { src: '/assets/img/' + image, alt: ext.toUpperCase() }),
          el('h5.Body14pxSemiBold', nom),
          el('p.Body12pxRegular', explication),
        ),
      );
    const donnees = (valeur: string, libelle: string) =>
      el(
        'label.toggle-button-export.pages',
        el('input', { type: 'radio', name: 'donnee', value: valeur, checked: e.donnee === valeur, onchange: () => (e.donnee = valeur) }),
        coche(),
        el('div.d-flex', { style: 'flex-direction:column' }, el('h6.Body14pxSemiBold', libelle)),
      );
    return this.fenetre(
      'export',
      'div.modal-dialog.modal-dialog-centered',
      el(
        'div.modal-content',
        { style: 'border-radius: 16px;padding:15px;' },
        el(
          'div.modal-body',
          el(
            'form',
            { onsubmit: (ev: Event) => this.exporter(ev) },
            el(
              'div#pagerecherche.box.cardsearch',
              el(
                'div.box-body',
                el('h3.h520pxSemibold.m-0', 'Exportation des données'),
                el('h4.Body14pxRegular', 'Sélectionnez le type de fichier dans lequel vous souhaitez exporter vos données.'),
                el(
                  'div.row',
                  el(
                    'div.col-md-12.d-flex.gap-2.toggle-button-export-container',
                    { style: 'margin-bottom: 25px;' },
                    format('csv', 'csv file.png', 'Format .csv', "Parfait pour l'importation dans des bases de données."),
                    format('xml', 'xml file.png', 'Format .xml', 'Recommandé pour les échanges de données entre systèmes.'),
                    format(
                      'pdf',
                      'pdf file.png',
                      'Format .pdf',
                      "Idéal pour l'impression ou le partage de rapports. Contenu non modifiable.",
                    ),
                  ),
                  el(
                    'div.row.m-0',
                    el(
                      'div.col-md-8',
                      el('label.Body14pxRegular', 'Sélectionnez les données à exporter :'),
                      el('div.d-flex.gap-2', donnees('0', 'Page actuelle'), donnees('1', 'Toutes les données')),
                    ),
                    e.ext === 'pdf' &&
                      el(
                        'div.col-md-4.orientation-section',
                        el('label.Body14pxRegular', 'Orientation'),
                        el(
                          'div.d-flex.gap-2',
                          el(
                            'label',
                            el('input', {
                              type: 'checkbox',
                              checked: e.paysage,
                              onchange: (ev: Event) => (e.paysage = (ev.target as HTMLInputElement).checked),
                            }),
                            ' Paysage',
                          ),
                        ),
                      ),
                  ),
                ),
              ),
              el(
                'div.box-footer.borderless',
                el('input.btn.btn-primary.pull-right', { type: 'submit', value: 'Télécharger le fichier', style: 'margin-left:8px' }),
                el('input.btn.btn-secondary.pull-right', { type: 'button', value: 'Annuler', onclick: () => this.fermer() }),
              ),
            ),
            this.boutonFermer(),
          ),
        ),
      ),
    );
  }

  private async exporter(ev: Event): Promise<void> {
    ev.preventDefault();
    const r = this.resultat;
    if (!r) return;
    const { ext, donnee, paysage } = this.exportChoisi;
    let lignes: Ligne[] = r.lignes;
    let total = r.total;
    if (donnee === '1') {
      try {
        lignes = await apj.tout(this.description.classe, this.parametresRecherche());
        total = lignes.length;
      } catch (e) {
        alerte(e);
        return;
      }
    }
    const cols = this.affichees();
    const types = this.types();
    const entetes = cols.map((c) => c.libelle);
    const valeurs = lignes.map((l) => cols.map((c) => afficher(l[c.nom], types[c.nom])));
    const champs: Record<string, string> = { ext, donnee: '0', titre: this.description.titre || 'export', nombreEncours: String(total) };
    const s = this.somme[0]?.[0];
    if (s) champs['recap'] = String(donnee === '1' ? lignes.reduce((a, l) => a + (Number(l[s]) || 0), 0) : (r.sommes[s] ?? 0));
    if (paysage) champs['landscape'] = '1';
    if (ext === 'csv') champs['csv'] = contenuCsv(entetes, valeurs);
    else if (ext === 'xml')
      champs['xml'] = contenuXml(
        cols.map((c) => c.nom),
        valeurs,
      );
    else champs['table'] = contenuTableau(entetes, valeurs);
    // formulaire cache poste a la servlet /download (le navigateur telecharge le fichier)
    const f = el(
      'form',
      { method: 'post', action: '/download', style: 'display: none;' },
      Object.entries(champs).map(([k, v]) => el('input', { type: 'hidden', name: k, value: v })),
    ) as HTMLFormElement;
    document.body.appendChild(f);
    f.submit();
    f.remove();
    this.fermer();
  }

  // ---- recapitulation, tableau et pagination ----

  private recapitulation(): Enfant {
    const r = this.resultat;
    if (!(this.choix.recap ?? true) || !r) return null;
    const entete = (t: string) => el('th.contenuetable', { align: 'center', valign: 'top', style: 'background-color:#ffffff' }, t);
    const cellule = (t: string) => el('td.contenuetable', { align: 'left' }, t);
    return [
      el(
        'div.col-md-12.nopadding',
        el(
          'div.box-solid.table-container.recap-table',
          el('div', el('h3.box-title.cardtitle.h520pxSemibold', { align: 'left' }, el('span', 'Récapitulation'))),
          el(
            'div.box-body.table-responsive.no-padding',
            el(
              'table.table.table-hover.table-striped',
              { style: 'margin-bottom:0;', width: '100%', border: '0', align: 'center', cellpadding: '3', cellspacing: '3' },
              el(
                'thead',
                el(
                  'tr.head',
                  entete(''),
                  entete('Nombre'),
                  this.somme.map(([, titre]) => entete(titre)),
                ),
              ),
              el(
                'tbody',
                el(
                  'tr',
                  { style: 'height:45px;' },
                  cellule('Total'),
                  cellule(nombre(r.total)),
                  this.somme.map(([champ]) => cellule(nombre(r.sommes[champ] ?? 0))),
                ),
              ),
            ),
          ),
        ),
      ),
      el('br'),
    ];
  }

  private resultats(): Enfant {
    const r = this.resultat;
    if (!r) return null;
    const vide = this.choix.vide ?? '';
    return [
      r.lignes.length === 0 && vide ? el('div.text-center', el('h4', vide)) : this.tableau(r),
      (this.choix.pagination ?? true) && this.pagination(r),
    ];
  }

  private tableau(r: Resultat): HTMLElement {
    const cols = this.affichees();
    const types = this.types();
    const largeur = Math.floor(100 / Math.max(1, cols.length)) + '%';
    const cellule = (l: Ligne, c: Colonne) => {
      const valeur = afficher(l[c.nom], types[c.nom]);
      const x = cible(c.lien, l, r.cle);
      return el('td.contenuetable', { width: largeur, align: 'left' }, x.page ? lien(x.page, x.params ?? {}, valeur) : valeur);
    };
    return el(
      'div.col-md-12.nopadding',
      el(
        'div.box.table-box',
        { class: this.etendu ? 'expand' : '' },
        el(
          'div.box-body.table-responsive.no-padding',
          el(
            'div.scroll-table-container',
            el(
              'table#table-apj.table.table-hover.table-striped',
              { style: 'margin-bottom:0;', width: '100%', border: '0', align: 'center', cellpadding: '3', cellspacing: '3' },
              el(
                'thead',
                el(
                  'tr.head',
                  cols.map((c) =>
                    el(
                      'th.contenuetable',
                      { width: largeur, align: 'center', valign: 'top' },
                      el(
                        'a',
                        {
                          href: '#',
                          onclick: (ev: Event) => {
                            ev.preventDefault();
                            this.trier(c.nom);
                          },
                        },
                        el('span', c.libelle),
                        el(
                          'i.material-symbols-rounded',
                          { style: 'font-size: 16px;color: var(--Text-primary);font-weight: 400;margin-left:var(--Bases-4-space-1,4px)' },
                          'expand_all',
                        ),
                      ),
                    ),
                  ),
                ),
              ),
              el(
                'tbody',
                r.lignes.map((l) =>
                  el(
                    'tr',
                    { style: 'height:45px;' },
                    cols.map((c) => cellule(l, c)),
                  ),
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }

  private pagination(r: Resultat): HTMLElement {
    const page = this.etat.page;
    const nbPages = this.nbPages();
    const aller = (p: number) => (ev: Event) => {
      ev.preventDefault();
      this.allerPage(p);
    };
    return el(
      'div.pagination-bas-page',
      el(
        'label.apj-npp-control',
        el('span.apj-npp-label', 'Résultats par page'),
        el(
          'select.apj-npp-select',
          {
            'aria-label': 'Nombre de résultats par page',
            onchange: (ev: Event) => this.appliquer({ npp: Number((ev.target as HTMLSelectElement).value) || 0, page: 1 }),
          },
          [0, 25, 50, 100, 200].map((n) => el('option', { value: String(n), selected: n === this.etat.npp }, n)),
        ),
      ),
      el('h3.Body12pxRegular.pagination-title.m-0', r.lignes.length + ' résultats sur ' + r.total),
      el(
        'nav',
        { 'aria-label': 'Page navigation' },
        el(
          'ul.pagination',
          el(
            'li',
            el(
              'span.page-link.btn.btn-secondary.btn-small',
              el('span.apj-page-state-label', 'Page: '),
              String(page),
              el('span.apj-page-state-separator', ' sur '),
              String(nbPages),
            ),
          ),
          el(
            'li.page-item',
            { class: page <= 1 ? 'disabled' : '' },
            el(
              'a.page-link.btn.btn-secondary.btn-small',
              { href: '#', onclick: aller(page - 1) },
              el('i.material-symbols-rounded', 'chevron_left'),
            ),
          ),
          el(
            'li.page-item',
            { class: page >= nbPages ? 'disabled' : '' },
            el(
              'a.page-link.btn.btn-secondary.btn-small',
              { href: '#', onclick: aller(page + 1) },
              el('i.material-symbols-rounded', 'chevron_right'),
            ),
          ),
          el(
            'li.apj-expand-page-item',
            el(
              'button.page-link.btn.btn-secondary.btn-small',
              {
                type: 'button',
                onclick: () => {
                  this.etendu = !this.etendu;
                  this.dessiner();
                },
              },
              el('i.expand-icon.material-symbols-rounded', this.etendu ? 'unfold_less' : 'unfold_more'),
            ),
          ),
        ),
      ),
    );
  }
}
