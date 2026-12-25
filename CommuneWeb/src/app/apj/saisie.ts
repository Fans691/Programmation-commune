// Formulaires : equivalent de affichage.PageInsert (champs) et de pages/apresTarif.jsp (enregistrement).

import { alerte, apj } from './api';
import { depuisIso, texte, versIso } from './format';
import { el, remplir } from './html';
import { naviguer } from './routeur';
import { Champ, ChampRendu, ChampSaisie, Option, PageSaisie, Params } from './types';

/** Valeurs d'un formulaire : nom du champ -> valeur (dates au format JJ/MM/AAAA du framework). */
export type Valeurs = Record<string, string>;

/** Valeur d'un champ en texte pour le formulaire. */
export function enTexte(v: unknown): string {
  return v === null || v === undefined ? '' : String(v);
}

/** Valeur par defaut d'un champ decrit (fonction appelee a l'ouverture du formulaire, ex. aujourdhui) ; undefined si aucune. */
export function valeurDefaut(c: ChampSaisie): string | undefined {
  return typeof c.defaut === 'function' ? c.defaut() : c.defaut;
}

/**
 * Listes sans choix vide : le navigateur affiche le premier choix, c'est donc aussi la valeur du champ tant qu'on n'en
 * choisit pas un autre (sinon « Choisissez la commune » alors qu'une commune est affichee).
 */
export function choisirPremiers(rendus: ChampRendu[], valeurs: Valeurs): void {
  for (const c of rendus) if (c.saisie === 'liste' && !c.estVide && !valeurs[c.nom]) valeurs[c.nom] = c.options[0]?.valeur ?? '';
}

/**
 * Champs d'un formulaire (rendu des champs de PageInsert) : libelle et zone de saisie, liste deroulante ou date.
 * Chaque saisie met a jour l'objet valeurs. A placer dans un el('div.input-container', ...).
 */
export function champs(rendus: ChampRendu[], valeurs: Valeurs): HTMLElement[] {
  return rendus.map((c) =>
    el('div.form-input', el('label.input-label', { for: c.nom }, c.libelle), el('span.d-flex.gap-2', zone(c, valeurs))),
  );
}

/** Zone de saisie d'un champ. */
function zone(c: ChampRendu, valeurs: Valeurs): HTMLElement {
  const maj = (ev: Event) => (valeurs[c.nom] = (ev.target as HTMLInputElement).value);
  switch (c.saisie) {
    case 'liste': {
      const valeur = valeurs[c.nom] ?? '';
      // valeur enregistree qui n'est plus proposee (client devenu inactif...) : elle reste affichee et gardee
      const absente = valeur !== '' && !c.options.some((o) => o.valeur === valeur);
      return el(
        'select.form-control',
        { id: c.nom, name: c.nom, onchange: maj },
        c.estVide && el('option', { value: '', selected: !valeur }, c.libelleVide),
        absente && el('option', { value: valeur, selected: true }, valeur + ' (valeur actuelle)'),
        c.options.map((o) => el('option', { value: o.valeur, selected: o.valeur === valeur }, o.libelle)),
      );
    }
    case 'date':
      return el('input.form-control', {
        type: 'date',
        id: c.nom,
        name: c.nom,
        value: versIso(valeurs[c.nom]),
        oninput: (ev: Event) => (valeurs[c.nom] = depuisIso((ev.target as HTMLInputElement).value)),
      });
    case 'zone':
      return el('textarea.form-control', { id: c.nom, name: c.nom, rows: 3, value: valeurs[c.nom] ?? '', oninput: maj });
    default:
      return el('input.form-control', { type: 'text', id: c.nom, name: c.nom, value: valeurs[c.nom] ?? '', oninput: maj });
  }
}

/**
 * Prepare les champs a afficher (comme PageInsert : champs decrits dans l'ordre donne, puis les autres champs de la
 * classe sauf la cle et les champs caches) et charge les listes deroulantes.
 */
export async function preparerChamps(
  champs: Champ[],
  decrits: Record<string, string | ChampSaisie>,
  caches: string[],
  cle: string,
): Promise<ChampRendu[]> {
  const parNom = new Map(champs.map((c) => [c.nom.toLowerCase(), c]));
  const masques = new Set([cle.toLowerCase(), ...caches.map((c) => c.toLowerCase())]);
  const ordre: [string, ChampSaisie][] = [];
  for (const [nom, c] of Object.entries(decrits)) {
    if (!masques.has(nom.toLowerCase()) && parNom.has(nom.toLowerCase())) ordre.push([nom, typeof c === 'string' ? { libelle: c } : c]);
  }
  const vus = new Set(ordre.map(([nom]) => nom.toLowerCase()));
  for (const c of champs) if (!masques.has(c.nom.toLowerCase()) && !vus.has(c.nom.toLowerCase())) ordre.push([c.nom, {}]);
  return Promise.all(
    ordre.map(async ([nom, c]) => {
      const champ = parNom.get(nom.toLowerCase())!;
      let options: Option[] = [];
      if (typeof c.options === 'string') options = await apj.get<Option[]>(c.options);
      else if (c.options) options = c.options;
      if (c.liste) options = await apj.liste(c.liste.classe, c.liste.libelle, c.liste.criteres ?? {}, c.liste.valeur);
      const saisie =
        c.saisie ?? (c.liste || c.options ? 'liste' : champ.type === 'date' ? 'date' : champ.type === 'nombre' ? 'nombre' : 'texte');
      return {
        nom: champ.nom,
        libelle: texte(c.libelle ?? nom),
        saisie,
        options: options.map((o) => ({ valeur: o.valeur, libelle: texte(o.libelle) })),
        estVide: !!c.estVide,
        libelleVide: c.libelleVide ?? '',
      } as ChampRendu;
    }),
  );
}

/**
 * Formulaire de saisie et de modification decrit par pageSaisie(...) : equivalent de PageInsert + apresTarif.jsp.
 * Creation : /api/crud acte=insert ; modification (id renseigne) : acte=update avec tous les champs de la classe
 * (les champs caches gardent leur valeur). Creation : les defauts (parametres de la page) qui portent le nom d'un
 * champ le preremplissent. Apres l'enregistrement : fiche retour avec l'id enregistre, ou page apres.
 */
export async function formulaire(d: PageSaisie, id?: string, defauts: Params = {}): Promise<HTMLElement> {
  const s = await apj.champs(d.classe);
  const initiales: Valeurs = {};
  if (id) {
    const f = await apj.objet(d.classe, id);
    for (const c of s.champs) initiales[c.nom] = enTexte(f.objet[c.nom]);
  } else {
    for (const c of s.champs) initiales[c.nom] = enTexte(c.defaut);
    for (const [nom, c] of Object.entries(d.champs)) {
      const defaut = typeof c === 'string' ? undefined : valeurDefaut(c);
      if (defaut !== undefined) initiales[nom] = defaut;
    }
    for (const c of s.champs) {
      const x = defauts[c.nom];
      if (x !== undefined && x !== null && x !== '') initiales[c.nom] = String(x);
    }
  }
  const rendus = await preparerChamps(s.champs, d.champs, d.caches ?? [], s.cle);
  if (!id) choisirPremiers(rendus, initiales);
  let valeurs: Valeurs = { ...initiales };
  const zoneChamps = el('div.input-container', champs(rendus, valeurs));

  const reinitialiser = () => {
    valeurs = { ...initiales };
    remplir(zoneChamps, champs(rendus, valeurs));
  };

  const bouton = el('button.btn.btn-primary.pull-right', { type: 'submit', style: 'margin-right: 0;' }, 'Enregistrer') as HTMLButtonElement;
  const enregistrer = async (ev: Event) => {
    ev.preventDefault();
    const p: Params = { nomtable: d.nomtable || undefined };
    for (const c of s.champs) p[c.nom] = valeurs[c.nom] ?? '';
    // un seul envoi a la fois : un double clic n'enregistre pas deux fois
    bouton.disabled = true;
    try {
      const r = await apj.crud(id ? 'update' : 'insert', d.classe, p);
      if (d.retour) naviguer(d.retour, { id: r.id });
      else if (typeof d.apres === 'string') naviguer(d.apres);
      else if (d.apres) naviguer(d.apres.page, d.apres.params);
    } catch (e) {
      alerte(e);
    } finally {
      bouton.disabled = false;
    }
  };

  return el(
    'form',
    { name: d.nomtable, onsubmit: enregistrer },
    el(
      'div.col-md-12.cardradius',
      zoneChamps,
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

/** Formulaire qui n'enregistre pas une classe mais lance une action : formulaireAction({ champs, libelle, action }). */
export interface FormulaireAction {
  /** champs, comme pageSaisie : liste(...), choix(...), { libelle, saisie: 'date', defaut } */
  champs: Record<string, string | ChampSaisie>;
  /** libelle du bouton */
  libelle: string;
  /** recoit les valeurs saisies : (v) => apj.executer('caisse.MouvementCaisse', 'virer', v) */
  action: (valeurs: Valeurs) => Promise<unknown>;
  /** page ouverte quand l'action a reussi */
  apres: { page: string; params?: Params };
}

/**
 * Formulaire libre : ses champs ne sont pas ceux d'une classe, ils sont envoyes a une methode metier.
 *   await formulaireAction({
 *     champs: { montant: 'Montant (Ar)', date_mouvement: { libelle: 'Date', saisie: 'date', defaut: aujourdhui } },
 *     libelle: 'Virer', action: (v) => apj.executer('caisse.MouvementCaisse', 'virer', v), apres: { page: 'tresorerie/journal' },
 *   })
 */
export async function formulaireAction(f: FormulaireAction): Promise<HTMLElement> {
  const structure: Champ[] = Object.entries(f.champs).map(([nom, c]) => ({
    nom,
    type: typeof c !== 'string' && c.saisie === 'date' ? 'date' : typeof c !== 'string' && c.saisie === 'nombre' ? 'nombre' : 'texte',
  }));
  const rendus = await preparerChamps(structure, f.champs, [], '');
  const valeurs: Valeurs = {};
  for (const [nom, c] of Object.entries(f.champs)) valeurs[nom] = (typeof c === 'string' ? undefined : valeurDefaut(c)) ?? '';
  choisirPremiers(rendus, valeurs);
  const bouton = el('button.btn.btn-primary.pull-right', { type: 'submit', style: 'margin-right: 0;' }, f.libelle) as HTMLButtonElement;
  const envoyer = async (ev: Event) => {
    ev.preventDefault();
    bouton.disabled = true;
    try {
      await f.action(valeurs);
      naviguer(f.apres.page, f.apres.params);
    } catch (e) {
      alerte(e);
    } finally {
      bouton.disabled = false;
    }
  };
  return el(
    'form',
    { onsubmit: envoyer },
    el(
      'div.col-md-12.cardradius',
      el('div.input-container', champs(rendus, valeurs)),
      el('div.box-footer.borderless.nopadding', { style: 'margin-top: 1rem;' }, bouton),
    ),
  );
}
