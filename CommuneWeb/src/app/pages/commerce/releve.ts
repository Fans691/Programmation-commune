// Onglet « Releve de compte » d'un client ou d'un fournisseur (vue TIERS_RELEVE) : factures, avoirs et paiements par date,
// avec le solde apres chaque operation.

import { Enfant, apj, ariary, el, lien } from '../../apj';
import { Cote } from './commun';

export function ongletReleve(cote: Cote) {
  return async (id: string): Promise<Enfant> => {
    const pieces = await apj.tout('commerce.Releve', {
      eq_type_tiers: cote.module === 'vente' ? 'CLIENT' : 'FOURNISSEUR',
      eq_id_tiers: id,
      ordre: 'date_piece, rang, id',
    });
    let solde = 0;
    return el(
      'div.box-body',
      el(
        'table.table.table-striped.table-bordered.table-condensed',
        el(
          'thead',
          el(
            'tr',
            ['Date', 'Pièce', 'Opération'].map((t) => el('th', t)),
            ['Facturé', 'Réglé', 'Solde'].map((t) => el('th.text-right', t)),
          ),
        ),
        el(
          'tbody',
          pieces.map((r) => {
            solde += Number(r.facture) - Number(r.regle);
            return el(
              'tr',
              el('td', r.date_piece),
              el('td', lien(cote.module + (r.rang === 2 ? '/avoir-fiche' : '/facture-fiche'), { id: r.id_facture }, r.piece)),
              el('td', r.libelle),
              el('td.text-right', r.facture > 0 && ariary(r.facture)),
              el('td.text-right', r.regle !== 0 && ariary(r.regle)),
              el('td.text-right', ariary(solde)),
            );
          }),
          pieces.length === 0 && el('tr', el('td', { colspan: 6 }, 'Aucune opération')),
        ),
      ),
      el('p.help-block', 'Solde positif : reste à payer. Solde négatif : trop payé, à rembourser ou à utiliser sur une autre facture.'),
    );
  };
}
