// Types d'actes (tarifs) et mouvements de la population : pages decrites, affichees par le moteur (apj/).

import { ariary, bouton, choix, info, intervalle, liste, pageFiche, pageListe, pageSaisie } from '../../apj';

/** acte/typeacte-liste : types d'actes et tarifs (vue TYPE_ACTE_LIB). */
export const TypeActeListe = pageListe({
  titre: "Types d'actes et tarifs",
  texte: "Le prix d'un type s'applique aux nouveaux actes ; un acte déjà créé garde le montant de sa création.",
  classe: 'acte.TypeActeLib',
  criteres: { code: 'Code', nom: "Type d'acte", actif_lib: 'Statut' },
  colonnes: {
    id: 'Id',
    code: 'Code',
    nom: "Type d'acte",
    prix: 'Prix (Ar)',
    nom_type_requis: 'Acte requis',
    actif_lib: 'Statut',
    rang: 'Ordre',
  },
  liens: { id: 'acte/typeacte-fiche' },
  boutons: [bouton("Nouveau type d'acte", 'acte/typeacte-saisie')],
});

/** acte/typeacte-saisie : creation et modification (&acte=update) d'un type d'acte (acte.TypeActe : prix, detail, acte requis). */
export const TypeActeSaisie = pageSaisie({
  titre: "Nouveau type d'acte",
  titreModif: "Modification d'un type d'acte",
  texte:
    'Un nouveau type peut réutiliser des informations spécifiques existantes (ex. « Certificat de vie » sans détail, ou avec Certification).',
  classe: 'acte.TypeActe',
  nomtable: 'TYPE_ACTE',
  champs: {
    code: 'Code (unique, ex. NAISSANCE)',
    nom: 'Nom',
    prix: 'Prix (Ariary)',
    description: 'Description',
    // classes de detail connues du metier (TypeActe.CLASSES_DETAIL)
    classe_detail: { libelle: 'Informations spécifiques', options: '/api/acte/classes' },
    id_type_requis: liste('Acte requis (ex. bulletin → naissance)', 'acte.TypeActe', 'nom', { vide: true }),
    titre_document: 'Titre du document imprimé (vide = nom)',
    titre_malagasy: 'Titre en malagasy (optionnel)',
    est_registre: choix(
      'Nature du document',
      ['0', 'Certificat délivré par la commune'],
      ['1', "Acte du registre de l'état civil (copie certifiée conforme)"],
    ),
    actif: choix('Statut', ['1', 'Actif (délivré)'], ['0', 'Inactif']),
    rang: "Ordre d'affichage",
  },
  retour: 'acte/typeacte-fiche',
});

/** acte/typeacte-fiche : fiche d'un type d'acte et recette des actes valides de ce type. */
export const TypeActeFiche = pageFiche({
  titre: "Fiche d'un type d'acte",
  classe: 'acte.TypeActeLib',
  retour: 'acte/typeacte-liste',
  libelles: {
    code: 'Code',
    nom: 'Nom',
    description: 'Description',
    prix: 'Prix (Ariary)',
    classe_detail: 'Classe de détail',
    nom_type_requis: 'Acte requis',
    actif_lib: 'Statut',
    rang: 'Ordre',
    titre_document: 'Titre du document',
    titre_malagasy: 'Titre en malagasy',
    est_registre: 'Acte du registre (1) / certificat (0)',
  },
  masques: ['id_type_requis', 'actif'],
  // recette : actes payes (etat 11) de ce type
  resume: async (type, apj) => {
    const valides = await apj.tout('acte.ActeCivil', { eq_etat: 11, eq_id_type_acte: type.id });
    const recette = valides.reduce((total, acte) => total + Number(acte.montant ?? 0), 0);
    return info(`${valides.length} acte(s) validé(s), recette totale : **${ariary(recette)}**`);
  },
  boutons: [
    { ...bouton('Modifier (prix...)', 'acte/typeacte-saisie', (type) => ({ acte: 'update', id: type.id })), style: 'secondary' },
    bouton('Créer un acte de ce type', 'acte/acte-saisie', (type) => ({ id_type_acte: type.id })),
  ],
  supprimer: { classe: 'acte.TypeActe', question: "Supprimer ce type d'acte ?" },
});

/** acte/mouvement-liste : mouvements de la population (vue MOUVEMENT_LIB), crees par la validation des actes. */
export const MouvementListe = pageListe({
  titre: 'Mouvements de la population',
  texte: "Chaque mouvement est créé par la validation d'un acte.",
  classe: 'mouvement.MouvementLib',
  criteres: {
    date_mouvement: intervalle('Date du', 'au'),
    type_mouvement: 'Type (NAISSANCE, DECES, MARIAGE, DIVORCE, DEMENAGEMENT_...)',
    nom_personne: 'Personne',
    nom_commune_depart: 'Commune de départ',
    nom_commune_arrivee: "Commune d'arrivée",
  },
  colonnes: {
    date_mouvement: 'Date',
    type_mouvement: 'Mouvement',
    nom_personne: 'Personne',
    adresse_depart: 'Départ',
    adresse_arrivee: 'Arrivée',
    id_acte: 'Acte',
  },
  liens: {
    nom_personne: { page: 'commune/personne-fiche', valeur: 'id_personne' },
    id_acte: { page: 'acte/acte-fiche', valeur: 'id_acte' },
  },
});
