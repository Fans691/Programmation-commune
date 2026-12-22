// Budget de la commune : entrees d'argent calculees depuis les actes payes (vue RECETTE_ACTE).

import {
  Enfant,
  ESPACE_INSECABLE,
  Ligne,
  Option,
  ParamsPage,
  apj,
  apresAffichage,
  ariary,
  aujourdhui,
  cadre,
  el,
  enQuittant,
  lien,
  naviguer,
  options,
  titre,
} from '../../apj';
import { chargerScript } from '../../layout/feuilles';

const MOIS = ['Janv.', 'Févr.', 'Mars', 'Avr.', 'Mai', 'Juin', 'Juil.', 'Août', 'Sept.', 'Oct.', 'Nov.', 'Déc.'];
const PART = new Intl.NumberFormat('fr-FR', { maximumFractionDigits: 1 });

/** Reponse de /api/budget : actes payes de la periode (du plus recent au plus ancien), attente, listes des filtres. */
interface Budget {
  recettes: Ligne[];
  attente: { montant: number; nb: number };
  communes: Option[];
  fokontany: (Option & { nom: string })[];
  types: Option[];
}

/** Groupe d'entrees : libelles (mois, type, fokontany et commune), nombre d'actes, montant. */
interface Groupe {
  libelles: string[];
  nb: number;
  montant: number;
}

/** Tableau de repartition des entrees (par mois, par type d'acte, par fokontany). */
interface Repartition {
  /** titres des premieres colonnes */
  colonnes: string[];
  /** titre de la colonne du nombre d'actes */
  nb: string;
  lignes: Groupe[];
  /** total des entrees : colonne Part (% du total) si renseigne */
  total?: number;
  /** couleur et largeur de la barre de progression */
  barre: string;
  largeur: string;
  /** ligne affichee quand il n'y a rien */
  vide?: string;
}

/** Tableau de repartition : premieres colonnes, nombre d'actes, entrees, part du total, barre de progression. */
function repartition(r: Repartition, style?: string): HTMLElement {
  // montant le plus eleve : barre pleine
  const max = Math.max(0, ...r.lignes.map((g) => g.montant));
  const pourcent = (montant: number) => (max <= 0 ? 0 : Math.round((montant / max) * 100));
  const avecPart = r.total !== undefined;
  const part = (montant: number) => (!r.total || r.total <= 0 ? '' : PART.format((montant * 100) / r.total) + ' %');
  return el(
    'table.table.table-striped.table-bordered.table-condensed',
    { style },
    el(
      'thead',
      el(
        'tr',
        r.colonnes.map((c) => el('th', c)),
        el('th.text-right', r.nb),
        el('th.text-right', 'Entrées'),
        avecPart && el('th.text-right', 'Part'),
        el('th', { style: 'width: ' + r.largeur + ';' }),
      ),
    ),
    el(
      'tbody',
      r.lignes.map((g) =>
        el(
          'tr',
          g.libelles.map((v) => el('td', v)),
          el('td.text-right', g.nb),
          el('td.text-right', ariary(g.montant)),
          avecPart && el('td.text-right', part(g.montant)),
          el(
            'td',
            el(
              'div.progress.progress-xs',
              { style: 'margin:4px 0 0 0' },
              el('div.progress-bar', { class: r.barre, style: 'width: ' + pourcent(g.montant) + '%;' }),
            ),
          ),
        ),
      ),
      r.lignes.length === 0 && r.vide && el('tr', el('td', { colspan: r.colonnes.length + (avecPart ? 4 : 3) }, r.vide)),
    ),
  );
}

/** Chart.js du gabarit (/dist/js/chart.js, charge par la page). */
declare const Chart: any;

/**
 * acte/budget : entrees d'argent de la commune, calculees depuis les actes payes (vue RECETTE_ACTE) :
 * total, a encaisser, evolution par mois (graphique Chart.js), repartition par type et par fokontany, derniers actes.
 * Les filtres sont dans l'adresse de la page (comme le formulaire GET de la page JSP).
 */
export async function BudgetPage(p: ParamsPage): Promise<Enfant> {
  // parametre absent = valeur par defaut de la page (1er janvier de l'annee -> aujourd'hui) ; parametre vide = sans borne
  const debut = p['date_debut'] ?? '01/01/' + new Date().getFullYear();
  const fin = p['date_fin'] ?? aujourdhui();
  const commune = p['id_commune'] ?? '';
  const fokontany = p['id_fokontany'] ?? '';
  const type = p['id_type_acte'] ?? '';
  const [d] = await Promise.all([
    apj.get<Budget>('/api/budget', { date_debut: debut, date_fin: fin, id_commune: commune, id_fokontany: fokontany, id_type_acte: type }),
    chargerScript('/dist/js/chart.js'),
  ]);

  // actes payes, du plus recent au plus ancien
  const recettes = d.recettes;
  const total = montant(recettes);
  const moyenne = recettes.length === 0 ? 0 : Math.round(total / recettes.length);
  const parMois = mois(recettes, debut, fin);

  // filtres appliques, en clair : « du 01/01/2026 au 17/12/2026, commune, fokontany, type »
  const filtres = ['du ' + (debut === '' ? 'début' : debut) + ' au ' + (fin === '' ? "aujourd'hui" : fin)];
  if (commune !== '') filtres.push(d.communes.find((c) => c.valeur === commune)?.libelle ?? '');
  if (fokontany === 'HORS') filtres.push('hors fokontany');
  else if (fokontany !== '') filtres.push('fokontany ' + (d.fokontany.find((c) => c.valeur === fokontany)?.nom ?? ''));
  if (type !== '') filtres.push(d.types.find((c) => c.valeur === type)?.libelle ?? '');

  // bouton Filtrer : comme le formulaire GET de la page JSP, tous les champs dans l'adresse (un champ vide reste vide)
  const filtrer = (ev: Event) => {
    ev.preventDefault();
    const f = new FormData(ev.target as HTMLFormElement);
    const params: Record<string, string> = {};
    for (const n of ['date_debut', 'date_fin', 'id_commune', 'id_fokontany', 'id_type_acte']) params[n] = String(f.get(n) ?? '');
    naviguer('acte/budget', params);
  };

  // graphique des entrees par mois (meme configuration que la page JSP), cree une fois la page a l'ecran
  const graphique = el('canvas') as HTMLCanvasElement;
  if (parMois.lignes.length > 0) {
    apresAffichage(() => {
      if (typeof Chart === 'undefined') return;
      const chart = new Chart(graphique, {
        type: 'bar',
        data: {
          labels: parMois.lignes.map((m) => m.libelles[0]),
          datasets: [{ label: 'Entrées (Ar)', backgroundColor: '#3c8dbc', data: parMois.lignes.map((m) => Math.trunc(m.montant)) }],
        },
        options: {
          responsive: true,
          maintainAspectRatio: false,
          plugins: { legend: { display: false } },
          scales: { y: { beginAtZero: true } },
        },
      });
      enQuittant(() => chart.destroy());
    });
  }

  const choix = (largeur: string, libelle: string, nom: string, liste: Option[], valeur: string, vide: string) =>
    el(largeur, el('label', libelle), el('select.form-control', { name: nom }, options(liste, valeur, vide)));

  return [
    titre("Budget de la commune : entrées d'argent"),
    cadre(
      el(
        'form',
        { onsubmit: filtrer },
        el(
          'div.row.m-0',
          el('div.col-md-2', el('label', 'Du (JJ/MM/AAAA)'), el('input.form-control', { type: 'text', name: 'date_debut', value: debut })),
          el('div.col-md-2', el('label', 'Au'), el('input.form-control', { type: 'text', name: 'date_fin', value: fin })),
          choix('div.col-md-2', 'Commune', 'id_commune', d.communes, commune, 'Toutes'),
          choix(
            'div.col-md-3',
            'Fokontany',
            'id_fokontany',
            [...d.fokontany, { valeur: 'HORS', libelle: 'Hors fokontany' }],
            fokontany,
            'Tous',
          ),
          choix('div.col-md-2', "Type d'acte", 'id_type_acte', d.types, type, 'Tous'),
          el('div.col-md-1', el('label', ESPACE_INSECABLE), el('br'), el('button.btn.btn-primary', { type: 'submit' }, 'Filtrer')),
        ),
      ),
    ),
    cadre(
      el('h4', 'Total des entrées — ' + filtres.join(', ')),
      el(
        'table.table.table-striped.table-bordered.table-condensed',
        el(
          'thead',
          el(
            'tr',
            el('th', 'Total des entrées'),
            el('th', 'Actes payés'),
            el('th', 'Moyenne par acte'),
            el('th', 'À encaisser (actes non payés)'),
          ),
        ),
        el(
          'tbody',
          el(
            'tr',
            el('td', el('b', { style: 'font-size:18px' }, ariary(total))),
            el('td', recettes.length),
            el('td', ariary(moyenne)),
            el('td', `${ariary(d.attente.montant)} (${d.attente.nb} acte(s))`),
          ),
        ),
      ),
      el(
        'p.help-block',
        "Calculé depuis les actes payés, au prix appliqué le jour de l'acte (un changement de tarif ne modifie pas les entrées passées).",
      ),
    ),
    cadre(
      el('h4', 'Évolution par mois'),
      parMois.lignes.length > 0
        ? [el('div', { style: 'position:relative;height:260px' }, graphique), repartition(parMois, 'margin-top:12px')]
        : el('p', el('i', 'Aucune entrée sur la période')),
    ),
    cadre(
      el('h4', "Répartition par type d'acte"),
      repartition({
        colonnes: ["Type d'acte"],
        nb: 'Actes',
        lignes: grouper(recettes, (r) => [r.nom_type ?? '']),
        total,
        barre: 'progress-bar-primary',
        largeur: '30%',
        vide: 'Aucune entrée',
      }),
    ),
    cadre(
      el('h4', 'Répartition par fokontany'),
      repartition({
        colonnes: ['Fokontany', 'Commune'],
        nb: 'Actes',
        lignes: grouper(recettes, (r) => [r.nom_fokontany ?? '', r.nom_commune ?? '']),
        total,
        barre: 'progress-bar-yellow',
        largeur: '25%',
        vide: 'Aucune entrée',
      }),
      el(
        'p.help-block',
        "Fokontany de l'acte : celui du logement concerné (naissance : logement de la mère, mariage : foyer, déménagement : logement quitté...), fixé à la création de l'acte.",
      ),
    ),
    cadre(
      el('h4', 'Derniers actes payés'),
      el(
        'table.table.table-striped.table-bordered.table-condensed',
        el(
          'thead',
          el(
            'tr',
            ['N°', 'Date', "Type d'acte", 'Demandeur', 'Bénéficiaire'].map((t) => el('th', t)),
            el('th.text-right', 'Prix'),
          ),
        ),
        el(
          'tbody',
          recettes.length
            ? recettes
                .slice(0, 15)
                .map((r) =>
                  el(
                    'tr',
                    el('td', lien('acte/acte-fiche', { id: r.id }, r.numero_registre)),
                    el('td', r.date_acte),
                    el('td', r.nom_type),
                    el('td', r.nom_demandeur),
                    el('td', r.nom_titulaire),
                    el('td.text-right', ariary(r.montant)),
                  ),
                )
            : el('tr', el('td', { colspan: 6 }, 'Aucun acte payé')),
        ),
      ),
      boutonRegistre(),
    ),
  ];
}

/** Lien « Voir tout le registre des actes » (bouton). */
function boutonRegistre(): HTMLElement {
  const a = lien('acte/acte-liste', {}, 'Voir tout le registre des actes');
  a.className = 'btn btn-secondary';
  return a;
}

/** Mois de la periode (dates des filtres, sinon premiere et derniere recette ; 36 mois au plus). */
function mois(recettes: Ligne[], du: string, au: string): Repartition {
  let debut = moisDe(du);
  let fin = moisDe(au);
  if (!debut && recettes.length > 0) debut = moisDe(recettes[recettes.length - 1].date_acte);
  if (!fin && recettes.length > 0) fin = moisDe(recettes[0].date_acte);
  const lignes: Groupe[] = [];
  if (debut && fin) {
    let [a, m] = debut;
    while ((a < fin[0] || (a === fin[0] && m <= fin[1])) && lignes.length < 36) {
      const duMois = recettes.filter((x) => Number(x.annee) === a && Number(x.mois) === m);
      lignes.push({ libelles: [MOIS[m - 1] + ' ' + a], nb: duMois.length, montant: montant(duMois) });
      if (++m > 12) {
        m = 1;
        a++;
      }
    }
  }
  return { colonnes: ['Mois'], nb: 'Actes payés', lignes, barre: 'progress-bar-green', largeur: '35%' };
}

/** Somme des montants. */
function montant(recettes: Ligne[]): number {
  return recettes.reduce((s, r) => s + Number(r.montant ?? 0), 0);
}

/** Regroupe les recettes par libelles (type, ou fokontany et commune), du plus gros montant au plus petit. */
function grouper(recettes: Ligne[], libelles: (r: Ligne) => string[]): Groupe[] {
  const groupes = new Map<string, Groupe>();
  for (const r of recettes) {
    const l = libelles(r);
    const cle = l.join('|');
    let g = groupes.get(cle);
    if (!g) {
      g = { libelles: l, nb: 0, montant: 0 };
      groupes.set(cle, g);
    }
    g.nb++;
    g.montant += Number(r.montant ?? 0);
  }
  return [...groupes.values()].sort((a, b) => b.montant - a.montant);
}

/** [annee, mois] d'une date JJ/MM/AAAA, null si la date est vide ou invalide */
function moisDe(d: string | null | undefined): [number, number] | null {
  const m = /^(\d{1,2})\/(\d{1,2})\/(\d{4})$/.exec((d ?? '').trim());
  if (!m) return null;
  const mois = Number(m[2]);
  return mois >= 1 && mois <= 12 ? [Number(m[3]), mois] : null;
}
