# `src/RDVMaker.Core/Validation/AdresseCourriel.cs`

## Rôle

- `public static class AdresseCourriel` — Contrôle sommaire des adresses de messagerie.

## Membres documentés

### `private static readonly char[] Separateurs`

Séparateurs acceptés dans une zone de saisie de participants.

### `public static IEnumerable<string> Decouper(string? saisie)`

Adresses d'une saisie libre, dans leur ordre de saisie.

### `public static IReadOnlyList<string> Invalides(IEnumerable<string> adresses)`

Adresses de la liste qui ne passent pas le contrôle, dans l'ordre de saisie.
