# `src/RDVMaker.App/Controles/ChampsArrondis.cs`

## Rôle

- `internal static class ChampsArrondis` — Donne des bords arrondis à tous les champs que l'on remplit — zones de texte, listes déroulantes, compteurs, sélecteurs de date, listes —, sans jamais les déplacer ni les envelopper.

## Membres documentés

### `public static bool EstDecore(Control champ)`

Le champ est-il arrondi par ce mécanisme ? Le thème ne doit alors plus lui rendre sa bordure carrée.

### `public static void Appliquer(Control racine)`

Arrondit tous les champs de la descendance de `racine` qui ne le sont pas encore.

### `private static int Anneau(Control champ)`

L'épaisseur de la bordure native que la région doit couvrir : deux pixels sur une liste déroulante, un sur le reste.

### `private static void PoserLesMarges(Control champ)`

Une marge de chaque côté du texte : sans elle, le texte colle au trait arrondi.
