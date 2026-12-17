# `src/RDVMaker.Core/Import/EnTeteCfHtml.cs`

## Rôle

- `public sealed record ContenuCfHtml(string Html, string? AdresseSource)` — Contenu utile d'une capture HTML du presse-papiers, en-tête retiré.
- `public static class EnTeteCfHtml` — Retire l'en-tête que Windows place en tête du format `CF_HTML`.

## Membres documentés

### `public bool EstVide`

Vrai quand la capture ne contient aucun balisage exploitable.

### `public static ContenuCfHtml Depouiller(string? brut)`

Sépare l'en-tête du fragment.

### `public static string? Hote(string? adresseSource)`

Hôte de l'adresse source, en minuscules : « exemple.service-now.com ».

## Notes

- Trois sources (navigateur intégré, capture d'un navigateur, presse-papiers) produisent chacune un document HTML habillé d'un en-tête de capture ; ce fichier le retire. Les décalages de l'en-tête sont inexacts selon les sources : on se fie aux marqueurs `StartFragment`/`EndFragment`, jamais aux décalages.
- `SourceURL` fournit l'hôte, qui choisit l'instance du catalogue.
