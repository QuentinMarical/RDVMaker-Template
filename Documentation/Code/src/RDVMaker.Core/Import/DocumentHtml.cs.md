# `src/RDVMaker.Core/Import/DocumentHtml.cs`

## Rôle

- `public sealed class DocumentHtml` — Fragment HTML capturé, analysé et indexé par identifiant.
- `private sealed class Analyseur` — Balayage en une passe du fragment.

## Membres documentés

### `private static readonly HashSet<string> BalisesVides = new(StringComparer.OrdinalIgnoreCase)`

Balises sans contenu, qui ne se ferment pas.

### `private static readonly HashSet<string> BalisesOpaques = new(StringComparer.OrdinalIgnoreCase)`

Balises dont le contenu n'est pas du balisage.

### `public NoeudHtml Racine`

Nœud englobant, artificiel : un fragment n'a pas d'élément racine garanti.

### `public bool EstVide`

Vrai quand l'analyse n'a trouvé aucun élément identifié.

### `public int NombreIdentifiants`

Nombre d'éléments portant un identifiant, pour le diagnostic.

### `public NoeudHtml? ParId(string? id)`

Élément portant cet identifiant, ou `null`.

### `public string? ValeurParId(string? id)`

Valeur de l'attribut `value` de l'élément désigné, ou `null`.

### `public string? TexteParId(string? id)`

Texte de l'élément désigné, ou `null`.

### `public string? OptionSelectionnee(string? id)`

Libellé de l'option retenue d'une liste déroulante, ou `null`.

### `private static string? OptionRetenue(NoeudHtml liste)`

Libellé de l'option retenue d'une liste, ou `null` quand elle est restée sur son invite de choix.

### `public IReadOnlyList<NoeudHtml> BlocsParPrefixe(string prefixe)`

Éléments dont l'identifiant commence par ce préfixe, dans l'ordre du document.

### `public static (string? Libelle, string? Valeur) LibelleEtValeur(NoeudHtml bloc)`

Libellé et valeur d'un bloc de variable, appariés par proximité.

### `private bool TraiterBalise()`

Rend faux quand le « &lt; » rencontré n'ouvre pas une balise exploitable.

## Notes

- Le navigateur **n'exporte pas les champs cachés** quand on copie une page (Ctrl+C), alors qu'ils sont présents quand on lit le DOM : l'analyseur lit donc ce que la capture contient, et le navigateur intégré, lui, capture le DOM complet.
- Une variable de type **référence** porte trois valeurs : le `sys_id`, le nom de la table visée et le libellé lisible. C'est le libellé qu'il faut ; `LibelleEtValeur` prend l'élément `sys_display.…` quand il existe.
- Les variables d'un article de catalogue se reconnaissent à l'identifiant de leur bloc (`variable_ni.VE…` ou `element.ni.VE…`) ; elles n'ont pas de nom technique lisible, d'où l'appariement par libellé.
