// Liste avec recherche : equivalent de affichage.PageRecherche (filtre, colonnes a afficher, export, recherche par mots-cles,
// recapitulation, tableau avec liens et tri, pagination). Les donnees viennent de /api/rechercher (UserEJB.getDataPage).
// Affichee par les pages pageListe(...) et les onglets ongletListe(...) ; dans une page .html :
//   <apj-liste [description]="FACTURES" [filtres]="{ eq_id_client: id() }" [url]="false" />

import { Component, computed, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Valeur } from '../blocs/valeur';
import { apj } from '../api';
import { charger } from '../charger';
import { versColonnes, versValeur } from '../colonnes';
import { ExportListe } from '../export';
import { afficher } from '../format';
import { changerParametres, parametres } from '../navigation';
import { NombrePipe } from '../pipes';
import { Ligne, Params, ParamsPage, Recherche } from '../types';
import { lireCriteres } from './criteres';
import { ChoixColonnes, FenetreColonnes } from './fenetre-colonnes';
import { FenetreExport } from './fenetre-export';
import { FenetreFiltre } from './fenetre-filtre';

/** Etat de la liste : criteres appliques, page, nombre par page (0 = valeur du framework), tri, colonnes choisies, mots-cles. */
interface Etat {
  appliques: Record<string, string>;
  page: number;
  npp: number;
  tri: string;
  colonnes: string[];
  motscles: string;
}

/** debut des parametres de l'adresse qui sont des criteres */
const PREFIXES = ['crit_', 'min_', 'max_', 'eq_'];

/** Etat garde dans l'adresse de la page : /app/acte/acte-liste?crit_nom_type=Mariage&page=2 */
function lireEtat(p: ParamsPage): Etat {
  return {
    appliques: Object.fromEntries(Object.entries(p).filter(([nom]) => PREFIXES.some((x) => nom.startsWith(x)))),
    page: Number(p['page']) || 1,
    npp: Number(p['npp']) || 0,
    tri: p['ordre'] ?? '',
    colonnes: p['col'] ? p['col'].split(',') : [],
    motscles: p['motscles'] ?? '',
  };
}

@Component({
  selector: 'apj-liste',
  imports: [FormsModule, Valeur, NombrePipe, FenetreFiltre, FenetreColonnes, FenetreExport],
  templateUrl: './liste.html',
  // contient ses tableaux, qui sont flottants (col-md-12)
  host: { style: 'display: flow-root' },
})
export class Liste {
  readonly description = input.required<Recherche>();
  /** criteres fixes : { eq_id_personne: id } */
  readonly filtres = input<Params>();
  /** filtre, tri et page dans l'adresse de la page ; false dans un onglet */
  readonly url = input(true);
  /** barre d'outils : filtre, colonnes, export, mots-cles */
  readonly outils = input(true);
  readonly recap = input(true);
  readonly pagination = input(true);
  /** nombre de lignes par page ; 0 = valeur du framework */
  readonly npp = input(0);
  /** message quand il n'y a aucune ligne */
  readonly vide = input<string>();
  /** aide affichee sous les lignes */
  readonly aide = input<string>();

  // ---- etat et donnees ----

  private readonly p = parametres();
  /** etat d'une liste d'onglet, garde ici */
  private readonly local = signal(lireEtat({}));
  protected readonly etat = computed(() => (this.url() ? lireEtat(this.p()) : this.local()));

  /** colonnes totalisees : [champ, titre] */
  protected readonly sommes = computed<[string, string][]>(() => {
    const somme = this.description().somme ?? [];
    return Array.isArray(somme) ? somme.map((champ) => [champ, 'Somme de ' + champ]) : Object.entries(somme);
  });

  /** criteres envoyes a l'API (sans la page) */
  private readonly recherche = computed<Params>(() => {
    const { appliques, tri, motscles } = this.etat();
    const somme = this.sommes().map(([champ]) => champ);
    return {
      ...this.filtres(),
      ...appliques,
      ordre: tri || this.description().ordre || undefined,
      somme: somme.length ? somme.join(',') : undefined,
      motscles: motscles || undefined,
    };
  });

  protected readonly criteres = charger(() => lireCriteres(this.description().criteres));
  protected readonly resultat = charger(() => {
    const { page, npp } = this.etat();
    return apj.rechercher(this.description().classe, { ...this.recherche(), page, npp: npp || this.npp() });
  });

  // ---- affichage ----

  private readonly decrites = computed(() => versColonnes(this.description()));
  /** colonnes affichees : celles de la description, ou celles choisies dans « Reorganiser » */
  protected readonly colonnes = computed(() => {
    const choisies = this.etat().colonnes;
    if (choisies.length === 0) return this.decrites();
    return choisies.map((nom) => this.decrites().find((c) => c.nom === nom) ?? { nom, libelle: nom });
  });
  protected readonly largeur = computed(() => Math.floor(100 / Math.max(1, this.colonnes().length)) + '%');

  protected readonly types = computed<Record<string, string>>(() =>
    Object.fromEntries((this.resultat()?.champs ?? []).map((c) => [c.nom, c.type])),
  );
  protected readonly rangees = computed(() => {
    const r = this.resultat();
    if (!r) return [];
    return r.lignes.map((l) => this.colonnes().map((c) => versValeur(l, c.nom, this.types()[c.nom], c.lien, r.cle)));
  });

  protected readonly nbFiltres = computed(() => Object.values(this.etat().appliques).filter((v) => v !== '').length);
  protected readonly nbPages = computed(() => {
    const r = this.resultat();
    return !r || r.npp <= 0 ? 1 : Math.max(1, Math.ceil(r.total / r.npp));
  });
  protected readonly choixNpp = [0, 25, 50, 100, 200];
  /** tableau agrandi (bouton de la pagination) */
  protected readonly etendu = signal(false);

  // ---- fenetres ----

  protected readonly fenetre = signal<'' | 'filtre' | 'colonnes' | 'export'>('');

  /** tous les champs de la classe, pour choisir les colonnes et le tri */
  protected readonly tousChamps = computed(() =>
    (this.resultat()?.champs ?? []).map(({ nom }) => ({
      nom,
      libelle: (this.decrites().find((c) => c.nom === nom) ?? this.criteres()?.find((c) => c.nom === nom))?.libelle ?? nom,
    })),
  );
  protected readonly choixActuel = computed<ChoixColonnes>(() => ({
    colonnes: this.colonnes().map((c) => c.nom),
    tri: this.etat().tri || this.description().ordre || '',
  }));

  // ---- actions ----

  /** Nouvel etat : dans l'adresse de la page, ou garde ici (onglet) ; les donnees sont relues. */
  private appliquer(nouveau: Partial<Etat>): void {
    this.fenetre.set('');
    if (!this.url()) {
      this.local.update((e) => ({ ...e, ...nouveau }));
      return;
    }
    const q: Params = {};
    if (nouveau.appliques) {
      for (const nom of Object.keys(this.etat().appliques)) q[nom] = null;
      Object.assign(q, nouveau.appliques);
    }
    if (nouveau.page !== undefined) q['page'] = nouveau.page > 1 ? nouveau.page : null;
    if (nouveau.npp !== undefined) q['npp'] = nouveau.npp || null;
    if (nouveau.tri !== undefined) q['ordre'] = nouveau.tri;
    if (nouveau.colonnes !== undefined) q['col'] = nouveau.colonnes.join(',');
    if (nouveau.motscles !== undefined) q['motscles'] = nouveau.motscles;
    changerParametres(q);
  }

  protected filtrer(appliques: Record<string, string>): void {
    this.appliquer({ appliques, page: 1 });
  }

  protected chercher(motscles: string): void {
    this.appliquer({ motscles: motscles.trim(), page: 1 });
  }

  protected reorganiser(c: ChoixColonnes): void {
    this.appliquer({ ...c, page: 1 });
  }

  /** Clic sur l'entete d'une colonne : tri croissant, puis decroissant. */
  protected trier(nom: string): void {
    const [colonne, sens = 'asc'] = this.etat().tri.trim().split(/\s+/);
    this.appliquer({ tri: nom + (colonne === nom && sens.toLowerCase() === 'asc' ? ' desc' : ' asc'), page: 1 });
  }

  protected allerPage(page: number): void {
    if (page >= 1 && page <= this.nbPages()) this.appliquer({ page });
  }

  protected changerNpp(npp: string): void {
    this.appliquer({ npp: Number(npp), page: 1 });
  }

  /** Donnees de l'export : la page affichee, ou toutes les lignes de la recherche. */
  protected readonly preparerExport = async (toutes: boolean): Promise<ExportListe> => {
    const r = this.resultat()!;
    const lignes: Ligne[] = toutes ? await apj.tout(this.description().classe, this.recherche()) : r.lignes;
    const somme = this.sommes()[0]?.[0];
    const total = toutes ? lignes.reduce((s, l) => s + (Number(l[somme]) || 0), 0) : (r.sommes[somme] ?? 0);
    return {
      titre: this.description().titre || 'export',
      colonnes: this.colonnes(),
      valeurs: lignes.map((l) => this.colonnes().map((c) => afficher(l[c.nom], this.types()[c.nom]))),
      total: toutes ? lignes.length : r.total,
      recap: somme ? total : undefined,
    };
  };
}
