// Document imprimable d'une commune : devis, facture, avoir, bon de commande, bon de livraison ou de reception.
// Meme presentation que les actes (en-tete Faritra / Distrika / Kaominina et Republique) et meme impression : la classe
// .acte-document de assets/css/commune.css n'imprime que le document.

import { Enfant, Ligne, apj, ariary, el, nombre, somme } from '../../apj';
import { quantite } from './commun';

export interface DocumentImprime {
  /** FACTURE, BON DE COMMANDE... */
  titre: string;
  numero: string;
  id_commune: string;
  /** lignes sous le titre : [libelle, valeur] ; une valeur vide n'est pas imprimee */
  infos: [string, string | null | undefined][];
  /** client, fournisseur... : titre, puis nom et coordonnees */
  tiers?: { titre: string; lignes: (string | null | undefined)[] };
  lignes: Ligne[];
  /** faux : quantites seulement (bon de livraison, bon de reception) */
  prix?: boolean;
  /** totaux sous le tableau, a la place de HT / TVA / TTC */
  totaux?: [string, string][];
  /** phrase du montant : « Arrêtée la présente facture à la somme de » */
  arrete?: string;
  remarque?: string | null;
  /** titres des signatures, de gauche a droite */
  signatures: string[];
  /** texte en travers du document : BROUILLON, ANNULÉ */
  filigrane?: string | null;
}

/** Total HT, TVA et TTC d'un document (seulement le total quand il n'y a pas de TVA). */
export function totauxDocument(lignes: Ligne[]): [string, string][] {
  return somme(lignes, 'montant_tva') > 0
    ? [
        ['Total HT', ariary(somme(lignes, 'montant_ht'))],
        ['TVA', ariary(somme(lignes, 'montant_tva'))],
        ['Total TTC', ariary(somme(lignes, 'montant_ttc'))],
      ]
    : [['Total', ariary(somme(lignes, 'montant_ttc'))]];
}

/** Client d'un document : la personne du registre (nom, adresse actuelle, CIN, telephone). */
export async function clientImprime(id: string): Promise<{ titre: string; lignes: (string | null)[] }> {
  const { objet: p } = await apj.objet('personne.PersonneLib', id);
  return {
    titre: 'Client',
    lignes: [
      [p.nom, p.prenom].filter(Boolean).join(' '),
      p.adresse_logement && `${p.adresse_logement}, ${p.nom_fokontany} (${p.nom_commune})`,
      p.numero_cin && 'CIN ' + p.numero_cin,
      p.telephone,
    ],
  };
}

/** En-tete d'un document : administration a gauche, Republique a droite. */
function enteteCommune(commune: Ligne): HTMLElement {
  return el(
    'table',
    el(
      'tr',
      el(
        'td.admin',
        commune.region && ['Faritra ' + commune.region, el('br')],
        commune.district && ['Distrika ' + commune.district, el('br')],
        'Kaominina ' + commune.nom,
        [commune.adresse, commune.telephone && 'Tél. ' + commune.telephone]
          .filter(Boolean)
          .map((t) => [el('br'), el('span', { style: 'text-transform:none' }, t)]),
      ),
      el('td.rep', el('b', "REPOBLIKAN'I MADAGASIKARA"), el('br'), el('i', 'Fitiavana – Tanindrazana – Fandrosoana'), el('span.trait')),
    ),
  );
}

/** Bouton Imprimer, puis le document ; le filigrane signale un document non definitif. */
function cadreImpression(filigrane: string | null | undefined, ...contenu: Enfant[]): HTMLElement {
  const imprimer = (ev: Event) => {
    ev.preventDefault();
    window.print();
  };
  return el(
    'div.box-body',
    el(
      'p',
      el('a.btn.btn-primary', { href: '#', onclick: imprimer }, 'Imprimer'),
      filigrane && el('span.text-danger', ` Document non définitif, imprimé avec la mention « ${filigrane} ».`),
    ),
    el('div.acte-document', filigrane && el('div.filigrane', filigrane), ...contenu),
  );
}

const signatures = (titres: string[]) =>
  el(
    'table.pied',
    el(
      'tr',
      titres.map((s) => el('td.signature', s, el('div.place'))),
    ),
  );

/** Montant en toutes lettres : « deux cent mille ariary ». */
async function enLettres(montant: number): Promise<string> {
  return (await apj.appeler<{ valeur: string }>('commerce.Outils', 'montantEnLettres', { montant })).valeur + ' ariary';
}

/** Recu (entree d'argent) ou piece de caisse (sortie) d'un mouvement de caisse. */
export async function recuImprime(m: Ligne): Promise<HTMLElement> {
  const entree = m.sens === 'ENTREE';
  const [{ objet: commune }, lettres] = await Promise.all([apj.objet('commune.Commune', m.id_commune), enLettres(m.montant)]);
  return cadreImpression(
    m.etat === 0 ? 'ANNULÉ' : null,
    enteteCommune(commune),
    el('div.titre', el('div.fr', entree ? 'REÇU' : 'PIÈCE DE CAISSE'), el('div', 'N° ' + m.id)),
    el(
      'p',
      entree ? 'Reçu la somme de ' : 'Payé la somme de ',
      el('b', lettres),
      ` (${ariary(m.montant)}), le ${m.date_mouvement}, `,
      `${m.mode_lib.toLowerCase()}${m.reference ? ' n° ' + m.reference : ''}, ${m.nom_caisse}.`,
    ),
    el('p', 'Objet : ', el('b', m.libelle), '.'),
    signatures(entree ? ['Le payeur', 'Pour la commune'] : ['Le bénéficiaire', 'Pour la commune']),
  );
}

/** Onglet « Document (impression) » d'un document. */
export async function documentImprime(d: DocumentImprime): Promise<HTMLElement> {
  const avecPrix = d.prix ?? true;
  const total = somme(d.lignes, 'montant_ttc');
  const [{ objet: commune }, lettres] = await Promise.all([apj.objet('commune.Commune', d.id_commune), d.arrete ? enLettres(total) : null]);

  const infos = el(
    'table',
    el(
      'tr',
      el(
        'td',
        { style: 'width:50%' },
        d.infos.filter(([, v]) => v).map(([libelle, v]) => el('div', libelle + ' : ', el('b', v))),
      ),
      el('td', d.tiers && [el('u', d.tiers.titre), d.tiers.lignes.filter(Boolean).map((l, i) => el('div', i === 0 ? el('b', l) : l))]),
    ),
  );

  const titres = avecPrix ? ['Quantité', 'Prix unitaire', 'Remise', 'TVA', 'Montant TTC'] : ['Quantité'];
  const rangee = (l: Ligne): Enfant =>
    el(
      'tr',
      el('td', l.designation),
      el('td.droite', quantite(l)),
      avecPrix && [
        el('td.droite', ariary(l.prix_unitaire)),
        el('td.droite', l.remise > 0 ? nombre(l.remise) + ' %' : ''),
        el('td.droite', l.tva > 0 ? nombre(l.tva) + ' %' : ''),
        el('td.droite', ariary(l.montant_ttc)),
      ],
    );
  const totaux = d.totaux ?? totauxDocument(d.lignes);
  const articles = el(
    'table.articles',
    el(
      'thead',
      el(
        'tr',
        el('th', 'Désignation'),
        titres.map((t) => el('th.droite', t)),
      ),
    ),
    el('tbody', d.lignes.map(rangee)),
    avecPrix &&
      el(
        'tfoot',
        totaux.map(([libelle, valeur]) => el('tr', el('th.droite', { colspan: 5 }, libelle), el('th.droite', valeur))),
      ),
  );

  return cadreImpression(
    d.filigrane,
    enteteCommune(commune),
    el('div.titre', el('div.fr', d.titre), el('div', 'N° ' + d.numero)),
    infos,
    articles,
    lettres && el('p', d.arrete + ' ', el('b', lettres), ` (${ariary(total)}).`),
    d.remarque && el('p', 'Remarque : ' + d.remarque),
    signatures(d.signatures),
  );
}
