# `src/RDVMaker.Core/Import/ChampsImport.cs`

## Rôle

- `public static class ChampsImport` — Cibles qu'une règle d'extraction peut alimenter.

## Membres documentés

### `public const string TelephonesUtilisateur = "TelephonesUtilisateur";`

Les numéros que la fiche attribue elle-même au bénéficiaire (« Téléphone mobile »), par opposition à `Telephones` dont le propriétaire se déduit des identités.

### `public const string Technicien = "Technicien";`

Relevés mais sans champ correspondant dans l'intervention.

### `public static bool EstVariableDeTravail(string? cible)`

Une cible préfixée par un blanc soulignement est une variable de travail : qui n'existe que le temps d'être recombinée.
