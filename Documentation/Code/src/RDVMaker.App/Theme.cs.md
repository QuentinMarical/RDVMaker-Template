# `src/RDVMaker.App/Theme.cs`

## Rôle

- `public static class Theme` — Palette et réglages visuels de l'application.
- `private sealed record Palette(` — Les couleurs d'un thème.

## Membres documentés

### `public static bool EstSombre`

Le thème sombre est-il actif ?

### `public static void Definir(bool sombre)`

Choisit le thème. Les contrôles déjà affichés se recolorent par `Recolorer`.

### `public static void AppliquerModeNatif(bool sombre)`

Fait suivre au système de contrôles de Windows Forms le thème choisi : zones de saisie, listes déroulantes, sélecteurs de date, barres de défilement et boîtes de message.

### `public static Color Lieu`

Bloc « Lieu ».

### `public static Color Personnes`

Blocs « Utilisateur » et « Contact sur site ».

### `public static Color Statut`

Champ « Statut », mis en évidence car il conditionne les droits sur le poste.

### `public static Color Coordinateur`

Bloc « Coordinateur ».

### `public static Color Neutre`

Sections neutres : intervention, matériel, mission.

### `public static Color FondChamp`

Fond des zones de saisie : légèrement distinct de celui du cadre en thème sombre.

### `public static Color TexteDesactive`

Texte d'un champ ou d'un libellé inactif : le gris du système disparaît sur le fond des cadres en thème sombre.

### `public static Color Succes`

Réussite : un travail confirmé. Un vert de texte, assez sombre sur fond blanc, éclairci en thème sombre.

### `public static Color Danger`

Échec ou refus : un rouge de texte qui tient 4,5:1 sur le fond des cadres dans les deux thèmes.

### `public static Color Teinte(Color accent, double part)`

Un fond teinté : l'accent dilué dans le fond du cadre, pour signaler un état sans qu'un aplat de couleur écrase le texte.

- `accent` : La couleur de l'état.
- `part` : La part d'accent, entre 0 et 1.

### `public static readonly Color Excel = ColorTranslator.FromHtml("#217346");`

Le vert d'Excel, celui du bouton qui copie la cellule du tableau de suivi.

### `public static readonly Font PoliceTitreSection = new("Segoe UI Semibold", 9.5F);`

Titre d'une section : capitales espacées, discrètes mais lisibles.

### `public static void TeinterBarreMenus(MenuStrip barre, string? couleurHtml)`

Teinte la barre de menus à la couleur du compte client, avec un texte dont la clarté est déduite du fond.

- `couleurHtml` : Couleur du compte, ou `null` pour revenir au fond neutre.

### `public static Color TexteLisibleSur(Color fond)`

Noir ou blanc, selon celui qui se détache le mieux du fond. Le seuil suit la luminance perçue, l'œil étant bien plus sensible au vert qu'au bleu.

### `public static void StyliserBoutonPrincipal(Button bouton)`

Donne à un bouton l'aspect d'une action principale.

### `public static void StyliserBoutonSecondaire(Button bouton)`

Donne à un bouton l'aspect d'une action secondaire.

### `public static void Recolorer(Control racine, bool versSombre)`

Fait passer un écran déjà construit d'un thème à l'autre.

### `public static void AppliquerThemeNatif(Control controle)`

Donne aux barres de défilement natives d'une zone de texte multiligne ou d'une liste le thème du mode choisi : sans cela elles restaient d'un blanc éclatant dans un cadre sombre.

### `private static Color Traduire(Color couleur, Palette de, Palette vers)`

Traduit une couleur du thème que l'on quitte vers celle du même rôle dans le thème d'arrivée.
