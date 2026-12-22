// Fiche d'un acte (etat, paiement, actes rattaches) et ses onglets : informations et participants, suivi, document.

import {
  Bouton,
  Champ,
  Enfant,
  ESPACE_INSECABLE,
  Ligne,
  Option,
  ParamsPage,
  Tableau,
  alerte,
  apj,
  ariary,
  boite,
  bouton,
  details,
  el,
  lien,
  nombre,
  onglet,
  onglets,
  options,
  pied,
  recharger,
  remplir,
  suppression,
  tableau,
  texte,
  titre,
} from '../../apj';

// ===================== onglet « Informations et participants » =====================

/** Reponse de /api/acte/informations : lignes du detail (getLignes), participants, roles possibles. */
interface InformationsActe {
  id: string;
  /** acte cree (non paye) : participants modifiables */
  cree: boolean;
  lignes: string[][];
  participants: { id: string; id_personne: string; nom: string; role: string }[];
  roles: { id: string; nom: string; libelle: string; explication: string }[];
  explications: { libelle: string; explication: string }[];
  accompagnantSeul: boolean;
  personnes: Option[];
}

/** Onglet "Informations et participants" : informations specifiques (getLignes) et autres personnes de l'acte. */
export async function ActeInformations(id: string): Promise<Enfant> {
  const zone = el('div.box-body');
  // l'onglet se redessine apres l'ajout ou le retrait d'un participant
  const dessiner = async () =>
    remplir(zone, contenuInformations(await apj.get<InformationsActe>('/api/acte/informations', { id }), id, dessiner));
  await dessiner();
  return zone;
}

function contenuInformations(i: InformationsActe, id: string, redessiner: () => Promise<void>): Enfant {
  const lignes = i.lignes.filter((l) => l[1]);
  const participant = async (valeurs: Record<string, string>) => {
    try {
      await apj.post('/api/acte/participant', valeurs);
      await redessiner();
    } catch (e) {
      alerte(e);
    }
  };
  const ajouter = (ev: Event) => {
    ev.preventDefault();
    const f = new FormData(ev.target as HTMLFormElement);
    participant({
      action: 'ajouter',
      id_acte: id,
      id_personne: String(f.get('id_personne') ?? ''),
      id_role: String(f.get('id_role') ?? ''),
    });
  };
  const retirer = (idParticipant: string) => (ev: Event) => {
    ev.preventDefault();
    participant({ action: 'retirer', id: idParticipant });
  };
  const personnes = i.personnes.map((p) => ({ valeur: p.valeur, libelle: texte(p.libelle) }));
  const roles = i.roles.map((r) => ({ valeur: r.id, libelle: texte(r.libelle) }));

  return [
    el('h4', 'Informations spécifiques'),
    el(
      'table.table.table-striped.table-bordered.table-condensed',
      el(
        'tbody',
        lignes.length
          ? lignes.map((l) => el('tr', el('th', { style: 'width:30%' }, l[0]), el('td', l[1])))
          : el('tr', el('td', "Aucune information spécifique pour ce type d'acte")),
      ),
    ),
    (i.roles.length > 0 || i.participants.length > 0) && [
      el('h4', "Autres personnes de l'acte"),
      el(
        'p.help-block',
        "Personnes qui interviennent dans l'acte en plus du titulaire (à qui appartient l'acte) et du demandeur (qui le prend et le paie).",
      ),
      el(
        'table.table.table-striped.table-bordered.table-condensed',
        el('thead', el('tr', el('th', 'Rôle'), el('th', 'Personne'), el('th'))),
        el(
          'tbody',
          i.participants.length
            ? i.participants.map((p) =>
                el(
                  'tr',
                  el('td', texte(p.role)),
                  el('td', lien('commune/personne-fiche', { id: p.id_personne }, p.nom)),
                  el('td', i.cree && el('a.btn.btn-danger.btn-sm', { href: '#', onclick: retirer(p.id) }, 'Retirer')),
                ),
              )
            : el('tr', el('td', { colspan: 3 }, 'Aucune pour le moment')),
        ),
      ),
      i.cree &&
        i.roles.length > 0 &&
        el(
          'form',
          { onsubmit: ajouter },
          el(
            'div.row.m-0',
            el(
              'div.col-md-5.nopadding',
              el('label', 'Ajouter une personne'),
              el('select.form-control', { name: 'id_personne', required: true }, options(personnes, '', '-- Choisir une personne --')),
            ),
            el(
              'div.col-md-4',
              el('label', 'En tant que'),
              el('select.form-control', { name: 'id_role' }, options(roles, i.roles[0]?.id ?? '')),
            ),
            el('div.col-md-3', el('label', ESPACE_INSECABLE), el('br'), el('button.btn.btn-primary', { type: 'submit' }, 'Ajouter')),
          ),
          el(
            'ul.help-block',
            i.explications.map((e) => el('li', el('b', texte(e.libelle)), ' : ' + texte(e.explication) + '.')),
            i.accompagnantSeul && i.personnes.length === 0 && el('li', "Personne d'autre n'habite le logement du titulaire."),
          ),
        ),
    ],
  ];
}

// ===================== onglet « Mentions et mouvements » =====================

interface SuiviActe {
  etat: number;
  id_acte_lie: string;
  mentions: Ligne[];
  lies: Ligne[];
  mouvements: Ligne[];
}

const LIES: Tableau = {
  colonnes: { numero_registre: 'N°', nom_type: 'Type', nom_titulaire: 'Titulaire', date_acte: 'Date', etat_lib: 'État', lien: 'Lien' },
  liens: { numero_registre: 'acte/acte-fiche' },
};

const MOUVEMENTS: Tableau = {
  colonnes: {
    date_mouvement: 'Date',
    type_mouvement: 'Mouvement',
    nom_personne: 'Personne',
    adresse_depart: 'Départ',
    adresse_arrivee: 'Arrivée',
  },
  liens: { nom_personne: { page: 'commune/personne-fiche', valeur: 'id_personne' } },
};

/** Onglet "Mentions et mouvements" : mentions marginales, actes lies (prerequis), mouvements produits. */
export async function ActeSuivi(id: string): Promise<Enfant> {
  const s = await apj.get<SuiviActe>('/api/acte/suivi', { id });
  // actes lies, avec le sens du lien
  const lies = s.lies.map((l) => ({ ...l, lien: l.id === s.id_acte_lie ? 'Acte de référence' : 'Fait référence à cet acte' }));
  return el(
    'div.box-body',
    el('h4', 'Mentions marginales'),
    el(
      'table.table.table-striped.table-bordered.table-condensed',
      el('thead', el('tr', el('th', { style: 'width:120px' }, 'Date'), el('th', 'Mention'))),
      el(
        'tbody',
        s.mentions.length
          ? s.mentions.map((m) =>
              el(
                'tr',
                el('td', m.date_mention),
                el('td', m.texte + ' ', m.id_acte_origine && lien('acte/acte-fiche', { id: m.id_acte_origine }, "(acte d'origine)")),
              ),
            )
          : el('tr', el('td', { colspan: 2 }, 'Aucune mention')),
      ),
    ),
    el('h4', 'Actes liés'),
    tableau(LIES, lies, { vide: 'Aucun acte lié', condense: true }),
    el('h4', 'Mouvements produits'),
    tableau(MOUVEMENTS, s.mouvements, {
      vide: s.etat === 1 ? "Les mouvements sont produits à la validation de l'acte" : 'Aucun mouvement',
      condense: true,
    }),
  );
}

// ===================== onglet « Document (impression) » =====================

/** Reponse de /api/acte/document : acte, type, commune, corps redige (ActeDetail.redaction), participants, mentions. */
interface DocumentActe {
  acte: Ligne;
  type: { nom: string; titre_document: string; titre_malagasy: string; est_registre: number };
  commune: Ligne;
  corps: string[] | null;
  extrait: boolean;
  lignes: string[][];
  participants: Ligne[];
  mentions: Ligne[];
  delivrance: string;
  dateActe: string;
  montantLettres: string;
}

/** Nom d'un participant : nom et prenom. */
function nomParticipant(p: Ligne): string {
  return ((p.nom ?? '') + ' ' + (p.prenom ?? '')).trim();
}

/**
 * Onglet "Document (impression)" : acte officiel au modele malgache (en-tete Faritra / Distrika / Kaominina,
 * Repoblikan'i Madagasikara, marge avec numero et mentions, corps redige par ActeDetail.redaction, pied, droit percu).
 * Filigrane si l'acte n'est pas paye ou annule. Styles et impression : assets/css/commune.css (classes .acte-document).
 */
export async function ActeDocument(id: string): Promise<Enfant> {
  const d = await apj.get<DocumentActe>('/api/acte/document', { id });
  const { acte, type, commune } = d;
  // filigrane : acte annule (etat 0) ou non paye (etat 1)
  const filigrane = acte.etat === 0 ? 'ANNULÉ' : acte.etat === 1 ? 'NON PAYÉ' : null;
  const imprimer = (ev: Event) => {
    ev.preventDefault();
    window.print();
  };

  // en-tete : administration a gauche, Republique a droite
  const entete = el(
    'table',
    el(
      'tr',
      el(
        'td.admin',
        commune.region && ['Faritra ' + commune.region, el('br')],
        commune.district && ['Distrika ' + commune.district, el('br')],
        'Kaominina ' + commune.nom,
        el('br'),
        el('span', { style: 'text-transform:none' }, "Service de l'état civil"),
        commune.adresse && [el('br'), el('span', { style: 'text-transform:none' }, commune.adresse)],
      ),
      el('td.rep', el('b', "REPOBLIKAN'I MADAGASIKARA"), el('br'), el('i', 'Fitiavana – Tanindrazana – Fandrosoana'), el('span.trait')),
    ),
  );

  // corps : texte redige (participants non cites ajoutes), sinon tableau des informations
  const participantsCorps = d.participants
    .filter((p) => !['TEMOIN', 'ACCOMPAGNANT', 'ADOPTANT', 'TUTEUR'].includes(p.nom_role))
    .map((p) => {
      const role: string = p.nom_role ?? '';
      return role.substring(0, 1) + role.substring(1).toLowerCase() + ' : ' + nomParticipant(p) + '.';
    });
  const corps = d.corps
    ? [...d.corps, ...participantsCorps].map((p) => el('p', p))
    : el(
        'table.infos',
        el(
          'tbody',
          el('tr', el('td', { style: 'width:38%' }, 'Titulaire'), el('td', el('b', acte.nom_titulaire))),
          el('tr', el('td', 'Demandeur'), el('td', acte.nom_demandeur)),
          d.lignes.filter((l) => l[1]).map((l) => el('tr', el('td', l[0]), el('td', l[1]))),
          d.participants.map((p) => el('tr', el('td', p.nom_role), el('td', nomParticipant(p)))),
          acte.observation && el('tr', el('td', 'Observation'), el('td', acte.observation)),
        ),
      );

  // marge (numero, mentions) et texte de l'acte
  const milieu = el(
    'table',
    el(
      'tr',
      el(
        'td.marge',
        el('div.num', 'N° ' + acte.numero_acte),
        el('div', 'Année ' + acte.annee_registre),
        el('br'),
        el('div', el('b', type.nom.toUpperCase())),
        el('div', acte.nom_titulaire),
        d.mentions.length > 0 &&
          el(
            'div.mentions',
            el('u', 'Mentions marginales'),
            d.mentions.map((m) => el('div', m.date_mention + ' : ' + m.texte)),
          ),
      ),
      el('td.texte', corps),
    ),
  );

  // pied : delivrance et signature
  const basDePage = el(
    'table.pied',
    el(
      'tr',
      el(
        'td',
        type.est_registre === 1
          ? [
              (d.extrait ? 'Pour extrait conforme' : 'Pour copie certifiée conforme') + ',',
              el('br'),
              `délivrée à ${commune.nom}, le ${d.delivrance}.`,
            ]
          : `Fait à ${commune.nom}, le ${d.dateActe}.`,
      ),
      el(
        'td.signature',
        "L'Officier de l'état civil",
        el('div.place'),
        commune.officier_etat_civil ? el('b', commune.officier_etat_civil) : '(signature et cachet)',
      ),
    ),
  );

  return el(
    'div.box-body',
    el(
      'p',
      el('a.btn.btn-primary', { href: '#', onclick: imprimer }, "Imprimer l'acte"),
      filigrane &&
        el(
          'span.text-danger',
          ` Acte ${acte.etat === 0 ? 'annulé' : 'non payé'} : imprimé avec un filigrane, il ne peut pas être délivré.`,
        ),
    ),
    el(
      'div.acte-document',
      filigrane && el('div.filigrane', filigrane),
      entete,
      el(
        'div.titre',
        type.titre_malagasy && el('div.mg', type.titre_malagasy),
        el('div.fr', type.titre_document || type.nom.toUpperCase()),
      ),
      milieu,
      basDePage,
      el(
        'div.droit',
        `Droit ${acte.etat === 11 ? 'perçu' : 'à percevoir'} : `,
        el('b', nombre(acte.montant) + ' Ariary'),
        ` (${d.montantLettres} ariary) — Réf. ${acte.id} — Registre ${commune.nom} ${acte.annee_registre}, n° ${acte.numero_acte}`,
      ),
    ),
  );
}

// ===================== fiche d'un acte =====================

/** Reponse de /api/acte/fiche : l'acte, l'acte principal (si rattache), les actes rattaches et le total a payer. */
interface FicheActe {
  cle: string;
  champs: Champ[];
  objet: Ligne;
  principal?: { id: string; numero: string };
  rattaches: { id: string; nom_type: string; montant: number }[];
  total: number;
}

const LIBELLES = {
  numero_registre: 'N° au registre',
  nom_type: "Type d'acte",
  nom_titulaire: 'Titulaire',
  nom_demandeur: 'Demandeur',
  nom_commune: 'Commune',
  nom_fokontany: 'Fokontany',
  date_acte: "Date de l'acte",
  montant: 'Montant (Ar)',
  etat_lib: 'État',
  observation: 'Observation',
  id_acte_lie: 'Acte lié',
  id_acte_principal: "Rattaché à l'acte",
};

const LIENS = { id_acte_lie: 'acte/acte-fiche', id_acte_principal: 'acte/acte-fiche' };

const ONGLETS = [
  onglet('acte-informations', 'Informations et participants', ActeInformations),
  onglet('acte-suivi', 'Mentions et mouvements', ActeSuivi),
  onglet('acte-document', 'Document (impression)', ActeDocument),
];

/** acte/acte-fiche : fiche d'un acte (etat, paiement, actes rattaches) et onglets informations, suivi, document. */
export async function ActeFiche(p: ParamsPage): Promise<Enfant> {
  const f = await apj.get<FicheActe>('/api/acte/fiche', { id: p['id'] });
  const acte = f.objet;
  /** acte cree, pas encore paye (etat 1) */
  const nonPaye = acte.etat === 1;
  /** valider, annuler, supprimer : acte non paye qui n'est pas rattache a un autre */
  const modifiable = nonPaye && !f.principal;

  // champs techniques caches ; acte lie, acte principal et observation seulement s'ils sont remplis
  const masques = [
    'numero_acte',
    'annee_registre',
    'id_type_acte',
    'id_commune',
    'id_fokontany',
    'id_titulaire',
    'id_demandeur',
    'etat',
    'iduser',
    'code_type',
  ];
  for (const c of ['id_acte_lie', 'id_acte_principal', 'observation']) if (!acte[c]) masques.push(c);

  // Valider (encaisser) : paiement, effets de l'acte (ActeCivil.validerObject) ; Annuler : ActeCivil.annulerObject
  const action = async (nom: 'valider' | 'annuler', question: string) => {
    if (!confirm(question)) return;
    try {
      await apj.crud(nom, 'acte.ActeCivil', { id: acte.id });
      // la fiche et l'onglet actif sont recharges (mouvements, mentions produits par la validation)
      recharger();
    } catch (e) {
      alerte(e);
    }
  };

  // pied de la fiche, de gauche a droite ; Supprimer a gauche
  const pieds: Bouton[] = [
    { ...bouton('Fiche du titulaire', 'commune/personne-fiche', { id: acte.id_titulaire }), style: 'secondary' },
    { ...bouton('Imprimer', 'acte/acte-fiche', { id: acte.id, tab: 'acte-document' }), style: 'secondary' },
  ];
  if (modifiable) {
    pieds.push(
      { libelle: 'Annuler', style: 'secondary', action: () => action('annuler', 'Annuler cet acte ?') },
      {
        libelle: 'Valider (encaisser)',
        action: () => action('valider', 'Encaisser ' + ariary(f.total) + ' et valider cet acte ? Il ne sera plus modifiable.'),
      },
      suppression('acte.ActeCivil', 'Supprimer cet acte ?', 'acte/acte-liste'),
    );
  }

  const lienActe = (r: { id: string; nom_type: string }) => lien('acte/acte-fiche', { id: r.id }, r.nom_type + ' ' + r.id);
  let bandeau: Enfant = null;
  if (f.principal) {
    bandeau = el(
      'div.alert.alert-info',
      "Acte rattaché à l'acte ",
      lien('acte/acte-fiche', { id: f.principal.id }, el('b', `${f.principal.id} (n° ${f.principal.numero})`)),
      ' : il est payé, validé, annulé ou supprimé avec lui.',
    );
  } else if (nonPaye) {
    bandeau = el(
      'div.alert.alert-warning',
      'Acte non payé : ',
      el('b', ariary(f.total)),
      ' à encaisser',
      f.rattaches.length > 0 && [
        ` (${acte.nom_type} ${ariary(acte.montant)}`,
        f.rattaches.map((r) => [' + ', lienActe(r), ' ' + ariary(r.montant)]),
        ')',
      ],
      '. Les effets (mouvements, mentions) sont appliqués à la validation.',
    );
  } else if (f.rattaches.length > 0) {
    bandeau = el(
      'div.alert.alert-info',
      'Payé avec cet acte : ',
      f.rattaches.map((r) => [lienActe(r), ` (${ariary(r.montant)}) `]),
      `— total encaissé ${ariary(f.total)}.`,
    );
  }

  return [
    titre(`${acte.nom_type} n° ${acte.numero_registre}`, 'acte/acte-liste'),
    boite(bandeau, details(f, { libelles: LIBELLES, masques, liens: LIENS }), pied(pieds, acte)),
    await onglets(ONGLETS, acte.id),
  ];
}
