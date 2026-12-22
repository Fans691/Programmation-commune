// Pages de l'application : page(chemin, titre de l'onglet du navigateur, contenu).
// Chemin = ancienne page JSP sans ".jsp" (module.jsp?but=commune/commune-liste.jsp -> /app/commune/commune-liste).
// Le menu dynamique (MENUDYNAMIQUE.HREF) est converti en page ; une entree dont la page n'existe pas est masquee.

import { Page, page } from './apj';
import { ActeChoix, ActeListe, ActeSaisie } from './pages/acte/acte';
import { ActeFiche } from './pages/acte/acte-fiche';
import { BudgetPage } from './pages/acte/budget';
import { MouvementListe, TypeActeFiche, TypeActeListe, TypeActeSaisie } from './pages/acte/typeacte';
import { CommuneFiche, CommuneListe, CommuneSaisie, FokontanyFiche, FokontanyListe, FokontanySaisie } from './pages/commune/commune';
import { HabitationListe, HabitationSaisie, LogementCarte, LogementFiche, LogementListe, LogementSaisie } from './pages/commune/logement';
import { PersonneFiche, PersonneListe, PersonneSaisie } from './pages/commune/personne';
import { Accueil } from './pages/connexion';

export const PAGES_APPLICATION: Page[] = [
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
];
