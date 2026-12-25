// Document a lignes (facture, bon de commande, reception...) : equivalent de affichage.PageInsertMultiple et de
// pages/apresMultiple.jsp. Un en-tete, puis un tableau dont chaque ligne est un objet de la classe fille.

import { alerte, apj } from './api';
import { texte, versNombre } from './format';
import { Enfant, el, remplir } from './html';
import { naviguer } from './routeur';
import { Valeurs, champs, choisirPremiers, enTexte, preparerChamps, valeurDefaut } from './saisie';
import { Champ, ChampLigne, Ligne, Option, PageSaisieLignes, Params, SaisieLignes } from './types';

/** Colonne du tableau, prete a afficher : les listes sont chargees. */
interface Colonne extends ChampLigne {
  nom: string;
  libelle: string;
  options?: Option[];
  /** objets de la liste, pour recopier leurs colonnes dans la ligne */
  objets?: Map<string, Ligne>;
}

/** Charge les listes des colonnes (affichage.Liste) ; avec recopier, les objets complets sont lus. */
async function preparerColonnes(d: SaisieLignes): Promise<Colonne[]> {
  return Promise.all(
    Object.entries(d.champs).map(async ([nom, c]): Promise<Colonne> => {
      if (typeof c === 'string') return { nom, libelle: c };
      const colonne = { ...c, nom, libelle: c.libelle ?? nom } as Colonne;
      if (!c.liste) return colonne;
      const { classe, libelle, valeur = 'id', criteres = {} } = c.liste;
      if (c.recopier) {
        const lus = await apj.tout(classe, { ...criteres, ordre: libelle });
        colonne.options = lus.map((o) => ({ valeur: String(o[valeur]), libelle: texte(String(o[libelle] ?? '')) }));
        colonne.objets = new Map(lus.map((o) => [String(o[valeur]), o]));
      } else {
        colonne.options = (await apj.liste(classe, libelle, criteres, valeur)).map((o) => ({ ...o, libelle: texte(o.libelle) }));
      }
      return colonne;
    }),
  );
}

/** Tableau de saisie des lignes : ajoute, retire, recopie l'objet choisi, recalcule montants et totaux a chaque saisie. */
class TableauLignes {
  readonly element: HTMLElement;
  private readonly corps = el('tbody');
  private readonly pied = el('tfoot');
  private lignes: Ligne[];
  /** cellules calculees de l'affichage en cours */
  private calculees: { cellule: HTMLElement; valeur: () => string }[] = [];

  constructor(
    private readonly d: SaisieLignes,
    private readonly colonnes: Colonne[],
    lignes: Ligne[],
    private readonly entete: () => Ligne,
  ) {
    this.lignes = lignes.map((l) => ({ ...l }));
    this.completer();
    this.element = el(
      'div.table-responsive',
      el(
        'table.table.table-striped.table-bordered.table-condensed.saisie-lignes',
        { onkeydown: (ev: KeyboardEvent) => this.entree(ev) },
        el(
          'thead',
          el(
            'tr',
            colonnes.map((c) => el('th', { style: c.largeur && 'width: ' + c.largeur }, c.libelle)),
            Object.values(d.calculs ?? {}).map(([libelle]) => el('th.text-right', libelle)),
            el('th', { style: 'width: 40px' }),
          ),
        ),
        this.corps,
        this.pied,
      ),
    );
    this.dessiner();
  }

  /** Entree passe au champ suivant du tableau au lieu d'envoyer le formulaire. */
  private entree(ev: KeyboardEvent): void {
    if (ev.key !== 'Enter' || !(ev.target instanceof HTMLInputElement)) return;
    ev.preventDefault();
    const saisies = [...this.corps.querySelectorAll<HTMLElement>('input, select')];
    saisies[saisies.indexOf(ev.target) + 1]?.focus();
  }

  /** Lignes a enregistrer : celles dont le champ requis est rempli. */
  remplies(): Ligne[] {
    const requis = this.d.requis ?? this.colonnes[0].nom;
    return this.lignes.filter((l) => !['', '0'].includes(enTexte(l[requis]).trim()));
  }

  /** il y a toujours une ligne vide a la fin, sauf quand les lignes viennent d'un autre document */
  private completer(): void {
    const derniere = this.lignes[this.lignes.length - 1];
    if (this.d.fixes || (derniere && this.vide(derniere))) return;
    const neuve: Ligne = {};
    for (const c of this.colonnes) neuve[c.nom] = valeurDefaut(c) ?? '';
    this.lignes.push(neuve);
  }

  private vide(l: Ligne): boolean {
    return enTexte(l[this.colonnes[0].nom]) === '';
  }

  private dessiner(): void {
    this.calculees = [];
    remplir(
      this.corps,
      this.lignes.map((l) => this.rangee(l)),
    );
    if (this.lignes.length === 0) {
      remplir(this.corps, el('tr', el('td', { colspan: this.largeur() }, 'Aucune ligne')));
    }
    this.recalculer();
  }

  private largeur(): number {
    return this.colonnes.length + Object.keys(this.d.calculs ?? {}).length + 1;
  }

  /** Montants des lignes et totaux : appele a chaque saisie (lignes et en-tete). */
  recalculer(): void {
    for (const c of this.calculees) remplir(c.cellule, c.valeur());
    const totaux = this.d.totaux?.(this.remplies(), this.entete()) ?? [];
    remplir(
      this.pied,
      totaux.map(([libelle, valeur]) =>
        el('tr', el('th.text-right', { colspan: this.largeur() - 2 }, libelle), el('th.text-right', valeur), el('th')),
      ),
    );
  }

  private rangee(ligne: Ligne): HTMLElement {
    const calculs = Object.values(this.d.calculs ?? {}).map(([, valeur]) => {
      const cellule = el('td.text-right', { style: 'white-space: nowrap' });
      this.calculees.push({ cellule, valeur: () => (this.vide(ligne) && !this.d.fixes ? '' : valeur(ligne, this.entete())) });
      return cellule;
    });
    const retirer = () => {
      this.lignes = this.lignes.filter((l) => l !== ligne);
      this.completer();
      this.dessiner();
    };
    return el(
      'tr',
      this.colonnes.map((c) => el('td', this.cellule(c, ligne))),
      calculs,
      el(
        'td.text-center',
        (this.d.fixes || !this.vide(ligne)) &&
          el(
            'button.btn.btn-default.btn-sm',
            { type: 'button', title: 'Retirer la ligne', onclick: retirer },
            el('i.material-symbols-rounded', 'close'),
          ),
      ),
    );
  }

  private cellule(c: Colonne, ligne: Ligne): Enfant {
    const valeur = enTexte(ligne[c.nom]);
    if (c.saisie === 'affiche') return texte(valeur);
    if (c.fige?.(ligne)) return c.options?.find((o) => o.valeur === valeur)?.libelle ?? texte(valeur);
    const saisir = (ev: Event) => {
      ligne[c.nom] = (ev.target as HTMLInputElement).value;
      this.recalculer();
    };
    if (!c.options) {
      return el('input.form-control', { type: 'text', 'aria-label': c.libelle, name: c.nom, value: valeur, oninput: saisir });
    }
    const choisir = (ev: Event) => {
      const choisi = (ev.target as HTMLSelectElement).value;
      ligne[c.nom] = choisi;
      const objet = c.objets?.get(choisi);
      if (objet) for (const [champ, colonne] of Object.entries(c.recopier ?? {})) ligne[champ] = enTexte(objet[colonne]);
      const rang = this.lignes.indexOf(ligne);
      this.completer();
      this.dessiner();
      // le tableau est redessine : la liste qui vient d'etre utilisee garde le clavier
      (this.corps.children[rang]?.querySelector('select[name="' + c.nom + '"]') as HTMLElement | null)?.focus();
    };
    return el(
      'select.form-control',
      { 'aria-label': c.libelle, name: c.nom, onchange: choisir },
      el('option', { value: '', selected: valeur === '' }, ''),
      c.options.map((o) => el('option', { value: o.valeur, selected: o.valeur === valeur }, o.libelle)),
    );
  }
}

/**
 * Formulaire d'un document a lignes decrit par pageSaisieLignes(...). Creation : valeurs de depart (d.depart), puis
 * parametres de l'adresse qui portent le nom d'un champ ; modification : document id et ses lignes.
 */
export async function formulaireLignes(d: PageSaisieLignes, id: string | undefined, params: Record<string, string>): Promise<HTMLElement> {
  const [document, fille, colonnes, depart] = await Promise.all([
    apj.champs(d.classe),
    apj.champs(d.lignes.classe),
    preparerColonnes(d.lignes),
    id ? null : (d.depart?.(params) ?? null),
  ]);

  // en-tete et lignes de depart
  const initiales: Valeurs = {};
  let lignes: Ligne[] = [];
  if (id) {
    const [f, lues] = await Promise.all([
      apj.objet(d.classe, id),
      apj.tout(d.lignes.lecture ?? d.lignes.classe, { ['eq_' + d.lignes.liaison]: id, ordre: 'id' }),
    ]);
    for (const c of document.champs) initiales[c.nom] = enTexte(f.objet[c.nom]);
    lignes = lues;
  } else {
    for (const c of document.champs) initiales[c.nom] = enTexte(c.defaut);
    for (const [nom, c] of Object.entries(d.champs)) {
      const defaut = typeof c === 'string' ? undefined : valeurDefaut(c);
      if (defaut !== undefined) initiales[nom] = defaut;
    }
    for (const c of document.champs) if (params[c.nom]) initiales[c.nom] = params[c.nom];
    for (const [nom, v] of Object.entries(depart?.entete ?? {})) initiales[nom] = enTexte(v);
    lignes = depart?.lignes ?? [];
  }

  // les champs de l'en-tete qui ne sont pas decrits sont caches : ils gardent leur valeur
  const decrits = new Set(Object.keys(d.champs).map((n) => n.toLowerCase()));
  const caches = [...(d.caches ?? []), ...document.champs.map((c) => c.nom).filter((n) => !decrits.has(n.toLowerCase()))];
  const rendus = await preparerChamps(document.champs, d.champs, caches, document.cle);
  if (!id) choisirPremiers(rendus, initiales);

  let valeurs: Valeurs = { ...initiales };
  const zoneEntete = el(
    'div.input-container',
    { oninput: () => tableau.recalculer(), onchange: () => tableau.recalculer() },
    champs(rendus, valeurs),
  );
  const zoneLignes = el('div');
  let tableau = new TableauLignes(d.lignes, colonnes, lignes, () => valeurs);
  remplir(zoneLignes, tableau.element);

  const reinitialiser = () => {
    valeurs = { ...initiales };
    remplir(zoneEntete, champs(rendus, valeurs));
    tableau = new TableauLignes(d.lignes, colonnes, lignes, () => valeurs);
    remplir(zoneLignes, tableau.element);
  };

  const bouton = el('button.btn.btn-primary.pull-right', { type: 'submit', style: 'margin-right: 0;' }, 'Enregistrer') as HTMLButtonElement;
  const enregistrer = async (ev: Event) => {
    ev.preventDefault();
    if (d.question && !confirm(d.question)) return;
    // un seul envoi a la fois : un double clic ne cree pas deux documents
    bouton.disabled = true;
    try {
      const entete = extraire(valeurs, document.champs, id ? '' : document.cle);
      const r = await apj.multiple(
        id ? 'update' : 'insert',
        d.classe,
        entete,
        tableau.remplies().map((l) => extraire(l, fille.champs, '')),
      );
      naviguer(d.retour, { id: r.id });
    } catch (e) {
      alerte(e);
    } finally {
      bouton.disabled = false;
    }
  };

  return el(
    'form',
    { onsubmit: enregistrer },
    el(
      'div.col-md-12.cardradius',
      zoneEntete,
      d.lignes.titre && el('h4', { style: 'margin-top: 1.5rem;' }, d.lignes.titre),
      zoneLignes,
      el(
        'div.box-footer.borderless.nopadding',
        { style: 'margin-top: 1rem;' },
        bouton,
        el(
          'button.btn.btn-secondary.pull-right',
          { type: 'button', style: 'margin-right: 15px;', onclick: reinitialiser },
          'Réinitialiser',
        ),
      ),
    ),
  );
}

/** Champs de la classe presents dans l'objet (sans la cle a la creation) : ce qui est envoye au serveur. */
function extraire(objet: Ligne, champsClasse: Champ[], sauf: string): Params {
  const p: Params = {};
  for (const c of champsClasse) {
    if (c.nom === sauf || objet[c.nom] === undefined || objet[c.nom] === null) continue;
    // nombre saisi « 1 500,5 » -> 1500.5
    p[c.nom] = c.type === 'nombre' && enTexte(objet[c.nom]).trim() !== '' ? versNombre(objet[c.nom]) : enTexte(objet[c.nom]);
  }
  return p;
}
