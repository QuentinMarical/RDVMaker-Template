# `src/RDVMaker.App/Interface/DialogueNotes.cs`

## Rôle

- `public sealed class DialogueNotes : Form` — Le choix, parmi les notes de l'historique d'une fiche, de celles qui partent dans l'invitation, dans l'habillage de l'application.

## Membres documentés

### `public DialogueNotes(IEnumerable<CommentaireFiche> proposees, IEnumerable<CommentaireFiche> retenues)`

- `proposees` : Les notes lues par le dernier import.
- `retenues` : Les notes déjà retenues.

### `public IReadOnlyList<CommentaireFiche> Retenues`

Les notes cochées à la validation.
