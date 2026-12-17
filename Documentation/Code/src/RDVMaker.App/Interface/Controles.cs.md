# `src/RDVMaker.App/Interface/Controles.cs`

## Rôle

- `public sealed class Bouton : Button` — Un bouton plat : plein pour l'action principale d'un écran, filaire pour les autres.
- `public enum Ecran` — Les écrans de l'application.
- `public sealed class RailDesModes : Control` — Le rail des modes, sur le bord gauche : un onglet par mode, le mode actif marqué d'un liseré à sa couleur.
- `public sealed class EnTeteDuBon : Panel` — L'en-tête du bon : le numéro du ticket en grand, la pastille du compte et ce que le bon décrit.
- `public sealed class SectionDuBon : TableLayoutPanel` — Une section du bon : son titre dans la marge de gauche, ses champs à droite sur deux colonnes. Une ligne fine la sépare de la suivante.
- `public static class Champs` — Les fabriques des contrôles de saisie, tous dans le même habillage.

## Membres documentés

### `public Bouton(string texte, bool principal, Color accent)`

- `texte` : Le libellé, qui dit ce que fait le bouton.
- `principal` : `true` pour l'action principale.
- `accent` : La couleur du mode courant.

### `public bool Principal`

Le bouton porte-t-il l'action principale ?

### `public void Colorer(Color accent)`

Repeint le bouton dans la couleur du mode.

- `accent` : La couleur du mode courant.

### `protected override void OnEnabledChanged(EventArgs e)`

### `protected override void OnMouseEnter(EventArgs e)`

### `protected override void OnMouseLeave(EventArgs e)`

### `protected override void OnMouseDown(MouseEventArgs mevent)`

### `protected override void OnMouseUp(MouseEventArgs mevent)`

### `private void PeindreFluent(Graphics g)`

Le bouton Fluent : coins de 4 px, trait d'un pixel et anneau de focus à la couleur du mode, dessinés lissés.

### `protected override void OnPaint(PaintEventArgs pevent)`

### `protected override void OnGotFocus(EventArgs e)`

### `protected override void OnLostFocus(EventArgs e)`

### `public Ecran Mode`

Le mode affiché.

### `public event EventHandler<Ecran>? ModeChoisi;`

Levé quand le technicien choisit un autre mode.

### `public void Marquer(Ecran mode)`

Marque un mode comme actif sans lever l'événement.

- `mode` : Le mode à marquer.

### `protected override void OnPaint(PaintEventArgs e)`

### `protected override void OnMouseMove(MouseEventArgs e)`

### `protected override void OnMouseLeave(EventArgs e)`

### `protected override void OnMouseClick(MouseEventArgs e)`

### `protected override bool IsInputKey(Keys keyData)`

### `protected override void OnKeyDown(KeyEventArgs e)`

### `protected override void OnGotFocus(EventArgs e)`

### `protected override void OnLostFocus(EventArgs e)`

### `public FlowLayoutPanel Actions`

La zone des actions de l'en-tête.

### `public void Afficher(string? ticket, string? compte, Color couleurCompte, string objet)`

Affiche le ticket, son compte et son objet.

- `ticket` : Le numéro du ticket, ou `null`.
- `compte` : Le compte client, ou `null`.
- `couleurCompte` : La couleur du compte.
- `objet` : La ligne qui dit ce que le bon décrit.

### `public void AfficherTitre(string titre, string objet)`

Affiche un titre d'écran à la place du ticket.

- `titre` : Le titre de l'écran.
- `objet` : La phrase qui dit à quoi il sert.

### `public void Colorer(Color accent)`

Repeint l'en-tête dans la couleur du mode.

- `accent` : La couleur du mode.

### `protected override void OnPaint(PaintEventArgs e)`

### `public SectionDuBon(string titre, string? aide = null)`

- `titre` : Le titre de la section.
- `aide` : Une phrase qui dit à quoi sert la section, ou `null`.

### `public T Ajouter<T>(string libelle, T controle, bool large = false)`

Ajoute un champ, libellé au-dessus.

- `libelle` : Le libellé.
- `controle` : Le contrôle de saisie.
- `large` : `true` pour occuper les deux colonnes.

Rend : Le contrôle, pour chaîner.

### `public static void Etiqueter(Control controle, string libelle)`

Change le libellé d'un champ déjà ajouté.

- `controle` : Le contrôle de saisie.
- `libelle` : Le nouveau libellé.

### `protected override void OnPaint(PaintEventArgs e)`

### `public static TextBox Texte(string? indication = null)`

Une zone de texte d'une ligne.

### `public static TextBox Lignes(int lignes)`

Une zone de texte de plusieurs lignes.

- `lignes` : Le nombre de lignes visibles.

### `public static ComboBox Liste()`

Une liste où l'on peut aussi saisir.

### `public static CheckBox Case(string texte)`

Une case à cocher.

- `texte` : Son libellé.
