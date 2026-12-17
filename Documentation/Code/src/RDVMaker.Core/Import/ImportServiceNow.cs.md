# `src/RDVMaker.Core/Import/ImportServiceNow.cs`

## Rôle

- `public sealed record ResultatImport(` — Ce qu'un import a produit.
- `public sealed class ImportServiceNow` — Point d'entrée de l'import : une capture entre, des champs et un rapport sortent.

## Membres documentés

### `public IReadOnlyList<CommentaireFiche> Notes`

Les notes proposées, jamais nulles.

### `public CatalogueComptes Comptes`

Les comptes et leurs préfixes de ticket.

### `public CatalogueExtraction Catalogue`

Sélecteurs en vigueur. Le diagnostic en rend compte.

### `public static ImportServiceNow ChargerEmbarque()`

Version embarquée, sans lecture disque.

### `public ResultatImport Analyser(string? html, string? texte)`

Analyse une capture du presse-papiers.

- `html` : Le format HTML, en-tête compris. Nul quand la copie n'en portait pas.
- `texte` : Le format texte, qui sert de repli.
