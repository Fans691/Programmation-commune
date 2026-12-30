// Utilisateur connecte (attribut "u" de la session du serveur) : /api/session, /api/connexion, /api/deconnexion.

import { signal } from '@angular/core';
import { apj } from './api';
import { Utilisateur } from './types';

const utilisateur = signal<Utilisateur | null>(null);

export const session = {
  /** utilisateur connecte, ou null */
  utilisateur: utilisateur.asReadonly(),

  /** Pages du module : vrai si une session est ouverte sur le serveur. */
  async verifier(): Promise<boolean> {
    if (utilisateur()) return true;
    try {
      utilisateur.set(await apj.get<Utilisateur>('/api/session'));
      return true;
    } catch {
      return false;
    }
  },

  /** Connexion (comme testLogin.jsp). */
  async connecter(identifiant: string, passe: string): Promise<void> {
    utilisateur.set(await apj.post<Utilisateur>('/api/connexion', { identifiant, passe }));
  },

  async deconnecter(): Promise<void> {
    try {
      await apj.post('/api/deconnexion');
    } finally {
      utilisateur.set(null);
    }
  },
};
