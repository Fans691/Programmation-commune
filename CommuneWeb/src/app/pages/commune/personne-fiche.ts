// commune/personne-fiche : fiche d'une personne (statut, identite) et onglets logements, mouvements, actes, famille, factures.

import { Component, input } from '@angular/core';
import { BLOCS, Bouton, Fiche, Params, apj, bouton, charger, onglet, situation, suppression } from '../../apj';
import { VENTE } from '../commerce/commun';
import { PersonneFactures } from './personne-factures';
import { PersonneFamille } from './personne-famille';
import { PersonneActes, PersonneLogements, PersonneMouvements } from './personne-onglets';

/** Reponse de /api/personne/fiche : la personne, son conjoint actuel, sa situation, son age. */
interface FichePersonne extends Fiche {
  conjoint: { id: string; nom: string } | null;
  situation: string;
  age: number;
  decede: boolean;
}

/** Champs affiches, dans l'ordre ; la date de deces seulement si la personne est decedee. */
const CHAMPS: Record<string, string> = {
  nom: 'Nom',
  prenom: 'Prénom',
  sexe: 'Sexe',
  date_naissance: 'Date de naissance',
  lieu_naissance: 'Lieu de naissance',
  nationalite: 'Nationalité',
  profession: 'Profession',
  statut: 'Statut',
  numero_cin: 'Numéro CIN',
  adresse_logement: 'Logement actuel',
  nom_fokontany: 'Fokontany',
  nom_commune: 'Commune',
  date_deces: 'Date de décès',
  telephone: 'Téléphone',
  adresse: 'Adresse postale',
};

@Component({ imports: [BLOCS], templateUrl: './personne-fiche.html', host: { class: 'content-wrapper' } })
export class PersonneFiche {
  readonly id = input<string>();

  protected readonly fiche = charger(async () => {
    const f = await apj.get<FichePersonne>('/api/personne/fiche', { id: this.id() });
    return { ...f, statut: statut(f), resume: resume(f), boutons: boutons(f) };
  });

  protected readonly libelles = CHAMPS;
  protected readonly situation = situation;
  protected ordre(decede: boolean): string[] {
    return Object.keys(CHAMPS).filter((c) => decede || c !== 'date_deces');
  }

  protected readonly onglets = [
    onglet('personne-logements', 'Historique des logements', PersonneLogements),
    onglet('personne-mouvements', 'Mouvements', PersonneMouvements),
    onglet('personne-actes', 'Actes (demandeur / bénéficiaire)', PersonneActes),
    onglet('personne-famille', 'Situation matrimoniale et famille', PersonneFamille),
    onglet(VENTE.ongletFactures, 'Factures et devis', PersonneFactures),
  ];
}

function statut({ objet }: FichePersonne): string {
  return (objet.statut ?? '').replace('Decede', 'Décédé(e)').replace('Resident', 'Résident(e)');
}

/** CIN, logement et age, a la fin du message de la fiche. */
function resume({ objet, age }: FichePersonne): string {
  const r = [objet.numero_cin ? 'CIN ' + objet.numero_cin : 'sans CIN'];
  if (objet.adresse_logement) r.push(`${objet.adresse_logement}, ${objet.nom_fokontany} (${objet.nom_commune})`);
  if (age >= 0) r.push(age + ' ans');
  return r.join(' — ');
}

/** Pied de la fiche, de gauche a droite ; Supprimer a gauche. */
function boutons({ objet: personne, conjoint, decede }: FichePersonne): Bouton[] {
  const vivant = () => !decede;
  const loge = () => !!personne.id_logement;
  // « Declarer une naissance » : la personne et son conjoint actuel (homme = pere, femme = mere)
  let parents: Params | null = null;
  if (conjoint && personne.sexe === 'M') parents = { id_pere: personne.id, id_mere: conjoint.id };
  if (conjoint && personne.sexe === 'F') parents = { id_pere: conjoint.id, id_mere: personne.id };

  return [
    { ...bouton('Modifier', 'commune/personne-saisie', { acte: 'update', id: personne.id }), style: 'secondary' },
    { ...bouton('Logement', 'commune/logement-fiche', { id: personne.id_logement }), style: 'secondary', si: loge },
    { ...bouton('Voir sur la carte', 'commune/logement-carte', { id: personne.id_logement }), style: 'secondary', si: loge },
    { ...bouton('Déclarer une naissance', 'acte/acte-saisie', { code: 'NAISSANCE', ...parents }), si: () => !decede && !!parents },
    { ...bouton('Nouvelle adresse', 'commune/habitation-saisie', { idpersonne: personne.id }), si: vivant },
    { ...bouton('Nouvel acte', 'acte/acte-choix', { id_titulaire: personne.id }), si: vivant },
    suppression('personne.Personne', 'Supprimer cette personne ?', 'commune/personne-liste'),
  ];
}
