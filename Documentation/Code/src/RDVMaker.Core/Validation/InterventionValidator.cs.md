# `src/RDVMaker.Core/Validation/InterventionValidator.cs`

## Rôle

- `public enum NiveauValidation` — Gravité d'un constat de validation.
- `public readonly record struct ErreurValidation(` — Champ en défaut et raison, pour un signalement précis dans le formulaire.
- `public static class InterventionValidator` — Signale ce qui manque ou détonne, sans jamais se substituer au jugement du coordinateur.

## Membres documentés

### `Erreur,`

Empêche la génération : l'invitation serait inexploitable ou n'arriverait pas.

### `Avertissement,`

Signalé sans bloquer : la situation est inhabituelle mais peut être voulue.

### `public static bool EstValide(Intervention intervention)`

Vrai si rien ne bloque la génération. Les avertissements n'entrent pas en compte.
