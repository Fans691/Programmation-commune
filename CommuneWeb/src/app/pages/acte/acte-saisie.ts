// acte/acte-saisie?code=... ou ?id_type_acte=... : creation d'un acte (acte + informations specifiques du type + personne
// creee par l'acte pour une naissance ou une arrivee), envoyee a /api/acte/creer (ActeCivil.creer).

import { Component, linkedSignal } from '@angular/core';
import { BLOCS, Envoi, Params, apj, charger, choisirPremiers, naviguer, parametres } from '../../apj';
import { FormulaireActe, Partie, parties } from './acte-champs';

@Component({ imports: [BLOCS], templateUrl: './acte-saisie.html', host: { class: 'content-wrapper' } })
export class ActeSaisie {
  private readonly p = parametres();

  protected readonly formulaire = charger(async () => {
    const p = this.p();
    const f = await apj.get<FormulaireActe>('/api/acte/formulaire', {
      code: p['id_type_acte'] ? undefined : p['code'],
      id_type_acte: p['id_type_acte'],
    });
    const initiales = parties(f, p);
    for (const partie of initiales) choisirPremiers(partie.champs, partie.valeurs);
    return { ...f, parties: initiales };
  });
  protected readonly parties = linkedSignal(() => this.copie());
  protected readonly envoi = new Envoi();

  private copie(): Partie[] {
    return (this.formulaire()?.parties ?? []).map((p) => ({ ...p, valeurs: { ...p.valeurs } }));
  }

  protected reinitialiser(): void {
    this.parties.set(this.copie());
  }

  /**
   * Comme le formulaire JSP, tous les champs des trois parties sont envoyes ; pour un nom en double (date_naissance), la
   * premiere partie gagne, comme request.getParameter.
   */
  protected creer(): Promise<void> {
    return this.envoi.lancer(async () => {
      const valeurs: Params = { id_type_acte: this.formulaire()!.type.id, acte: 'creer' };
      for (const partie of this.parties()) for (const nom of partie.noms) valeurs[nom] ??= partie.valeurs[nom] ?? '';
      const { id } = await apj.post<{ id: string }>('/api/acte/creer', valeurs);
      naviguer('acte/acte-fiche', { id });
    });
  }
}
