# `src/RDVMaker.Core/Import/PostTraitements.cs`

## Rôle

- `internal static class PostTraitements` — Les recombinaisons du catalogue, une par nom.

## Membres documentés

### `internal delegate string? Operation(ChampsExtraits champs, PostTraitement consigne);`

Applique une consigne. Rend la valeur à écrire dans `Cible`, ou `null` pour effacer.

### `private static readonly HashSet<string> Constructives = new(StringComparer.OrdinalIgnoreCase)`

Opérations qui construisent une valeur, par opposition à celles qui en écartent une.

### `internal static void Appliquer(ChampsExtraits champs, PostTraitement consigne, RapportImport rapport)`

Applique la consigne si elle est connue.

### `private static string? PremierNonVide(ChampsExtraits champs, PostTraitement consigne)`

Première source renseignée.

### `private static string? Concatener(ChampsExtraits champs, PostTraitement consigne)`

Sources renseignées, jointes par le séparateur.

### `private static string? ViderSiCommencePar(ChampsExtraits champs, PostTraitement consigne)`

Efface la valeur si elle commence par l'un des préfixes donnés.

### `private static string? ViderSiPlusLongQue(ChampsExtraits champs, PostTraitement consigne)`

Efface la valeur au-delà d'une longueur.

### `private static string? SiEgal(ChampsExtraits champs, PostTraitement consigne)`

Produit un texte fixe quand la source vaut la valeur attendue, rien sinon.

### `private static string? SiRenseigne(ChampsExtraits champs, PostTraitement consigne)`

Rend la seconde source quand la première est renseignée, rien sinon.

### `private static string? ViderSiRenseigne(ChampsExtraits champs, PostTraitement consigne)`

Efface la cible quand la source est renseignée, la laisse telle quelle sinon.

### `private static string? Etiqueter(ChampsExtraits champs, PostTraitement consigne)`

Fait précéder la valeur de sa source d'un libellé, rien si la source est vide.

### `private static string? ValeurConstante(ChampsExtraits champs, PostTraitement consigne)`

Pose une valeur littérale, quel que soit ce qui a été relevé.

### `private static string? RetirerMotif(ChampsExtraits champs, PostTraitement consigne)`

Retire d'une valeur tout ce qui correspond à l'expression, et rend ce qui reste.

### `private static string? RemplacerMotif(ChampsExtraits champs, PostTraitement consigne)`

Remplace dans une valeur ce qui correspond à l'expression.
