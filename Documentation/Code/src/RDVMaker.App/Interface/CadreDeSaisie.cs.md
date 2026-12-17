# `src/RDVMaker.App/Interface/CadreDeSaisie.cs`

## Rôle

- `public sealed class CadreDeSaisie : Panel` — Le cadre arrondi d'un champ de saisie en Fluent : un filet de 1 px aux coins de 4 px, et un trait d'accent de 2 px en bas quand le champ a le focus.

## Membres documentés

### `public CadreDeSaisie(Control champ)`

- `champ` : La zone de texte ou la liste à entourer.

### `public Control Champ`

Le champ entouré.

### `protected override void OnSizeChanged(EventArgs e)`

### `protected override void OnFontChanged(EventArgs e)`

### `protected override void OnPaint(PaintEventArgs e)`
