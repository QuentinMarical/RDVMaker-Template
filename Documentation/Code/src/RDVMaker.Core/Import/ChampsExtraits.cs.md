# `src/RDVMaker.Core/Import/ChampsExtraits.cs`

## Rôle

- `public sealed class ChampsExtraits` — Valeurs relevées sur une fiche, indexées par cible.

## Membres documentés

### `public IReadOnlyDictionary<string, string> Valeurs`

Cibles réellement destinées à l'intervention : les variables de travail en sont exclues.

### `internal void Poser(string cible, string? valeur)`

Pose une valeur, ou l'efface si elle est vide.
