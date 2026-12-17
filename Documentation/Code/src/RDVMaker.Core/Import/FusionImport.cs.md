# `src/RDVMaker.Core/Import/FusionImport.cs`

## Rôle

- `public readonly record struct ArbitrageChamp(string Champ, string? Actuelle, string? Importee)` — Ce qu'un champ est devenu à la fusion.
- `public sealed record ResultatFusion(Intervention Fusionnee, IReadOnlyList<ArbitrageChamp> Conserves);` — Résultat d'une fusion.
- `public static class FusionImport` — Combine la saisie en cours et ce que l'import a relevé.

## Membres documentés

### `public static ResultatFusion Appliquer(`

Fusionne, ou écrase franchement quand le formulaire n'a rien à perdre.

- `formulaire` : Ce que le coordinateur a sous les yeux.
- `importee` : Ce que l'import a produit.
- `importPrecedent` : Ce qu'un import antérieur avait déposé, ou `null` si le contenu ne vient pas d'un import — formulaire réinitialisé, fiche rechargée.

### `private static void AppliquerCompteEtDate(`

Le compte et la date ne sont pas des champs de texte, et n'ont pas de valeur « vide » : la date d'un formulaire neuf vaut demain 9 h, ce qui n'est pas une saisie.

### `private static void AjouterParticipants(Intervention formulaire, Intervention importee)`

Les participants s'ajoutent au lieu de remplacer : le coordinateur en met souvent un de son cru, et l'import n'a aucune raison de le chasser.

## Notes

- Un import ne doit pas écraser en silence ce que l'utilisateur a saisi : les valeurs contradictoires sont conservées et listées pour confirmation.
