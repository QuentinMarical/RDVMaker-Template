# `src/RDVMaker.App/GestionnaireImage.cs`

## Rôle

- `public static class GestionnaireImage` — Gère l'image de signature.

## Membres documentés

### `public static string? CheminComplet(string? nomFichier)`

Chemin complet de l'image, ou `null` si aucune n'est enregistrée.

### `public static string? Importer(string cheminSource)`

Copie l'image dans le dossier de l'application et retourne son nom de fichier, ou `null` si la copie a échoué.
