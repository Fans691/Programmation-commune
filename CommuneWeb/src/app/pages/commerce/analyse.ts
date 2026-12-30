// vente/analyse et achat/analyse : montants factures (avoirs deduits) de la periode, evolution par mois, repartition par
// article, categorie et client (ou fournisseur) ; et, toutes dates confondues, ce qui reste a encaisser ou a payer.

import { Component, computed, input } from '@angular/core';
import { BLOCS, Ligne, Repartition, apj, ariary, charger, grouper, parMois, parametres, somme } from '../../apj';
import { Chiffre, Chiffres } from './chiffres';
import { Cote } from './commun';
import { FiltrePeriode, Periode, criteres, periode } from './periode';

@Component({ imports: [BLOCS, Chiffres, FiltrePeriode], templateUrl: './analyse.html', host: { class: 'content-wrapper' } })
export class Analyse {
  /** VENTE ou ACHAT, donne par la route */
  readonly cote = input.required<Cote>();

  private readonly p = parametres();
  protected readonly periode = computed(() => periode(this.p()));
  protected readonly analyse = charger(() => (this.cote().module === 'vente' ? this.ventes(this.periode()) : this.achats(this.periode())));

  private async ventes(p: Periode) {
    const [d, aLivrer] = await Promise.all([
      this.lire(p),
      apj.tout('vente.FactureLib', { eq_etat: 11, min_reste_a_livrer: 0.001, eq_id_commune: p.id_commune }),
    ]);
    d.chiffres.push({
      titre: 'Factures à livrer',
      valeur: String(aLivrer.length),
      lien: { libelle: 'Voir la liste', page: 'vente/facture-liste', params: { crit_livraison: 'À livrer' } },
    });
    return d;
  }

  private async achats(p: Periode) {
    const [d, demandes, commandes] = await Promise.all([
      this.lire(p),
      apj.tout('achat.DemandeLib', { eq_etat: 1, eq_id_commune: p.id_commune }),
      apj.tout('achat.CommandeLib', { eq_etat: 11, min_reste_a_recevoir: 0.001, eq_id_commune: p.id_commune }),
    ]);
    d.chiffres.push(
      { titre: 'Demandes à approuver', valeur: String(demandes.length), detail: ariary(somme(demandes, 'montant_ht')) + ' estimés' },
      { titre: 'Commandes à recevoir', valeur: String(commandes.length), detail: ariary(somme(commandes, 'montant_ttc')) },
    );
    return d;
  }

  /** Ce qui est commun aux ventes et aux achats. */
  private async lire(p: Periode) {
    const cote = this.cote();
    const vente = cote.module === 'vente';
    const [lignes, dues] = await Promise.all([
      apj.tout(cote.module + '.FactureLigneLib', { eq_etat: 11, ...criteres(p, 'date_facture') }),
      apj.tout(cote.module + '.FactureLib', { min_montant_reste: 1, eq_id_commune: p.id_commune }),
    ]);
    const retards = dues.filter((f) => f.jours_retard > 0);
    const factures = new Set(lignes.filter((l) => l.type_facture === 'FACTURE').map((l) => l.id_facture));
    const chiffres: Chiffre[] = [
      {
        titre: vente ? 'Ventes de la période' : 'Achats de la période',
        valeur: ariary(somme(lignes, 'montant_net')),
        detail: `${factures.size} facture(s), avoirs déduits`,
      },
      {
        titre: vente ? 'Reste à encaisser' : 'Reste à payer',
        valeur: ariary(somme(dues, 'montant_reste')),
        detail: `${dues.length} facture(s), toutes dates`,
      },
      {
        titre: 'En retard',
        valeur: ariary(somme(retards, 'montant_reste')),
        detail: `${retards.length} facture(s) dont l'échéance est dépassée`,
      },
    ];
    const mois = lignes.length > 0 || (p.du && p.au) ? parMois(lignes, 'date_facture', 'montant_net', p.du, p.au) : [];
    return {
      titre: vente ? 'Analyse des ventes' : 'Analyse des achats',
      chiffres,
      series: mois.length > 0 && [{ titre: vente ? 'Ventes (Ar)' : 'Achats (Ar)', couleur: '#3c8dbc', mois }],
      repartitions: [
        repartir('Article', lignes, 'nom_article', 'quantite_nette'),
        repartir('Catégorie', lignes, 'nom_categorie'),
        repartir(vente ? 'Client' : 'Fournisseur', lignes, cote.nomTiers),
      ],
    };
  }
}

/** Repartition du montant selon un libelle (article, client, categorie...), du plus gros au plus petit. */
function repartir(titre: string, lignes: Ligne[], champ: string, quantite?: string): Repartition {
  return {
    colonnes: [titre],
    nb: quantite ? 'Quantité' : undefined,
    titreMontant: 'Montant TTC',
    lignes: grouper(lignes, (l) => [l[champ] ?? ''], 'montant_net', quantite).slice(0, 15),
    total: somme(lignes, 'montant_net'),
    barre: 'progress-bar-primary',
    largeur: '30%',
    vide: 'Aucune facture sur la période',
  };
}
