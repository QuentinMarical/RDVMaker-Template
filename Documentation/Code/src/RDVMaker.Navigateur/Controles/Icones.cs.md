# `src/RDVMaker.Navigateur/Controles/Icones.cs`

## Rôle

- `public static class Icones` — La seule famille d'icônes de l'interface : Segoe Fluent Icons, ou Segoe MDL2 Assets aux mêmes points de code.

## Membres documentés

### `public const string Enregistrer = "";`

Enregistrer (disquette).

### `public const string Notes = "";`

Notes, commentaires.

### `public const string Lire = "";`

Lire, télécharger depuis la fiche.

### `public const string OuvrirVolet = "";`

Ouvrir le volet latéral.

### `public const string FermerVolet = "";`

Fermer le volet latéral.

### `public const string Coche = "";`

Coche.

### `public const string Alerte = "";`

Avertissement.

### `public const string Retour = "";`

Page précédente.

### `public const string Avance = "";`

Page suivante.

### `public const string Accueil = "";`

Accueil.

### `public static string? Famille`

Le nom de la police d'icônes installée, ou `null` quand le poste n'en a aucune.

### `public static Font? Police(float taille)`

La police d'icônes à cette taille, ou `null` sans police d'icônes.

- `taille` : La taille en points.

### `public static void Poser(ButtonBase bouton, string glyphe)`

Pose une icône à côté du texte d'un bouton, redessinée à chaque changement de couleur, d'état ou d'échelle.

- `bouton` : Le bouton.
- `glyphe` : Le point de code de l'icône.

### `public static void PoserSeule(ButtonBase bouton, string glyphe, string nom)`

Pose une icône seule sur un bouton ; le texte de repli reste sur un poste sans police d'icônes.

- `bouton` : Le bouton.
- `glyphe` : Le point de code de l'icône.
- `nom` : Ce que le bouton fait, pour l'info-bulle et les lecteurs d'écran.

### `public static bool Dessiner(Graphics g, string glyphe, Rectangle zone, Color couleur, float taille)`

Dessine une icône à la taille du texte du contrôle.

- `g` : La surface.
- `glyphe` : Le point de code de l'icône.
- `zone` : Le rectangle où la centrer.
- `couleur` : L'encre.
- `taille` : La taille en points.

Rend : `false` sans police d'icônes : à l'appelant d'écrire son repli.
