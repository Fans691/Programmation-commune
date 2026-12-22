// Actes : choix du type, registre des actes et formulaire de creation d'un acte.

import {
  Champ,
  ChampRendu,
  Enfant,
  Ligne,
  Option,
  Params,
  ParamsPage,
  Structure,
  Valeurs,
  alerte,
  apj,
  ariary,
  aujourdhui,
  bouton,
  cadre,
  champs,
  el,
  enTexte,
  intervalle,
  lien,
  naviguer,
  pageListe,
  remplir,
  texte,
  titre,
} from '../../apj';

/** acte/acte-choix : choix du type d'acte a creer (types actifs ; une seule ligne Demenagement interne / externe). */
export async function ActeChoix(p: ParamsPage): Promise<Enfant> {
  const types = await apj.get<Ligne[]>('/api/acte/types');
  // titulaire choisi depuis sa fiche (bouton « Nouvel acte »)
  const params = (t: Ligne) => ({ id_type_acte: t.id, id_titulaire: p['id_titulaire'] || undefined });
  const demenagements = types.filter((t) => t.demenagement);
  const ligne = (nom: string, description: string, requis: string, prix: string, t: Ligne) =>
    el(
      'tr',
      el('td', lien('acte/acte-saisie', params(t), el('b', nom))),
      el('td', description),
      el('td', requis),
      el('td.text-right', { style: 'white-space:nowrap' }, prix),
      el('td', boutonCreer(params(t))),
    );
  const lignes: HTMLElement[] = [];
  for (const t of types) {
    if (!t.demenagement) lignes.push(ligne(t.nom, t.description ?? '', t.nom_type_requis ?? '', ariary(t.prix), t));
    else if (t === demenagements[0]) {
      // une seule ligne : le type (interne / externe) est determine d'apres le logement d'arrivee
      lignes.push(
        ligne(
          'Déménagement',
          "Interne (même commune) ou externe (autre commune ou hors registre) : déterminé automatiquement d'après le logement d'arrivée",
          '',
          demenagements.map((d) => ariary(d.prix)).join(' / '),
          t,
        ),
      );
    }
  }
  return [
    titre('Nouvel acte : choisissez le type'),
    cadre(
      el(
        'table.table.table-striped.table-bordered.table-condensed',
        el(
          'thead',
          el('tr', el('th', "Type d'acte"), el('th', 'Description'), el('th', 'Requiert'), el('th.text-right', 'Prix'), el('th')),
        ),
        el('tbody', lignes),
      ),
    ),
  ];
}

/** Bouton « Creer » d'une ligne du choix. */
function boutonCreer(params: Params): HTMLElement {
  const a = lien('acte/acte-saisie', params, 'Créer');
  a.className = 'btn btn-primary btn-sm';
  return a;
}

/** acte/acte-liste : registre des actes (vue ACTE_CIVIL_LIB), total des montants. */
export const ActeListe = pageListe({
  titre: 'Registre des actes',
  classe: 'acte.ActeCivilLib',
  criteres: {
    date_acte: intervalle('Date du', 'au'),
    nom_type: "Type d'acte",
    nom_titulaire: 'Titulaire',
    nom_demandeur: 'Demandeur',
    nom_commune: 'Commune',
    etat_lib: 'État',
    numero_registre: 'N° (ex. 3/2026)',
  },
  colonnes: {
    numero_registre: 'N°',
    nom_type: 'Type',
    nom_titulaire: 'Titulaire',
    nom_commune: 'Commune',
    date_acte: 'Date',
    montant: 'Montant (Ar)',
    etat_lib: 'État',
  },
  liens: { numero_registre: 'acte/acte-fiche' },
  somme: ['montant'],
  boutons: [bouton('Nouvel acte', 'acte/acte-choix')],
});

interface Prix {
  nom: string;
  prix: number;
}

/** Reponse de /api/acte/formulaire : type d'acte, champs de l'acte, du detail et de la personne creee, listes. */
interface FormulaireActe {
  type: { id: string; code: string; nom: string; prix: number; description: string };
  creePersonne: boolean;
  demenagement: boolean;
  interne?: Prix;
  externe?: Prix;
  acte: Structure;
  detail?: Structure & { classe: string };
  personne?: Structure & { visibles: string[] };
  listes: Record<string, (Option | string)[]>;
}

/** Partie du formulaire : titre, champs affiches, valeurs, noms envoyes. */
interface Section {
  titre: string;
  champs: ChampRendu[];
  valeurs: Valeurs;
  noms: string[];
}

const LIBELLES_DETAIL: Record<string, string> = {
  date_naissance: 'Date de naissance',
  heure_naissance: 'Heure (HH:MM)',
  lieu_naissance: 'Lieu de naissance',
  id_pere: 'Père (facultatif)',
  id_mere: 'Mère (facultatif)',
  id_conjoint: 'Conjoint(e)',
  date_celebration: "Date de célébration (mariage civil : le jour de l'acte ; antérieure = mariage traditionnel enregistré)",
  lieu_celebration: 'Lieu de célébration',
  epoux_rejoint: "Qui rejoint l'autre ?",
  regime_matrimonial: 'Régime matrimonial',
  date_deces: 'Date du décès',
  heure_deces: 'Heure (HH:MM)',
  lieu_deces: 'Lieu du décès',
  cause_deces: 'Cause',
  date_decision: 'Date de la décision',
  juridiction: 'Juridiction',
  reference_decision: 'Référence du jugement',
  date_debut: "Réside depuis le (vide = date d'arrivée connue)",
  motif: 'Motif de la demande',
  objet_certification: 'Objet (document, signature)',
  reference_document: 'Référence du document',
  nombre_pages: 'Nombre de pages',
  id_logement_arrivee: "Logement d'arrivée",
  commune_destination: 'Commune de destination (si hors registre)',
  adresse_destination: 'Adresse de destination',
  date_demenagement: 'Date du déménagement',
  commune_provenance: 'Commune de provenance',
  adresse_provenance: 'Adresse de provenance',
  date_arrivee: "Date d'arrivée",
  nature: 'Nature de la demande',
  numero_cin: 'Numéro de CIN attribué (12 chiffres, optionnel)',
};

const LIBELLES_PERSONNE: Record<string, string> = {
  nom: 'Nom',
  prenom: 'Prénom',
  sexe: 'Sexe',
  date_naissance: 'Date de naissance',
  lieu_naissance: 'Lieu de naissance',
  numero_cin: 'Numéro CIN (12 chiffres)',
  nationalite: 'Nationalité',
  profession: 'Profession',
  telephone: 'Téléphone',
};

const CACHES_ACTE = [
  'id',
  'numero_acte',
  'annee_registre',
  'id_type_acte',
  'id_commune',
  'id_acte_lie',
  'id_acte_principal',
  'id_fokontany',
  'montant',
  'etat',
  'iduser',
];
const CACHES_DETAIL = ['id_acte', 'id_logement', 'id_logement_depart', 'id_logement_foyer'];

/**
 * acte/acte-saisie?code=... ou ?id_type_acte=... : creation d'un acte (acte + informations specifiques du type +
 * personne creee par l'acte pour une naissance ou une arrivee), envoyee a /api/acte/creer (ActeCivil.creer).
 * Comme le formulaire JSP, tous les champs des trois parties sont envoyes, la premiere partie gagnant pour un nom en
 * double (detail avant personne : date_naissance de l'acte de naissance).
 */
export async function ActeSaisie(p: ParamsPage): Promise<Enfant> {
  const f = await apj.get<FormulaireActe>('/api/acte/formulaire', {
    code: p['id_type_acte'] ? undefined : p['code'],
    id_type_acte: p['id_type_acte'],
  });
  const sections = parties(f, p);
  const initiales = sections.map((s) => ({ ...s.valeurs }));
  const zones = sections.map((s) => el('div.input-container', champs(s.champs, s.valeurs)));

  const reinitialiser = () =>
    sections.forEach((s, i) => {
      s.valeurs = { ...initiales[i] };
      remplir(zones[i], champs(s.champs, s.valeurs));
    });

  const enregistrer = el(
    'button.btn.btn-primary.pull-right',
    { type: 'submit', style: 'margin-right: 0;' },
    'Enregistrer',
  ) as HTMLButtonElement;
  const creer = async (ev: Event) => {
    ev.preventDefault();
    // comme request.getParameter : la premiere valeur d'un nom gagne (ordre des parties du formulaire)
    const valeurs: Params = { id_type_acte: f.type.id, acte: 'creer' };
    for (const s of sections) for (const n of s.noms) if (!(n in valeurs)) valeurs[n] = s.valeurs[n] ?? '';
    enregistrer.disabled = true;
    try {
      const r = await apj.post<{ id: string }>('/api/acte/creer', valeurs);
      naviguer('acte/acte-fiche', { id: r.id });
    } catch (e) {
      alerte(e);
    } finally {
      enregistrer.disabled = false;
    }
  };

  return [
    el('h1', lien('acte/acte-choix', {}, el('i.fa.fa-angle-left')), ' ' + (f.demenagement ? 'Déménagement' : f.type.nom)),
    explication(f),
    el(
      'form#ACTE_CIVIL',
      { name: 'ACTE_CIVIL', onsubmit: creer },
      sections.map((s, i) => [
        el('h4', { style: 'clear: both; padding-top: 10px' }, s.titre),
        el(
          'div.col-md-12.cardradius',
          zones[i],
          i === sections.length - 1 &&
            el(
              'div.box-footer.borderless.nopadding',
              { style: 'margin-top: 1rem;' },
              enregistrer,
              el(
                'button.btn.btn-secondary.pull-right',
                { type: 'button', style: 'margin-right: 15px;', onclick: reinitialiser },
                'Réinitialiser',
              ),
            ),
        ),
      ]),
    ),
  ];
}

/** Encadre sous le titre : prix, regles du type d'acte, commune determinee automatiquement. */
function explication(f: FormulaireActe): HTMLElement {
  const commune = "La commune qui délivre l'acte est déterminée automatiquement (résidence des personnes concernées).";
  if (f.demenagement) {
    return el(
      'div.alert.alert-info',
      'Le type est ',
      el('b', 'déterminé automatiquement'),
      " d'après le logement d'arrivée : ",
      el('b', f.interne?.nom),
      ` (${ariary(f.interne?.prix)}) si le logement est dans la même commune (changement de fokontany ou de logement), `,
      el('b', f.externe?.nom),
      ` (${ariary(f.externe?.prix)}) s'il est dans une autre commune ou hors registre. Payé à la validation de l'acte. `,
      el('br'),
      commune,
    );
  }
  return el(
    'div.alert.alert-info',
    'Prix : ',
    el('b', ariary(f.type.prix)),
    " — payé à la validation de l'acte. " + (f.type.description ?? '') + ' ',
    f.type.code === 'MARIAGE' && [
      el('br'),
      "Si l'époux qui rejoint l'autre habite un autre logement, son déménagement est créé avec le mariage et payé avec lui : ",
      el('b', '+ ' + ariary(f.interne?.prix)),
      ` (${f.interne?.nom}, même commune) ou `,
      el('b', '+ ' + ariary(f.externe?.prix)),
      ` (${f.externe?.nom}, autre commune). `,
      el('br'),
      "Le demandeur est l'un des deux époux (pas de tiers). ",
    ],
    f.type.code === 'NAISSANCE' && [
      el('br'),
      "Père et mère facultatifs (parent inconnu, absent ou décédé) ; s'ils sont déclarés tous les deux, ils doivent être mariés. Sans parent, le déclarant est obligatoire et l'enfant est installé dans son logement. ",
    ],
    el('br'),
    commune,
  );
}

/** Parties du formulaire : acte, informations specifiques du type, personne creee par l'acte (naissance, arrivee). */
function parties(f: FormulaireActe, p: ParamsPage): Section[] {
  const naissance = f.type.code === 'NAISSANCE';
  const options = (nom: string) => (f.listes[nom] ?? []) as Option[];

  // acte (ActeCivil)
  const acteChamps: ChampRendu[] = [];
  if (!f.creePersonne) acteChamps.push(rendu('id_titulaire', "Titulaire (personne à qui appartient l'acte)", options('id_titulaire')));
  acteChamps.push(
    rendu(
      'id_demandeur',
      naissance
        ? 'Déclarant (vide = le père, sinon la mère)'
        : "Demandeur (personne majeure qui prend et paie l'acte ; vide = le titulaire)",
      options('id_demandeur'),
      true,
    ),
    { nom: 'date_acte', libelle: "Date de l'acte", saisie: 'date', options: [], estVide: false, libelleVide: '' },
    { nom: 'observation', libelle: 'Observation', saisie: 'texte', options: [], estVide: false, libelleVide: '' },
  );
  const acteValeurs = defauts(f.acte.champs);
  acteValeurs['date_acte'] = aujourdhui();
  acteValeurs['id_type_acte'] = f.type.id;
  if (!f.creePersonne && p['id_titulaire']) acteValeurs['id_titulaire'] = p['id_titulaire'];
  const sectionActe: Section = { titre: '', champs: acteChamps, valeurs: acteValeurs, noms: f.acte.champs.map((c) => c.nom) };

  // informations specifiques (detail du type)
  let sectionDetail: Section | null = null;
  if (f.detail) {
    const noms = f.detail.champs.map((c) => c.nom);
    const rendus = f.detail.champs.filter((c) => !CACHES_DETAIL.includes(c.nom)).map((c) => champDetail(c, f, noms));
    const v = defauts(f.detail.champs);
    for (const n of ['id_pere', 'id_mere', 'id_conjoint', 'id_logement_arrivee']) if (p[n] && noms.includes(n)) v[n] = p[n];
    sectionDetail = { titre: 'Informations spécifiques', champs: rendus, valeurs: v, noms };
  }

  // personne creee par l'acte (naissance, arrivee)
  let sectionPersonne: Section | null = null;
  if (f.creePersonne && f.personne) {
    const parNom = new Map(f.personne.champs.map((c) => [c.nom.toLowerCase(), c]));
    const rendus: ChampRendu[] = f.personne.visibles
      .filter((n) => parNom.has(n.toLowerCase()))
      .map((n) => {
        const c = parNom.get(n.toLowerCase())!;
        if (c.nom === 'sexe')
          return rendu('sexe', 'Sexe', [
            { valeur: 'M', libelle: 'Masculin' },
            { valeur: 'F', libelle: 'Féminin' },
          ]);
        return {
          nom: c.nom,
          libelle: LIBELLES_PERSONNE[c.nom] ?? c.nom,
          saisie: c.type === 'date' ? 'date' : 'texte',
          options: [],
          estVide: false,
          libelleVide: '',
        };
      });
    // seuls les champs visibles de la personne sont remplis (les autres prennent la valeur de l'acte ou du detail)
    sectionPersonne = { titre: '', champs: rendus, valeurs: defauts(f.personne.champs), noms: f.personne.champs.map((c) => c.nom) };
  }

  if (f.creePersonne && sectionDetail && sectionPersonne) {
    sectionDetail.titre = naissance ? 'Naissance' : 'Arrivée';
    sectionPersonne.titre = naissance ? 'Enfant (nouvelle personne)' : 'Personne qui arrive (nouvelle personne)';
    sectionActe.titre = naissance ? 'Déclaration' : 'Acte';
    return [sectionDetail, sectionPersonne, sectionActe];
  }
  sectionActe.titre = 'Acte';
  return sectionDetail ? [sectionActe, sectionDetail] : [sectionActe];
}

/** Champ des informations specifiques : libelle, listes deroulantes (parents, conjoint, logement, nature...). */
function champDetail(c: Champ, f: FormulaireActe, noms: string[]): ChampRendu {
  let libelle = LIBELLES_DETAIL[c.nom] ?? c.nom;
  if (f.demenagement) {
    if (c.nom === 'id_logement_arrivee') libelle = "Logement d'arrivée (vide = départ vers une commune hors registre)";
    if (c.nom === 'commune_destination') libelle = 'Commune de destination (seulement si hors registre)';
    if (c.nom === 'adresse_destination') libelle = 'Adresse de destination (seulement si hors registre)';
  }
  const options = (f.listes[c.nom] ?? []) as (Option | string)[];
  switch (c.nom) {
    case 'id_pere':
    case 'id_mere':
      return rendu(c.nom, libelle, options as Option[], true);
    case 'id_conjoint':
      return rendu(c.nom, libelle, options as Option[]);
    case 'id_logement_arrivee':
      return rendu(c.nom, libelle, options as Option[], noms.includes('commune_destination'));
    case 'nature': {
      const lib: Record<string, string> = { PREMIERE: 'Première demande', DUPLICATA: 'Duplicata', RENOUVELLEMENT: 'Renouvellement' };
      return rendu(
        c.nom,
        libelle,
        (options as string[]).map((v) => ({ valeur: v, libelle: lib[v] ?? v })),
      );
    }
    case 'epoux_rejoint': {
      const lib: Record<string, string> = {
        CONJOINT: 'Le conjoint rejoint le titulaire (foyer = logement du titulaire)',
        TITULAIRE: 'Le titulaire rejoint le conjoint (foyer = logement du conjoint)',
      };
      return rendu(
        c.nom,
        libelle,
        (options as string[]).map((v) => ({ valeur: v, libelle: lib[v] ?? v })),
      );
    }
  }
  return {
    nom: c.nom,
    libelle,
    saisie: c.type === 'date' ? 'date' : c.type === 'nombre' ? 'nombre' : 'texte',
    options: [],
    estVide: false,
    libelleVide: '',
  };
}

/** Champ en liste deroulante. */
function rendu(nom: string, libelle: string, options: Option[], estVide = false): ChampRendu {
  return {
    nom,
    libelle,
    saisie: 'liste',
    options: options.map((o) => ({ valeur: o.valeur, libelle: texte(o.libelle) })),
    estVide,
    libelleVide: '',
  };
}

/** Valeurs par defaut des champs d'une classe. */
function defauts(liste: Champ[]): Valeurs {
  const v: Valeurs = {};
  for (const c of liste) v[c.nom] = enTexte(c.defaut);
  return v;
}
