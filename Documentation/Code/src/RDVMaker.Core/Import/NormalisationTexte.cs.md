# `src/RDVMaker.Core/Import/NormalisationTexte.cs`

## Rôle

- `public static class NormalisationTexte` — Mises à plat appliquées avant toute comparaison de libellé.

## Membres documentés

### `private const char EspaceLargeurNulle = '\u200B';`

Espace de largeur nulle.

### `public static string EspacesUnifies(string? texte)`

Ramène tous les blancs à l'espace ordinaire, réduit les suites d'espaces à une seule et retire celles des extrémités.

### `public static string ValeurLisible(string? texte)`

Nettoie une valeur destinée au formulaire, en préservant ses retours à la ligne.

### `public static string FormeDeComparaison(string? texte)`

Forme de comparaison d'un libellé : espaces unifiés, sans diacritiques, en minuscules.
