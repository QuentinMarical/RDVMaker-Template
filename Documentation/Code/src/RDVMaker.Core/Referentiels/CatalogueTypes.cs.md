# `src/RDVMaker.Core/Referentiels/CatalogueTypes.cs`

## Rôle

- `public sealed class CatalogueTypes` — Catalogue des niveaux de traitement, organisé par compte : deux comptes n'ont pas forcément les mêmes codes ni les mêmes libellés.

## Membres documentés

### `public IReadOnlyList<string> Comptes`

Comptes disponibles, dans l'ordre du fichier.

### `public static CatalogueTypes ChargerEmbarque()`

Charge uniquement le catalogue embarqué, sans regarder le disque (utilisé par les tests).

### `public IReadOnlyList<TypeIntervention> TypesPour(string? compte)`

Niveaux de traitement du compte demandé. Un compte inconnu retourne une liste vide : la saisie libre reste possible.

### `public TypeIntervention? Trouver(string? compte, string? code)`

Retourne le niveau de traitement correspondant au code dans le compte donné, ou `null` si le code n'y figure pas : un code hors catalogue reste saisissable.

### `public TypeIntervention? Resoudre(string? compte, TypeIntervention? selection, string? saisie)`

Niveau de traitement retenu, qu'il vienne de la liste déroulante ou d'une saisie libre.

- `selection` : Entrée choisie dans la liste, ou `null` en saisie libre.
- `saisie` : Texte du champ, tel que tapé.

Rend : Le niveau retenu, ou `null` si rien n'est saisi. Un code absent du catalogue est rendu tel quel : le catalogue n'est pas limitatif.

### `public string CodeSeul(string? compte, string? saisie)`

Code seul, isolé du libellé qui le suit.

### `internal static Dictionary<string, List<TypeIntervention>>? Deserialiser(string json)`

Interne plutôt que privée : le fichier étant documenté comme éditable à la main, c'est la robustesse de cette méthode face à un JSON malformé qui protège le démarrage.
