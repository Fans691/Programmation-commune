// Formats d'affichage dans un fichier .html : {{ montant | ariary }}, {{ quantite | nombre }}, {{ libelle | texte }}.

import { Pipe, PipeTransform } from '@angular/core';
import { ariary, nombre, texte } from './format';

/** Montant : 28000 -> « 28 000 Ar ». */
@Pipe({ name: 'ariary' })
export class AriaryPipe implements PipeTransform {
  transform = ariary;
}

/** Nombre : 28000 -> « 28 000 ». */
@Pipe({ name: 'nombre' })
export class NombrePipe implements PipeTransform {
  transform = nombre;
}

/** Texte du metier qui contient des entites HTML : &eacute; -> é. */
@Pipe({ name: 'texte' })
export class TextePipe implements PipeTransform {
  transform = texte;
}
