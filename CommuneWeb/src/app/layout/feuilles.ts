// Feuilles de style du gabarit APJ (index.html) : pages du module (ancien module.jsp) ou page de connexion (index.jsp).

/** Active les feuilles d'un gabarit et les classes de la balise body. */
export function gabarit(nom: 'module' | 'connexion'): void {
  document.querySelectorAll<HTMLLinkElement>('link[data-gabarit]').forEach((l) => (l.disabled = l.dataset['gabarit'] !== nom));
  document.body.className = nom === 'module' ? 'skin-yellow-light sidebar-mini' : '';
}

/** Icone de l'onglet du navigateur. */
export function favicon(href: string): void {
  document.querySelector<HTMLLinkElement>('link[rel=icon]')!.href = href;
}
