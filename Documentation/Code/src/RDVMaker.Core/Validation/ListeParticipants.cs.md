# `src/RDVMaker.Core/Validation/ListeParticipants.cs`

## Rôle

- `public static class ListeParticipants` — La liste des participants d'une invitation, telle qu'on la saisit : une adresse par ligne, ou séparées par des points-virgules.

## Membres documentés

### `public static bool Contient(string? liste, string? adresse)`

L'adresse figure-t-elle dans la liste ?

- `liste` : La saisie.
- `adresse` : L'adresse cherchée.

### `public static string Remplacer(string? liste, IEnumerable<string?> aRetirer, IEnumerable<string?> aAjouter)`

Retire de la liste des adresses posées plus tôt, puis y ajoute les nouvelles, sans doublon.

- `liste` : La saisie.
- `aRetirer` : Les adresses à retirer.
- `aAjouter` : Les adresses à ajouter ; les vides sont ignorées.

Rend : La liste, une adresse par ligne.

### `public static string Basculer(string? liste, string? adresse, bool presente)`

Ajoute l'adresse à la liste ou l'en retire.

- `liste` : La saisie.
- `adresse` : L'adresse.
- `presente` : `true` pour l'ajouter.

Rend : La liste, une adresse par ligne.
