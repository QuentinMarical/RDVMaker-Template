# Brancher son instance ServiceNow

Ce guide suit l'ordre dans lequel on met RDVMaker en service. Chaque fichier a une version embarquée
(fictive) et se remplace par un fichier du même nom placé dans le dossier de l'exécutable.
**Outils ▸ Diagnostic** liste ce qui a été chargé et les avertissements éventuels.

## 1. Les comptes — `Referentiels\comptes.json`

Un compte est une entité pour laquelle vous intervenez. Champs : `Nom` (clé de liaison avec les autres
fichiers), `Couleur` (`#RRGGBB`), `PrefixesTicket` (un numéro qui commence par l'un d'eux sélectionne le
compte ; le plus long préfixe l'emporte, une égalité ne sélectionne rien), `LibelleIdentifiant` (le nom
que le compte donne au matricule d'un agent).

## 2. Les niveaux de traitement — `Referentiels\types-intervention.json`

Un objet par compte (clé : le `Nom` du compte), une liste de `{ Code, Libelle, DureeMinutes }`. Le
code figure dans l'objet de l'invitation, la durée est proposée au choix du niveau.

## 3. Les sélecteurs — `Referentiels\extraction-servicenow.json`

Une instance par hôte (`Hote`), rattachée à un `Compte`, avec un ou plusieurs modèles (un par type de
fiche). Un modèle est choisi quand le numéro lu commence par l'un de ses `PrefixesTicket`.

Chaque cible (Ticket, Utilisateur, Site, DateDebut, Technicien…) se cherche à trois niveaux :

1. `Champs` — l'identifiant technique du champ (`incident.caller_id`) ;
2. `Variables` — le libellé affiché d'une variable d'article de catalogue ;
3. `ReplisTexte` — un libellé dans le texte copié puis un décalage de lignes ; filet de sécurité qui
   signale qu'un sélecteur ne répond plus.

`Composition` recombine les valeurs relevées (`PremierNonVide`, `Concatener`, `ExtraireMotif`,
`RemplacerMotif`, `RetirerMotif`, `ViderSiCommencePar`, `ViderSiPlusLongQue`, `Prefixer`, `Valeur`,
`SiEgal`, `Etiqueter`, `SiRenseigne`, `ViderSiRenseigne`) et s'applique avant et après les replis. Une cible
commençant par `_` est une variable de travail.

**Mise au point** : ouvrez une fiche, importez-la, puis **Outils ▸ Détail du dernier import**. Le
rapport donne, pour chaque cible, le niveau qui a répondu, ce qui manque, et ce que la fiche porte sans
que le catalogue le connaisse.

## 4. Les alias de service — `Referentiels\alias-services.json`

Associe le département écrit par l'annuaire au service tel qu'il doit paraître dans l'invitation. L'écran
**Listes ▸ Services** l'édite ; à l'import, un département inconnu propose de créer l'alias.

## 5. Les modèles d'invitation — `Modeles\`

`objet.txt`, `corps.txt`, `corps.html` (invitation) et `fiche.html` (fiche imprimable). **Outils ▸
Exporter le modèle d'invitation** écrit les versions embarquées dans le dossier `Modeles\`.

## 6. La connexion

L'application ne gère aucun identifiant elle-même (le profil du navigateur peut proposer d'en retenir). L'utilisateur se connecte à ServiceNow dans le navigateur
intégré ; sa session reste dans un profil WebView2 propre à l'application. Pour une authentification
Windows intégrée, renseignez `AuthentificationWindowsExplicite` et `DomainesAuthentificationWindows` dans
`settings.json`.

## 7. Les sites et les techniciens

Écran **Listes**. Les deux listes s'exportent et s'importent en JSON (menu **Plus ▸ Outils**) pour être
partagées entre postes. Un technicien porte un nom, un prénom, un matricule facultatif et un courriel
obligatoire.
