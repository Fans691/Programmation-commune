// Budget de la commune : entrees d'argent calculees depuis les actes payes (vue RECETTE_ACTE).

import {
  Enfant,
  ESPACE_INSECABLE,
  Ligne,
  Option,
  ParamsPage,
  apj,
  ariary,
  aujourdhui,
  cadre,
  el,
  graphiqueMois,
  grouper,
  lien,
  naviguer,
  options,
  parMois,
  repartition,
  somme,
  titre,
} from '../../apj';

/** Reponse de /api/budget : actes payes de la periode (du plus recent au plus ancien), attente, listes des filtres. */
interface Budget {
  recettes: Ligne[];
  attente: { montant: number; nb: number };
  communes: Option[];
  fokontany: (Option & { nom: string })[];
  types: Option[];
}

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
  const d = await apj.get<Budget>('/api/budget', {
    date_debut: debut,
    date_fin: fin,
    id_commune: commune,
    id_fokontany: fokontany,
    id_type_acte: type,
  });

  // actes payes, du plus recent au plus ancien
  const recettes = d.recettes;
  const total = somme(recettes, 'montant');
  const moyenne = recettes.length === 0 ? 0 : Math.round(total / recettes.length);
  const mois = recettes.length > 0 || (debut !== '' && fin !== '') ? parMois(recettes, 'date_acte', 'montant', debut, fin) : [];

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
        "Calculé depuis les actes payés, au prix appliqué le jour de l'acte (un changement de tarif ne modifie pas les entrées passées). ",
        'Avec les ventes et les achats : ',
        lien('tresorerie/budget', {}, 'recettes et dépenses de la commune'),
        '.',
      ),
    ),
    cadre(
      el('h4', 'Évolution par mois'),
      mois.length > 0
        ? [
            await graphiqueMois([{ titre: 'Entrées (Ar)', couleur: '#3c8dbc', mois }]),
            repartition(
              { colonnes: ['Mois'], nb: 'Actes payés', lignes: mois, barre: 'progress-bar-green', largeur: '35%' },
              'margin-top:12px',
            ),
          ]
        : el('p', el('i', 'Aucune entrée sur la période')),
    ),
    cadre(
      el('h4', "Répartition par type d'acte"),
      repartition({
        colonnes: ["Type d'acte"],
        nb: 'Actes',
        lignes: grouper(recettes, (r) => [r.nom_type ?? ''], 'montant'),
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
        lignes: grouper(recettes, (r) => [r.nom_fokontany ?? '', r.nom_commune ?? ''], 'montant'),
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
