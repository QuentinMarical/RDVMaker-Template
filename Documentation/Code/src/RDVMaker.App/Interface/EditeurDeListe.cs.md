# `src/RDVMaker.App/Interface/EditeurDeListe.cs`

## Rôle

- `public sealed class EditeurDeListe : UserControl` — Une liste du poste à tenir : les éléments à gauche, avec une recherche, et la fiche de l'élément choisi à droite.

## Membres documentés

### `public EditeurDeListe(SectionDuBon fiche, string nouveau)`

- `fiche` : La section qui porte les champs de l'élément.
- `nouveau` : Le libellé du bouton qui commence un nouvel élément : « Nouveau site ».

### `public Func<IReadOnlyList<string>> Noms`

Les noms des éléments, dans l'ordre où les montrer.

### `public Action<string?> Charger`

Remplit la fiche avec l'élément de ce nom, ou la vide pour un nouvel élément quand le nom est `null`.

### `public Func<string?, (string? Nom, string Message)> Enregistrer`

Enregistre la fiche à la place de l'élément de ce nom (`null` pour un nouvel élément). Rend le nom retenu et la phrase à annoncer, ou un nom `null` et l'erreur à afficher sous la fiche.

### `public Func<string, string> Supprimer`

Retire l'élément de ce nom ; rend la phrase à annoncer.

### `public event EventHandler<string>? Annonce;`

Levé pour une phrase à afficher dans la barre d'état.

### `public void Rafraichir()`

Relit la liste, en gardant l'élément choisi quand il existe encore, et la fiche en cours de saisie.
