// commune/personne-saisie : une personne ne se cree que par un acte (message et boutons) ; modification
// (&acte=update&id=...) de son identite, avec son logement actuel.

import { Component, computed, input } from '@angular/core';
import { BLOCS, DescriptionSaisie, apj, bouton, charger, choix } from '../../apj';

@Component({ imports: [BLOCS], templateUrl: './personne-saisie.html', host: { class: 'content-wrapper' } })
export class PersonneSaisie {
  readonly acte = input<string>();
  readonly id = input<string>();

  protected readonly modification = computed(() => this.acte() === 'update' && !!this.id());
  protected readonly personne = charger(async () => {
    if (!this.modification()) return undefined;
    return (await apj.objet('personne.PersonneLib', this.id())).objet;
  });

  /** une personne s'enregistre par un acte : boutons de la page « Nouvelle personne » */
  protected readonly actes = [
    bouton('Déclarer une naissance', 'acte/acte-saisie', { code: 'NAISSANCE' }),
    bouton('Enregistrer une arrivée', 'acte/acte-saisie', { code: 'ARRIVEE' }),
  ];

  /** identite (personne.Personne, controlerPersonne) ; le logement et le deces ne changent que par des actes */
  protected readonly identite: DescriptionSaisie = {
    titre: "Modification d'une personne",
    classe: 'personne.Personne',
    nomtable: 'PERSONNE',
    champs: {
      nom: 'Nom',
      prenom: 'Prénom',
      sexe: choix('Sexe', ['M', 'Masculin'], ['F', 'Féminin'], ['AUTRE', 'Autre']),
      date_naissance: 'Date de naissance',
      lieu_naissance: 'Lieu de naissance',
      numero_cin: 'Numéro CIN (12 chiffres)',
      nationalite: 'Nationalité',
      profession: 'Profession',
      telephone: 'Téléphone',
      adresse: 'Adresse postale',
    },
    caches: ['id_logement', 'date_deces'],
    retour: 'commune/personne-fiche',
  };
}
