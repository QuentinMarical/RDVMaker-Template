# `src/RDVMaker.Core/Modeles/ContexteTemplate.cs`

## Rôle

- `public sealed record HtmlBrut(string Html);` — Fragment déjà écrit en HTML (lien, image). Le moteur l'insère tel quel au lieu de l'encoder, contrairement aux valeurs saisies par l'utilisateur.
- `public sealed class ContexteTemplate` — Valeurs et blocs actifs fournis au moteur de gabarit.

## Membres documentés

### `public ContexteTemplate Ajouter(string cle, object? valeur)`

Déclare une valeur substituable par `{{cle}}`.

### `public ContexteTemplate ActiverBloc(string nom, bool actif = true)`

Active un bloc `{{#nom}}…{{/nom}}`. Un bloc non activé est supprimé.

### `public string Resoudre(string cle, string? format, out bool estHtmlBrut)`

Rend une valeur. Retourne la chaîne vide si la clé est inconnue ou la valeur nulle, ce qui déclenche la suppression de la ligne porteuse.

- `estHtmlBrut` : Vrai si la valeur ne doit pas être encodée en mode HTML.
