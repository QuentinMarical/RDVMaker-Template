# `src/RDVMaker.Core/Import/PropositionsAdresse.cs`

## Rôle

- `public sealed record PropositionAdresse(string Source, string Adresse, AdresseDecrite? Detail = null);` — Une adresse candidate et l'endroit d'où elle vient.
- `public static class PropositionsAdresse` — Les adresses qu'une fiche permet de retenir pour l'intervention.

## Membres documentés

### `public static IReadOnlyList<PropositionAdresse> Lister(string? adresseFiche, string? description)`

Les adresses distinctes, celle de la fiche en premier. Vide quand la fiche n'en porte aucune.

### `public static bool Equivalentes(string? a, string? b)`

Deux écritures de la même adresse : casse, accents, ponctuation et séparateurs ne comptent pas (« 4 R ST EXEMPLE 75000 - VILLE » ne se confond pas avec « 4 rue Saint Exemple » : les abréviations ne sont pas devinées, la fenêtre de choix tranchera).
