// Gabarit des pages du module (ancien pages/module.jsp) : en-tete, menu dynamique, contenu (#butjsp), pied.
// Les pages s'affichent dans #butjsp, dans un bloc content-wrapper, comme les pages JSP.

import { Component, afterNextRender, inject, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterLink, RouterOutlet } from '@angular/router';
import { naviguer, pageActuelle, session } from '../apj';
import { Barre } from './barre';
import { favicon, gabarit } from './feuilles';

@Component({
  imports: [RouterOutlet, RouterLink, Barre],
  templateUrl: './gabarit.html',
  host: {
    class: 'wrapper',
    style: 'max-width: none !important; padding: 0 !important',
    '(window:resize)': 'ajusterHauteur()',
    '(click)': 'clicPage($event)',
  },
})
export class Gabarit {
  protected readonly utilisateur = session.utilisateur;
  /** logo de la societe (MaSociete) */
  protected readonly logo = chemin(this.utilisateur()?.logo || 'assets/img/logo.png');
  /** fenetre « Déconnexion » de l'utilisateur */
  protected readonly popup = signal(false);
  private readonly barre = viewChild.required(Barre);

  constructor() {
    gabarit('module');
    favicon('/assets/img/favicon.png');
    let precedente = '';
    inject(Router)
      .events.pipe(takeUntilDestroyed())
      .subscribe((e) => {
        if (!(e instanceof NavigationEnd)) return;
        // une autre page s'ouvre en haut ; un onglet, un tri ou un filtre ne bouge pas la page
        const { page } = pageActuelle();
        if (page !== precedente) window.scrollTo(0, 0);
        precedente = page;
        this.ajusterHauteur();
      });
    afterNextRender(() => this.ajusterHauteur());
  }

  /** Hauteur minimale des pages = fenetre - en-tete - pied (comme $.AdminLTE.layout.fix() du gabarit). */
  protected ajusterHauteur(): void {
    const hauteur = (bloc: string) => document.querySelector<HTMLElement>(bloc)?.offsetHeight ?? 0;
    const contenu = Math.max(0, window.innerHeight - hauteur('.main-header') - hauteur('.main-footer'));
    document.documentElement.style.setProperty('--apj-hauteur-contenu', contenu + 'px');
  }

  /** Un clic ailleurs ferme la fenetre de l'utilisateur, et le menu sur petit ecran. */
  protected clicPage(ev: MouseEvent): void {
    this.popup.set(false);
    this.barre().clicPage(ev.target);
  }

  protected async deconnecter(): Promise<void> {
    await session.deconnecter();
    naviguer('');
  }
}

/** Chemin d'une image de la societe : "assets/img/logo.png" -> "/assets/img/logo.png". */
function chemin(image: string): string {
  return /^(https?:|\/)/.test(image) ? image : '/' + image;
}
