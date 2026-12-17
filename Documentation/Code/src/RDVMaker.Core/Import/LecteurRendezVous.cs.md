# `src/RDVMaker.Core/Import/LecteurRendezVous.cs`

## Rôle

- `public static class LecteurRendezVous` — Relève les dates du rendez-vous dans la liste « Rendez-vous » d'une fiche.

## Membres documentés

### `public static DateTime? Lire(DocumentHtml document)`

La date du premier rendez-vous planifié, ou `null` quand la liste est absente, vide, ou sans colonne de date planifiée.

### `public static DateTime? LirePropose(DocumentHtml document)`

La date proposée, quand la liste la porte. Informative : elle ne fixe pas le rendez-vous.
