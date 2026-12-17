# `src/RDVMaker.Core/Domaine/CommentaireFiche.cs`

## Rôle

- `public sealed class CommentaireFiche` — Une note de l'historique d'une fiche ServiceNow — note de travail ou commentaire additionnel — que le coordinateur a choisi de porter dans l'invitation.

## Membres documentés

### `public string? Type`

Nature du champ journal : « Notes de travail » ou « Commentaires additionnels ».

### `public string Cle`

Ce qui identifie l'entrée d'un import à l'autre.

### `public string Entete()`

Ligne d'en-tête : « 03/09/2026 10:00 — NOM Prénom (note de travail) ».
