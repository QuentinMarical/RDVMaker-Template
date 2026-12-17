# `src/RDVMaker.App/Interface/DialogueInvitation.cs`

## Rôle

- `public sealed class DialogueInvitation : Form` — La relecture avant de créer le rendez-vous : le résumé, les participants, et l'adresse du coordinateur à ajouter.

## Membres documentés

### `public DialogueInvitation(`

- `resume` : L'objet, la date et le lieu, une ligne chacun.
- `obligatoires` : Les participants obligatoires déjà saisis.
- `facultatifs` : Les participants facultatifs déjà saisis.
- `adresseCoordinateur` : L'adresse du coordinateur, ou `null`.
- `inclureCoordinateur` : Le dernier choix pour l'adresse du coordinateur.
- `dansCalendrierDedie` : Le dernier choix de calendrier.

### `public string Obligatoires`

Les participants obligatoires retenus.

### `public string Facultatifs`

Les participants facultatifs retenus.

### `public bool? InclureCoordinateur`

Le choix pour l'adresse du coordinateur, ou `null` quand la case n'était pas proposée.

### `public bool DansCalendrierDedie`

L'invitation va-t-elle dans le calendrier « RDVMaker » ?
