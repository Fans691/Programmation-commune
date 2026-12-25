// Demandes d'achat des services de la commune : liste, saisie, fiche (approbation, suivi de la commande).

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
  tableau,
  validation,
} from '../../apj';
import { ARTICLE_ACHETE, COMMUNE, brouillon, montantHt, quantite, valide } from '../commerce/commun';

/** achat/demande-liste : demandes d'achat (vue ACHAT_DEMANDE_LIB). */
export const DemandeListe = pageListe({
  titre: "Demandes d'achat",
  classe: 'achat.DemandeLib',
  criteres: {
    numero: 'Numéro',
    service_demandeur: 'Service',
    objet: 'Objet',
    date_demande: intervalle('Date du', 'au'),
    situation: choix(
      'Situation',
      ['', 'Toutes'],
      ['À approuver', 'À approuver'],
      ['À commander', 'À commander'],
      ['En partie', 'Commandée en partie'],
      ['Commandée', 'Commandée'],
      ['Refusée', 'Refusée'],
    ),
    id_commune: COMMUNE,
  },
  colonnes: {
    numero: 'N°',
    date_demande: 'Date',
    service_demandeur: 'Service',
    objet: 'Objet',
    date_besoin: 'Besoin le',
    montant_ht: 'Estimation (Ar)',
    situation: 'Situation',
  },
  liens: { numero: 'achat/demande-fiche' },
  ordre: 'date_demande desc, id desc',
  boutons: [bouton("Nouvelle demande d'achat", 'achat/demande-saisie')],
});

/** achat/demande-saisie : creation, et modification tant que la demande n'est pas approuvee. */
export const DemandeSaisie = pageSaisieLignes({
  titre: "Nouvelle demande d'achat",
  titreModif: "Modification d'une demande d'achat",
  classe: 'achat.Demande',
  champs: {
    id_commune: COMMUNE,
    service_demandeur: 'Service demandeur (état civil, voirie, école...)',
    objet: 'Objet de la demande',
    date_demande: { libelle: 'Date de la demande', defaut: aujourdhui },
    date_besoin: 'Besoin pour le',
    remarque: 'Remarque',
  },
  lignes: {
    titre: 'Articles demandés',
    classe: 'achat.DemandeLigne',
    liaison: 'id_demande',
    champs: {
      id_article: { ...ARTICLE_ACHETE, largeur: '35%' },
      designation: { libelle: 'Désignation', largeur: '30%' },
      quantite: { libelle: 'Quantité', defaut: '1' },
      prix_unitaire: 'Prix estimé (Ar)',
    },
    calculs: { montant: ['Estimation', (l) => ariary(montantHt(l))] },
    totaux: (lignes) => [['Total estimé', ariary(lignes.reduce((s, l) => s + montantHt(l), 0))]],
  },
  retour: 'achat/demande-fiche',
});

/** Onglet « Articles » : demande, deja commande, reste a commander. */
async function Articles(id: string): Promise<Enfant> {
  const lignes = await apj.tout('achat.DemandeLigneLib', { eq_id_demande: id, ordre: 'id' });
  return el(
    'div.box-body',
    tableau(
      {
        colonnes: {
          designation: 'Article',
          demande: 'Demandé',
          prix_unitaire: 'Prix estimé (Ar)',
          montant_ht: 'Estimation (Ar)',
          quantite_commandee: 'Commandé',
          reste_a_commander: 'Reste à commander',
        },
      },
      lignes.map((l) => ({ ...l, demande: quantite(l) })),
      { condense: true },
    ),
  );
}

/** achat/demande-fiche : approbation ou refus, puis commande en une ou plusieurs fois. */
export const DemandeFiche = pageFiche({
  titre: (d) => "Demande d'achat " + d.numero,
  classe: 'achat.DemandeLib',
  retour: 'achat/demande-liste',
  bandeau: (d) => {
    if (brouillon(d))
      return el('div.alert.alert-warning', 'Demande de ', el('b', ariary(d.montant_ht)), ' (estimation) à approuver ou à refuser.');
    if (valide(d) && d.reste_a_commander > 0) {
      return el(
        'div.alert.alert-info',
        'Demande approuvée : elle se commande en une ou plusieurs fois, chez un ou plusieurs fournisseurs.',
      );
    }
    return null;
  },
  champs: {
    objet: 'Objet',
    service_demandeur: 'Service demandeur',
    nom_commune: 'Commune',
    date_demande: 'Date de la demande',
    date_besoin: 'Besoin pour le',
    montant_ht: 'Estimation (Ar)',
    situation: 'Situation',
    remarque: 'Remarque',
  },
  modifier: 'achat/demande-saisie',
  supprimer: { classe: 'achat.Demande', question: 'Supprimer cette demande ?' },
  modifiable: brouillon,
  boutons: [
    annulation('Refuser', 'achat.Demande', 'Refuser cette demande ?', brouillon),
    annulation('Annuler', 'achat.Demande', 'Annuler cette demande approuvée ?', valide),
    validation('Approuver', 'achat.Demande', 'Approuver cette demande ? Elle ne sera plus modifiable.', brouillon),
    { ...bouton('Commander', 'achat/commande-saisie', (d) => ({ id_demande: d.id })), si: (d) => valide(d) && d.reste_a_commander > 0 },
  ],
  onglets: [
    onglet('articles', 'Articles', Articles),
    onglet(
      'commandes',
      'Bons de commande',
      ongletListe({
        classe: 'achat.CommandeLib',
        filtres: (id) => ({ eq_id_demande: id }),
        ordre: 'date_commande, id',
        colonnes: {
          numero: 'N°',
          date_commande: 'Date',
          nom_fournisseur: 'Fournisseur',
          montant_ttc: 'Montant TTC',
          reception: 'Réception',
          facturation: 'Facturation',
        },
        liens: { numero: 'achat/commande-fiche' },
        outils: false,
        vide: 'Aucun bon de commande',
      }),
    ),
  ],
});
