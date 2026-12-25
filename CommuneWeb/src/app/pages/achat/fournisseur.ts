// Fournisseurs de la commune.

import { ariary, bouton, choix, el, onglet, ongletListe, pageFiche, pageListe, pageSaisie } from '../../apj';
import { ACHAT } from '../commerce/commun';
import { ongletReleve } from '../commerce/releve';

/** achat/fournisseur-liste : fournisseurs, ce que la commune leur a achete et leur doit (vue ACHAT_FOURNISSEUR_LIB). */
export const FournisseurListe = pageListe({
  titre: 'Fournisseurs',
  classe: 'achat.FournisseurLib',
  criteres: {
    nom: 'Nom',
    nif: 'NIF',
    telephone: 'Téléphone',
    actif_lib: choix('Statut', ['', 'Tous'], ['Actif', 'Actif'], ['Inactif', 'Inactif']),
  },
  colonnes: {
    nom: 'Fournisseur',
    contact: 'Contact',
    telephone: 'Téléphone',
    nb_facture: 'Factures',
    montant_facture: 'Facturé (Ar)',
    montant_du: 'Reste à payer (Ar)',
    actif_lib: 'Statut',
  },
  liens: { nom: 'achat/fournisseur-fiche' },
  somme: { montant_du: 'Total dû aux fournisseurs (Ar)' },
  ordre: 'nom',
  boutons: [bouton('Nouveau fournisseur', 'achat/fournisseur-saisie')],
});

/** achat/fournisseur-saisie : creation et modification d'un fournisseur. */
export const FournisseurSaisie = pageSaisie({
  titre: 'Nouveau fournisseur',
  titreModif: "Modification d'un fournisseur",
  classe: 'achat.Fournisseur',
  nomtable: 'ACHAT_FOURNISSEUR',
  champs: {
    nom: 'Nom ou raison sociale',
    nif: 'NIF',
    stat: 'STAT',
    adresse: 'Adresse',
    telephone: 'Téléphone',
    email: 'Adresse électronique',
    contact: 'Personne à contacter',
    compte_bancaire: 'Compte bancaire (RIB)',
    actif: choix('Statut', ['1', 'Actif'], ['0', 'Inactif (plus proposé dans les achats)']),
  },
  retour: 'achat/fournisseur-fiche',
});

/** achat/fournisseur-fiche : coordonnees, situation, commandes, factures et releve de compte. */
export const FournisseurFiche = pageFiche({
  titre: (f) => 'Fournisseur ' + f.nom,
  classe: 'achat.FournisseurLib',
  retour: 'achat/fournisseur-liste',
  bandeau: (f) => [
    f.montant_du > 0 && el('div.alert.alert-warning', 'Reste à payer : ', el('b', ariary(f.montant_du))),
    f.trop_paye > 0 &&
      el(
        'div.alert.alert-info',
        'Avoir disponible (à se faire rembourser, ou à utiliser sur une facture) : ',
        el('b', ariary(f.trop_paye)),
      ),
  ],
  champs: {
    nom: 'Nom',
    nif: 'NIF',
    stat: 'STAT',
    adresse: 'Adresse',
    telephone: 'Téléphone',
    email: 'Adresse électronique',
    contact: 'Personne à contacter',
    compte_bancaire: 'Compte bancaire (RIB)',
    nb_facture: 'Factures',
    montant_facture: 'Facturé (Ar)',
    montant_paye: 'Payé (Ar)',
    actif_lib: 'Statut',
  },
  modifier: 'achat/fournisseur-saisie',
  supprimer: { classe: 'achat.Fournisseur', question: 'Supprimer ce fournisseur ?' },
  boutons: [
    { ...bouton('Régler ses factures', 'achat/reglement', (f) => ({ id: f.id })), style: 'secondary', si: (f) => f.montant_du > 0 },
    {
      ...bouton('Nouvelle facture', 'achat/facture-saisie', (f) => ({ id_fournisseur: f.id })),
      style: 'secondary',
      si: (f) => f.actif === 1,
    },
    { ...bouton('Nouveau bon de commande', 'achat/commande-saisie', (f) => ({ id_fournisseur: f.id })), si: (f) => f.actif === 1 },
  ],
  onglets: [
    onglet(
      'factures',
      'Factures',
      ongletListe({
        titre: 'Factures du fournisseur',
        classe: 'achat.FactureLib',
        filtres: (id) => ({ eq_id_fournisseur: id, eq_type_facture: 'FACTURE' }),
        ordre: 'date_facture desc, id desc',
        colonnes: {
          numero: 'N°',
          reference: 'Facture du fournisseur',
          date_facture: 'Date',
          nom_commune: 'Commune',
          montant_ttc: 'Montant TTC',
          montant_reste: 'Reste à payer',
          situation: 'Paiement',
        },
        liens: { numero: 'achat/facture-fiche' },
        vide: 'Aucune facture',
      }),
    ),
    onglet(
      'commandes',
      'Bons de commande',
      ongletListe({
        classe: 'achat.CommandeLib',
        filtres: (id) => ({ eq_id_fournisseur: id }),
        ordre: 'date_commande desc, id desc',
        colonnes: {
          numero: 'N°',
          date_commande: 'Date',
          nom_commune: 'Commune',
          montant_ttc: 'Montant TTC',
          reception: 'Réception',
          facturation: 'Facturation',
        },
        liens: { numero: 'achat/commande-fiche' },
        outils: false,
        vide: 'Aucun bon de commande',
      }),
    ),
    onglet('releve', 'Relevé de compte', ongletReleve(ACHAT)),
  ],
});
