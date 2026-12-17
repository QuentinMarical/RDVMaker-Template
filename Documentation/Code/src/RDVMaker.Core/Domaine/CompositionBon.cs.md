# `src/RDVMaker.Core/Domaine/CompositionBon.cs`

## Rôle

- `public static class CompositionBon` — Complète une intervention lue dans un bon avec ce que le bon n'affiche pas : la fiche importée, le contact et le coordinateur.

## Membres documentés

### `public static void ReprendreLeNonAffiche(Intervention lue, Intervention depart)`

Reprend de l'intervention de départ les champs que le bon ne montre pas.

- `lue` : L'intervention lue dans les champs du bon.
- `depart` : L'intervention écrite dans le bon, importée ou rouverte.

### `public static void PorterLeContact(Intervention intervention, bool identique, string? identite, string? telephones, string? serviceDepart)`

Porte le contact : l'utilisateur lui-même, ou la personne saisie.

- `intervention` : L'intervention dont l'utilisateur et le service sont déjà lus.
- `identique` : `true` quand le contact est l'utilisateur.
- `identite` : Le contact saisi.
- `telephones` : Les téléphones du contact saisi.
- `serviceDepart` : Le service du contact de l'intervention de départ.

### `public static void PorterLeCoordinateur(Intervention intervention, ParametresUtilisateur parametres, string? cheminImage)`

Porte le coordinateur des réglages.

- `intervention` : L'intervention à compléter.
- `parametres` : Les réglages du technicien.
- `cheminImage` : Le chemin complet de la signature, résolu par l'application.
