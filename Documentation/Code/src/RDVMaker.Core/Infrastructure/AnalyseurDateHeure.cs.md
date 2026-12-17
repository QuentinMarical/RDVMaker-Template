# `src/RDVMaker.Core/Infrastructure/AnalyseurDateHeure.cs`

## Rôle

- `public static class AnalyseurDateHeure` — Lit une date et une heure saisies en un seul champ, au format « JJ/MM/AAAA hh:mm:ss ».

## Membres documentés

### `public const string FormatAffichage = "dd/MM/yyyy HH:mm:ss";`

Format de référence, celui qu'affiche le champ.

### `public static string Formater(DateTime date)`

Formate une date pour l'affichage dans le champ de saisie.

### `public static bool TryAnalyser(string? saisie, out DateTime date)`

Tente de lire la saisie. Retourne `false` si elle est vide ou incompréhensible.
