# `src/RDVMaker.Core/Domaine/Intervention.cs`

## Rôle

- `public sealed class Intervention` — Intervention à communiquer au technicien.

## Membres documentés

### `public string? Ticket`

Numéro de ticket : INC..., SCTASK..., RITM...

### `public string? Compte`

Compte (client, entité ou instance) tel que la liste des comptes le nomme.

### `public DateTime DateFin`

Dérivée du début et de la durée, jamais écrite sur disque : elle n'a pas d'accesseur en écriture, si bien qu'une valeur corrigée à la main dans une fiche serait ignorée sans le moindre message.

### `public string? Site`

Code site complet tel que la liste des sites le nomme, ex. « FR/Ville/Site A ».

### `public string? Batiment`

Lettre du bâtiment.

### `public string? Etage`

Étage : RDJ, RDC, 1er, 2ème…

### `public string? Statut`

Statut de l'utilisateur : salarié, intérimaire, prestataire, alternant…

### `public string? Service`

Service d'affectation de l'utilisateur.

### `public string? ServiceContact`

Service du contact sur site, tel que sa fiche d'utilisateur le porte quand aucun alias ne le nomme.

### `public string? MaterielARetirer`

Étiquette du matériel à reprendre.

### `public string? MaterielAInstaller`

Étiquette du matériel à poser.

### `public List<CommentaireFiche> Commentaires`

Entrées de l'historique de la fiche que le coordinateur a retenues pour l'invitation.

### `public bool EstVierge`

Vrai quand rien de ce que le coordinateur saisit n'est renseigné.

### `public Intervention Assainir()`

Rétablit les sous-objets qu'une désérialisation a pu laisser nuls.

### `public string LocalisationPrecise()`

Localisation dans le bâtiment sur une ligne : « Bâtiment A - 2ème étage - bureau 132 », en omettant les parties non renseignées.

### `public static string? EtageLisible(string? etage)`

L'étage tel qu'il se lit : « RDC » et « RDJ » se suffisent à eux-mêmes, contrairement à « 1er » ou « 2ème », auxquels on ajoute « étage ».

### `public string TypeComplet()`

Type au format « MAT03 - Remplacement de matériel ».
