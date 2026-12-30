// Onglet "Factures et devis" de la fiche personne : la personne est le client des ventes (vues VENTE_FACTURE_LIB et
// VENTE_COMMANDE_LIB).

import { Component, input } from '@angular/core';
import { BLOCS, Bouton, ColonnesTableau, apj, ariary, attention, bouton, charger, info, somme } from '../../apj';
import { VENTE } from '../commerce/commun';
import { Releve } from '../commerce/releve';

@Component({
  imports: [BLOCS, Releve],
  templateUrl: './personne-factures.html',
  host: { class: 'box-body' },
})
export class PersonneFactures {
  readonly id = input.required<string>();
  protected readonly vente = VENTE;

  protected readonly d = charger(async () => {
    const id = this.id();
    const [{ objet: personne }, factures, devis] = await Promise.all([
      apj.objet('personne.PersonneLib', id),
      apj.tout('vente.FactureLib', { eq_id_client: id, eq_type_facture: 'FACTURE', ordre: 'date_facture desc, id desc' }),
      apj.tout('vente.CommandeLib', { eq_id_client: id, ordre: 'date_commande desc, id desc' }),
    ]);
    const du = somme(
      factures.filter((f) => f.montant_reste > 0),
      'montant_reste',
    );
    const avoir = -somme(
      factures.filter((f) => f.montant_reste < 0),
      'montant_reste',
    );
    const messages = [
      du > 0 && attention(`Reste dû : **${ariary(du)}**`),
      avoir > 0 && info(`Avoir disponible (à rembourser, ou à utiliser sur une facture) : **${ariary(avoir)}**`),
    ];
    const habitant = () => personne.statut === 'Resident';
    const boutons: Bouton[] = [
      { ...bouton('Nouvelle vente', 'vente/facture-saisie', { id_client: id }), si: habitant },
      { ...bouton('Nouveau devis', 'vente/commande-saisie', { id_client: id }), style: 'secondary', si: habitant },
      { ...bouton('Régler ses factures', 'vente/reglement', { id }), style: 'secondary', si: () => du > 0 },
    ];
    return { factures, devis, messages, boutons };
  });

  protected readonly factures: ColonnesTableau = {
    colonnes: {
      numero_lib: 'N°',
      date_facture: 'Date',
      nom_commune: 'Commune',
      montant_ttc: 'Montant TTC',
      montant_reste: 'Reste à payer',
      situation: 'Paiement',
      livraison: 'Livraison',
    },
    liens: { numero_lib: 'vente/facture-fiche' },
  };
  protected readonly devis: ColonnesTableau = {
    colonnes: { numero: 'N°', date_commande: 'Date', nom_commune: 'Commune', montant_ttc: 'Montant TTC', situation: 'Situation' },
    liens: { numero: 'vente/commande-fiche' },
  };
}
