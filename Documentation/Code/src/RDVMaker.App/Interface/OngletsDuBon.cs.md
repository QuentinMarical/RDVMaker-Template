# `src/RDVMaker.App/Interface/OngletsDuBon.cs`

## Rôle

- `public sealed class OngletsDuBon : Panel` — Des onglets par type de champs : chaque page tient à l'écran, le bon ne se parcourt plus à la molette.

## Membres documentés

### `public int Index`

Le rang de l'onglet affiché, ou -1 tant qu'il n'y en a pas.

### `public event EventHandler? OngletChoisi;`

Levé quand un autre onglet s'affiche.

### `public Color? Accent`

La couleur du mode, pour le liseré de l'onglet choisi ; `null` pour celle du rendez-vous.

### `public void Ajouter(string titre, params Control[] sections)`

Ajoute un onglet dont la page empile des sections.

- `titre` : Le titre de l'onglet.
- `sections` : Les sections de la page, de haut en bas.

### `public void Choisir(int rang)`

Affiche un onglet, remonté en haut de sa page.

- `rang` : Le rang de l'onglet.

### `protected override bool ProcessCmdKey(ref Message msg, Keys keyData)`
