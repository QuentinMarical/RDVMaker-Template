# `src/RDVMaker.Core/Import/TexteColle.cs`

## Rôle

- `public sealed class TexteColle` — Le texte brut de la capture, découpé en lignes et interrogeable par libellé.

## Membres documentés

### `private readonly Lazy<string[]> _comparables;`

Formes de comparaison des lignes, calculées une fois pour la deuxième passe.

### `public IReadOnlyList<string> Lignes`

Lignes brutes, séparateurs retirés et rien d'autre. Les vides sont conservées.

### `public bool EstExploitable`

Vrai quand le texte n'a aucune chance de porter une fiche. Une capture d'une seule ligne est un mauvais clic, pas un formulaire.

### `public int Trouver(string? libelle, int occurrence, out bool approche)`

Index de la ligne portant ce libellé, ou -1.

### `public string? LigneApres(int index, int decalage, bool sauterLignesVides = false)`

Ligne située `decalage` crans après `index`, ou `null`.

### `public string? Valeur(string? libelle, int decalage, int occurrence, bool sauterLignesVides, out bool approche)`

Valeur d'un libellé, en une opération : recherche puis décalage.
