// commune/logement-carte : carte des logements (Leaflet + OpenStreetMap) ; ?id_commune= filtre, ?id= centre sur un logement
// et ouvre sa bulle.

import { Component, DestroyRef, ElementRef, afterRenderEffect, computed, inject, input, viewChild, viewChildren } from '@angular/core';
import * as L from 'leaflet';
import { BLOCS, apj, charger, naviguer } from '../../apj';

@Component({ imports: [BLOCS], templateUrl: './logement-carte.html', host: { class: 'content-wrapper' } })
export class LogementCarte {
  readonly id_commune = input<string>();
  readonly id = input<string>();

  protected readonly communes = charger(() => apj.liste('commune.Commune', 'nom'));
  protected readonly logements = charger(() =>
    apj.tout('logement.LogementLib', { eq_id_commune: this.id_commune() || undefined, ordre: 'nom_commune, nom_fokontany' }),
  );
  /** logements places : un logement sans coordonnees (0, 0) n'est pas sur la carte */
  protected readonly places = computed(() => (this.logements() ?? []).filter((l) => Number(l.latitude) !== 0 || Number(l.longitude) !== 0));

  private readonly zone = viewChild.required<ElementRef<HTMLElement>>('zone');
  /** bulles ecrites dans le .html, une par logement place */
  private readonly bulles = viewChildren<ElementRef<HTMLElement>>('bulle');
  private carte?: L.Map;

  constructor() {
    // la carte se cree une fois la page a l'ecran : Leaflet a besoin de sa taille
    afterRenderEffect(() => {
      if (this.logements()) this.dessiner();
    });
    inject(DestroyRef).onDestroy(() => this.carte?.remove());
  }

  /** Un marqueur par logement ; carte centree sur le logement choisi, sinon sur tous les logements. */
  private dessiner(): void {
    // icones copiees dans /app/leaflet/ a la compilation ; sans imagePath, Leaflet les cherche a cote de sa feuille de style
    L.Icon.Default.mergeOptions({ imagePath: 'leaflet/' });
    this.carte?.remove();
    const carte = (this.carte = L.map(this.zone().nativeElement).setView([-18.91, 47.52], 11));
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 19, attribution: '&copy; OpenStreetMap' }).addTo(carte);

    const bulles = this.bulles();
    const marqueurs = this.places().map((l, i) =>
      L.marker([Number(l.latitude), Number(l.longitude)])
        .addTo(carte)
        .bindPopup(bulles[i].nativeElement),
    );
    const choisi = marqueurs[this.places().findIndex((l) => l.id === this.id())];
    if (choisi) {
      carte.setView(choisi.getLatLng(), 17);
      choisi.openPopup();
    } else if (marqueurs.length > 0) {
      carte.fitBounds(L.latLngBounds(marqueurs.map((m) => m.getLatLng())), { padding: [30, 30], maxZoom: 16 });
    }
  }

  /** Bouton Afficher : la commune choisie passe dans l'adresse de la page. */
  protected afficher(id_commune: string): void {
    naviguer('commune/logement-carte', { id_commune: id_commune || null });
  }
}
