# `src/RDVMaker.Core/Export/FicheIntervention.cs`

## Rôle

- `public sealed class FicheIntervention` — Fiche d'intervention transportable : le coordinateur la joint au mail de rendez-vous, le technicien l'ouvre sur son poste, complète les étiquettes de matériel qu'il est seul à connaître, puis imprime.

## Membres documentés

### `public const string Extension = ".rdvi";`

Extension des fiches, associée à l'application sur le poste du technicien.

### `public const string MarqueurFormat = "RDVMaker.Fiche";`

Marqueur permettant de distinguer une fiche de n'importe quel autre JSON.

### `public const int VersionCourante = 2;`

Version du format lisible par cette version de l'application.

### `public string Format`

Vide par défaut, et non pré-rempli avec le marqueur : sinon un JSON dépourvu de ce champ hériterait de la valeur attendue et passerait pour une fiche valide.

### `public static bool Enregistrer(Intervention intervention, string chemin)`

Écrit la fiche. Retourne `false` si le fichier n'a pas pu être créé.

### `public static Intervention? Lire(string chemin, out string? erreur)`

Lit une fiche.

### `public static Intervention? Lire(string chemin, out string? erreur, out DateTime genere)`

Même lecture, en rendant aussi la date d'écriture portée par la fiche.

### `public static string NomFichierPropose(Intervention intervention)`

Nom de fichier proposé, construit sur le ticket.
