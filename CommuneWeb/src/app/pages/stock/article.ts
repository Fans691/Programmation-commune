// Articles et services vendus ou achetes par la commune, et leurs categories.

import { apj, ariary, bouton, choix, el, liste, nombre, onglet, ongletListe, pageFiche, pageListe, pageSaisie } from '../../apj';
import { ACHAT, VENTE, fichePiece } from '../commerce/commun';

const CATEGORIE = liste('Catégorie', 'article.CategorieArticle', 'nom');

// ===================== articles =====================

/** stock/article-liste : articles et services (vue ARTICLE_LIB). */
export const ArticleListe = pageListe({
  titre: 'Articles et services',
  texte:
    'Un article en stock est suivi à chaque réception et livraison ; un service (location de salle, entretien) se vend ou s’achète sans stock.',
  classe: 'article.ArticleLib',
  criteres: {
    code: 'Code',
    libelle: 'Libellé',
    id_categorie: CATEGORIE,
    nature_lib: choix('Nature', ['', 'Toutes'], ['Article en stock', 'Article en stock'], ['Service', 'Service']),
    usage_lib: choix('Utilisation', ['', 'Toutes'], ['Vente', 'Vente'], ['Achat', 'Achat']),
    actif_lib: choix('Statut', ['', 'Tous'], ['Actif', 'Actif'], ['Retiré', 'Retiré']),
  },
  colonnes: {
    code: 'Code',
    libelle: 'Libellé',
    nom_categorie: 'Catégorie',
    nature_lib: 'Nature',
    prix_achat: 'Dernier prix d’achat',
    prix_vente: 'Prix de vente',
    quantite_stock: 'En stock',
  },
  liens: { code: 'stock/article-fiche' },
  ordre: 'libelle',
  boutons: [bouton('Nouvel article', 'stock/article-saisie')],
});

/** stock/article-saisie : creation et modification d'un article ou d'un service. */
export const ArticleSaisie = pageSaisie({
  titre: 'Nouvel article ou service',
  titreModif: "Modification d'un article",
  texte: 'Le prix est proposé dans les nouveaux documents ; les documents existants gardent le leur.',
  classe: 'article.Article',
  nomtable: 'ARTICLE',
  champs: {
    code: 'Code (vide = automatique)',
    libelle: 'Libellé',
    id_categorie: CATEGORIE,
    unite: { libelle: 'Unité (pièce, kg, jour...)', defaut: 'Pièce' },
    est_stocke: choix('Nature', ['1', 'Article suivi en stock'], ['0', 'Service (pas de stock)']),
    usage_article: {
      ...choix('Utilisation', ['LES_DEUX', 'Vendu et acheté'], ['VENTE', 'Vendu seulement'], ['ACHAT', 'Acheté seulement']),
      defaut: 'LES_DEUX',
    },
    prix_vente: 'Prix de vente (Ar)',
    prix_achat: "Prix d'achat (Ar)",
    tva: 'TVA (%)',
    seuil_alerte: "Seuil d'alerte du stock",
    actif: choix('Statut', ['1', 'Actif'], ['0', 'Retiré (plus proposé dans les documents)']),
    description: { libelle: 'Description', saisie: 'zone' },
  },
  retour: 'stock/article-fiche',
});

/** stock/article-fiche : prix, stock par commune, mouvements, ventes et achats. */
export const ArticleFiche = pageFiche({
  titre: (a) => a.libelle,
  classe: 'article.ArticleLib',
  retour: 'stock/article-liste',
  bandeau: async (a) => {
    if (a.est_stocke !== 1) return el('div.alert.alert-info', 'Service : il se vend ou s’achète sans stock.');
    const etats = await apj.tout('stock.EtatStock', { eq_id_article: a.id, ordre: 'nom_commune' });
    if (etats.length === 0)
      return el('div.alert.alert-warning', 'Aucun stock : il entre par une réception, une facture directe ou une entrée diverse.');
    return el(
      'div.alert',
      { class: etats.some((s) => s.situation !== 'Suffisant') ? 'alert-warning' : 'alert-info' },
      etats.map((s) =>
        el(
          'div',
          el('b', s.nom_commune),
          ` : ${nombre(s.quantite)} en stock, ${nombre(s.reserve)} vendu(s) à livrer, `,
          el('b', nombre(s.disponible) + ' disponible(s)'),
          ` — ${s.situation.toLowerCase()} — valeur ${ariary(s.valeur)}`,
        ),
      ),
    );
  },
  champs: {
    code: 'Code',
    libelle: 'Libellé',
    nom_categorie: 'Catégorie',
    nature_lib: 'Nature',
    usage_lib: 'Utilisation',
    unite: 'Unité',
    prix_vente: 'Prix de vente (Ar)',
    prix_achat: "Dernier prix d'achat (Ar)",
    tva: 'TVA (%)',
    seuil_alerte: "Seuil d'alerte",
    actif_lib: 'Statut',
    description: 'Description',
  },
  modifier: 'stock/article-saisie',
  supprimer: { classe: 'article.Article', question: 'Supprimer cet article ?' },
  onglets: [
    onglet(
      'mouvements',
      'Mouvements de stock',
      ongletListe({
        titre: 'Mouvements de stock',
        classe: 'stock.BonLigneLib',
        filtres: (id) => ({ eq_id_article: id }),
        ordre: 'date_bon desc, id desc',
        colonnes: {
          date_bon: 'Date',
          numero: 'Bon',
          type_lib: 'Opération',
          nom_commune: 'Commune',
          entree: 'Entrée',
          sortie: 'Sortie',
          nom_tiers: 'Client ou fournisseur',
        },
        liens: { numero: { page: 'stock/bon-fiche', valeur: 'id_bon' } },
        vide: 'Aucun mouvement',
      }),
    ),
    onglet(
      'ventes',
      'Ventes',
      ongletListe({
        titre: 'Ventes',
        classe: 'vente.FactureLigneLib',
        filtres: (id) => ({ eq_id_article: id, eq_etat: 11 }),
        ordre: 'date_facture desc, id desc',
        colonnes: {
          date_facture: 'Date',
          numero: 'Facture ou avoir',
          nom_client: 'Client',
          quantite_nette: 'Quantité',
          prix_unitaire: 'Prix unitaire',
          montant_net: 'Montant TTC',
        },
        liens: { numero: { page: fichePiece(VENTE), valeur: 'id_facture' } },
        vide: 'Aucune vente',
      }),
    ),
    onglet(
      'achats',
      'Achats',
      ongletListe({
        titre: 'Achats',
        classe: 'achat.FactureLigneLib',
        filtres: (id) => ({ eq_id_article: id, eq_etat: 11 }),
        ordre: 'date_facture desc, id desc',
        colonnes: {
          date_facture: 'Date',
          numero: 'Facture ou avoir',
          nom_fournisseur: 'Fournisseur',
          quantite_nette: 'Quantité',
          prix_unitaire: 'Prix unitaire',
          montant_net: 'Montant TTC',
        },
        liens: { numero: { page: fichePiece(ACHAT), valeur: 'id_facture' } },
        vide: 'Aucun achat',
      }),
    ),
  ],
});

// ===================== categories =====================

/** stock/categorie-liste : categories d'articles. */
export const CategorieListe = pageListe({
  titre: "Catégories d'articles",
  classe: 'article.CategorieArticle',
  criteres: { nom: 'Catégorie' },
  colonnes: { nom: 'Catégorie', description: 'Description' },
  liens: { nom: 'stock/categorie-fiche' },
  ordre: 'nom',
  boutons: [bouton('Nouvelle catégorie', 'stock/categorie-saisie')],
});

/** stock/categorie-saisie : creation et modification d'une categorie. */
export const CategorieSaisie = pageSaisie({
  titre: 'Nouvelle catégorie',
  titreModif: "Modification d'une catégorie",
  classe: 'article.CategorieArticle',
  nomtable: 'ARTICLE_CATEGORIE',
  champs: { nom: 'Catégorie', description: 'Description' },
  retour: 'stock/categorie-fiche',
});

/** stock/categorie-fiche : une categorie et ses articles. */
export const CategorieFiche = pageFiche({
  titre: (c) => 'Catégorie ' + c.nom,
  classe: 'article.CategorieArticle',
  retour: 'stock/categorie-liste',
  libelles: { nom: 'Catégorie', description: 'Description' },
  modifier: 'stock/categorie-saisie',
  supprimer: { classe: 'article.CategorieArticle', question: 'Supprimer cette catégorie ?' },
  listes: [
    {
      titre: 'Articles de la catégorie',
      classe: 'article.ArticleLib',
      filtres: (c) => ({ eq_id_categorie: c.id }),
      ordre: 'libelle',
      colonnes: { code: 'Code', libelle: 'Libellé', nature_lib: 'Nature', prix_vente: 'Prix de vente' },
      liens: { code: 'stock/article-fiche' },
      vide: 'Aucun article',
    },
  ],
});
