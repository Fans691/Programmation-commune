// Champs du formulaire de creation d'un acte (acte-saisie.ts) : acte, informations specifiques du type, personne creee par
// l'acte (naissance, arrivee). Les champs et les listes viennent de /api/acte/formulaire.

import { Champ, ChampRendu, Option, ParamsPage, Structure, Valeurs, aujourdhui, enTexte, texte } from '../../apj';

export interface Prix {
  nom: string;
  prix: number;
}

/** Reponse de /api/acte/formulaire : type d'acte, champs de l'acte, du detail et de la personne creee, listes. */
export interface FormulaireActe {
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
export interface Partie {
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

/** Libelles propres au demenagement, dont le type (interne, externe) depend du logement d'arrivee. */
const LIBELLES_DEMENAGEMENT: Record<string, string> = {
  id_logement_arrivee: "Logement d'arrivée (vide = départ vers une commune hors registre)",
  commune_destination: 'Commune de destination (seulement si hors registre)',
  adresse_destination: 'Adresse de destination (seulement si hors registre)',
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

/** Choix que l'API donne par leur code seulement. */
const LIBELLES_CHOIX: Record<string, Record<string, string>> = {
  nature: { PREMIERE: 'Première demande', DUPLICATA: 'Duplicata', RENOUVELLEMENT: 'Renouvellement' },
  epoux_rejoint: {
    CONJOINT: 'Le conjoint rejoint le titulaire (foyer = logement du titulaire)',
    TITULAIRE: 'Le titulaire rejoint le conjoint (foyer = logement du conjoint)',
  },
};

const CACHES_DETAIL = ['id_acte', 'id_logement', 'id_logement_depart', 'id_logement_foyer'];

/** Parties du formulaire, dans l'ordre d'affichage (et d'envoi). */
export function parties(f: FormulaireActe, p: ParamsPage): Partie[] {
  const naissance = f.type.code === 'NAISSANCE';
  const acte = partieActe(f, p, naissance);
  const detail = f.detail && partieDetail(f, f.detail.champs, p);
  const personne = f.creePersonne && f.personne && partiePersonne(f.personne);
  if (detail && personne) {
    detail.titre = naissance ? 'Naissance' : 'Arrivée';
    acte.titre = naissance ? 'Déclaration' : 'Acte';
    personne.titre = naissance ? 'Enfant (nouvelle personne)' : 'Personne qui arrive (nouvelle personne)';
    return [detail, personne, acte];
  }
  return detail ? [acte, detail] : [acte];
}

/** Acte (ActeCivil) : titulaire, demandeur, date, observation. */
function partieActe(f: FormulaireActe, p: ParamsPage, naissance: boolean): Partie {
  const demandeur = naissance
    ? 'Déclarant (vide = le père, sinon la mère)'
    : "Demandeur (personne majeure qui prend et paie l'acte ; vide = le titulaire)";
  const champs = [
    champ('id_demandeur', demandeur, 'liste', options(f, 'id_demandeur'), true),
    champ('date_acte', "Date de l'acte", 'date'),
    champ('observation', 'Observation', 'texte'),
  ];
  const valeurs = { ...defauts(f.acte.champs), date_acte: aujourdhui(), id_type_acte: f.type.id };
  if (!f.creePersonne) {
    champs.unshift(champ('id_titulaire', "Titulaire (personne à qui appartient l'acte)", 'liste', options(f, 'id_titulaire')));
    if (p['id_titulaire']) Object.assign(valeurs, { id_titulaire: p['id_titulaire'] });
  }
  return { titre: 'Acte', champs, valeurs, noms: noms(f.acte.champs) };
}

/** Informations specifiques du type ; les personnes et le logement donnes dans l'adresse sont deja choisis. */
function partieDetail(f: FormulaireActe, champs: Champ[], p: ParamsPage): Partie {
  const valeurs = defauts(champs);
  for (const n of ['id_pere', 'id_mere', 'id_conjoint', 'id_logement_arrivee']) if (p[n] && n in valeurs) valeurs[n] = p[n];
  // parents facultatifs ; logement d'arrivee facultatif quand la personne peut partir hors du registre
  const facultatifs = ['id_pere', 'id_mere', ...('commune_destination' in valeurs ? ['id_logement_arrivee'] : [])];
  const libelles = f.demenagement ? { ...LIBELLES_DETAIL, ...LIBELLES_DEMENAGEMENT } : LIBELLES_DETAIL;
  const listes = ['id_pere', 'id_mere', 'id_conjoint', 'id_logement_arrivee', 'nature', 'epoux_rejoint'];
  return {
    titre: 'Informations spécifiques',
    champs: champs
      .filter((c) => !CACHES_DETAIL.includes(c.nom))
      .map(({ nom, type }) =>
        listes.includes(nom)
          ? champ(nom, libelles[nom], 'liste', options(f, nom), facultatifs.includes(nom))
          : champ(nom, libelles[nom] ?? nom, type),
      ),
    valeurs,
    noms: noms(champs),
  };
}

/** Personne creee par l'acte : seuls ses champs visibles se remplissent (les autres prennent la valeur de l'acte ou du detail). */
function partiePersonne({ champs, visibles }: Structure & { visibles: string[] }): Partie {
  const parNom = new Map(champs.map((c) => [c.nom.toLowerCase(), c]));
  const sexes = [
    { valeur: 'M', libelle: 'Masculin' },
    { valeur: 'F', libelle: 'Féminin' },
  ];
  return {
    titre: '',
    champs: visibles
      .map((n) => parNom.get(n.toLowerCase()))
      .filter((c) => c !== undefined)
      .map(({ nom, type }) => {
        const libelle = LIBELLES_PERSONNE[nom] ?? nom;
        return nom === 'sexe' ? champ(nom, libelle, 'liste', sexes) : champ(nom, libelle, type === 'date' ? 'date' : 'texte');
      }),
    valeurs: defauts(champs),
    noms: noms(champs),
  };
}

function champ(nom: string, libelle: string, saisie: ChampRendu['saisie'], options: Option[] = [], estVide = false): ChampRendu {
  return { nom, libelle, saisie, options, estVide, libelleVide: '' };
}

/** Choix d'une liste du formulaire : personnes, logements ({ valeur, libelle }), ou codes (nature, epoux_rejoint). */
function options(f: FormulaireActe, nom: string): Option[] {
  return (f.listes[nom] ?? []).map((o) =>
    typeof o === 'string' ? { valeur: o, libelle: LIBELLES_CHOIX[nom]?.[o] ?? o } : { valeur: o.valeur, libelle: texte(o.libelle) },
  );
}

function defauts(champs: Champ[]): Valeurs {
  return Object.fromEntries(champs.map((c) => [c.nom, enTexte(c.defaut)]));
}

function noms(champs: Champ[]): string[] {
  return champs.map((c) => c.nom);
}
