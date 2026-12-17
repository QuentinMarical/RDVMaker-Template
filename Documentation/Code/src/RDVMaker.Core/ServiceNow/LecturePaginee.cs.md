# `src/RDVMaker.Core/ServiceNow/LecturePaginee.cs`

## Rôle

- `public sealed record ResultatPagine(IReadOnlyList<Enregistrement> Enregistrements, ReponseTable? Echec, bool Tronquee)` — Le résultat d'une lecture paginée : les enregistrements lus et, s'il y en a un, l'échec qui l'a interrompue.
- `public static class LecturePaginee` — Lit une liste de l'API de table page par page, par `sysparm_offset`, jusqu'au total annoncé par `X-Total-Count`, à une page incomplète, ou au plafond.

## Membres documentés

### `public bool Complete`

Toutes les pages sont arrivées.

### `public const int PlafondParDefaut = 2000;`

Le nombre d'enregistrements au-delà duquel la lecture s'arrête, quand rien d'autre n'est dit.

### `public static async Task<ResultatPagine> Tout(RequeteTable requete, Func<RequeteTable, Task<ReponseTable>> appeler, int plafond = PlafondParDefaut)`

Lit toutes les pages d'une requête.

- `requete` : La première page : colonnes, conditions, tri et taille de page.
- `appeler` : Le transport, qui rend une réponse pour une requête.
- `plafond` : Le nombre maximal d'enregistrements lus.

Rend : Les enregistrements lus ; une page en échec arrête la lecture et garde ce qui précède.
