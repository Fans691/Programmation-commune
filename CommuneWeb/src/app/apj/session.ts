// Utilisateur connecte (attribut "u" de la session du serveur) : /api/session, /api/connexion, /api/deconnexion.

import { apj } from './api';
import { Utilisateur } from './types';

let utilisateur: Utilisateur | null = null;

export const session = {
  /** utilisateur connecte, ou null */
  utilisateur(): Utilisateur | null {
    return utilisateur;
  },

  /** Pages du module : vrai si une session est ouverte sur le serveur. */
  async verifier(): Promise<boolean> {
    if (utilisateur) return true;
    try {
      utilisateur = await apj.get<Utilisateur>('/api/session');
      return true;
    } catch {
      return false;
    }
  },

  /** Connexion (comme testLogin.jsp). */
  async connecter(identifiant: string, passe: string): Promise<Utilisateur> {
    utilisateur = await apj.post<Utilisateur>('/api/connexion', { identifiant, passe });
    return utilisateur;
  },

  async deconnecter(): Promise<void> {
    try {
      await apj.post('/api/deconnexion');
    } finally {
      utilisateur = null;
    }
  },
};
