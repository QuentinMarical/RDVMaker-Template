# `src/RDVMaker.Core/Export/NouvelOutlookService.cs`

## Rôle

- `public readonly record struct LienComposition(string Url, bool CorpsTronque);` — Résultat de la préparation d'un lien de composition.
- `public sealed class NouvelOutlookService` — Ouvre le compositeur d'événement du « nouvel Outlook » (et d'Outlook sur le web) avec les champs pré-remplis.

## Membres documentés

### `private const int LongueurMaxUrl = 4000;`

Longueur maximale retenue pour l'adresse.

### `public LienComposition ConstruireLien(Intervention intervention)`

Construit le lien de composition de l'événement.
