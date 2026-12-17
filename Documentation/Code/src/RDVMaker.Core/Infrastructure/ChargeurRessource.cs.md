# `src/RDVMaker.Core/Infrastructure/ChargeurRessource.cs`

## Rôle

- `public static class ChargeurRessource` — Lit une ressource selon la cascade « fichier externe prioritaire, sinon copie embarquée ».

## Membres documentés

### `private const int HistoriqueMaximal = 50;`

Nombre d'avertissements conservés pour le diagnostic.

### `public static IReadOnlyList<string> Avertissements`

Tous les avertissements de la session, du plus ancien au plus récent, pour le diagnostic.

### `private static readonly List<string> EnAttente = new();`

Ceux que l'interface n'a pas encore montrés.

### `public static string Lire(string cheminExterne, string nomRessource)`

Retourne le contenu du fichier `cheminExterne` s'il existe et est lisible, sinon celui de la ressource embarquée `nomRessource`.

### `public static string LireEmbarquee(string nomRessource)`

Lit une ressource embarquée. Absente, c'est une erreur de compilation à corriger.

### `public static void Avertir(string message)`

Consigne un incident non bloquant à présenter à l'utilisateur.

### `public static IReadOnlyList<string> Prelever()`

Rend les avertissements que l'interface n'a pas encore montrés, et les marque comme tels.

## Notes

- Toute ressource est un `EmbeddedResource` avec un `LogicalName` explicite (`RDVMaker.Ressources.<fichier>`), jamais un `CopyToOutputDirectory` : la publication est mono-fichier.
- Un fichier externe de même nom la surcharge ; s'il est illisible, la version embarquée prend le relais et `Avertir` le consigne pour le diagnostic.
