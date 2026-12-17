# `src/RDVMaker.Core/Modeles/CodeBarres.cs`

## Rôle

- `public static class CodeBarres` — Générateur de codes-barres Code 128 rendus en SVG inline.

## Membres documentés

### `public const double LargeurModuleMm = 0.42;`

Largeur du module le plus fin, en millimètres : 0,42 mm tombe sur 5 points d'une imprimante à 300 ppp et 10 à 600 ppp, là où 0,30 mm (3,5 points) laissait chaque barre sortir de 3 ou de 4 points selon sa position, et la douchette lire de travers.

### `public const double HauteurMm = 5.0;`

Hauteur des barres, en millimètres.

### `public const int MargeSilencieuseModules = 10;`

Marge silencieuse, en modules, de part et d'autre du code.

### `public const double LargeurMaxMm = 160;`

Largeur au-delà de laquelle le code ne tient plus sur la feuille (A4, marges de 14 mm et marge de sécurité à droite) : il n'est pas tracé.

### `public static HtmlBrut? Svg(string? valeur, string? description = null)`

Code-barres de `valeur`, prêt à être inséré dans la fiche, ou `null` si la valeur est vide ou ne peut pas être encodée.

- `valeur` : Contenu à encoder ; seuls les caractères ASCII imprimables le sont.
- `description` : Texte lu par les lecteurs d'écran, à défaut la valeur elle-même.

### `public static bool EstEncodable(string? valeur)`

Vrai si tous les caractères sont de l'ASCII imprimable (32 à 126).

### `private static int[] Modules(string contenu)`

Suite des largeurs, en modules, en partant d'une barre : les modules noirs et blancs que ZXing produit, regroupés par plages de même couleur.

### `private static string Nombre(double valeur)`

Nombre écrit avec un point décimal quelle que soit la culture du poste : « 0,3 » dans un attribut SVG couperait la barre en deux valeurs et le code deviendrait illisible.
