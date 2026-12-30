// Exports d'une liste (fenetre « Exporter ») : contenu csv, xml, ou tableau du pdf, envoye a la servlet /download du
// framework. Le xml et le tableau sont construits avec le DOM : les valeurs sont echappees automatiquement et aucune balise
// n'est ecrite a la main.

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
function contenuCsv(entetes: string[], lignes: string[][]): string {
  return [entetes, ...lignes].map((ligne) => ligne.map((v) => v.replace(/[;\r\n*]/g, ' ')).join(';')).join(FIN_DE_LIGNE);
}

/** xml : element racine tableau, un element ligne par enregistrement, et dedans un element par colonne (nom du champ). */
function contenuXml(colonnes: string[], lignes: string[][]): string {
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
function contenuTableau(entetes: string[], lignes: string[][]): string {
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

/** Donnees d'un export : titre du fichier, colonnes (champ et libelle), valeurs affichees, nombre de lignes, total. */
export interface ExportListe {
  titre: string;
  colonnes: { nom: string; libelle: string }[];
  valeurs: string[][];
  total: number;
  /** somme de la premiere colonne totalisee */
  recap?: number;
}

/** Envoie l'export a la servlet /download du framework, qui renvoie le fichier : le navigateur le telecharge. */
export function telecharger(ext: string, e: ExportListe, paysage: boolean): void {
  const libelles = e.colonnes.map((c) => c.libelle);
  const noms = e.colonnes.map((c) => c.nom);
  const champs: Record<string, string> = { ext, donnee: '0', titre: e.titre, nombreEncours: String(e.total) };
  if (e.recap !== undefined) champs['recap'] = String(e.recap);
  if (paysage) champs['landscape'] = '1';
  if (ext === 'csv') champs['csv'] = contenuCsv(libelles, e.valeurs);
  else if (ext === 'xml') champs['xml'] = contenuXml(noms, e.valeurs);
  else champs['table'] = contenuTableau(libelles, e.valeurs);

  const formulaire = document.createElement('form');
  formulaire.method = 'post';
  formulaire.action = '/download';
  formulaire.hidden = true;
  for (const [nom, valeur] of Object.entries(champs)) {
    const champ = document.createElement('input');
    champ.type = 'hidden';
    champ.name = nom;
    champ.value = valeur;
    formulaire.append(champ);
  }
  document.body.append(formulaire);
  formulaire.submit();
  formulaire.remove();
}
