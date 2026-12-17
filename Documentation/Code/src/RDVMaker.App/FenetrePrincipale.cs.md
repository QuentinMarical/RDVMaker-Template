# `src/RDVMaker.App/FenetrePrincipale.cs`

## Rôle

- `public sealed partial class FenetrePrincipale : Form` — La fenêtre unique : le rail des écrans, l'en-tête du bon, la vue de l'écran et, à droite, le tiroir du navigateur.

## Membres documentés

### `public FenetrePrincipale(string? ficheAOuvrir)`

- `ficheAOuvrir` : Une fiche `.rdvi` à ouvrir au démarrage, ou `null`.

### `protected override void OnHandleCreated(EventArgs e)`

### `protected override void OnShown(EventArgs e)`

### `protected override void OnKeyDown(KeyEventArgs e)`

### `private void PlacerLeTiroir()`

Montre le navigateur, ou le range hors de l'écran : un panneau masqué n'a pas de fenêtre native et le moteur ne démarre pas.
