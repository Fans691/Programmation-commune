// Criteres du filtre d'une liste (listeCrt / listeInt de PageRecherche), prets a afficher.

import { apj } from '../api';
import { texte } from '../format';
import { Critere, Option } from '../types';

/** Champ du filtre ; cle = parametre envoye a l'API : crit_nom (contient), eq_id_commune (egal), min_date / max_date. */
export interface ChampFiltre {
  /** champ de la classe */
  nom: string;
  cle: string;
  libelle: string;
  /** liste deroulante */
  options?: Option[];
  /** champ d'un intervalle : moins large */
  intervalle?: boolean;
}

/** Champs du filtre d'une liste ; les choix lus dans une classe ou une servlet ont un choix vide en tete (pas de filtre). */
export async function lireCriteres(criteres: Record<string, string | Critere> = {}): Promise<ChampFiltre[]> {
  const champs = await Promise.all(
    Object.entries(criteres).map(([nom, c]) => lireCritere(nom, typeof c === 'string' ? { libelle: c } : c)),
  );
  return champs.flat();
}

async function lireCritere(nom: string, c: Critere): Promise<ChampFiltre[]> {
  const libelle = texte(c.libelle ?? nom);
  if (c.intervalle) {
    const [du, au] = c.intervalle;
    return [
      { nom, cle: 'min_' + nom, libelle: du, intervalle: true },
      { nom, cle: 'max_' + nom, libelle: au, intervalle: true },
    ];
  }
  let lus: Option[] | null = null;
  if (c.liste) lus = await apj.liste(c.liste.classe, c.liste.libelle, c.liste.criteres ?? {}, c.liste.valeur);
  else if (typeof c.options === 'string') lus = await apj.get<Option[]>(c.options);
  if (lus) {
    const options = [
      { valeur: '', libelle: c.libelleVide ?? 'Tous' },
      ...lus.map((o) => ({ valeur: o.valeur, libelle: texte(o.libelle) })),
    ];
    return [{ nom, cle: 'eq_' + nom, libelle, options }];
  }
  return [{ nom, cle: 'crit_' + nom, libelle, options: c.options as Option[] | undefined }];
}
