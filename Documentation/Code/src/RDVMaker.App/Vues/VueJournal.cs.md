# `src/RDVMaker.App/Vues/VueJournal.cs`

## Rôle

- `public sealed class VueJournal : UserControl` — Le journal des invitations générées sur ce poste : chercher, reprendre un bon, exporter.

## Membres documentés

### `public VueJournal(JournalInvitations journal)`

- `journal` : Le journal du poste.

### `public event EventHandler<Intervention>? Reprendre;`

Levé pour reprendre un bon du journal dans le mode Rendez-vous.

### `public event EventHandler<string>? Annonce;`

Levé pour une phrase à afficher dans la barre d'état.

### `public void Actualiser()`

Relit le journal avec le filtre saisi.
