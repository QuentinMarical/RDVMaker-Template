# `src/RDVMaker.App/Interface/Jetons.cs`

## Rôle

- `public static class Jetons` — Les jetons de la nouvelle interface : couleurs, polices et espacements, en clair et en sombre.

## Membres documentés

### `public static bool EstSombre`

L'apparence sombre est-elle active ?

### `public static bool Fluent`

La variante Fluent est-elle active ? Le fond de la fenêtre et du rail laisse alors voir le matériau Mica.

### `public static bool MicaActif`

Le matériau Mica est-il posé sur la fenêtre ? Faux sous Windows 10, ou quand le gestionnaire de fenêtres le refuse : les fonds restent unis.

### `public static void Definir(bool sombre)`

Choisit l'apparence.

- `sombre` : `true` pour l'apparence sombre.

### `public static void Repeindre(Control racine, bool sombre, params Control[] autres)`

Change d'apparence à chaud : chaque couleur de l'ancienne palette posée sur un contrôle devient sa correspondante.

- `racine` : La fenêtre à repeindre.
- `sombre` : `true` pour l'apparence sombre.
- `autres` : Les écrans que la fenêtre ne porte pas en ce moment : ils sont retirés de la fenêtre tant qu'on n'y va pas, donc la descente depuis la racine ne les atteint pas et ils reviendraient dans l'ancienne apparence.

### `public static void AlignerLeNavigateur()`

Donne au navigateur intégré les couleurs de cette palette. `Theme.Definir` de l'ancienne interface les lui impose à chaque changement d'apparence : sans cet alignement, le navigateur s'affichait avec une autre palette que la fenêtre.

### `public static bool RailClair`

Le rail est-il clair ? Seulement en Fluent clair : le Mica ou, à défaut, le fond uni y est clair, donc le texte y est foncé.

### `public static Color TexteRail`

Le texte posé sur le rail : clair sur le rail sombre, foncé sur le rail clair.

### `public static Color TexteRailActif`

Le texte du mode actif sur le rail.

### `private static void ChargerLesPolices()`

Les polices de la variante choisie. Fluent emploie Segoe UI Variable quand le poste l'a (Windows 11) ; les contrôles déjà créés gardent la leur, donc la bascule se fait avant la construction de la fenêtre.

### `public static Font PoliceIcones(float taille)`

La police d'icônes du poste : Segoe Fluent Icons sous Windows 11, Segoe MDL2 Assets sous Windows 10, aux mêmes points de code.

- `taille` : La taille en points.

### `public static Color LisibleSur(Color fond)`

Le texte lisible sur un fond donné : encre foncée ou blanc.

- `fond` : La couleur du fond.

### `public static Color Lire(string? html, Color repli)`

Lit une couleur HTML, ou rend la couleur de repli quand elle est illisible.

- `html` : La couleur, au format `#RRGGBB`.
- `repli` : La couleur rendue quand la valeur est illisible.
