# `src/RDVMaker.Core/Domaine/ListeTelephones.cs`

## Rôle

- `public static class ListeTelephones` — Une saisie pouvant contenir plusieurs numéros, ramenée à une écriture unique.

## Membres documentés

### `public const string Separateur = " / ";`

Séparateur retenu à la recomposition.

### `public static IEnumerable<string> Decouper(string? saisie)`

Numéros d'une saisie éventuellement multiple, dans leur ordre de saisie.

### `public static string Normaliser(string? saisie)`

Chaque numéro au format courant, doublons retirés.

### `public static string Recomposer(params string?[] numeros)`

Recompose une liste à partir de champs séparés. Sert à relire les journaux et les fiches antérieurs, où les numéros vivaient dans deux propriétés distinctes.
