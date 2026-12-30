// acte/budget : entrees d'argent de la commune, calculees depuis les actes payes (vue RECETTE_ACTE) : total, a encaisser,
// evolution par mois, repartition par type et par fokontany, derniers actes. Les filtres sont dans l'adresse de la page.

import { Component, computed, linkedSignal } from '@angular/core';
import { BLOCS, Ligne, Option, Repartition, apj, aujourdhui, charger, grouper, naviguer, parMois, parametres, somme } from '../../apj';

/** Reponse de /api/budget : actes payes de la periode (du plus recent au plus ancien), attente, listes des filtres. */
interface Budget {
  recettes: Ligne[];
  attente: { montant: number; nb: number };
  communes: Option[];
  fokontany: (Option & { nom: string })[];
  types: Option[];
}

/** Filtres choisis ; un parametre vide = sans limite. */
interface Filtres {
  date_debut: string;
  date_fin: string;
  id_commune: string;
  id_fokontany: string;
  id_type_acte: string;
}

@Component({ imports: [BLOCS], templateUrl: './budget.html', host: { class: 'content-wrapper' } })
export class BudgetPage {
  private readonly p = parametres();
  /** filtres de l'adresse ; par defaut du 1er janvier a aujourd'hui */
  protected readonly filtres = computed<Filtres>(() => {
    const p = this.p();
    return {
      date_debut: p['date_debut'] ?? '01/01/' + new Date().getFullYear(),
      date_fin: p['date_fin'] ?? aujourdhui(),
      id_commune: p['id_commune'] ?? '',
      id_fokontany: p['id_fokontany'] ?? '',
      id_type_acte: p['id_type_acte'] ?? '',
    };
  });
  protected readonly saisie = linkedSignal(() => ({ ...this.filtres() }));

  protected readonly budget = charger(async () => {
    const f = this.filtres();
    const d = await apj.get<Budget>('/api/budget', { ...f });
    const { recettes } = d;
    const total = somme(recettes, 'montant');
    const mois =
      recettes.length > 0 || (f.date_debut && f.date_fin) ? parMois(recettes, 'date_acte', 'montant', f.date_debut, f.date_fin) : [];
    return {
      ...d,
      choix: enClair(f, d),
      total,
      moyenne: recettes.length === 0 ? 0 : Math.round(total / recettes.length),
      series: mois.length > 0 && [{ titre: 'Entrées (Ar)', couleur: '#3c8dbc', mois }],
      parMois: { colonnes: ['Mois'], nb: 'Actes payés', lignes: mois, barre: 'progress-bar-green', largeur: '35%' } as Repartition,
      parType: {
        colonnes: ["Type d'acte"],
        nb: 'Actes',
        lignes: grouper(recettes, (r) => [r.nom_type ?? ''], 'montant'),
        total,
        barre: 'progress-bar-primary',
        largeur: '30%',
        vide: 'Aucune entrée',
      } as Repartition,
      parFokontany: {
        colonnes: ['Fokontany', 'Commune'],
        nb: 'Actes',
        lignes: grouper(recettes, (r) => [r.nom_fokontany ?? '', r.nom_commune ?? ''], 'montant'),
        total,
        barre: 'progress-bar-yellow',
        largeur: '25%',
        vide: 'Aucune entrée',
      } as Repartition,
      derniers: recettes.slice(0, 15),
    };
  });

  /** Bouton Filtrer : tous les champs vont dans l'adresse (un champ vide reste vide). */
  protected filtrer(): void {
    naviguer('acte/budget', { ...this.saisie() });
  }
}

/** Filtres appliques, en clair : « du 01/01/2026 au 17/12/2026, commune, fokontany, type ». */
function enClair(f: Filtres, d: Budget): string {
  const libelle = (options: Option[], valeur: string) => options.find((o) => o.valeur === valeur)?.libelle ?? '';
  const r = [`du ${f.date_debut || 'début'} au ${f.date_fin || "aujourd'hui"}`];
  if (f.id_commune) r.push(libelle(d.communes, f.id_commune));
  if (f.id_fokontany === 'HORS') r.push('hors fokontany');
  else if (f.id_fokontany) r.push('fokontany ' + (d.fokontany.find((o) => o.valeur === f.id_fokontany)?.nom ?? ''));
  if (f.id_type_acte) r.push(libelle(d.types, f.id_type_acte));
  return r.join(', ');
}
