// Construction de l'affichage en TypeScript : une seule fonction, el(...), cree les elements du gabarit APJ.
//
//   el('h1', 'Liste des communes')
//   el('div.box-body', el('p', 'Bonjour'), el('b', nom))
//   el('a.btn.btn-primary.pull-right', { href: '#', onclick: () => valider() }, 'Valider')
//   el('input#nom.form-control', { type: 'text', name: 'nom', value: commune.nom })
//
// Le selecteur donne la balise, puis les classes (.classe) et l'identifiant (#id). L'objet facultatif qui suit donne
// les autres attributs et les evenements (onclick, onsubmit, oninput, onchange...). Les enfants sont des textes, des
// nombres, des elements ou des tableaux d'enfants ; null, undefined et false sont ignores, ce qui permet d'ecrire
// une condition directement : condition && el('p', '...').

/** Ce qu'on peut mettre dans un element. */
export type Enfant = Node | string | number | null | undefined | false | Enfant[];

/** Attributs et evenements d'un element : { href, style, name, onclick... }. */
export interface Attributs {
  [nom: string]: unknown;
}

/** Espace insecable (equivalent de &nbsp;). */
export const ESPACE_INSECABLE = String.fromCharCode(160);

const SVG = 'http://www.w3.org/2000/svg';
const BALISES_SVG = new Set(['svg', 'path']);
/** proprietes du champ (pas des attributs) : valeur saisie, case cochee, option choisie */
const PROPRIETES = new Set(['value', 'checked', 'selected']);

/** Cree un element : el(selecteur, attributs?, ...enfants). */
export function el(selecteur: string, ...reste: (Attributs | Enfant)[]): HTMLElement {
  const [balise, ...morceaux] = selecteur.split(/(?=[.#])/);
  const e = BALISES_SVG.has(balise) ? document.createElementNS(SVG, balise) : document.createElement(balise);
  const classes = morceaux.filter((m) => m.startsWith('.')).map((m) => m.slice(1));
  if (classes.length) e.setAttribute('class', classes.join(' '));
  const id = morceaux.find((m) => m.startsWith('#'));
  if (id) e.id = id.slice(1);
  let enfants = reste;
  if (estAttributs(reste[0])) {
    appliquer(e, reste[0]);
    enfants = reste.slice(1);
  }
  e.append(...noeuds(enfants as Enfant[]));
  return e as HTMLElement;
}

/** Remplace tout le contenu d'un element. */
export function remplir(e: Element, ...enfants: Enfant[]): void {
  e.replaceChildren(...noeuds(enfants));
}

/** Enfants -> noeuds du DOM (textes et elements), sans les valeurs vides. */
export function noeuds(enfants: Enfant[]): Node[] {
  const r: Node[] = [];
  for (const x of enfants) {
    if (x === null || x === undefined || x === false) continue;
    if (Array.isArray(x)) r.push(...noeuds(x));
    else if (x instanceof Node) r.push(x);
    else r.push(document.createTextNode(String(x)));
  }
  return r;
}

function estAttributs(x: unknown): x is Attributs {
  return typeof x === 'object' && x !== null && !Array.isArray(x) && !(x instanceof Node);
}

function appliquer(e: Element, attributs: Attributs): void {
  for (const [nom, v] of Object.entries(attributs)) {
    if (nom.startsWith('on') && typeof v === 'function') e.addEventListener(nom.slice(2), v as EventListener);
    else if (PROPRIETES.has(nom)) (e as unknown as Record<string, unknown>)[nom] = v ?? '';
    else if (nom === 'class') {
      const ajout = String(v ?? '').trim();
      if (ajout) e.setAttribute('class', ((e.getAttribute('class') ?? '') + ' ' + ajout).trim());
    } else if (v === true) e.setAttribute(nom, '');
    else if (v !== null && v !== undefined && v !== false) e.setAttribute(nom, String(v));
  }
}
