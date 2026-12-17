# `src/RDVMaker.App/AccessibiliteFormulaire.cs`

## Rôle

- `internal static class AccessibiliteFormulaire` — Donne un nom accessible à chaque champ de saisie, en reprenant le libellé qui le précède.

## Membres documentés

### `public static void Appliquer(Control racine)`

Applique les noms accessibles à toute la descendance de `racine`.

### `private static bool EstChampDeSaisie(Control champ)`

Les cases à cocher et les boutons portent leur propre texte : le leur remplacer par celui de la cellule voisine dirait autre chose que ce qui est écrit dessus.

### `private static string? LibelleVoisin(Control champ)`

Texte de la cellule qui désigne le champ : celle de gauche d'abord, comme sur la majorité des lignes, puis celle du dessus — c'est ainsi que sont posés les deux champs de participants, dont le titre de section ne distinguerait pas les obligatoires des facultatifs.

### `private static string? Filigrane(Control champ)`

Filigrane du champ, seule indication de certains d'entre eux. Il disparaît dès la première frappe, alors que le nom accessible, lui, demeure.

### `private static string? TitreDeSection(Control champ)`

À défaut, le titre du cadre qui contient le champ : « Description de la mission » vaut mieux que rien pour une zone qui occupe seule sa section, et situe au moins l'endroit où se trouve le curseur.

### `private static string CasseDePhrase(string titre)`

Ramène un titre de section à une casse ordinaire.

### `private static string Nettoyer(string texte)`

Retire le deux-points final et les caractères d'accès rapide.
