// Pages de l'application : page(chemin, titre de l'onglet du navigateur, contenu).
// Chemin = ancienne page JSP sans ".jsp" (module.jsp?but=commune/commune-liste.jsp -> /app/commune/commune-liste).
// Le menu dynamique (MENUDYNAMIQUE.HREF) est converti en page ; une entree dont la page n'existe pas est masquee.

import { inject } from '@angular/core';
import { Router, Routes } from '@angular/router';
import { page, session } from './apj';
import { Gabarit } from './layout/gabarit';
import { Accueil } from './pages/accueil';
import * as achatCommande from './pages/achat/commande';
import * as achatDemande from './pages/achat/demande';
import * as achatFacture from './pages/achat/facture';
import * as fournisseur from './pages/achat/fournisseur';
import { ActeListe } from './pages/acte/acte';
import { ActeChoix } from './pages/acte/acte-choix';
import { ActeFiche } from './pages/acte/acte-fiche';
import { ActeSaisie } from './pages/acte/acte-saisie';
import { BudgetPage } from './pages/acte/budget';
import { MouvementListe, TypeActeFiche, TypeActeListe, TypeActeSaisie } from './pages/acte/typeacte';
import { Analyse } from './pages/commerce/analyse';
import { ACHAT, VENTE } from './pages/commerce/commun';
import { CommuneFiche, CommuneListe, CommuneSaisie, FokontanyFiche, FokontanyListe, FokontanySaisie } from './pages/commune/commune';
import { HabitationListe, HabitationSaisie, LogementFiche, LogementListe, LogementSaisie } from './pages/commune/logement';
import { LogementCarte } from './pages/commune/logement-carte';
import { PersonneListe } from './pages/commune/personne';
import { PersonneFiche } from './pages/commune/personne-fiche';
import { PersonneSaisie } from './pages/commune/personne-saisie';
import { Connexion } from './pages/connexion';
import * as article from './pages/stock/article';
import * as stock from './pages/stock/stock';
import { Budget } from './pages/tresorerie/budget';
import * as tresorerie from './pages/tresorerie/tresorerie';
import * as venteCommande from './pages/vente/commande';
import * as venteFacture from './pages/vente/facture';

/** Pages du module, affichees dans le gabarit (menu, en-tete, pied). */
const PAGES: Routes = [
  page('accueil', 'Accueil', Accueil),
  // territoire et population
  page('commune/commune-liste', 'Communes', CommuneListe),
  page('commune/commune-saisie', 'Commune', CommuneSaisie),
  page('commune/commune-fiche', 'Commune', CommuneFiche),
  page('commune/fokontany-liste', 'Fokontany', FokontanyListe),
  page('commune/fokontany-saisie', 'Fokontany', FokontanySaisie),
  page('commune/fokontany-fiche', 'Fokontany', FokontanyFiche),
  page('commune/logement-liste', 'Logements', LogementListe),
  page('commune/logement-saisie', 'Logement', LogementSaisie),
  page('commune/logement-fiche', 'Logement', LogementFiche),
  page('commune/logement-carte', 'Carte des logements', LogementCarte),
  page('commune/habitation-liste', 'Historique des logements', HabitationListe),
  page('commune/habitation-saisie', 'Nouvelle adresse', HabitationSaisie),
  page('commune/personne-liste', 'Personnes', PersonneListe),
  page('commune/personne-saisie', 'Personne', PersonneSaisie),
  page('commune/personne-fiche', 'Personne', PersonneFiche),
  // actes (recettes de la commune)
  page('acte/acte-choix', 'Nouvel acte', ActeChoix),
  page('acte/acte-saisie', 'Nouvel acte', ActeSaisie),
  page('acte/acte-liste', 'Registre des actes', ActeListe),
  page('acte/acte-fiche', 'Acte', ActeFiche),
  page('acte/mouvement-liste', 'Mouvements', MouvementListe),
  page('acte/budget', 'Budget', BudgetPage),
  page('acte/typeacte-liste', "Types d'actes", TypeActeListe),
  page('acte/typeacte-saisie', "Type d'acte", TypeActeSaisie),
  page('acte/typeacte-fiche', "Type d'acte", TypeActeFiche),
  // ventes a un habitant (commune/personne-fiche, onglet « Factures et devis ») : devis / commande -> facture -> livraison, paiement, avoir
  page('vente/facture-saisie', 'Nouvelle vente', venteFacture.FactureSaisie),
  page('vente/facture-liste', 'Factures', venteFacture.FactureListe),
  page('vente/facture-fiche', 'Facture', venteFacture.FactureFiche),
  page('vente/paiement-saisie', 'Paiement', venteFacture.PaiementSaisie),
  page('vente/reglement', 'Règlement', venteFacture.Reglement),
  page('vente/livraison-saisie', 'Livraison', venteFacture.LivraisonSaisie),
  page('vente/livraison-liste', 'Livraisons', venteFacture.LivraisonListe),
  page('vente/avoir-saisie', 'Avoir', venteFacture.AvoirSaisie),
  page('vente/avoir-liste', 'Avoirs', venteFacture.AvoirListe),
  page('vente/avoir-fiche', 'Avoir', venteFacture.AvoirFiche),
  page('vente/commande-saisie', 'Devis', venteCommande.CommandeSaisie),
  page('vente/commande-liste', 'Devis et commandes', venteCommande.CommandeListe),
  page('vente/commande-fiche', 'Devis ou commande', venteCommande.CommandeFiche),
  page('vente/analyse', 'Analyse des ventes', Analyse, { cote: VENTE }),
  // achats : demande -> bon de commande -> reception -> facture du fournisseur -> paiement, avoir
  page('achat/demande-saisie', "Demande d'achat", achatDemande.DemandeSaisie),
  page('achat/demande-liste', "Demandes d'achat", achatDemande.DemandeListe),
  page('achat/demande-fiche', "Demande d'achat", achatDemande.DemandeFiche),
  page('achat/commande-saisie', 'Bon de commande', achatCommande.CommandeSaisie),
  page('achat/commande-liste', 'Bons de commande', achatCommande.CommandeListe),
  page('achat/commande-fiche', 'Bon de commande', achatCommande.CommandeFiche),
  page('achat/reception-saisie', 'Réception', achatCommande.ReceptionSaisie),
  page('achat/reception-liste', 'Réceptions', achatCommande.ReceptionListe),
  page('achat/facture-saisie', 'Facture fournisseur', achatFacture.FactureSaisie),
  page('achat/facture-liste', 'Factures des fournisseurs', achatFacture.FactureListe),
  page('achat/facture-fiche', 'Facture fournisseur', achatFacture.FactureFiche),
  page('achat/paiement-saisie', 'Paiement', achatFacture.PaiementSaisie),
  page('achat/reglement', 'Règlement', achatFacture.Reglement),
  page('achat/avoir-saisie', 'Avoir fournisseur', achatFacture.AvoirSaisie),
  page('achat/avoir-liste', 'Avoirs des fournisseurs', achatFacture.AvoirListe),
  page('achat/avoir-fiche', 'Avoir fournisseur', achatFacture.AvoirFiche),
  page('achat/fournisseur-saisie', 'Fournisseur', fournisseur.FournisseurSaisie),
  page('achat/fournisseur-liste', 'Fournisseurs', fournisseur.FournisseurListe),
  page('achat/fournisseur-fiche', 'Fournisseur', fournisseur.FournisseurFiche),
  page('achat/analyse', 'Analyse des achats', Analyse, { cote: ACHAT }),
  // stock : articles, etat, mouvements, bons
  page('stock/etat-liste', 'État du stock', stock.EtatListe),
  page('stock/mouvement-liste', 'Mouvements de stock', stock.MouvementListe),
  page('stock/ajustement-saisie', 'Entrée, sortie, inventaire', stock.AjustementSaisie),
  page('stock/bon-fiche', 'Bon de stock', stock.BonFiche),
  page('stock/article-saisie', 'Article', article.ArticleSaisie),
  page('stock/article-liste', 'Articles et services', article.ArticleListe),
  page('stock/article-fiche', 'Article', article.ArticleFiche),
  page('stock/categorie-saisie', 'Catégorie', article.CategorieSaisie),
  page('stock/categorie-liste', 'Catégories', article.CategorieListe),
  page('stock/categorie-fiche', 'Catégorie', article.CategorieFiche),
  // tresorerie : toutes les entrees et sorties d'argent (actes, ventes, achats, divers)
  page('tresorerie/budget', 'Recettes et dépenses', Budget),
  page('tresorerie/journal', 'Journal de caisse', tresorerie.JournalListe),
  page('tresorerie/mouvement-fiche', 'Mouvement de caisse', tresorerie.MouvementFiche),
  page('tresorerie/operation-saisie', 'Opération diverse', tresorerie.OperationSaisie),
  page('tresorerie/virement-saisie', 'Virement entre caisses', tresorerie.VirementSaisie),
  page('tresorerie/caisse-saisie', 'Caisse', tresorerie.CaisseSaisie),
  page('tresorerie/caisse-liste', 'Caisses', tresorerie.CaisseListe),
  page('tresorerie/caisse-fiche', 'Caisse', tresorerie.CaisseFiche),
];

/** Pages du module : utilisateur connecte obligatoire, sinon page de connexion. */
async function connecte() {
  const routeur = inject(Router);
  return (await session.verifier()) || routeur.createUrlTree(['/']);
}

export const routes: Routes = [
  { path: '', pathMatch: 'full', title: 'Connexion', component: Connexion },
  { path: '', component: Gabarit, canActivate: [connecte], children: PAGES },
  // page inconnue
  { path: '**', redirectTo: 'accueil' },
];
