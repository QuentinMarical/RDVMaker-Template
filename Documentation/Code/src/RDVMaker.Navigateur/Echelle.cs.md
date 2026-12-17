# `src/RDVMaker.Navigateur/Echelle.cs`

## Rôle

- `public static class Echelle` — Les dimensions écrites en pixels sont celles d'un écran à 96 points par pouce.

## Membres documentés

### `public static float? Imposee`

Un facteur imposé, pour les essais hors écran : un poste de développement à 100 % ne montre pas les défauts d'un portable à 125 %. `null` en usage normal.

### `public static float Facteur(this Control controle)`

Le rapport entre le DPI du contrôle et 96 : 1 à 100 %, 1,25 à 125 %.

### `public static int Px(this Control controle, int valeur)`

Une cote en pixels à 96 DPI, ramenée au DPI du contrôle.

### `public static void Appliquer(Control racine)`

Agrandit un contrôle et tout ce qu'il contient du facteur du poste : positions, tailles, lignes et colonnes de tableaux.
