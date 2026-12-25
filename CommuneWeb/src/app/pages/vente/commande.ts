// Devis des clients, qui deviennent des commandes une fois confirmes : liste, saisie, fiche.

import {
  Enfant,
  annulation,
  apj,
  ariary,
  aujourdhui,
  bouton,
  choix,
  el,
  intervalle,
  onglet,
  ongletListe,
  pageFiche,
  pageListe,
  pageSaisieLignes,
  validation,
} from '../../apj';
import {
  ARTICLE_VENDU,
  CLIENT,
  COMMUNE,
  FICHE_CLIENT,
  MONTANT_TTC,
  PRIX,
  brouillon,
  tableauArticles,
  totaux,
  valide,
} from '../commerce/commun';
import { clientImprime, documentImprime } from '../commerce/document';

/** vente/commande-liste : devis et commandes (vue VENTE_COMMANDE_LIB). */
export const CommandeListe = pageListe({
  titre: 'Devis et commandes des clients',
  classe: 'vente.CommandeLib',
  criteres: {
    numero: 'Numéro',
    nom_client: 'Client',
    date_commande: intervalle('Date du', 'au'),
    situation: choix(
      'Situation',
      ['', 'Toutes'],
      ['Devis', 'Devis'],
      ['À facturer', 'À facturer'],
      ['En partie', 'Facturée en partie'],
      ['Facturée', 'Facturée'],
      ['Annulée', 'Annulée'],
    ),
    id_commune: COMMUNE,
  },
  colonnes: {
    numero: 'N°',
    date_commande: 'Date',
    nom_client: 'Client',
    date_validite: 'Valable jusqu’au',
    montant_ttc: 'Montant TTC',
    situation: 'Situation',
  },
  liens: { numero: 'vente/commande-fiche', nom_client: FICHE_CLIENT },
  somme: { montant_ttc: 'Total TTC (Ar)' },
  ordre: 'date_commande desc, id desc',
  boutons: [bouton('Nouveau devis', 'vente/commande-saisie')],
});

/** vente/commande-saisie : nouveau devis (?id_client=) et modification d'un devis non confirme. */
export const CommandeSaisie = pageSaisieLignes({
  titre: 'Nouveau devis',
  titreModif: "Modification d'un devis",
  classe: 'vente.Commande',
  champs: {
    id_commune: COMMUNE,
    id_client: CLIENT,
    date_commande: { libelle: 'Date du devis', defaut: aujourdhui },
    date_validite: 'Valable jusqu’au',
    remarque: 'Remarque',
  },
  lignes: {
    titre: 'Articles et services',
    classe: 'vente.CommandeLigne',
    liaison: 'id_commande',
    champs: { id_article: ARTICLE_VENDU, ...PRIX },
    calculs: { montant: MONTANT_TTC },
    totaux,
  },
  retour: 'vente/commande-fiche',
});

/** Onglet « Articles » : ce qui est deja facture. */
async function Articles(id: string): Promise<Enfant> {
  const lignes = await apj.tout('vente.CommandeLigneLib', { eq_id_commande: id, ordre: 'id' });
  return el('div.box-body', tableauArticles(lignes, { quantite_facturee: 'Facturé', reste_a_facturer: 'Reste à facturer' }));
}

async function DocumentCommande(id: string): Promise<Enfant> {
  const [{ objet: d }, lignes] = await Promise.all([
    apj.objet('vente.CommandeLib', id),
    apj.tout('vente.CommandeLigneLib', { eq_id_commande: id, ordre: 'id' }),
  ]);
  return documentImprime({
    titre: valide(d) ? 'COMMANDE' : 'DEVIS',
    numero: d.numero,
    id_commune: d.id_commune,
    infos: [
      ['Date', d.date_commande],
      ['Valable jusqu’au', d.date_validite],
    ],
    tiers: await clientImprime(d.id_client),
    lignes,
    arrete: valide(d) ? 'Arrêtée la présente commande à la somme de' : 'Arrêté le présent devis à la somme de',
    remarque: d.remarque,
    signatures: ['Bon pour accord, le client', 'Pour la commune'],
    filigrane: d.etat === 0 ? 'ANNULÉ' : null,
  });
}

/** vente/commande-fiche : devis ou commande, factures faites a partir d'elle. */
export const CommandeFiche = pageFiche({
  titre: (d) => (valide(d) ? 'Commande ' : 'Devis ') + d.numero,
  classe: 'vente.CommandeLib',
  retour: 'vente/commande-liste',
  bandeau: (d) => {
    if (brouillon(d))
      return el(
        'div.alert.alert-info',
        'Devis de ',
        el('b', ariary(d.montant_ttc)),
        '. Une fois accepté par le client, confirmez-le : il devient une commande et se facture.',
      );
    if (valide(d) && d.reste_a_facturer > 0)
      return el('div.alert.alert-warning', 'Commande confirmée, à facturer en une ou plusieurs fois.');
    return null;
  },
  champs: {
    nom_client: 'Client',
    nom_commune: 'Commune',
    date_commande: 'Date',
    date_validite: 'Valable jusqu’au',
    montant_ht: 'Montant HT (Ar)',
    montant_ttc: 'Montant TTC (Ar)',
    situation: 'Situation',
    remarque: 'Remarque',
  },
  liens: { nom_client: FICHE_CLIENT },
  modifier: 'vente/commande-saisie',
  supprimer: { classe: 'vente.Commande', question: 'Supprimer ce devis ?' },
  modifiable: brouillon,
  boutons: [
    annulation('Annuler', 'vente.Commande', 'Annuler ce document ?', (d) => d.etat !== 0),
    validation(
      'Confirmer la commande',
      'vente.Commande',
      'Le client accepte ce devis ? Il devient une commande et ne sera plus modifiable.',
      brouillon,
    ),
    { ...bouton('Facturer', 'vente/facture-saisie', (d) => ({ id_commande: d.id })), si: (d) => valide(d) && d.reste_a_facturer > 0 },
  ],
  onglets: [
    onglet('articles', 'Articles', Articles),
    onglet(
      'factures',
      'Factures',
      ongletListe({
        classe: 'vente.FactureLib',
        filtres: (id) => ({ eq_id_commande: id }),
        ordre: 'date_facture, id',
        colonnes: {
          numero_lib: 'N°',
          date_facture: 'Date',
          montant_ttc: 'Montant TTC',
          montant_reste: 'Reste à payer',
          situation: 'Paiement',
          livraison: 'Livraison',
        },
        liens: { numero_lib: 'vente/facture-fiche' },
        outils: false,
        vide: 'Aucune facture',
      }),
    ),
    onglet('document', 'Document (impression)', DocumentCommande),
  ],
});
