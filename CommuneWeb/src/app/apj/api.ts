// Acces aux servlets JSON du back-end C# (CommuneApp/Web/Api) : recherche, objet, listes, CRUD du framework, et
// servlets propres aux modules (/api/acte/..., /api/personne/..., /api/budget). Utilisation : await apj.objet(...).

import { Fiche, Ligne, Option, Params, Resultat, Structure } from './types';

/** Erreur renvoyee par une servlet : message metier ({"erreur": "..."}) et code HTTP. */
export class ErreurApi extends Error {
  constructor(
    message: string,
    readonly statut: number,
  ) {
    super(message);
  }
}

/** Parametres -> corps ou requete (les valeurs null / undefined ne sont pas envoyees). */
function encoder(p?: Params): URLSearchParams {
  const u = new URLSearchParams();
  if (p) for (const [k, v] of Object.entries(p)) if (v !== undefined && v !== null) u.append(k, String(v));
  return u;
}

let connexionDemandee = false;

/** Session expiree : message (une seule fois), puis page de connexion ; la page est quittee, la reponse n'arrive jamais. */
function demanderConnexion(message: string): Promise<never> {
  if (!connexionDemandee) {
    connexionDemandee = true;
    alert(message);
    location.href = '/app/';
  }
  return new Promise<never>(() => undefined);
}

/** Appel d'une servlet : en-tete X-Requested-With exige par les servlets ; session expiree (401) : page de connexion. */
async function appeler<T>(url: string, init: RequestInit): Promise<T> {
  const headers = { ...(init.headers as Record<string, string>), 'X-Requested-With': 'XMLHttpRequest' };
  const r = await fetch(url, { ...init, headers }).catch(() => {
    throw new ErreurApi("Le serveur ne répond pas : vérifiez que l'application est lancée.", 0);
  });
  const texte = await r.text();
  let corps: unknown = null;
  try {
    corps = texte ? JSON.parse(texte) : null;
  } catch {
    corps = null;
  }
  if (!r.ok) {
    const message = (corps as { erreur?: string } | null)?.erreur ?? r.status + ' ' + r.statusText;
    if (r.status === 401 && !url.startsWith('/api/session') && !url.startsWith('/api/connexion')) return demanderConnexion(message);
    throw new ErreurApi(message, r.status);
  }
  return corps as T;
}

/** GET d'une servlet : get('/api/personne/fiche', { id }). */
function get<T>(url: string, params?: Params): Promise<T> {
  const q = encoder(params).toString();
  return appeler<T>(url + (q ? '?' + q : ''), { method: 'GET' });
}

/** POST d'une servlet (formulaire) : post('/api/acte/creer', valeurs). */
function post<T>(url: string, params: Params = {}): Promise<T> {
  return appeler<T>(url, {
    method: 'POST',
    headers: { 'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8' },
    body: encoder(params).toString(),
  });
}

/** Les servlets du framework, comme les classes affichage du framework Java. */
export const apj = {
  get,
  post,

  /** Recherche paginee (PageRecherche) : criteres crit_, min_, max_, eq_, ne_, null_, ordre, page, npp, somme. */
  rechercher(classe: string, params: Params = {}): Promise<Resultat> {
    return get<Resultat>('/api/rechercher', { classe, ...params });
  },

  /** Toutes les lignes (npp = -1). */
  async tout(classe: string, params: Params = {}): Promise<Ligne[]> {
    return (await get<Resultat>('/api/rechercher', { classe, ...params, npp: -1 })).lignes;
  },

  /** Un objet par son identifiant (PageConsulte). */
  objet(classe: string, id: string | undefined): Promise<Fiche> {
    return get<Fiche>('/api/objet', { classe, id: id ?? '' });
  },

  /** Champs d'une classe et valeurs par defaut (PageInsert). */
  champs(classe: string): Promise<Structure> {
    return get<Structure>('/api/champs', { classe });
  },

  /** Options d'une liste deroulante (affichage.Liste). */
  liste(classe: string, libelle: string, criteres: Params = {}, valeur?: string): Promise<Option[]> {
    return get<Option[]>('/api/liste', { classe, libelle, valeur, ...criteres });
  },

  /** CRUD du framework (apresTarif) : acte = insert | update | delete | valider | annuler. */
  crud(acte: string, classe: string, valeurs: Params = {}): Promise<{ id: string }> {
    return post<{ id: string }>('/api/crud', { ...valeurs, acte, classe });
  },

  /**
   * Document a lignes (apresMultiple) : acte = insert | update, en-tete, puis lignes (champ -> valeur). Le serveur recoit
   * id_article_0, quantite_0, id_article_1... ; en modification, une ligne absente est supprimee. Tout ou rien.
   */
  multiple(acte: 'insert' | 'update', classe: string, entete: Params, lignes: Params[]): Promise<{ id: string }> {
    const p: Params = { ...entete, acte, classe, ids: lignes.map((_, i) => i).join(',') };
    lignes.forEach((ligne, i) => Object.entries(ligne).forEach(([champ, v]) => (p[champ + '_' + i] = v)));
    return post<{ id: string }>('/api/multiple', p);
  },

  /**
   * Methode [ApiMethode] d'une classe metier, en lecture (rien n'est enregistre) :
   *   const r = await apj.appeler<Resume>('acte.TypeActe', 'recette', { id })
   */
  appeler<T>(classe: string, methode: string, params: Params = {}): Promise<T> {
    return get<T>('/api/methode', { ...params, classe, methode });
  },

  /** Methode [ApiMethode] d'une classe metier qui enregistre (transaction validee si elle reussit, annulee sinon). */
  executer<T>(classe: string, methode: string, params: Params = {}): Promise<T> {
    return post<T>('/api/methode', { ...params, classe, methode });
  },
};

/** Type de l'objet apj (passe aux fonctions des descriptions, ex. resume d'une fiche). */
export type Apj = typeof apj;

/** Message d'une erreur (exception metier renvoyee par la servlet, ou erreur du navigateur). */
export function erreur(e: unknown): string {
  return e instanceof Error ? e.message : String(e);
}

/** Affiche l'erreur comme les pages JSP (alert). */
export function alerte(e: unknown): void {
  alert(erreur(e));
}
