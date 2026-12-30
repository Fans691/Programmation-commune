// acte/acte-fiche : fiche d'un acte (etat, paiement, actes rattaches) et onglets informations, suivi, document.

import { Component, input } from '@angular/core';
import { BLOCS, Bouton, Fiche, apj, ariary, bouton, charger, onglet, recharger, suppression } from '../../apj';
import { ActeDocument } from './acte-document';
import { ActeInformations } from './acte-informations';
import { ActeSuivi } from './acte-suivi';

/** Reponse de /api/acte/fiche : l'acte, l'acte principal (si rattache), les actes rattaches et le total a payer. */
interface FicheActe extends Fiche {
  principal?: { id: string; numero: string };
  rattaches: { id: string; nom_type: string; montant: number }[];
  total: number;
}

/** Champs techniques caches. */
const MASQUES = [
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

@Component({ imports: [BLOCS], templateUrl: './acte-fiche.html', host: { class: 'content-wrapper' } })
export class ActeFiche {
  readonly id = input<string>();

  protected readonly fiche = charger(async () => {
    const f = await apj.get<FicheActe>('/api/acte/fiche', { id: this.id() });
    // acte lie, acte principal et observation seulement s'ils sont remplis
    const vides = ['id_acte_lie', 'id_acte_principal', 'observation'].filter((c) => !f.objet[c]);
    return { ...f, masques: [...MASQUES, ...vides], boutons: boutons(f) };
  });

  protected readonly libelles = {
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
  protected readonly liens = { id_acte_lie: 'acte/acte-fiche', id_acte_principal: 'acte/acte-fiche' };

  protected readonly onglets = [
    onglet('acte-informations', 'Informations et participants', ActeInformations),
    onglet('acte-suivi', 'Mentions et mouvements', ActeSuivi),
    onglet('acte-document', 'Document (impression)', ActeDocument),
  ];
}

/** Pied de la fiche, de gauche a droite ; Supprimer a gauche. */
function boutons({ objet: acte, principal, total }: FicheActe): Bouton[] {
  const consulter: Bouton[] = [
    { ...bouton('Fiche du titulaire', 'commune/personne-fiche', { id: acte.id_titulaire }), style: 'secondary' },
    { ...bouton('Imprimer', 'acte/acte-fiche', { id: acte.id, tab: 'acte-document' }), style: 'secondary' },
  ];
  // valider, annuler, supprimer : acte non paye (etat 1) qui n'est pas rattache a un autre
  if (acte.etat !== 1 || principal) return consulter;
  return [
    ...consulter,
    { libelle: 'Annuler', style: 'secondary', action: () => changerEtat('annuler', acte.id, 'Annuler cet acte ?') },
    {
      libelle: 'Valider (encaisser)',
      action: () => changerEtat('valider', acte.id, `Encaisser ${ariary(total)} et valider cet acte ? Il ne sera plus modifiable.`),
    },
    suppression('acte.ActeCivil', 'Supprimer cet acte ?', 'acte/acte-liste'),
  ];
}

/**
 * Valider (encaisser) : paiement, effets de l'acte (ActeCivil.validerObject) ; Annuler : ActeCivil.annulerObject. La fiche et
 * l'onglet affiche sont ensuite relus (mouvements, mentions produits par la validation).
 */
async function changerEtat(action: 'valider' | 'annuler', id: string, question: string): Promise<void> {
  if (!confirm(question)) return;
  await apj.crud(action, 'acte.ActeCivil', { id });
  recharger();
}
