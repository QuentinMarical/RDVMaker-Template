# `src/RDVMaker.App/Interface/MaterielsWindows.cs`

## Rôle

- `internal static class MaterielsWindows` — Les matériaux de Windows 11 pour la barre de titre et, en Fluent, le fond de la fenêtre : mode sombre du cadre, couleur de la légende, coins arrondis et Mica. Chaque attribut est un appel DWM dont l'échec est ignoré : sous Windows 10 ou sans transparence, la fenêtre garde ses couleurs unies.

## Membres documentés

### `public static bool CadreColorable`

Windows 11 ou plus récent : les couleurs de la légende et des bordures sont prises en charge.

### `public static bool MicaDisponible`

Windows 11 22H2 ou plus récent : le matériau Mica est pris en charge par le gestionnaire de fenêtres.

### `public static bool Appliquer(Form fenetre, bool sombre, Color? legende, Color? texte, bool mica, int margeGauche)`

Habille le cadre de la fenêtre aux couleurs de la palette courante. Avec `mica`, la zone cliente s'ouvre au matériau : seuls les pixels que la fenêtre laisse noirs (ou dessine en transparence) le laissent voir.

- `fenetre` : La fenêtre, dont le handle doit exister.
- `sombre` : `true` pour l'apparence sombre.
- `legende` : La couleur de la barre de titre, ou `null` pour celle du système (le Mica la traverse alors).
- `texte` : La couleur du titre, ou `null` pour celle du système.
- `mica` : Poser le matériau Mica sur le fond de la fenêtre.
- `margeGauche` : La largeur, en pixels, de la bande de gauche qui laisse voir le matériau : le reste de la zone cliente reste opaque, car le texte que GDI y dessine n'a pas de canal alpha et disparaîtrait sur du verre.

Rend : `true` quand le Mica est posé.
