// Bons de commande aux fournisseurs : liste, saisie, fiche, et reception des articles commandes.

import {
  ChampLigne,
  Enfant,
  ParamsPage,
  annulation,
  apj,
  ariary,
  aujourdhui,
  bouton,
  choix,
  el,
  formulaireLignes,
  intervalle,
  liste,
  nombre,
  onglet,
  ongletListe,
  pageFiche,
  pageListe,
  pageSaisieLignes,
  titre,
  validation,
} from '../../apj';
import { ARTICLE_ACHETE, COMMUNE, MONTANT_TTC, PRIX, brouillon, quantite, tableauArticles, totaux, valide } from '../commerce/commun';
import { documentImprime } from '../commerce/document';

/** Liste des fournisseurs actifs. */
export const FOURNISSEUR = liste('Fournisseur', 'achat.Fournisseur', 'nom', { criteres: { eq_actif: 1 } });

/** achat/commande-liste : bons de commande, reception et facturation (vue ACHAT_COMMANDE_LIB). */
export const CommandeListe = pageListe({
  titre: 'Bons de commande',
  classe: 'achat.CommandeLib',
  criteres: {
    numero: 'Numéro',
    nom_fournisseur: 'Fournisseur',
    date_commande: intervalle('Date du', 'au'),
    reception: choix(
      'Réception',
      ['', 'Toutes'],
      ['Brouillon', 'Brouillon'],
      ['À recevoir', 'À recevoir'],
      ['En partie', 'En partie'],
      ['Reçue', 'Reçue'],
      ['Annulée', 'Annulée'],
    ),
    facturation: choix('Facturation', ['', 'Toutes'], ['À facturer', 'À facturer'], ['En partie', 'En partie'], ['Facturée', 'Facturée']),
    id_commune: COMMUNE,
  },
  colonnes: {
    numero: 'N°',
    date_commande: 'Date',
    nom_fournisseur: 'Fournisseur',
    date_livraison: 'Livraison prévue',
    montant_ttc: 'Montant TTC',
    reception: 'Réception',
    facturation: 'Facturation',
  },
  liens: { numero: 'achat/commande-fiche', nom_fournisseur: { page: 'achat/fournisseur-fiche', valeur: 'id_fournisseur' } },
  somme: { montant_ttc: 'Total TTC (Ar)' },
  ordre: 'date_commande desc, id desc',
  boutons: [bouton('Nouveau bon de commande', 'achat/commande-saisie')],
});

/** article d'une ligne de demande d'achat : il ne se change pas */
const ARTICLE: ChampLigne = { ...ARTICLE_ACHETE, fige: (l) => !!l.id_demande_ligne };

/** achat/commande-saisie : bon de commande direct, ou d'apres une demande approuvee (?id_demande= : reste a commander). */
export const CommandeSaisie = pageSaisieLignes({
  titre: 'Nouveau bon de commande',
  titreModif: "Modification d'un bon de commande",
  classe: 'achat.Commande',
  champs: {
    id_commune: COMMUNE,
    id_fournisseur: FOURNISSEUR,
    date_commande: { libelle: 'Date de la commande', defaut: aujourdhui },
    date_livraison: 'Livraison prévue le',
    remarque: 'Remarque (imprimée sur le bon)',
  },
  lignes: {
    titre: 'Articles commandés',
    classe: 'achat.CommandeLigne',
    lecture: 'achat.CommandeLigneLib',
    liaison: 'id_commande',
    champs: { id_article: ARTICLE, ...PRIX },
    calculs: { montant: MONTANT_TTC },
    totaux,
  },
  depart: async (p) => {
    if (!p['id_demande']) return null;
    const [{ objet: demande }, lignes] = await Promise.all([
      apj.objet('achat.Demande', p['id_demande']),
      apj.tout('achat.DemandeLigneLib', { eq_id_demande: p['id_demande'], ordre: 'id' }),
    ]);
    return {
      entete: { id_demande: demande.id, id_commune: demande.id_commune },
      lignes: lignes
        .filter((l) => l.reste_a_commander > 0)
        .map((l) => ({
          id_article: l.id_article,
          id_demande_ligne: l.id,
          designation: l.designation,
          quantite: l.reste_a_commander,
          prix_unitaire: l.prix_unitaire,
          remise: 0,
          tva: 0,
        })),
    };
  },
  retour: 'achat/commande-fiche',
});

/** Onglet « Articles » : commande, recu, facture. */
async function Articles(id: string): Promise<Enfant> {
  const lignes = await apj.tout('achat.CommandeLigneLib', { eq_id_commande: id, ordre: 'id' });
  return el('div.box-body', tableauArticles(lignes, { quantite_recue: 'Reçu', quantite_facturee: 'Facturé' }));
}

async function DocumentCommande(id: string): Promise<Enfant> {
  const [{ objet: d }, lignes] = await Promise.all([
    apj.objet('achat.CommandeLib', id),
    apj.tout('achat.CommandeLigneLib', { eq_id_commande: id, ordre: 'id' }),
  ]);
  const { objet: f } = await apj.objet('achat.Fournisseur', d.id_fournisseur);
  return documentImprime({
    titre: 'BON DE COMMANDE',
    numero: d.numero,
    id_commune: d.id_commune,
    infos: [
      ['Date', d.date_commande],
      ['Livraison prévue le', d.date_livraison],
      ["Demande d'achat", d.numero_demande],
    ],
    tiers: { titre: 'Fournisseur', lignes: [f.nom, f.adresse, f.telephone, f.nif && 'NIF ' + f.nif, f.stat && 'STAT ' + f.stat] },
    lignes,
    arrete: 'Arrêté le présent bon de commande à la somme de',
    remarque: d.remarque,
    signatures: ['Le fournisseur', 'Le Maire'],
    filigrane: d.etat === 1 ? 'BROUILLON' : d.etat === 0 ? 'ANNULÉ' : null,
  });
}

/** achat/commande-fiche : validation, receptions, factures. */
export const CommandeFiche = pageFiche({
  titre: (d) => 'Bon de commande ' + d.numero,
  classe: 'achat.CommandeLib',
  retour: 'achat/commande-liste',
  bandeau: (d) => {
    if (brouillon(d))
      return el(
        'div.alert.alert-warning',
        'Brouillon de ',
        el('b', ariary(d.montant_ttc)),
        '. Validez le bon avant de l’envoyer au fournisseur ; il ne sera plus modifiable.',
      );
    if (!valide(d)) return el('div.alert.alert-warning', 'Bon de commande annulé.');
    if (d.reste_a_recevoir > 0)
      return el('div.alert.alert-info', 'Commande en attente de réception : enregistrez chaque livraison du fournisseur, même partielle.');
    if (d.reste_a_facturer > 0) return el('div.alert.alert-info', 'Tout est reçu. Il reste à enregistrer la facture du fournisseur.');
    return el('div.alert.alert-success', 'Commande reçue et facturée.');
  },
  champs: {
    nom_fournisseur: 'Fournisseur',
    nom_commune: 'Commune',
    date_commande: 'Date',
    date_livraison: 'Livraison prévue le',
    numero_demande: "Demande d'achat",
    montant_ht: 'Montant HT (Ar)',
    montant_ttc: 'Montant TTC (Ar)',
    reception: 'Réception',
    facturation: 'Facturation',
    remarque: 'Remarque',
  },
  liens: {
    nom_fournisseur: { page: 'achat/fournisseur-fiche', valeur: 'id_fournisseur' },
    numero_demande: { page: 'achat/demande-fiche', valeur: 'id_demande' },
  },
  modifier: 'achat/commande-saisie',
  supprimer: { classe: 'achat.Commande', question: 'Supprimer ce bon de commande ?' },
  modifiable: brouillon,
  boutons: [
    annulation(
      'Annuler',
      'achat.Commande',
      'Annuler ce bon de commande ? Ses articles seront de nouveau à commander.',
      (d) => d.etat !== 0,
    ),
    validation('Valider', 'achat.Commande', 'Valider ce bon de commande ? Il ne sera plus modifiable.', brouillon),
    {
      ...bouton('Enregistrer la facture', 'achat/facture-saisie', (d) => ({ id_commande: d.id })),
      style: 'secondary',
      si: (d) => valide(d) && d.reste_a_facturer > 0,
    },
    { ...bouton('Réceptionner', 'achat/reception-saisie', (d) => ({ id_commande: d.id })), si: (d) => valide(d) && d.reste_a_recevoir > 0 },
  ],
  onglets: [
    onglet('articles', 'Articles', Articles),
    onglet(
      'receptions',
      'Réceptions',
      ongletListe({
        classe: 'stock.BonLigneLib',
        filtres: (id) => ({ eq_id_commande_achat: id }),
        ordre: 'date_bon, id',
        colonnes: { numero: 'Bon', date_bon: 'Date', designation: 'Article', quantite: 'Quantité reçue', etat_lib: 'État' },
        liens: { numero: { page: 'stock/bon-fiche', valeur: 'id_bon' } },
        outils: false,
        vide: 'Aucune réception',
      }),
    ),
    onglet(
      'factures',
      'Factures',
      ongletListe({
        classe: 'achat.FactureLib',
        filtres: (id) => ({ eq_id_commande: id }),
        ordre: 'date_facture, id',
        colonnes: {
          numero: 'N°',
          reference: 'Facture du fournisseur',
          date_facture: 'Date',
          montant_ttc: 'Montant TTC',
          montant_reste: 'Reste à payer',
          situation: 'Paiement',
        },
        liens: { numero: 'achat/facture-fiche' },
        outils: false,
        vide: 'Aucune facture',
      }),
    ),
    onglet('document', 'Document (impression)', DocumentCommande),
  ],
});

// ===================== reception =====================

const RECEPTION = pageSaisieLignes({
  titre: '',
  classe: 'achat.Reception',
  champs: {
    date_bon: { libelle: 'Date de réception', defaut: aujourdhui },
    reference: 'N° du bon de livraison du fournisseur',
    remarque: 'Remarque (état des articles...)',
  },
  lignes: {
    titre: 'Articles reçus',
    classe: 'stock.BonLigne',
    liaison: 'id_bon',
    fixes: true,
    requis: 'quantite',
    champs: {
      designation: { libelle: 'Article', saisie: 'affiche' },
      commande: { libelle: 'Commandé', saisie: 'affiche' },
      quantite_recue: { libelle: 'Déjà reçu', saisie: 'affiche' },
      reste: { libelle: 'Reste à recevoir', saisie: 'affiche' },
      quantite: { libelle: 'Quantité reçue', largeur: '15%' },
    },
  },
  depart: async (p) => {
    const lignes = await apj.tout('achat.CommandeLigneLib', { eq_id_commande: p['id_commande'], ordre: 'id' });
    return {
      entete: { id_commande_achat: p['id_commande'] },
      lignes: lignes
        .filter((l) => l.reste_a_recevoir > 0)
        .map((l) => ({
          id_article: l.id_article,
          id_commande_ligne: l.id,
          designation: l.designation,
          commande: quantite(l),
          quantite_recue: nombre(l.quantite_recue),
          reste: nombre(l.reste_a_recevoir),
          quantite: l.reste_a_recevoir,
        })),
    };
  },
  retour: 'stock/bon-fiche',
});

/** achat/reception-saisie : reception de tout ou partie d'un bon de commande (?id_commande=). */
export async function ReceptionSaisie(p: ParamsPage): Promise<Enfant> {
  const { objet: d } = await apj.objet('achat.CommandeLib', p['id_commande'] ?? '');
  return [
    titre('Réception du bon de commande ' + d.numero, 'achat/commande-fiche', { id: d.id }),
    el(
      'div.alert.alert-info',
      'Fournisseur : ',
      el('b', d.nom_fournisseur),
      '. Saisissez ce qui est réellement reçu : les articles entrent en stock. Pour un service, la réception atteste que le travail est fait.',
    ),
    await formulaireLignes(RECEPTION, undefined, p),
  ];
}

/** achat/reception-liste : bons de reception (vue STOCK_BON_LIB). */
export const ReceptionListe = pageListe({
  titre: 'Réceptions des fournisseurs',
  texte:
    "Une réception s'enregistre depuis la fiche du bon de commande (bouton « Réceptionner ») ; une facture sans bon de commande reçoit elle-même ses articles.",
  classe: 'stock.BonLib',
  filtres: { eq_type_bon: 'RECEPTION' },
  criteres: {
    numero: 'Numéro',
    nom_tiers: 'Fournisseur',
    numero_origine: 'Commande ou facture',
    date_bon: intervalle('Date du', 'au'),
    etat: choix('État', ['', 'Tous'], ['11', 'Validé'], ['0', 'Annulé']),
    id_commune: COMMUNE,
  },
  colonnes: {
    numero: 'N°',
    date_bon: 'Date',
    nom_tiers: 'Fournisseur',
    numero_origine: 'Commande ou facture',
    reference: 'Bon du fournisseur',
    nb_article: 'Articles',
    etat_lib: 'État',
  },
  liens: { numero: 'stock/bon-fiche' },
  ordre: 'date_bon desc, id desc',
  boutons: [{ ...bouton('Commandes à recevoir', 'achat/commande-liste', { crit_reception: 'À recevoir' }), style: 'secondary' }],
});
