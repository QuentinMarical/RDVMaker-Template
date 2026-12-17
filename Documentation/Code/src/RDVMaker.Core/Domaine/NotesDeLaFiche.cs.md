# `src/RDVMaker.Core/Domaine/NotesDeLaFiche.cs`

## Rôle

- `public static class NotesDeLaFiche` — Les notes de l'historique d'une fiche que le coordinateur peut reporter dans l'invitation.

## Membres documentés

### `public static IReadOnlyList<CommentaireFiche> Disponibles(IEnumerable<CommentaireFiche>? proposees, IEnumerable<CommentaireFiche>? retenues)`

Les notes à proposer : celles de l'import et celles déjà retenues, sans doublon, de la plus ancienne à la plus récente.

- `proposees` : Les notes lues par le dernier import.
- `retenues` : Les notes déjà retenues pour l'invitation.

Rend : La liste à cocher ; une note sans date vient en dernier.

### `public static List<CommentaireFiche> ApresImport(bool memeTicket, IEnumerable<CommentaireFiche>? retenues)`

Les notes retenues après un import : gardées quand c'est le même ticket, abandonnées sinon.

- `memeTicket` : `true` quand l'import relit le ticket du bon.
- `retenues` : Les notes retenues avant l'import.

Rend : Une nouvelle liste, jamais celle reçue.

### `public static string Libelle(CommentaireFiche note)`

Une ligne de liste : l'en-tête de la note et le début de sa première ligne.

- `note` : La note.

Rend : « 03/09/2026 10:00 — NOM Prénom (note de travail) — début du texte ».

### `public static string LibelleBouton(int retenues, int disponibles)`

Le libellé du bouton qui ouvre le choix des notes.

- `retenues` : Le nombre de notes retenues.
- `disponibles` : Le nombre de notes proposées.
