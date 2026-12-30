// tresorerie/budget : argent recu (actes, ventes, autres) et depense (achats, autres) sur la periode, solde des caisses.

import { Component, computed } from '@angular/core';
import { BLOCS, ColonnesTableau, Ligne, Repartition, apj, ariary, charger, grouper, parMois, parametres, somme } from '../../apj';
import { Chiffre, Chiffres } from '../commerce/chiffres';
import { FiltrePeriode, Periode, criteres, periode } from '../commerce/periode';

const NATURES: Record<string, string> = {
  ACTE: 'Actes payés',
  VENTE: 'Ventes encaissées',
  ACHAT: 'Achats payés',
  AUTRE: 'Opérations diverses',
};

@Component({ imports: [BLOCS, Chiffres, FiltrePeriode], templateUrl: './budget.html', host: { class: 'content-wrapper' } })
export class Budget {
  private readonly p = parametres();
  protected readonly periode = computed(() => periode(this.p()));
  protected readonly budget = charger(() => lire(this.periode()));

  protected readonly caisses: ColonnesTableau = {
    colonnes: {
      nom: 'Caisse',
      nom_commune: 'Commune',
      type_lib: 'Type',
      entrees: 'Entrées (Ar)',
      sorties: 'Sorties (Ar)',
      solde: 'Solde (Ar)',
    },
    liens: { nom: 'tresorerie/caisse-fiche' },
  };
  protected readonly operations: ColonnesTableau = {
    colonnes: {
      date_mouvement: 'Date',
      nature_lib: 'Nature',
      libelle: 'Opération',
      nom_commune: 'Commune',
      entree: 'Entrée (Ar)',
      sortie: 'Sortie (Ar)',
    },
  };
}

async function lire(p: Periode) {
  const [journal, caisses] = await Promise.all([
    apj.tout('caisse.Journal', {
      eq_etat: 11,
      ne_nature: 'VIREMENT',
      ...criteres(p, 'date_mouvement'),
      ordre: 'date_mouvement desc, id desc',
    }),
    apj.tout('caisse.CaisseLib', { eq_id_commune: p.id_commune, ordre: 'nom_commune, id' }),
  ]);
  const lignes = journal.map(classer);
  const recettes = somme(lignes, 'recette');
  const depenses = somme(lignes, 'depense');
  const chiffres: Chiffre[] = [
    { titre: 'Recettes', valeur: ariary(recettes), detail: 'Actes, ventes et autres entrées' },
    { titre: 'Dépenses', valeur: ariary(depenses), detail: 'Achats et autres sorties' },
    { titre: 'Résultat de la période', valeur: ariary(recettes - depenses) },
    { titre: 'Argent en caisse', valeur: ariary(somme(caisses, 'solde')), detail: 'Solde actuel de toutes les caisses' },
  ];
  const parMoisDe = (champ: string) => parMois(lignes, 'date_mouvement', champ, p.du, p.au);
  return {
    chiffres,
    series: (lignes.length > 0 || (p.du && p.au)) && [
      { titre: 'Recettes (Ar)', couleur: '#00a65a', mois: parMoisDe('recette') },
      { titre: 'Dépenses (Ar)', couleur: '#dd4b39', mois: parMoisDe('depense') },
    ],
    recettes: parNature(lignes, 'recette', recettes, 'progress-bar-green'),
    depenses: parNature(lignes, 'depense', depenses, 'progress-bar-red'),
    caisses,
    dernieres: lignes.slice(0, 15),
  };
}

/**
 * Recette et depense d'une ligne du journal. Un remboursement diminue les ventes (ou les achats) au lieu de compter comme
 * une depense (ou une recette) ; un avoir utilise d'une facture a l'autre s'annule donc de lui-meme.
 */
function classer(j: Ligne): Ligne {
  const net = Number(j.entree) - Number(j.sortie);
  const recette = j.nature === 'ACTE' || j.nature === 'VENTE' ? net : j.nature === 'AUTRE' ? Number(j.entree) : 0;
  const depense = j.nature === 'ACHAT' ? -net : j.nature === 'AUTRE' ? Number(j.sortie) : 0;
  return { ...j, recette, depense };
}

function parNature(lignes: Ligne[], champ: 'recette' | 'depense', total: number, barre: string): Repartition {
  return {
    colonnes: ['Origine'],
    titreMontant: 'Montant',
    lignes: grouper(
      lignes.filter((l) => l[champ] !== 0),
      (l) => [NATURES[l.nature]],
      champ,
    ),
    total,
    barre,
    largeur: '35%',
    vide: 'Rien sur la période',
  };
}
