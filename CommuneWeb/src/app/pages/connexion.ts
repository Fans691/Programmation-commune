// Page de connexion (ancien index.jsp + pages/testLogin.jsp) et accueil (ancien accueil.jsp).

import { Enfant, alerte, el, naviguer, session } from '../apj';

// icones de la page de connexion (dessins SVG du gabarit)
const ICONE_IDENTIFIANT = 'M12 12a5 5 0 1 0-5-5 5 5 0 0 0 5 5zm0 2c-5.33 0-8 2.67-8 6a1 1 0 0 0 1 1h14a1 1 0 0 0 1-1c0-3.33-2.67-6-8-6z';
const ICONE_CADENAS =
  'M17 10h-1V7a4 4 0 0 0-8 0v3H7a2 2 0 0 0-2 2v7a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2v-7a2 2 0 0 0-2-2zm-6 0V7a3 3 0 0 1 6 0v3z';
const ICONE_OEIL =
  'M12 5C7 5 2.73 8.11 1 12c1.73 3.89 6 7 11 7s9.27-3.11 11-7c-1.73-3.89-6-7-11-7zm0 12a5 5 0 1 1 5-5 5 5 0 0 1-5 5zm0-8a3 3 0 1 0 3 3 3 3 0 0 0-3-3z';

function icone(dessin: string): HTMLElement {
  return el('svg', { viewBox: '0 0 24 24', width: '18', height: '18', fill: 'currentColor' }, el('path', { d: dessin }));
}

/** Page de connexion : /api/connexion ouvre la session du framework, puis l'accueil. */
export function Connexion(): Enfant {
  const identifiant = el('input', {
    type: 'text',
    name: 'identifiant',
    placeholder: 'Entrez votre identifiant',
    required: true,
  }) as HTMLInputElement;
  const passe = el('input#password-input', {
    type: 'password',
    name: 'passe',
    placeholder: 'Entrez votre mot de passe',
    required: true,
  }) as HTMLInputElement;
  const envoyer = el('button#login-btn.btn-primary', { type: 'submit' }, el('span#login-btn-text', 'Se connecter')) as HTMLButtonElement;

  // bouton oeil : affiche ou masque le mot de passe
  const oeil = el(
    'button#toggle-password.toggle-eye',
    { type: 'button', onclick: () => montrerPasse(passe.type === 'password') },
    icone(ICONE_OEIL),
  );
  const montrerPasse = (visible: boolean) => {
    passe.type = visible ? 'text' : 'password';
    const texte = visible ? 'Masquer le mot de passe' : 'Afficher le mot de passe';
    oeil.setAttribute('aria-pressed', String(visible));
    oeil.setAttribute('aria-label', texte);
    oeil.setAttribute('title', texte);
  };
  montrerPasse(false);

  const connecter = async (ev: Event) => {
    ev.preventDefault();
    envoyer.disabled = true;
    try {
      await session.connecter(identifiant.value, passe.value);
      naviguer('accueil');
    } catch (e) {
      alerte(e);
    } finally {
      envoyer.disabled = false;
    }
  };

  const champ = (libelle: string, dessin: string, ...saisie: HTMLElement[]) =>
    el(
      'label.field',
      el('span.label', libelle),
      el('span.input-wrap', el('span.icon', { 'aria-hidden': 'true' }, icone(dessin)), ...saisie),
    );

  return el(
    'div.page',
    el(
      'div.frame',
      el(
        'section.panel-left',
        el(
          'header.brand',
          { style: 'text-align: center; margin-top: 70px;' },
          el('img.logo', { src: '/assets/img/logo-activo.png', alt: 'Logo' }),
        ),
        el(
          'main.card',
          el('h1', 'Connexion'),
          el('p.subtitle', 'Accédez à vos outils de gestion'),
          el(
            'form.form',
            { onsubmit: connecter },
            champ('Identifiant', ICONE_IDENTIFIANT, identifiant),
            champ('Mot de passe', ICONE_CADENAS, passe, oeil),
            envoyer,
          ),
        ),
        el('footer.footer', el('img.logo', { src: '/assets/img/Logo-Async-Footer.png', alt: 'Logo Async' }), el('span.by', 'by BICI')),
      ),
      el('aside.panel-right', { 'aria-hidden': 'true' }, el('div.image')),
    ),
  );
}

/** accueil : page d'arrivee apres la connexion. */
export function Accueil(): Enfant {
  return el(
    'div.row.m-0',
    el(
      'div.col-md-12.nopadding',
      el('h1.title-service.h142pxBold.m-0', 'Accueil'),
      el('p.desc-service.h617pxRegular', 'Bienvenue ' + (session.utilisateur()?.nom ?? '')),
    ),
  );
}
