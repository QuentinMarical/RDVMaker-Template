# `src/RDVMaker.Core/ServiceNow/Enregistrement.cs`

## Rôle

- `public sealed class Enregistrement` — Un enregistrement rendu par l'API de table, lu sans rien présumer : un champ peut manquer (non demandé, ou caché par une ACL), être vide, ou porter une valeur simple ou un objet `{ value, display_value, link }`. Aucune lecture ne lève.

## Membres documentés

### `public static IReadOnlyList<Enregistrement> Lire(string? corps)`

Les enregistrements d'un corps de réponse : `result` est une liste pour une requête, un objet pour une lecture par `sys_id`. Un corps illisible ou sans `result` donne une liste vide.

- `corps` : Le corps JSON.

### `public bool Visible(string champ)`

Le champ figure-t-il dans la réponse ? Un champ demandé mais absent est le plus souvent caché par une ACL.

- `champ` : Le nom du champ, tel que demandé (`location.city` compris).

### `public string? Valeur(string champ)`

La valeur technique (`value`), ou `null` quand le champ manque ou est vide.

- `champ` : Le nom du champ.

### `public string? Affiche(string champ)`

Le libellé lisible (`display_value`), à défaut la valeur ; `null` quand le champ manque ou est vide.

- `champ` : Le nom du champ.

### `public string? Lien(string champ)`

Le lien d'une référence, quand la requête l'a gardé.

- `champ` : Le nom du champ.

### `public IReadOnlyList<string> Manquants(IEnumerable<string> champs)`

Les champs demandés que la réponse ne porte pas : à signaler, une ACL a pu les retirer.

- `champs` : Les champs demandés.
