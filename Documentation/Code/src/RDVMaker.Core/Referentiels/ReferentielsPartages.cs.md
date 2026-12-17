# `src/RDVMaker.Core/Referentiels/ReferentielsPartages.cs`

## Rôle

- `public sealed record ReferentielsPartages(ReferentielSites Sites, AliasServices Alias, ReferentielTechniciens Techniciens)` — Les listes du poste, chargées une fois et partagées par toutes les fenêtres d'un même processus.

## Membres documentés

### `public static ReferentielsPartages Charger()`

Charge les trois listes depuis leurs fichiers.
