# Guide de test — Gestion de commune

Ce guide fait tester **toute l'application**, menu par menu. Vous créez une commune inventée, **Testville**, et vous suivez les étapes **dans l'ordre** : chaque étape utilise ce que la précédente a créé. Vos vraies communes ne sont pas touchées, et la [partie 14](#14-effacer-les-données-de-test) efface tout à la fin.

| Partie | Ce que vous testez | Menu |
|---|---|---|
| [1](#1-commune-fokontany-logements) | Commune, fokontany, logements, carte | Commune |
| [2](#2-actes--paul-lova-et-leur-enfant) | Arrivée, mariage, naissance, bulletin, résidence, déménagement, décès | Actes |
| [3](#3-actes--les-autres-types) | CIN, certification, divorce, départ de la commune | Actes |
| [4](#4-vérifier-les-personnes-et-les-actes) | Personnes, historiques, registre, budget | Commune, Actes |
| [5](#5-types-dactes-et-tarifs) | Changer un prix, ajouter un type d'acte | Actes |
| [6](#6-trésorerie) | Caisses, opérations, virement | Trésorerie |
| [7](#7-stock--articles-et-services) | Catégories, articles, services | Stock |
| [8](#8-achats) | Demande → commande → réception → facture → paiement → avoir | Achats |
| [9](#9-ventes) | Vente comptant, devis, livraison, paiement, avoir | Ventes |
| [10](#10-inventaire-et-analyses) | Inventaire, analyses | Stock, Ventes, Achats |
| [11](#11-contrôle-final) | **Les chiffres à retrouver à la fin** | Trésorerie |
| [12](#12-les-refus) | Ce que l'application doit refuser | partout |
| [13](#13-les-listes) | Filtrer, trier, chercher, exporter, imprimer | partout |
| [14](#14-effacer-les-données-de-test) | Effacer Testville | la base |
| [15](#15-après-une-modification-du-code) | Quoi refaire après une modification du code | |

---

## Avant de commencer

1. Dans le terminal, à la racine du projet :

   ```
   .\run.bat
   ```

2. Attendez la ligne `Now listening on: http://localhost:5080`. La page s'ouvre dans le navigateur (sinon : <http://localhost:5080/app/>).
3. Identifiant `admin`, mot de passe `test`, bouton **Se connecter**.
   ✅ La page **Accueil** s'affiche, avec six icônes à gauche : Commune, Actes, Ventes, Achats, Stock, Trésorerie.

**Comment lire ce guide**

- **Commune → Fokontany** veut dire : cliquer sur l'icône **Commune** à gauche, puis sur **Fokontany** dans la colonne qui s'ouvre.
- Pour ouvrir une fiche depuis une liste : cliquer sur le texte **bleu** de la ligne (un numéro, un nom, un Id, une date).
- Un champ que le guide ne cite pas se laisse comme il est.
- Pour choisir dans une longue liste déroulante : cliquer dessus, puis taper le début du nom (`MARIE`...).
- ✅ = ce que vous devez voir. Si l'écran montre autre chose, il y a un problème à cet endroit.
- ⛔ = un refus voulu : un message s'affiche, cliquez sur **OK**, corrigez, continuez.
- Quand l'application pose une question (« Encaisser 2 000 Ar... ? »), répondez **OK**.
- Les numéros contiennent l'année en cours : `FC-2026-0001` devient `FC-2027-0001` en 2027.
- L'écran met des majuscules (« Date De Naissance ») et certains noms sont sans accent (« Acte de deces ») : c'est normal.

---

## 1. Commune, fokontany, logements

### 1.1 La commune

**Commune → Communes**, bouton **Nouvelle commune**.

| Champ | À taper |
|---|---|
| Commune | `Testville` |
| District (Distrika) | `Test` |
| Région (Faritra) | `Analamanga` |
| Officier de l'état civil | `Le maire` |

Bouton **Enregistrer**. ✅ La « Fiche d'une commune » s'ouvre.

### 1.2 Le fokontany

En bas de cette fiche : **Ajouter un fokontany**. La commune Testville est déjà choisie. Fokontany : `Fokontany Test`, puis **Enregistrer**.
✅ La « Fiche d'un fokontany » s'ouvre.

### 1.3 Deux logements

1. **Ajouter un logement** : Adresse `Lot 1 Test`, Latitude `-18.90`, Longitude `47.50`, **Enregistrer**.
2. Sur la fiche du logement, cliquez sur le lien bleu **Voir le fokontany**, puis **Ajouter un logement** : Adresse `Lot 2 Test`, Latitude `-18.91`, Longitude `47.51`, **Enregistrer**.

### 1.4 La carte

**Commune → Carte des logements**, choisissez `Testville`, bouton **Afficher**.
✅ « 2 logement(s) placé(s) sur 2 », deux marqueurs sur la carte. Un clic sur un marqueur affiche l'adresse et le lien vers la fiche.

### 1.5 Ajouter, modifier, supprimer

1. **Commune → Fokontany**, **Nouveau fokontany** : Fokontany `Fokontany B`, Commune `Testville`, **Enregistrer**.
2. **Modifier**, remplacez par `Fokontany C`, **Enregistrer**. ✅ Le nouveau nom est sur la fiche.
3. **Supprimer**, **OK**. ✅ Retour à la liste, « Fokontany C » n'y est plus.

### 1.6 La caisse de la commune

**Trésorerie → Caisses**.
✅ **Caisse Commune Testville** existe déjà : elle a été créée en même temps que la commune (Espèces, 0 Ar, Active).

---

## 2. Actes : Paul, Lova et leur enfant

**Un acte se fait toujours de la même façon :**

1. **Actes → Nouvel acte**, puis bouton **Créer** sur la ligne de l'acte ;
2. remplir, **Enregistrer** ; ✅ bandeau orange « Acte non payé : ... Ar à encaisser » ;
3. **Valider (encaisser)**, **OK** ; ✅ le bandeau disparaît, l'état devient « Paye », et l'argent entre dans la caisse de la commune.

### 2.1 Arrivée de Paul (2 000 Ar)

Ligne **Arrivee dans la commune**. Une personne n'est créée que par une arrivée ou une naissance.

| Champ | À remplir |
|---|---|
| Logement d'arrivée | `Lot 1 Test` |
| Commune de provenance | `Toamasina` |
| Date d'arrivée | `01/01/2026` |
| Nom, Prénom | `JEANTEST`, `Paul` |
| Sexe | Masculin |
| Date de naissance | `15/03/1995` |
| Numéro CIN | `999000000001` |

**Enregistrer**, **Valider (encaisser)**, **OK**. ✅ « Arrivee dans la commune n° 1/2026 ».

### 2.2 Arrivée de Lova (2 000 Ar)

Même acte : `Lot 2 Test`, `Toamasina`, `01/01/2026`, `MARIETEST`, `Lova`, **Féminin**, `20/06/1997`, CIN `999000000002`. Enregistrez et validez.

### 2.3 Mariage (12 000 Ar)

Ligne **Acte de mariage** : Titulaire `JEANTEST Paul`, Conjoint `MARIETEST Lova`, Qui rejoint l'autre : **Le conjoint rejoint le titulaire**. **Enregistrer**.

✅ « Acte non payé : **12 000 Ar** à encaisser (Acte de mariage 10 000 Ar + Demenagement interne ... 2 000 Ar) » : Lova habite ailleurs, son déménagement est créé et payé avec le mariage.

**Valider (encaisser)**, puis **Fiche du titulaire**.
✅ « Résident(e) — Marié(e) avec MARIETEST Lova ».

### 2.4 Naissance de Solo (2 000 Ar)

Sur la fiche de Paul : **Déclarer une naissance**. ✅ Le père et la mère sont déjà choisis.

Date de naissance : aujourd'hui. Lieu de naissance `Maternité`. Nom `JEANTEST`, Prénom `Solo`, Sexe Masculin. Enregistrez et validez.

### 2.5 Bulletin de naissance (1 000 Ar)

Ligne **Bulletin de naissance** : Titulaire `JEANTEST Solo`, laissez Demandeur vide, **Enregistrer**.

⛔ « JEANTEST Solo a 0 ans : un mineur ne peut pas demander un acte, choisissez le demandeur (parent ou tuteur) »

Choisissez Demandeur `JEANTEST Paul`, enregistrez et validez.

### 2.6 Certificat de résidence et document imprimé (2 000 Ar)

Ligne **Certificat de residence** : Titulaire `JEANTEST Paul`, Motif de la demande `Dossier`. Enregistrez et validez.

Onglet **Document (impression)**. ✅ Le certificat : « Repoblikan'i Madagasikara », Kaominina Testville, « JEANTEST Paul, né le 15 mars 1995, ... réside à Lot 1 Test », droit perçu 2 000 Ariary. **Imprimer l'acte** ouvre l'impression du navigateur.

### 2.7 Déménagement dans la commune (2 000 Ar)

Ligne **Déménagement** : Titulaire `JEANTEST Paul`, Logement d'arrivée `Lot 2 Test`, **Enregistrer**.
✅ Le titre est « Demenagement **interne** » : l'application l'a reconnu toute seule (même commune).

Validez, **Fiche du titulaire**, onglet **Historique des logements**.
✅ `Lot 1 Test` « Ancien » avec une date de fin, `Lot 2 Test` « Actuel » sans date de fin.

### 2.8 Un acte annulé (0 Ar)

Ligne **Legalisation de signature** : Titulaire `JEANTEST Paul`, Objet `Signature`, **Enregistrer**, puis **Annuler**, **OK**.
✅ État « Annule » : rien n'entre dans la caisse.

### 2.9 Décès de Paul (2 000 Ar)

Ligne **Acte de deces** : Titulaire `JEANTEST Paul`, Date du décès : aujourd'hui, Cause `Maladie`, Demandeur vide, **Enregistrer**.

⛔ « Le declarant du deces doit etre une autre personne que le defunt »

Demandeur `MARIETEST Lova`, enregistrez et validez, puis **Fiche du titulaire**. ✅ « Décédé(e) le ... ».

### 2.10 Nouvelle adresse (gratuit, sans acte)

**Commune → Nouvelle adresse** : Personne `MARIETEST Lova`, Nouveau logement `Lot 2 Test`, **Enregistrer**.
✅ L'« Historique des logements » s'ouvre : Lova est « Actuel » à `Lot 2 Test`.

> **Point de contrôle.** **Trésorerie → Caisses** : ✅ Caisse Commune Testville = **25 000 Ar**.

---

## 3. Actes : les autres types

Même méthode : **Actes → Nouvel acte**, **Créer**, remplir, **Enregistrer**, **Valider (encaisser)**, **OK**.

| | Ligne à choisir | À remplir | ✅ Vous devez voir |
|---|---|---|---|
| 3.1 | Arrivee dans la commune | `Lot 2 Test`, provenance `Mahajanga`, `01/02/2026`, `KOTOTEST`, `Jean`, Masculin, né le `10/10/1990`, **CIN vide** | 2 000 Ar |
| 3.2 | Certificat pour CIN | Titulaire `KOTOTEST Jean`, Première demande, Numéro de CIN `999000000003` | 3 000 Ar ; sa fiche affiche ce numéro |
| 3.3 | Certification de copie conforme | Titulaire `KOTOTEST Jean`, Objet `Copie du diplôme` | 1 000 Ar |
| 3.4 | Acte de mariage | Titulaire `MARIETEST Lova`, Conjoint `KOTOTEST Jean` | 10 000 Ar **sans** déménagement : ils habitent le même logement |
| 3.5 | Acte de divorce | Titulaire `MARIETEST Lova`, Date de la décision : aujourd'hui, Juridiction `Tribunal Test` | 10 000 Ar ; fiche de Lova : « Divorcée » |
| 3.6 | Déménagement | Titulaire `KOTOTEST Jean`, Logement d'arrivée **vide**, Commune de destination `Toamasina` | 5 000 Ar, titre « Demenagement **externe** » ; fiche de Jean : « Parti (hors registre) » |

> **Point de contrôle.** **Trésorerie → Caisses** : ✅ Caisse Commune Testville = **56 000 Ar**.

---

## 4. Vérifier les personnes et les actes

| Cliquer sur | ✅ Vous devez voir |
|---|---|
| **Commune → Personnes (population)** | JEANTEST Paul (Decede), JEANTEST Solo, MARIETEST Lova (Divorcee), KOTOTEST Jean (Divorce, sans fokontany) |
| le nom **MARIETEST**, puis chaque onglet | *Historique des logements* : 3 lignes. *Mouvements* : 6. *Actes* : 7. *Situation matrimoniale et famille* : ses deux mariages et son enfant Solo. *Factures et devis* : « Aucune facture » |
| **Commune → Logements** | `Lot 1 Test` : 1 habitant (Solo) ; `Lot 2 Test` : 1 habitant (Lova) |
| **Commune → Historique des logements** | qui a habité où ; date de fin vide = y habite toujours |
| **Actes → Mouvements** | arrivées, mariages, naissance, déménagements, décès, divorce de vos personnes |
| **Actes → Registre des actes** | 16 actes à Testville, dont 1 « Annule » |
| **Actes → Budget (recettes)**, Commune `Testville`, **Filtrer** | Total des entrées **56 000 Ar**, 15 actes payés, 0 Ar à encaisser |

---

## 5. Types d'actes et tarifs

1. **Actes → Types d'actes et tarifs**, **Nouveau type d'acte** : Code `ATTESTATION_TEST`, Nom `Attestation Test`, Prix `500`, **Enregistrer**.
2. **Actes → Nouvel acte**. ✅ « Attestation Test » est dans la liste, à 500 Ar.
3. **Actes → Types d'actes et tarifs**, cliquez sur l'**Id** de la ligne « Attestation Test », **Modifier (prix...)**, Prix `700`, **Enregistrer**, puis **Actes → Nouvel acte**. ✅ 700 Ar.
4. Revenez sur la fiche du type : **Supprimer**, **OK**. ✅ Il a disparu.

---

## 6. Trésorerie

### 6.1 Une nouvelle caisse

**Trésorerie → Caisses**, **Nouvelle caisse** : Nom de la caisse `Banque Test`, Commune `Testville`, Type **Compte bancaire**, Solde à l'ouverture `100000`, **Enregistrer**.
✅ « Solde : 100 000 Ar ».

### 6.2 Une entrée d'argent

**Trésorerie → Opération diverse** : Opération **Entrée d'argent**, Caisse `Banque Test`, Montant `50000`, Objet `Subvention`, Mode de paiement **Virement**, **Enregistrer**.

⛔ « Indiquez la référence du paiement (numéro du chèque, du virement ou de la transaction) »

Référence `VIR-001`, **Enregistrer**. ✅ Banque Test passe à **150 000 Ar** (Trésorerie → Caisses).

### 6.3 Une sortie, puis son annulation

1. **Trésorerie → Opération diverse** : **Sortie d'argent**, Caisse `Caisse Commune Testville`, Montant `1000`, Objet `Timbres`, Mode **Espèces**, **Enregistrer**. ✅ La caisse descend à 55 000 Ar.
2. **Trésorerie → Journal de caisse**, cliquez sur la **date** de la ligne « Timbres », puis **Annuler ce mouvement**, **OK**. ✅ La caisse revient à 56 000 Ar ; le mouvement reste dans le journal, « Annulé ».

### 6.4 Un virement entre caisses

**Trésorerie → Virement entre caisses** : De la caisse `Caisse Commune Testville`, Vers la caisse `Banque Test`, Montant `5000`, **Enregistrer le virement**.

> **Point de contrôle.** ✅ Caisse Commune Testville = **51 000 Ar**, Banque Test = **155 000 Ar**.

---

## 7. Stock : articles et services

1. **Stock → Catégories**, **Nouvelle catégorie** : Catégorie `Catégorie Test`, **Enregistrer**, puis **Supprimer**, **OK**. ✅ Elle n'est plus dans la liste.
2. **Stock → Articles et services**, **Nouvel article** :

   | Champ | Un article | Un service |
   |---|---|---|
   | Libellé | `Cahier Test` | `Location salle Test` |
   | Catégorie | Fournitures de bureau | Services et locations |
   | Unité | Pièce | `Jour` |
   | Nature | Article suivi en stock | **Service (pas de stock)** |
   | Utilisation | Vendu et acheté | **Vendu seulement** |
   | Prix de vente (Ar) | `1500` | `20000` |
   | Prix d'achat (Ar) | `1000` | vide |
   | Seuil d'alerte du stock | `5` | vide |

   Enregistrez l'article, puis recommencez pour le service.
   ✅ Cahier Test : « Aucun stock : il entre par une réception... ». Location salle Test : « Service : il se vend ou s'achète sans stock. »

---

## 8. Achats

### 8.1 Le fournisseur

**Achats → Fournisseurs**, **Nouveau fournisseur** : Nom ou raison sociale `Librairie Test`, **Enregistrer**.

### 8.2 La demande d'un service

**Achats → Demandes d'achat**, **Nouvelle demande d'achat** : Commune `Testville`, Service demandeur `École`, Objet de la demande `Rentrée`. Dans le tableau : Article `Cahier Test`, Quantité `20`.
✅ Le prix se remplit tout seul, total estimé 20 000 Ar.

**Enregistrer** (✅ `DA-2026-0001`), puis **Approuver**, **OK**.

### 8.3 Le bon de commande

Sur la demande : **Commander**, Fournisseur `Librairie Test`, **Enregistrer** (✅ `BC-2026-0001`), puis **Valider**, **OK**.

### 8.4 La réception, en deux fois

1. **Réceptionner**, Quantité reçue `30`, **Enregistrer**.
   ⛔ « Cahier Test : il reste 20 à recevoir, la quantité 30 est trop élevée »
2. Mettez `12`, **Enregistrer**. ✅ `BR-2026-0001`.
3. **Voir le bon de commande**, **Réceptionner**. ✅ 8 est proposé : c'est le reste. **Enregistrer**.
4. **Stock → État du stock**. ✅ Cahier Test : **20** en stock.

### 8.5 La facture et son paiement

1. **Achats → Bons de commande**, cliquez sur `BC-2026-0001`, **Enregistrer la facture**, puis tout de suite **Enregistrer**.
   ⛔ « Indiquez le numéro de la facture du fournisseur »
2. N° de la facture du fournisseur `F-001`, **Enregistrer** (✅ `FF-2026-0001`), **Valider**, **OK**. ✅ « Reste à payer : 20 000 Ar ».
3. **Payer** : Caisse `Banque Test`, Mode de paiement **Chèque**, Référence `CHQ-001`, **Enregistrer**. ✅ « Facture soldée. »

### 8.6 Une facture directe, sans bon de commande

1. **Achats → Factures des fournisseurs**, **Nouvelle facture** : Commune `Testville`, Fournisseur `Librairie Test`, N° `F-001`, Article `Cahier Test`, Quantité `5`, **Enregistrer**.
   ⛔ « La facture F-001 de Librairie Test est déjà enregistrée (FF-2026-0001) »
2. N° `F-002`, **Enregistrer**, **Valider**, **OK**. ✅ « Reste à payer : 5 000 Ar », et le stock passe à **25** (Stock → État du stock).

### 8.7 Un avoir du fournisseur

1. **Achats → Factures des fournisseurs**, cliquez sur `FF-2026-0002`, **Enregistrer un avoir**. N° de l'avoir `AV-001`, Quantité de l'avoir `1`, Motif `Cahier abîmé`, **Enregistrer**, **OK**. ✅ `AF-2026-0001`.
2. **Voir la facture**. ✅ « Reste à payer : 4 000 Ar ».
3. **Payer** : Caisse `Caisse Commune Testville`, **Enregistrer**. ✅ « Facture soldée. »

> **Point de contrôle.** ✅ Caisse Commune Testville = **47 000 Ar**, Banque Test = **135 000 Ar**, stock de Cahier Test = **24**.
> **Achats → Fournisseurs**, `Librairie Test`, onglet **Relevé de compte** : ✅ 2 factures, 1 avoir, 2 paiements, solde final 0 Ar.

---

## 9. Ventes

**Le client est une personne du registre qui habite une des communes.** Il n'y a pas de liste de clients à part : ses factures et ses devis sont sur sa fiche.

### 9.1 Une vente au comptant

**Ventes → Nouvelle vente**.

1. Ouvrez la liste **Client**. ✅ `MARIETEST Lova` et `JEANTEST Solo` y sont. `JEANTEST Paul` (décédé) et `KOTOTEST Jean` (parti) n'y sont pas.
2. Commune `Testville`, laissez Client vide, Article `Cahier Test`, Quantité `4`. ✅ Disponible 24, total 6 000 Ar. **Enregistrer**.
   ⛔ « Choisissez le client »
3. Client `MARIETEST Lova`, **Enregistrer**. ✅ « Brouillon de 6 000 Ar ».
4. **Vente comptant**, **OK**. ✅ `FC-2026-0001`, « Facture soldée. » : en un clic, la facture est validée, livrée et payée.
5. Onglets **Livraisons**, **Paiements**, **Document (impression)**. ✅ Une livraison de 4, un paiement de 6 000 Ar, et la facture au nom de Lova avec son adresse.

### 9.2 Un devis, sa commande, sa facture

1. **Ventes → Devis et commandes**, **Nouveau devis** : Commune `Testville`, Client `MARIETEST Lova`. Ligne 1 : `Cahier Test`, Quantité `10`. Ligne 2 : `Location salle Test`, Quantité `1`. ✅ Total 35 000 Ar. **Enregistrer** (✅ `DV-2026-0001`).
2. **Confirmer la commande**, **OK**.
3. **Facturer** (✅ tout est repris), **Enregistrer**, **Valider**, **OK**. ✅ `FC-2026-0002`, reste à payer 35 000 Ar.
4. **Stock → État du stock**. ✅ Cahier Test : 20 en stock, 10 vendus à livrer, **10 disponibles**.

### 9.3 Livrer en deux fois

1. **Ventes → Factures**, cliquez sur `FC-2026-0002`, **Livrer**. ✅ Seul Cahier Test est proposé : un service ne se livre pas.
2. Quantité livrée `6`, **Enregistrer**. ✅ `BL-2026-0002`.
3. **Voir la facture**, **Livrer** (✅ 4 est proposé), **Enregistrer**. ✅ `BL-2026-0003`, stock : **10**.

### 9.4 Encaisser une partie

1. **Voir la facture**, **Encaisser**, Montant `40000`, **Enregistrer**.
   ⛔ « ... il reste 35 000 Ar à payer, le montant 40 000 Ar est trop élevé »
2. Montant `15000`, **Enregistrer**. ✅ Reste à payer 20 000 Ar.

### 9.5 Un avoir

**Créer un avoir** : Quantité de l'avoir `2` pour Cahier Test, `0` pour Location salle Test, Motif `Deux cahiers rendus`, **Enregistrer**, **OK**.
✅ `AC-2026-0001`, 3 000 Ar. **Voir la facture** : reste à payer **17 000 Ar**. Les 2 cahiers sont revenus en stock : **12**.

### 9.6 Tout régler depuis la fiche de la personne

1. Sur la facture, cliquez sur le nom **MARIETEST Lova**, puis sur l'onglet **Factures et devis**.
   ✅ « Reste dû : 17 000 Ar », ses factures, son devis et son relevé de compte.
2. **Régler ses factures** : ✅ 17 000 est proposé. Caisse `Caisse Commune Testville`, **Enregistrer le règlement**. ✅ Le « Reste dû » a disparu.

> **Point de contrôle.** ✅ Caisse Commune Testville = **85 000 Ar**.

---

## 10. Inventaire et analyses

1. **Stock → Entrée, sortie, inventaire** : Opération **Inventaire (quantité comptée)**, Commune `Testville`, Article `Cahier Test`, Quantité `10`. ✅ « En stock » affiche 12. **Enregistrer**.
   ⛔ « Indiquez le motif (don, consommation d'un service, perte, inventaire annuel...) »
2. Motif `Comptage`, **Enregistrer**. ✅ `MS-2026-0001` : l'écart de 2 est sorti du stock.
3. **Stock → État du stock**. ✅ Cahier Test : **10**, valeur 10 000 Ar, « Suffisant ». **Stock → Mouvements de stock** montre toutes les entrées et sorties.
4. **Ventes → Analyse des ventes**, Commune `Testville`, **Filtrer**. ✅ 38 000 Ar, 2 factures.
5. **Achats → Analyse des achats**, Commune `Testville`, **Filtrer**. ✅ 24 000 Ar.

---

## 11. Contrôle final

Si vous avez tout suivi, vous devez retrouver exactement ces chiffres.

| Où | Quoi | Montant |
|---|---|---|
| **Trésorerie → Caisses** | Caisse Commune Testville | **85 000 Ar** |
| | Banque Test | **135 000 Ar** |
| **Trésorerie → Recettes et dépenses**, Commune `Testville`, **Filtrer** | Recettes | **144 000 Ar** |
| | Dépenses | **24 000 Ar** |
| | Résultat | **120 000 Ar** |
| | Argent en caisse | **220 000 Ar** |
| **Actes → Budget (recettes)**, Commune `Testville` | Total des entrées | **56 000 Ar** |
| **Stock → État du stock** | Cahier Test | **10** |

D'où viennent les soldes :

| | Caisse Commune Testville | Banque Test |
|---|---|---|
| Au départ | 0 | 100 000 |
| Actes payés | + 56 000 | |
| Subvention | | + 50 000 |
| Virement | − 5 000 | + 5 000 |
| Achats | − 4 000 | − 20 000 |
| Ventes (6 000 + 15 000 + 17 000) | + 38 000 | |
| **Total** | **85 000** | **135 000** |

---

## 12. Les refus

Chaque ligne doit donner le message indiqué, et **rien ne doit changer**. Si l'application accepte, c'est une erreur.

| Faites ceci | ⛔ Message attendu |
|---|---|
| **Ventes → Nouvelle vente** : Testville, `MARIETEST Lova`, `Cahier Test`, Quantité `100`, **Enregistrer**, **Valider** | « Stock insuffisant pour Cahier Test : il en manque 90 ... ». Ensuite, **Supprimer** ce brouillon |
| **Trésorerie → Virement entre caisses** : de `Caisse Commune Testville` vers `Banque Test`, `900000`, **Enregistrer le virement** | « Solde insuffisant, Caisse Commune Testville : il manque 815 000 Ar » |
| **Trésorerie → Caisses**, `Caisse Commune Testville`, **Supprimer** | « La caisse de la commune ne se supprime pas » |
| **Commune → Communes**, **Nouvelle commune**, `Testville`, **Enregistrer** | « La commune Testville existe deja ... » |
| **Commune → Communes**, l'Id de Testville, **Supprimer** | « La commune a 1 fokontany : supprimez-les avant la commune » |
| **Commune → Logements**, l'Id de `Lot 2 Test`, **Supprimer** | « Le logement a 1 habitant(s) : changez-les de logement avant de le supprimer » |
| **Commune → Personnes (population)**, `MARIETEST`, **Modifier**, Numéro CIN `999000000001` (celui de Paul), **Enregistrer** | « Le CIN 999000000001 appartient deja a JEANTEST ... » |
| Revenez sur sa fiche (flèche à côté du titre), **Supprimer** | « MARIETEST Lova a des factures ou des devis : cette personne ne se supprime pas » |
| **Commune → Nouvelle adresse** : `MARIETEST Lova`, `Lot 2 Test`, **Enregistrer** | « MARIETEST Lova habite deja ce logement » |
| **Stock → Articles et services**, le code de Cahier Test, **Supprimer** | « Cahier Test figure dans des documents : retirez-le ... » |
| **Achats → Fournisseurs**, `Librairie Test`, **Supprimer** | « Le fournisseur Librairie Test a des documents : ... » |
| **admin** en haut à droite, **Déconnexion**, puis un faux mot de passe | « Identifiant ou mot de passe invalide » |

**La caisse suit le nom de sa commune.** **Commune → Communes**, l'Id de Testville, **Modifier**, Commune `Testbourg`, **Enregistrer**. **Trésorerie → Caisses** : ✅ « Caisse Commune Testbourg », même solde. **Remettez ensuite `Testville`** de la même façon : la partie 14 cherche ce nom.

---

## 13. Les listes

Toutes les listes marchent de la même façon. Essayez sur **Commune → Personnes (population)** :

| Outil | Faites ceci | ✅ Vous devez voir |
|---|---|---|
| Filtrer | **Filtre**, Commune `Testville`, **Filtrer** | 2 lignes, Lova et Solo (Paul est décédé, Jean est parti) ; le bouton Filtre affiche « 1 » |
| Trier | un clic sur le titre **Naissance**, puis un deuxième | du plus âgé au plus jeune, puis l'inverse |
| Chercher | Recherche par mots-clés : `Lova`, touche Entrée | 1 ligne |
| Enlever le filtre | **Filtre**, **Réinitialiser**, **Filtrer** ; videz aussi les mots-clés | toutes les personnes |
| Choisir les colonnes | **Réorganiser**, changez une colonne, **Afficher** | la liste avec vos colonnes |
| Exporter | **Exporter**, un format (.csv, .xml ou .pdf), **Toutes les données**, **Télécharger le fichier** | le fichier est téléchargé |

Dans **Ventes → Factures**, la « Récapitulation » donne en plus le total TTC et le reste à payer. L'onglet **Document (impression)** d'une facture, d'un devis, d'un bon de commande ou d'un acte s'imprime sans le menu.

---

## 14. Effacer les données de test

Les factures, les actes validés et les mouvements ne se suppriment pas dans l'application : c'est voulu. Pour effacer Testville, passez par la base.

1. Copiez ce bloc dans un fichier `effacer_test.sql` (ou directement dans SQL Developer, touche F5) :

```sql
SET SERVEROUTPUT ON
DECLARE
    -- les noms tapes en suivant le guide
    p_commune     VARCHAR2(150) := 'Testville';
    p_article     VARCHAR2(150) := 'Cahier Test';
    p_service     VARCHAR2(150) := 'Location salle Test';
    p_fournisseur VARCHAR2(150) := 'Librairie Test';
    p_simulation  BOOLEAN := TRUE;  -- TRUE : compte seulement ; FALSE : efface

    communes SYS.ODCIVARCHAR2LIST;
    actes    SYS.ODCIVARCHAR2LIST;
    gens     SYS.ODCIVARCHAR2LIST;

    PROCEDURE dit(quoi VARCHAR2, n NUMBER) IS
    BEGIN
        IF n > 0 THEN DBMS_OUTPUT.PUT_LINE(RPAD(quoi, 40) || n); END IF;
    END;
BEGIN
    SELECT ID BULK COLLECT INTO communes FROM COMMUNE WHERE NOM = p_commune;
    SELECT ID BULK COLLECT INTO actes FROM ACTE_CIVIL
    WHERE ID_COMMUNE IN (SELECT COLUMN_VALUE FROM TABLE(communes));
    -- personnes creees dans cette commune : par une arrivee ou par une naissance
    SELECT DISTINCT a.ID_TITULAIRE BULK COLLECT INTO gens
    FROM ACTE_CIVIL a JOIN TYPE_ACTE t ON t.ID = a.ID_TYPE_ACTE
    WHERE a.ID IN (SELECT COLUMN_VALUE FROM TABLE(actes)) AND t.CODE IN ('ARRIVEE', 'NAISSANCE');

    -- 1. actes : details, participants, mentions, mouvements, puis les actes
    FOR fk IN (SELECT c.TABLE_NAME t, cc.COLUMN_NAME col
               FROM USER_CONSTRAINTS c
               JOIN USER_CONSTRAINTS p ON p.CONSTRAINT_NAME = c.R_CONSTRAINT_NAME
               JOIN USER_CONS_COLUMNS cc ON cc.CONSTRAINT_NAME = c.CONSTRAINT_NAME
               WHERE c.CONSTRAINT_TYPE = 'R' AND p.TABLE_NAME = 'ACTE_CIVIL' AND c.TABLE_NAME <> 'ACTE_CIVIL') LOOP
        EXECUTE IMMEDIATE 'DELETE FROM ' || fk.t || ' WHERE ' || fk.col
            || ' IN (SELECT COLUMN_VALUE FROM TABLE(:actes))' USING actes;
        dit(fk.t, SQL%ROWCOUNT);
    END LOOP;
    DELETE FROM MOUVEMENT WHERE ID_PERSONNE IN (SELECT COLUMN_VALUE FROM TABLE(gens));
    dit('MOUVEMENT (nouvelles adresses)', SQL%ROWCOUNT);
    DELETE FROM ADRESSE WHERE IDPERSONNE IN (SELECT COLUMN_VALUE FROM TABLE(gens));
    dit('ADRESSE', SQL%ROWCOUNT);
    DELETE FROM ACTE_CIVIL WHERE ID IN (SELECT COLUMN_VALUE FROM TABLE(actes));
    dit('ACTE_CIVIL', SQL%ROWCOUNT);

    -- 2. personnes, logements, fokontany, puis la commune (ses ventes, achats, stock et caisses partent avec elle)
    DELETE FROM PERSONNE WHERE ID IN (SELECT COLUMN_VALUE FROM TABLE(gens));
    dit('PERSONNE', SQL%ROWCOUNT);
    DELETE FROM LOGEMENT WHERE ID_FOKONTANY IN
        (SELECT ID FROM FOKONTANY WHERE ID_COMMUNE IN (SELECT COLUMN_VALUE FROM TABLE(communes)));
    dit('LOGEMENT', SQL%ROWCOUNT);
    DELETE FROM FOKONTANY WHERE ID_COMMUNE IN (SELECT COLUMN_VALUE FROM TABLE(communes));
    dit('FOKONTANY', SQL%ROWCOUNT);
    DELETE FROM COMMUNE WHERE ID IN (SELECT COLUMN_VALUE FROM TABLE(communes));
    dit('COMMUNE', SQL%ROWCOUNT);

    -- 3. articles et fournisseur de test
    DELETE FROM ARTICLE WHERE LIBELLE IN (p_article, p_service);
    dit('ARTICLE', SQL%ROWCOUNT);
    DELETE FROM ACHAT_FOURNISSEUR WHERE NOM = p_fournisseur;
    dit('ACHAT_FOURNISSEUR', SQL%ROWCOUNT);

    IF p_simulation THEN
        ROLLBACK;
        DBMS_OUTPUT.PUT_LINE('SIMULATION : rien n''est efface');
    ELSE
        COMMIT;
        DBMS_OUTPUT.PUT_LINE('Donnees de test effacees');
    END IF;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        DBMS_OUTPUT.PUT_LINE('ERREUR, rien n''est efface : ' || SQLERRM);
END;
/
```

2. Ouvrez un terminal dans le dossier de ce fichier et lancez-le, **avec les guillemets** (utilisateur et mot de passe : ceux de `CommuneApp/apj.properties`) :

   ```
   sqlplus "UTILISATEUR/MOTDEPASSE@localhost:1521/ORCL" "@effacer_test.sql"
   ```

   ✅ Première fois, **simulation** : il compte sans effacer. Vous devez lire ACTE_CIVIL 16, PERSONNE 4, LOGEMENT 2, FOKONTANY 1, COMMUNE 1, ARTICLE 2, ACHAT_FOURNISSEUR 1. Tapez `exit` pour sortir.

3. Remplacez `TRUE` par `FALSE` dans la ligne `p_simulation`, puis relancez. ✅ « Donnees de test effacees ».

C'est tout ou rien : s'il reste un lien avec vos vraies données (par exemple `Cahier Test` vendu dans une autre commune), le bloc affiche l'erreur et n'efface rien.

---

## 15. Après une modification du code

1. Dans le terminal : **Ctrl+C** (répondez `O` si on vous demande de terminer), puis `.\run.bat`.
2. Reconnectez-vous.
3. Refaites la partie qui correspond à ce que vous avez changé :

| Vous avez modifié | Refaites |
|---|---|
| `Metier/commune`, `fokotany`, `logement`, `pages/commune` | parties 1 et 4 |
| `Metier/acte`, `mouvement`, `personne`, `pages/acte` | parties 2, 3 et 4 |
| `Metier/caisse`, `pages/tresorerie` | parties 6 et 11 |
| `Metier/article`, `stock`, `pages/stock` | parties 7 et 10 |
| `Metier/achat`, `pages/achat` | parties 7 et 8 |
| `Metier/vente`, `pages/vente` | parties 7, 8 et 9 |
| `Metier/commerce`, `pages/commerce` (commun aux ventes et aux achats) | parties 7 à 11 |
| `apj/` (moteur d'affichage) | parties 1, 9 et 13 |

Les parties se suivent : pour refaire les ventes, il faut une commune, un habitant, un article et du stock (parties 1, 2, 7 et 8).

**Si quelque chose bloque**

| Ce que vous voyez | Quoi faire |
|---|---|
| `[ERREUR] La compilation a echoue` avec « being used by another process » | L'application tourne déjà dans un autre terminal : Ctrl+C là-bas, puis relancez |
| « address already in use » | Même cause, ou un autre programme utilise le port : `.\run.bat 8080` |
| Un menu ajouté par une migration n'apparaît pas | Relancez `run.bat` et reconnectez-vous : le menu est gardé en mémoire |
| L'ancienne page s'affiche encore | Ctrl+F5 dans le navigateur |
| La carte reste grise | Elle a besoin d'Internet (OpenStreetMap) |
| Un message qui commence par `ORA-` | C'est la base : vérifiez qu'Oracle est démarré et que la dernière migration est passée |
