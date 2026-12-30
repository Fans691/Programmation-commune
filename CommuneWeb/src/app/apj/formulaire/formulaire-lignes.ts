// Document a lignes (facture, bon de commande, reception...) : equivalent de affichage.PageInsertMultiple et de
// apresMultiple.jsp. Un en-tete, puis un tableau dont chaque ligne est un objet de la classe fille ; tout est enregistre
// ensemble. Affiche par les pages pageSaisieLignes(...).

import { Component, input, linkedSignal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { apj } from '../api';
import { charger } from '../charger';
import { texte, versNombre } from '../format';
import { naviguer } from '../navigation';
import { Champ, ChampLigne, DescriptionLignes, Ligne, Option, Params, ParamsPage, SaisieLignes, Valeurs } from '../types';
import { Champs } from './champs';
import { Envoi, choisirPremiers, enTexte, preparerChamps, valeurDefaut, valeursDepart } from './preparation';

/** Colonne saisie du tableau : ses choix sont charges. */
interface ColonneSaisie extends Omit<ChampLigne, 'options'> {
  nom: string;
  libelle: string;
  options?: Option[];
  /** objets de la liste, pour recopier leurs colonnes dans la ligne */
  objets?: Map<string, Ligne>;
}

@Component({ selector: 'apj-formulaire-lignes', imports: [FormsModule, Champs], templateUrl: './formulaire-lignes.html' })
export class FormulaireLignes {
  readonly description = input.required<DescriptionLignes>();
  /** document a modifier ; vide = creation */
  readonly id = input<string>();
  /** creation : parametres de l'adresse, donnes a depart(...) et repris par les champs du meme nom */
  readonly adresse = input<ParamsPage>({});

  protected readonly formulaire = charger(() => this.preparer(this.description(), this.id(), this.adresse()));
  /** en-tete du document */
  protected readonly entete = linkedSignal<Valeurs>(() => ({ ...this.formulaire()?.initiales }));
  protected readonly lignes = linkedSignal<Ligne[]>(() => this.lignesDepart());
  protected readonly envoi = new Envoi();

  // ---- lecture ----

  private async preparer(d: DescriptionLignes, id: string | undefined, adresse: ParamsPage) {
    const [document, fille, colonnes, depart] = await Promise.all([
      apj.champs(d.classe),
      apj.champs(d.lignes.classe),
      preparerColonnes(d.lignes),
      id ? null : d.depart?.(adresse),
    ]);
    // les champs de l'en-tete qui ne sont pas decrits sont caches : ils gardent leur valeur
    const decrits = Object.keys(d.champs).map((n) => n.toLowerCase());
    const caches = document.champs.map((c) => c.nom).filter((n) => !decrits.includes(n.toLowerCase()));
    const rendus = await preparerChamps(document.champs, d.champs, [...caches, ...(d.caches ?? [])], document.cle);

    let initiales = valeursDepart(document.champs, d.champs, adresse);
    let lignes = depart?.lignes ?? [];
    if (id) {
      const { objet } = await apj.objet(d.classe, id);
      initiales = Object.fromEntries(document.champs.map((c) => [c.nom, enTexte(objet[c.nom])]));
      lignes = await apj.tout(d.lignes.lecture ?? d.lignes.classe, { ['eq_' + d.lignes.liaison]: id, ordre: 'id' });
    } else {
      for (const [nom, v] of Object.entries(depart?.entete ?? {})) initiales[nom] = enTexte(v);
      choisirPremiers(rendus, initiales);
    }
    const calculs = Object.entries(d.lignes.calculs ?? {}).map(([nom, [libelle, valeur]]) => ({ nom, libelle, valeur }));
    return { document, fille, colonnes, calculs, rendus, initiales, lignes };
  }

  // ---- lignes ----

  private lignesDepart(): Ligne[] {
    return this.completer((this.formulaire()?.lignes ?? []).map((l) => ({ ...l })));
  }

  /** Il y a toujours une ligne vide a la fin, sauf quand les lignes viennent d'un autre document. */
  private completer(lignes: Ligne[]): Ligne[] {
    const colonnes = this.formulaire()?.colonnes;
    const derniere = lignes.at(-1);
    if (!colonnes || this.description().lignes.fixes || (derniere && this.estVide(derniere))) return lignes;
    return [...lignes, Object.fromEntries(colonnes.map((c) => [c.nom, valeurDefaut(c) ?? '']))];
  }

  /** Ligne pas encore remplie : son premier champ est vide. */
  protected estVide(ligne: Ligne): boolean {
    return enTexte(ligne[this.formulaire()!.colonnes[0].nom]) === '';
  }

  protected retirer(ligne: Ligne): void {
    this.lignes.update((lignes) => this.completer(lignes.filter((l) => l !== ligne)));
  }

  /** Choix dans une liste : les colonnes de l'objet choisi sont recopiees dans la ligne (prix, TVA de l'article). */
  protected choisir(c: ColonneSaisie, ligne: Ligne, valeur: string): void {
    ligne[c.nom] = valeur;
    const objet = c.objets?.get(valeur);
    if (objet) for (const [champ, colonne] of Object.entries(c.recopier ?? {})) ligne[champ] = enTexte(objet[colonne]);
    this.lignes.update((lignes) => this.completer(lignes));
  }

  /** Texte d'une valeur qui ne se change pas. */
  protected libelleChoisi(c: ColonneSaisie, ligne: Ligne): string {
    const valeur = enTexte(ligne[c.nom]);
    return c.options?.find((o) => o.valeur === valeur)?.libelle ?? texte(valeur);
  }

  /** Lignes a enregistrer : celles dont le champ requis est rempli. */
  private remplies(): Ligne[] {
    const requis = this.description().lignes.requis ?? this.formulaire()!.colonnes[0].nom;
    return this.lignes().filter((l) => !['', '0'].includes(enTexte(l[requis]).trim()));
  }

  protected totaux(): [string, string][] {
    return this.description().lignes.totaux?.(this.remplies(), this.entete()) ?? [];
  }

  /** Entree passe au champ suivant du tableau au lieu d'envoyer le formulaire. */
  protected champSuivant(ev: Event): void {
    if (!(ev.target instanceof HTMLInputElement)) return;
    ev.preventDefault();
    const champs = [...(ev.currentTarget as HTMLElement).querySelectorAll<HTMLElement>('input, select')];
    champs[champs.indexOf(ev.target) + 1]?.focus();
  }

  // ---- enregistrement ----

  protected reinitialiser(): void {
    this.entete.set({ ...this.formulaire()?.initiales });
    this.lignes.set(this.lignesDepart());
  }

  protected enregistrer(): Promise<void> {
    return this.envoi.lancer(async () => {
      const d = this.description();
      const { document, fille } = this.formulaire()!;
      if (d.question && !confirm(d.question)) return;
      const entete = extraire(this.entete(), document.champs, this.id() ? '' : document.cle);
      const lignes = this.remplies().map((l) => extraire(l, fille.champs));
      const { id } = await apj.multiple(this.id() ? 'update' : 'insert', d.classe, entete, lignes);
      naviguer(d.retour, { id });
    });
  }
}

/** Charge les listes des colonnes (affichage.Liste) ; avec recopier, les objets complets sont lus. */
function preparerColonnes(d: SaisieLignes): Promise<ColonneSaisie[]> {
  return Promise.all(
    Object.entries(d.champs).map(async ([nom, c]): Promise<ColonneSaisie> => {
      if (typeof c === 'string') return { nom, libelle: c };
      const colonne = { ...c, nom, libelle: c.libelle ?? nom } as ColonneSaisie;
      if (!c.liste) return colonne;
      const { classe, libelle, valeur = 'id', criteres = {} } = c.liste;
      if (!c.recopier) {
        const options = await apj.liste(classe, libelle, criteres, valeur);
        return { ...colonne, options: options.map((o) => ({ ...o, libelle: texte(o.libelle) })) };
      }
      const objets = await apj.tout(classe, { ...criteres, ordre: libelle });
      return {
        ...colonne,
        options: objets.map((o) => ({ valeur: String(o[valeur]), libelle: texte(enTexte(o[libelle])) })),
        objets: new Map(objets.map((o) => [String(o[valeur]), o])),
      };
    }),
  );
}

/** Champs de la classe presents dans l'objet (sauf la cle d'un nouveau document) : ce qui est envoye au serveur. */
function extraire(objet: Ligne, champs: Champ[], sauf = ''): Params {
  const p: Params = {};
  for (const c of champs) {
    const valeur = enTexte(objet[c.nom]);
    if (c.nom === sauf || objet[c.nom] === undefined || objet[c.nom] === null) continue;
    // nombre saisi « 1 500,5 » -> 1500.5
    p[c.nom] = c.type === 'nombre' && valeur.trim() !== '' ? versNombre(valeur) : valeur;
  }
  return p;
}
