// Onglet "Document (impression)" d'un acte : acte officiel au modele malgache (en-tete Faritra / Distrika / Kaominina,
// Repoblikan'i Madagasikara, marge avec numero et mentions, corps redige par ActeDetail.redaction, pied, droit percu).
// Filigrane si l'acte n'est pas paye ou annule. Styles et impression : assets/css/commune.css (classes .acte-document).

import { Component, input } from '@angular/core';
import { BLOCS, Ligne, apj, charger } from '../../apj';
import { EnteteCommune } from '../commerce/entete-commune';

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

/** Participants deja cites dans le corps de l'acte. */
const CITES = ['TEMOIN', 'ACCOMPAGNANT', 'ADOPTANT', 'TUTEUR'];

@Component({ imports: [BLOCS, EnteteCommune], templateUrl: './acte-document.html', host: { class: 'box-body' } })
export class ActeDocument {
  readonly id = input.required<string>();

  protected readonly document = charger(async () => {
    const d = await apj.get<DocumentActe>('/api/acte/document', { id: this.id() });
    const autres = d.participants.filter((p) => !CITES.includes(p.nom_role)).map((p) => `${role(p)} : ${nom(p)}.`);
    return {
      ...d,
      /** texte redige, suivi des participants non cites ; sans texte, le document affiche un tableau */
      corps: d.corps && [...d.corps, ...autres],
      lignes: d.lignes.filter((l) => l[1]),
      filigrane: d.acte.etat === 0 ? 'ANNULÉ' : d.acte.etat === 1 ? 'NON PAYÉ' : null,
    };
  });
  protected readonly nom = nom;

  protected imprimer(): void {
    window.print();
  }
}

function nom(participant: Ligne): string {
  return [participant.nom, participant.prenom].filter(Boolean).join(' ');
}

/** TEMOIN -> Temoin */
function role(participant: Ligne): string {
  const r: string = participant.nom_role ?? '';
  return r.substring(0, 1) + r.substring(1).toLowerCase();
}
