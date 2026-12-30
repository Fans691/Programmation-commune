// Factures des fournisseurs : liste, saisie, fiche (articles, paiements, avoirs) et avoir.

import {
  ChampLigne,
  Ligne,
  apj,
  ariary,
  attention,
  aujourdhui,
  bouton,
  choix,
  contenu,
  info,
  intervalle,
  nombre,
  onglet,
  ongletListe,
  pageFiche,
  pageListe,
  pageSaisieLignes,
  validation,
} from '../../apj';
import {
  ACHAT,
  ARTICLE_ACHETE,
  COMMUNE,
  MONTANT_TTC,
  PRIX,
  brouillon,
  messageFacture,
  montantTtc,
  ongletPaiements,
  pagePaiement,
  pageReglement,
  totaux,
  valide,
} from '../commerce/commun';
import { TableauArticles } from '../commerce/tableau-articles';
import { LIGNES_AVOIR, ligneAvoir } from '../vente/facture';
import { FOURNISSEUR } from './commande';

/** achat/facture-liste : factures des fournisseurs et leur paiement (vue ACHAT_FACTURE_LIB). */
export const FactureListe = pageListe({
  titre: 'Factures des fournisseurs',
  classe: 'achat.FactureLib',
  filtres: { eq_type_facture: 'FACTURE' },
  criteres: {
    numero: 'Numéro',
    nom_fournisseur: 'Fournisseur',
    date_facture: intervalle('Date du', 'au'),
    date_echeance: intervalle('Échéance du', 'au'),
    situation: choix(
      'Paiement',
      ['', 'Tous'],
      ['Brouillon', 'Brouillon'],
      ['Impayée', 'Impayée'],
      ['Payée en partie', 'Payée en partie'],
      ['Soldée', 'Soldée'],
      ['À rembourser', 'À rembourser'],
    ),
    id_commune: COMMUNE,
  },
  colonnes: {
    numero: 'N°',
    date_facture: 'Date',
    nom_fournisseur: 'Fournisseur',
    date_echeance: 'Échéance',
    montant_ttc: 'Montant TTC',
    montant_reste: 'Reste à payer',
    situation: 'Paiement',
  },
  liens: { numero: 'achat/facture-fiche', nom_fournisseur: { page: 'achat/fournisseur-fiche', valeur: 'id_fournisseur' } },
  somme: { montant_ttc: 'Total TTC (Ar)', montant_reste: 'Reste à payer (Ar)' },
  ordre: 'date_facture desc, id desc',
  boutons: [bouton('Nouvelle facture', 'achat/facture-saisie')],
});

/** article d'une ligne de bon de commande : il ne se change pas */
const ARTICLE: ChampLigne = { ...ARTICLE_ACHETE, fige: (l) => !!l.id_commande_ligne };

/**
 * achat/facture-saisie : facture recue. ?id_commande= : ce qui est recu et pas encore facture (a defaut, ce qui est
 * commande), au prix du bon de commande. Sans bon de commande : petite depense, ses articles entrent en stock a la validation.
 */
export const FactureSaisie = pageSaisieLignes({
  titre: "Nouvelle facture d'un fournisseur",
  titreModif: "Modification d'une facture d'un fournisseur",
  texte:
    'Avec un bon de commande, la facture se valide seulement pour ce qui est reçu. Sans bon de commande (petite dépense), sa validation fait entrer les articles en stock.',
  classe: 'achat.Facture',
  champs: {
    id_commune: COMMUNE,
    id_fournisseur: FOURNISSEUR,
    date_facture: { libelle: 'Date de la facture', defaut: aujourdhui },
    date_echeance: 'Échéance de paiement (vide = le jour même)',
    remarque: 'Remarque',
  },
  lignes: {
    titre: 'Articles et services facturés',
    classe: 'achat.FactureLigne',
    lecture: 'achat.FactureLigneLib',
    liaison: 'id_facture',
    champs: { id_article: ARTICLE, ...PRIX },
    calculs: { montant: MONTANT_TTC },
    totaux,
  },
  depart: async (p) => {
    if (!p['id_commande']) return null;
    const [{ objet: commande }, lignes] = await Promise.all([
      apj.objet('achat.Commande', p['id_commande']),
      apj.tout('achat.CommandeLigneLib', { eq_id_commande: p['id_commande'], ordre: 'id' }),
    ]);
    const recu = (l: Ligne) => Math.max(0, l.quantite_recue - l.quantite_facturee);
    const toutRecu = lignes.some((l) => recu(l) > 0);
    return {
      entete: { id_commande: commande.id, id_commune: commande.id_commune, id_fournisseur: commande.id_fournisseur },
      lignes: lignes
        .map((l) => ({
          id_article: l.id_article,
          id_commande_ligne: l.id,
          designation: l.designation,
          quantite: toutRecu ? recu(l) : l.reste_a_facturer,
          prix_unitaire: l.prix_unitaire,
          remise: l.remise,
          tva: l.tva,
        }))
        .filter((l) => l.quantite > 0),
    };
  },
  retour: 'achat/facture-fiche',
});

/** Onglet « Articles » : lignes de la facture, avec l'ecart de prix par rapport au bon de commande. */
const articles = contenu(TableauArticles, async (id) => {
  const lignes = await apj.tout('achat.FactureLigneLib', { eq_id_facture: id, ordre: 'id' });
  const facture = lignes[0]?.type_facture === 'FACTURE';
  const ecarts = lignes
    .filter((l) => facture && l.ecart_prix !== 0)
    .map((l) => {
      const ecart = (l.ecart_prix > 0 ? '+' : '') + nombre(l.ecart_prix);
      return `${l.designation} facturé ${ariary(l.prix_unitaire)}, commandé ${ariary(l.prix_commande)} (${ecart} Ar)`;
    });
  const suivi: Record<string, string> = facture && valide(lignes[0]) ? { quantite_avoir: 'Repris (avoir)' } : {};
  return { lignes, suivi, message: ecarts.length > 0 && attention(`Prix différent du bon de commande : ${ecarts.join(' ; ')}.`) };
});

/** achat/facture-fiche : validation, paiement, avoir. */
export const FactureFiche = pageFiche({
  titre: (f) => 'Facture fournisseur ' + f.numero,
  classe: 'achat.FactureLib',
  retour: 'achat/facture-liste',
  message: (f) => {
    if (!brouillon(f)) return messageFacture(ACHAT, f);
    const suite = f.id_commande
      ? 'La validation vérifie que tout ce qui est facturé est reçu.'
      : 'Facture sans bon de commande : sa validation fait entrer les articles en stock.';
    return attention(`Brouillon de **${ariary(f.montant_ttc)}**. ${suite}`);
  },
  champs: {
    nom_fournisseur: 'Fournisseur',
    nom_commune: 'Commune',
    date_facture: 'Date',
    date_echeance: 'Échéance',
    numero_commande: 'Bon de commande',
    montant_ttc: 'Montant TTC (Ar)',
    montant_avoir: 'Avoirs (Ar)',
    montant_paye: 'Payé (Ar)',
    montant_reste: 'Reste à payer (Ar)',
    situation: 'Paiement',
    remarque: 'Remarque',
  },
  liens: {
    nom_fournisseur: { page: 'achat/fournisseur-fiche', valeur: 'id_fournisseur' },
    numero_commande: { page: 'achat/commande-fiche', valeur: 'id_commande' },
  },
  modifier: 'achat/facture-saisie',
  supprimer: { classe: 'achat.Facture', question: 'Supprimer ce brouillon ?' },
  modifiable: brouillon,
  boutons: [
    validation('Valider', 'achat.Facture', 'Valider cette facture ? Elle ne sera plus modifiable et pourra être payée.', brouillon),
    {
      ...bouton('Enregistrer un avoir', 'achat/avoir-saisie', (f) => ({ id_facture: f.id })),
      style: 'secondary',
      si: (f) => valide(f) && f.reste_avoir > 0,
    },
    { ...bouton('Remboursement reçu', 'achat/paiement-saisie', (f) => ({ id_facture: f.id })), si: (f) => f.montant_reste < 0 },
    { ...bouton('Payer', 'achat/paiement-saisie', (f) => ({ id_facture: f.id })), si: (f) => f.montant_reste > 0 },
  ],
  onglets: [
    onglet('articles', 'Articles', articles),
    onglet('paiements', 'Paiements', ongletPaiements(ACHAT)),
    onglet(
      'avoirs',
      'Avoirs',
      ongletListe({
        classe: 'achat.FactureLib',
        filtres: (id) => ({ eq_id_facture_origine: id }),
        ordre: 'date_facture, id',
        colonnes: { numero: 'N°', date_facture: 'Date', montant_ttc: 'Montant TTC', remarque: 'Motif' },
        liens: { numero: 'achat/avoir-fiche' },
        outils: false,
        vide: 'Aucun avoir',
      }),
    ),
    onglet(
      'stock',
      'Entrée en stock',
      ongletListe({
        classe: 'stock.BonLib',
        filtres: (id) => ({ eq_id_facture_achat: id }),
        ordre: 'date_bon, id',
        colonnes: { numero: 'Bon', type_lib: 'Opération', date_bon: 'Date', nb_article: 'Articles', etat_lib: 'État' },
        liens: { numero: 'stock/bon-fiche' },
        outils: false,
        vide: 'Aucun bon : avec un bon de commande, les articles sont entrés en stock par ses réceptions',
      }),
    ),
  ],
});

/** achat/paiement-saisie : paiement ou remboursement recu d'une facture (?id_facture=). */
export const PaiementSaisie = pagePaiement(ACHAT);

/** achat/reglement : un versement pour plusieurs factures d'un fournisseur (?id=). */
export const Reglement = pageReglement(ACHAT);

// ===================== avoir =====================

/** achat/avoir-saisie : avoir recu sur une facture validee (?id_facture=). */
export const AvoirSaisie = pageSaisieLignes(async ({ id_facture }) => {
  const [{ objet: f }, lignes] = await Promise.all([
    apj.objet('achat.FactureLib', id_facture),
    apj.tout('achat.FactureLigneLib', { eq_id_facture: id_facture, ordre: 'id' }),
  ]);
  return {
    titre: 'Avoir sur la facture ' + f.numero,
    precedent: { page: 'achat/facture-fiche', params: { id: f.id } },
    message: info(
      `Fournisseur : **${f.nom_fournisseur}**, reste à payer ${ariary(f.montant_reste)}. L'avoir diminue ce que la commune doit ; si la facture est déjà payée, le fournisseur rembourse ou l'avoir sert à payer une autre de ses factures.`,
    ),
    classe: 'achat.Avoir',
    champs: {
      date_facture: { libelle: "Date de l'avoir", defaut: aujourdhui },
      retour_stock: {
        ...choix(
          'Articles',
          ['1', 'Rendus au fournisseur : ils sortent du stock'],
          ['0', 'Gardés par la commune (erreur de prix, geste commercial)'],
        ),
        defaut: '1',
      },
      remarque: 'Motif (obligatoire)',
    },
    lignes: {
      titre: 'Articles repris',
      classe: 'achat.FactureLigne',
      liaison: 'id_facture',
      fixes: true,
      requis: 'quantite',
      champs: LIGNES_AVOIR,
      calculs: { montant: MONTANT_TTC },
      totaux: (lignes) => [["Montant de l'avoir", ariary(lignes.reduce((s, l) => s + montantTtc(l), 0))]],
    },
    depart: () => ({ entete: { id_facture_origine: f.id }, lignes: lignes.filter((l) => l.reste_avoir > 0).map(ligneAvoir) }),
    question: 'Enregistrer cet avoir ? Il est définitif et ne se modifie plus.',
    retour: 'achat/avoir-fiche',
  };
});

/** achat/avoir-liste : avoirs des fournisseurs. */
export const AvoirListe = pageListe({
  titre: 'Avoirs des fournisseurs',
  texte: "Un avoir s'enregistre depuis la fiche d'une facture validée (bouton « Enregistrer un avoir »).",
  classe: 'achat.FactureLib',
  filtres: { eq_type_facture: 'AVOIR' },
  criteres: {
    numero: 'Numéro',
    nom_fournisseur: 'Fournisseur',
    numero_origine: 'Facture',
    date_facture: intervalle('Date du', 'au'),
    id_commune: COMMUNE,
  },
  colonnes: {
    numero: 'N°',
    date_facture: 'Date',
    nom_fournisseur: 'Fournisseur',
    numero_origine: 'Facture',
    montant_ttc: 'Montant TTC',
    remarque: 'Motif',
  },
  liens: {
    numero: 'achat/avoir-fiche',
    nom_fournisseur: { page: 'achat/fournisseur-fiche', valeur: 'id_fournisseur' },
    numero_origine: { page: 'achat/facture-fiche', valeur: 'id_facture_origine' },
  },
  somme: { montant_ttc: 'Total TTC (Ar)' },
  ordre: 'date_facture desc, id desc',
});

/** achat/avoir-fiche : un avoir d'un fournisseur. */
export const AvoirFiche = pageFiche({
  titre: (a) => 'Avoir fournisseur ' + a.numero,
  classe: 'achat.FactureLib',
  retour: 'achat/avoir-liste',
  champs: {
    nom_fournisseur: 'Fournisseur',
    nom_commune: 'Commune',
    date_facture: 'Date',
    numero_origine: 'Facture corrigée',
    montant_ttc: 'Montant TTC (Ar)',
    remarque: 'Motif',
  },
  liens: {
    nom_fournisseur: { page: 'achat/fournisseur-fiche', valeur: 'id_fournisseur' },
    numero_origine: { page: 'achat/facture-fiche', valeur: 'id_facture_origine' },
  },
  boutons: [{ ...bouton('Voir la facture', 'achat/facture-fiche', (a) => ({ id: a.id_facture_origine })), style: 'secondary' }],
  onglets: [onglet('articles', 'Articles repris', articles)],
});
