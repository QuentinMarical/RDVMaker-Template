# `src/RDVMaker.Core/Modeles/MoteurTemplate.cs`

## Rôle

- `public static class MoteurTemplate` — Moteur de gabarit minimal, sans dépendance externe (contrainte de publication mono-fichier).

## Membres documentés

### `public static string Rendre(string gabarit, ContexteTemplate contexte, bool echapperHtml = false)`

Applique le contexte au gabarit et renvoie le texte final, nettoyé.

- `gabarit` : Contenu du gabarit.
- `contexte` : Valeurs et blocs actifs.
- `echapperHtml` : Vrai pour un gabarit HTML : les valeurs sont encodées.

### `private static string EncoderHtml(string valeur)`

Encode le texte pour HTML en préservant les retours à la ligne saisis par l'utilisateur.
