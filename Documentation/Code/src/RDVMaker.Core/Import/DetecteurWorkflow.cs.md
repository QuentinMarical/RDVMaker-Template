# `src/RDVMaker.Core/Import/DetecteurWorkflow.cs`

## Rôle

- `public sealed class DetecteurWorkflow` — Reconnaît le type de fiche capturé.

## Membres documentés

### `public ModeleExtraction? Detecter(`

Modèle applicable, ou `null`. Le rapport reçoit dans tous les cas de quoi expliquer la décision — un échec muet serait le pire des comportements.

### `private static string Diagnostic(string? hote, DocumentHtml document)`

Explique l'échec au lieu de le constater.

### `private static string? LireTicket(ModeleExtraction modele, DocumentHtml document)`

Numéro de ticket tel que le modèle sait le lire.
