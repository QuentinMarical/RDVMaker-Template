# `src/RDVMaker.Core/Import/LecteurHistorique.cs`

## Rôle

- `public static class LecteurHistorique` — Relève les notes de l'historique d'une fiche — notes de travail et commentaires additionnels — telles que l'interface les affiche dans son flux d'activités.

## Membres documentés

### `public static IReadOnlyList<CommentaireFiche> Lire(DocumentHtml document)`

Les entrées, de la plus ancienne à la plus récente. Vide quand le flux est absent.

### `private static string Nettoyer(string texte)`

Une ligne par saut : le balisage en produit deux, celui du source et celui du &lt;br&gt;.
