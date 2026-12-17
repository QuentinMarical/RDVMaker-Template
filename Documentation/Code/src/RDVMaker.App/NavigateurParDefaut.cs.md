# `src/RDVMaker.App/NavigateurParDefaut.cs`

## Rôle

- `public static class NavigateurParDefaut` — Ouvre un fichier HTML dans le navigateur, et non dans l'application associée à l'extension.

## Membres documentés

### `public static void Ouvrir(string cheminFichier)`

Ouvre `cheminFichier` dans le navigateur.

### `private static string? Localiser()`

Chemin de l'exécutable du navigateur par défaut, ou `null` s'il est introuvable.
