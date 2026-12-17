# `src/RDVMaker.Core/Domaine/TypeIntervention.cs`

## Rôle

- `public sealed class TypeIntervention` — Entrée du catalogue national des types d'intervention (PDT03, DS02...).

## Membres documentés

### `public string Code`

Code court repris dans l'objet de l'invitation, ex. « PDT03 ».

### `public string Libelle`

Libellé complet, ex. « Remplacement poste de travail ».

### `public int DureeMinutes`

Durée proposée par défaut, en minutes.

### `public const string Separateur = " - ";`

Séparateur inséré par `ToString` entre le code et le libellé.

### `public static (string Code, string? Libelle) Analyser(string? saisie)`

Sépare le code du libellé dans une saisie du type « PDT03 - Remplacement poste de travail ».

Rend : Le code et, s'il a pu être isolé, le libellé. Une saisie sans séparateur est rendue intégralement comme code : le catalogue national n'est pas limitatif.
