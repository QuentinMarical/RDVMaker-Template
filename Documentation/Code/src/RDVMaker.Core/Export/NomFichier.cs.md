# `src/RDVMaker.Core/Export/NomFichier.cs`

## Rôle

- `public static class NomFichier` — Nom de fichier proposé dans les boîtes d'enregistrement.

## Membres documentés

### `public const string Repli = "intervention";`

Nom retenu quand aucune partie n'est renseignée.

### `public static string Composer(string extension, params string?[] parties)`

Compose un nom à partir des parties renseignées, séparées par un tiret bas.

- `extension` : Extension à ajouter, point compris.
- `parties` : Parties du nom, dans l'ordre. Les vides sont ignorées.
