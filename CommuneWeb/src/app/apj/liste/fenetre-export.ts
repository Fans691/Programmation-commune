// Fenetre « Exporter » d'une liste : fichier csv, xml ou pdf prepare par ../export.ts, telecharge par la servlet /download
// du framework.

import { Component, input, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ExportListe, telecharger } from '../export';
import { Fenetre } from './fenetre';

@Component({ selector: 'apj-fenetre-export', imports: [FormsModule, Fenetre], templateUrl: './fenetre-export.html' })
export class FenetreExport {
  /** prepare les donnees : la page affichee, ou toutes les lignes de la recherche */
  readonly preparer = input.required<(toutes: boolean) => ExportListe | Promise<ExportListe>>();
  readonly fermer = output<void>();

  protected readonly formats = [
    { ext: 'csv', titre: 'Format .csv', texte: "Parfait pour l'importation dans des bases de données." },
    { ext: 'xml', titre: 'Format .xml', texte: 'Recommandé pour les échanges de données entre systèmes.' },
    { ext: 'pdf', titre: 'Format .pdf', texte: "Idéal pour l'impression ou le partage de rapports. Contenu non modifiable." },
  ];
  protected readonly ext = signal('csv');
  /** 0 = page affichee, 1 = toutes les donnees */
  protected readonly donnee = signal('0');
  protected readonly paysage = signal(false);

  protected async exporter(): Promise<void> {
    telecharger(this.ext(), await this.preparer()(this.donnee() === '1'), this.paysage());
    this.fermer.emit();
  }
}
