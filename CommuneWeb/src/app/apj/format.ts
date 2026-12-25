// Formats d'affichage du framework : nombres "28 000", dates JJ/MM/AAAA, entites HTML des libelles.

const NOMBRE = new Intl.NumberFormat('fr-FR', { maximumFractionDigits: 6 });

/** Nombre au format du framework : separateur de milliers espace, virgule decimale. */
export function nombre(v: unknown): string {
  if (v === null || v === undefined || v === '') return '';
  const n = Number(v);
  if (isNaN(n)) return String(v);
  return NOMBRE.format(n).replace(/[\u00A0\u202F]/g, ' '); // espaces insecables du format francais -> espace simple
}

/** Nombre saisi au clavier -> nombre : "1 500,5" -> 1500.5 ; 0 si vide ou invalide. */
export function versNombre(v: unknown): number {
  const n = Number(
    String(v ?? '')
      .replace(/[\s\u00A0\u202F]/g, '')
      .replace(',', '.'),
  );
  return isNaN(n) ? 0 : n;
}

/** Montant en ariary : "10 000 Ar". */
export function ariary(v: unknown): string {
  return nombre(v ?? 0) + ' Ar';
}

/** Valeur affichee dans un tableau ou une fiche. */
export function afficher(v: unknown, type?: string): string {
  if (v === null || v === undefined) return '';
  if (type === 'nombre' || typeof v === 'number') return nombre(v);
  return texte(String(v));
}

/** Zone de texte (textarea) du navigateur : un texte qu'on y place voit ses entites decodees (&eacute; -> é), sans creer de balise. */
const decodeur = typeof document !== 'undefined' ? document.createElement('textarea') : null;

/** Texte venant d'une classe metier qui contient des entites HTML (&eacute;...) : decode pour l'affichage. */
export function texte(s: string | null | undefined): string {
  if (!s) return '';
  if (!s.includes('&') || !decodeur) return s;
  decodeur.innerHTML = s;
  return decodeur.value;
}

/** JJ/MM/AAAA -> AAAA-MM-JJ (valeur d'un champ de type date). */
export function versIso(d: string | null | undefined): string {
  const m = /^(\d{2})\/(\d{2})\/(\d{4})$/.exec(d ?? '');
  return m ? `${m[3]}-${m[2]}-${m[1]}` : '';
}

/** AAAA-MM-JJ -> JJ/MM/AAAA (format attendu par le framework). */
export function depuisIso(d: string | null | undefined): string {
  const m = /^(\d{4})-(\d{2})-(\d{2})$/.exec(d ?? '');
  return m ? `${m[3]}/${m[2]}/${m[1]}` : '';
}

/** Date du jour JJ/MM/AAAA (Utilitaire.dateDuJour). */
export function aujourdhui(): string {
  const d = new Date();
  return `${String(d.getDate()).padStart(2, '0')}/${String(d.getMonth() + 1).padStart(2, '0')}/${d.getFullYear()}`;
}

/** JJ/MM/AAAA -> Date (null si invalide). */
export function versDate(d: string | null | undefined): Date | null {
  const m = /^(\d{2})\/(\d{2})\/(\d{4})$/.exec(d ?? '');
  return m ? new Date(Number(m[3]), Number(m[2]) - 1, Number(m[1])) : null;
}

/** Libelles accentues des valeurs sans accent de la base (Celibataire, Marie, Divorce, Decede...). */
export function situation(s: string | null | undefined): string {
  return (s ?? '')
    .replace('Celibataire', 'Célibataire')
    .replace('Mariee', 'Mariée')
    .replace(/^Marie$/, 'Marié')
    .replace('Divorcee', 'Divorcée')
    .replace(/^Divorce$/, 'Divorcé');
}
