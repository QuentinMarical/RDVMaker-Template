# `src/RDVMaker.Navigateur/Controles/BoutonIcone.cs`

## Rôle

- `public enum StyleBouton` — L'aspect d'un `BoutonIcone`.
- `public sealed class BoutonIcone : Control` — Un bouton d'icône à plat : un glyphe seul, dans un rond qui n'apparaît qu'au survol.

## Membres documentés

### `public Color? Accent`

La couleur du bouton ; `null` pour la couleur d accent.

### `public string Glyphe`

Le glyphe de la police d'icônes de Windows.

### `public string Repli`

Le caractère qui le remplace sur un poste sans cette police : sans lui, le bouton montrerait un carré vide.

### `public StyleBouton Style`

Le style d'un bouton rond : `Discret` sans fond au repos, `Contour` cerclé comme une pastille d'étape à venir, `Plein` rempli comme l'étape en cours.
