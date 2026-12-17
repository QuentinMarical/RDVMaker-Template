# `src/RDVMaker.Navigateur/Controles/BarreDeChargement.cs`

## Rôle

- `public sealed class BarreDeChargement : Control` — Un filet de chargement indéterminé : un segment qui court sur toute la largeur.

## Membres documentés

### `public bool Actif`

Le chargement est en cours : le filet s'anime. Au repos il ne dessine rien.

### `private float LargeurDuSegment()`

Le segment fait un tiers de la largeur : assez long pour se voir de loin, assez court pour qu'on voie qu'il avance.
