# `src/RDVMaker.Core/Referentiels/AliasServices.cs`

## Rôle

- `public sealed class AliasService` — Un département tel que l'annuaire l'écrit, et le nom de service qu'il faut saisir à sa place.
- `public sealed class AliasServices` — Les noms de service que le coordinateur saisit, indexés par le département de l'annuaire.

## Membres documentés

### `public IReadOnlyList<AliasService> Liste`

Les alias, triés par département.

### `public static AliasServices ChargerEmbarque()`

Charge uniquement la liste embarquée, sans regarder le disque (utilisé par les tests).

### `public string? AliasDe(string? departement)`

Le nom de service à saisir pour ce département, ou `null` quand il n'en a pas.

### `public bool Definir(string? departement, string? alias)`

Crée l'alias du département, ou remplace celui qu'il avait.

### `public bool Retirer(string? departement)`

Retire l'alias du département. Rend `false` quand il n'en avait pas.

### `public bool Enregistrer()`

Écrit la liste. Un échec ne doit jamais interrompre le coordinateur : il est signalé.

### `public bool Exporter(string chemin)`

Écrit la liste dans un fichier à partager.

### `public int Importer(string chemin)`

Fusionne une liste exportée.

### `internal static List<AliasService>? Deserialiser(string json)`

Interne plutôt que privée : le fichier est documenté comme éditable à la main, et c'est la robustesse de cette méthode face à un JSON malformé, une liste nulle ou une entrée nulle qui protège le démarrage.
