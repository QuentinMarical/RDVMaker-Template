# `src/RDVMaker.Core/Domaine/Personne.cs`

## Rôle

- `public sealed class Personne` — Personne impliquée dans l'intervention : utilisateur du poste ou contact sur site.

## Membres documentés

### `public string? Identite`

Nom, prénom et identifiant sur une seule ligne, tels que ServiceNow les affiche : « NOM PRENOM - MATRICULE ».

### `public string? Telephones`

Un ou plusieurs numéros, séparés par « / ».

### `public bool EstVide`

Vrai si aucun champ n'est renseigné : la section correspondante sera omise.

### `public string? Matricule`

Identifiant seul, extrait de l'identité saisie sous la forme « NOM Prénom - MATRICULE ».
