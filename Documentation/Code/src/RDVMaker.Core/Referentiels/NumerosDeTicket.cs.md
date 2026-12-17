# `src/RDVMaker.Core/Referentiels/NumerosDeTicket.cs`

## Rôle

- `public static class NumerosDeTicket` — Lecture des numéros de ticket : découpage d'une saisie multiple et reconnaissance du format.

## Membres documentés

### `private static readonly Regex FormeTicket = new(`

Un numéro de ticket ServiceNow : un préfixe de lettres suivi de chiffres (INC0012345, SCTASK0001234...).

### `public static bool FormatReconnu(string? ticket)`

Vrai si le ticket correspond à une forme connue : préfixe de lettres puis chiffres.

- `ticket` : La saisie, éventuellement multiple.

### `public static IEnumerable<string> Decouper(string? ticket)`

Tickets d'une saisie éventuellement multiple, dans l'ordre de saisie.

- `ticket` : La saisie.

### `public static string PremierTicket(string? ticket)`

Premier ticket de la saisie : c'est lui qui détermine le compte.

- `ticket` : La saisie.
