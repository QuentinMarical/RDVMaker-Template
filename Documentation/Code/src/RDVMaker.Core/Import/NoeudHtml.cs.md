# `src/RDVMaker.Core/Import/NoeudHtml.cs`

## Rôle

- `public sealed class NoeudHtml` — Un élément du fragment capturé : sa balise, ses attributs, ses enfants.

## Membres documentés

### `public string Balise`

Nom de la balise, en minuscules. La racine artificielle porte la chaîne vide.

### `public string? Id`

Identifiant de l'élément, ou `null`. C'est la clé de tout l'import.

### `public string? Attribut(string nom)`

Valeur d'un attribut, ou `null`. La recherche ignore la casse du nom, que les navigateurs ne garantissent pas.

### `public string Texte`

Texte de l'élément et de toute sa descendance, espaces unifiés.

### `public string TexteBrut`

Texte de l'élément, retours à la ligne conservés.

### `public IEnumerable<NoeudHtml> Descendants()`

Descendance complète, dans l'ordre du document, l'élément lui-même exclu.

### `public NoeudHtml? PremierDescendant(Func<NoeudHtml, bool> critere)`

Premier descendant satisfaisant le critère, ou `null`.
