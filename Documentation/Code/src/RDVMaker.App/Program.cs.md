# `src/RDVMaker.App/Program.cs`

## Membres documentés

### `private static void InstallerGardeFous()`

Rattrape les exceptions qui, sans cela, fermeraient la fenêtre sans un mot ni une trace.

### `private static void Signaler(Exception? exception, bool fatale)`

Consigne l'incident dans le journal et dit à l'utilisateur ce qu'il en est, sans trace de pile.
