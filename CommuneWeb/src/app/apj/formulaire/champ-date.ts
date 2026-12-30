// <input type="date" [(ngModel)]="..."> : la valeur echangee est au format JJ/MM/AAAA du framework (le navigateur, lui,
// travaille en AAAA-MM-JJ). S'applique toute seule a chaque champ date.

import { Directive, ElementRef, forwardRef, inject } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { depuisIso, versIso } from '../format';

@Directive({
  selector: 'input[type=date][ngModel]',
  providers: [{ provide: NG_VALUE_ACCESSOR, useExisting: forwardRef(() => ChampDate), multi: true }],
  host: { '(input)': 'surSaisie(depuisIso(champ.value))', '(blur)': 'surSortie()' },
})
export class ChampDate implements ControlValueAccessor {
  protected readonly champ: HTMLInputElement = inject(ElementRef).nativeElement;
  protected readonly depuisIso = depuisIso;
  protected surSaisie: (date: string) => void = () => undefined;
  protected surSortie: () => void = () => undefined;

  writeValue(date: string | null): void {
    this.champ.value = versIso(date);
  }

  registerOnChange(f: (date: string) => void): void {
    this.surSaisie = f;
  }

  registerOnTouched(f: () => void): void {
    this.surSortie = f;
  }
}
