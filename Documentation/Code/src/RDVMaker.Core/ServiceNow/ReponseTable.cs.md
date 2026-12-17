# `src/RDVMaker.Core/ServiceNow/ReponseTable.cs`

## Rôle

- `public enum MotifEchec` — Pourquoi un appel à l'API de table n'a pas abouti.
- `public sealed record ReponseTable(int Statut, string? Corps, int? Total, TimeSpan? Attente, MotifEchec Motif)` — Ce qu'un appel à l'API de table a rendu : le statut, le corps, le total annoncé par `X-Total-Count` et, pour une limitation, l'attente demandée par `Retry-After`. Lu depuis l'enveloppe JSON que le script de la page dépose ; ne lève jamais.

## Membres documentés

### `Aucun,`

L'appel a abouti.

### `SessionAbsente,`

Pas de session ou session expirée : pas de jeton dans la page, ou HTTP 401.

### `AccesRefuse,`

HTTP 403 : les droits de l'utilisateur (ACL) ne permettent pas cette lecture.

### `Introuvable,`

HTTP 404 : la table ou l'enregistrement n'existe pas, ou n'est pas visible.

### `Limite,`

HTTP 429 : l'instance limite le nombre d'appels.

### `Serveur,`

HTTP 5xx : l'instance a échoué.

### `DelaiDepasse,`

La réponse n'est pas arrivée dans le délai.

### `Reseau,`

L'appel n'a pas pu partir ou n'a pas eu de réponse (réseau, page fermée).

### `Illisible,`

Une réponse est arrivée, mais elle est illisible ou d'un statut inattendu.

### `public bool Reussie`

L'appel a-t-il abouti ?

### `public static ReponseTable Lire(string? enveloppe)`

Lit l'enveloppe déposée par le script : `{ statut, corps, total?, reessayer?, erreur? }`, où `erreur` vaut `sans-jeton`, `delai` ou un message réseau. L'ancienne forme, où `corps` portait `sans-jeton` ou « erreur : … », est comprise aussi.

- `enveloppe` : Le JSON de l'enveloppe, ou `null` quand rien n'est arrivé.

### `public IReadOnlyList<Enregistrement> Enregistrements()`

Les enregistrements du corps ; une liste vide quand l'appel a échoué ou que le corps est illisible.

### `public string Message(string instance)`

La phrase à montrer au technicien : ce qui s'est passé et quoi faire.

- `instance` : Le nom de l'instance, « exemple ».
