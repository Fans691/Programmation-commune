// Contenu des exports d'une liste (bouton Exporter de apj-liste), envoye a la servlet /download du framework :
// csv, xml, ou tableau pour le pdf. Le xml et le tableau sont construits avec le DOM : les valeurs sont echappees
// automatiquement et aucune balise n'est ecrite a la main.

const FIN_DE_LIGNE = '\r\n';
const DECLARATION_XML = '<?xml version="1.0" encoding="UTF-8"?>';

/**
 * Valeur d'une cellule. La servlet /download change l'etoile en guillemet et l'espace insecable en espace simple.
 * Ici l'etoile devient une espace, et l'espace insecable une espace simple des maintenant : le DOM l'ecrirait
 * sous forme d'entite, que la servlet ne remplace pas.
 */
function valeurExport(valeur: string): string {
  return valeur.replace(/[*\u00A0]/g, ' ');
}

/** csv : ligne des entetes puis une ligne par enregistrement, valeurs separees par des points-virgules. */
export function contenuCsv(entetes: string[], lignes: string[][]): string {
  return [entetes, ...lignes].map((ligne) => ligne.map((v) => v.replace(/[;\r\n*]/g, ' ')).join(';')).join(FIN_DE_LIGNE);
}

/** xml : element racine tableau, un element ligne par enregistrement, et dedans un element par colonne (nom du champ). */
export function contenuXml(colonnes: string[], lignes: string[][]): string {
  const doc = document.implementation.createDocument(null, 'tableau');
  const tableau = doc.documentElement;
  tableau.append(FIN_DE_LIGNE);
  lignes.forEach((valeurs, n) => {
    if (n > 0) tableau.append(FIN_DE_LIGNE);
    const ligne = doc.createElement('ligne');
    colonnes.forEach((colonne, i) => {
      const champ = doc.createElement(colonne);
      champ.append(valeurExport(valeurs[i])); // toujours un texte, meme vide : balise ouvrante et fermante
      ligne.append(champ);
    });
    tableau.append(ligne);
  });
  tableau.append(FIN_DE_LIGNE);
  return DECLARATION_XML + FIN_DE_LIGNE + new XMLSerializer().serializeToString(doc) + FIN_DE_LIGNE;
}

/** Tableau du pdf (bordure, centre) : ligne des entetes puis une ligne par enregistrement. */
export function contenuTableau(entetes: string[], lignes: string[][]): string {
  const tableau = document.createElement('table');
  tableau.setAttribute('align', 'center');
  tableau.setAttribute('border', '1');
  tableau.append(ligneTableau('th', entetes));
  for (const valeurs of lignes) tableau.append(ligneTableau('td', valeurs));
  return tableau.outerHTML;
}

/** Une ligne du tableau : cellules d'entete (th) ou de donnees (td). */
function ligneTableau(cellule: 'th' | 'td', valeurs: string[]): HTMLTableRowElement {
  const ligne = document.createElement('tr');
  for (const v of valeurs) {
    const c = document.createElement(cellule);
    c.textContent = valeurExport(v);
    ligne.append(c);
  }
  return ligne;
}
