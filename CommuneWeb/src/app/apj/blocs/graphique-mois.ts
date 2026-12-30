// Graphique en barres par mois, une couleur par serie (Chart.js du gabarit) :
//   <apj-graphique-mois [series]="series()" />       series = computed(() => [{ titre: 'Entrées (Ar)', couleur: '#3c8dbc', mois }])

import { Component, DestroyRef, ElementRef, afterRenderEffect, inject, input, viewChild } from '@angular/core';
import { Serie } from '../analyse';

/** Chart.js du gabarit (wwwroot/dist/js/chart.js), charge au premier graphique. */
declare const Chart: any;
let chargement: Promise<void> | undefined;

function chargerChart(): Promise<void> {
  chargement ??= new Promise((fin) => {
    const script = document.createElement('script');
    script.src = '/dist/js/chart.js';
    script.onload = script.onerror = () => fin();
    document.head.append(script);
  });
  return chargement;
}

@Component({
  selector: 'apj-graphique-mois',
  templateUrl: './graphique-mois.html',
  host: { style: 'position: relative; height: 260px' },
})
export class GraphiqueMois {
  readonly series = input.required<Serie[]>();

  private readonly dessin = viewChild.required<ElementRef<HTMLCanvasElement>>('dessin');
  private graphique: any;
  private quitte = false;

  constructor() {
    // dessine une fois la page a l'ecran (il lui faut sa taille reelle), et a chaque changement des series
    afterRenderEffect(() => void this.dessiner(this.series(), this.dessin().nativeElement));
    inject(DestroyRef).onDestroy(() => {
      this.quitte = true;
      this.graphique?.destroy();
    });
  }

  private async dessiner(series: Serie[], dessin: HTMLCanvasElement): Promise<void> {
    await chargerChart();
    if (this.quitte || typeof Chart === 'undefined') return;
    this.graphique?.destroy();
    this.graphique = new Chart(dessin, {
      type: 'bar',
      data: {
        labels: series[0].mois.map((m) => m.libelles[0]),
        datasets: series.map((s) => ({ label: s.titre, backgroundColor: s.couleur, data: s.mois.map((m) => Math.trunc(m.montant)) })),
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: { legend: { display: series.length > 1 } },
        scales: { y: { beginAtZero: true } },
      },
    });
  }
}
