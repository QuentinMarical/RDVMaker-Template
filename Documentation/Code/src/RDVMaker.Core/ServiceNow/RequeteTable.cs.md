# `src/RDVMaker.Core/ServiceNow/RequeteTable.cs`

## Rôle

- `public enum FormeValeurs` — La forme des valeurs que l'API de table rend.
- `public sealed partial record RequeteTable` — Une lecture de l'API de table de ServiceNow (`/api/now/table/…`), construite pour un utilisateur sans droits d'administration : colonnes toujours nommées, volume toujours borné, valeurs de la requête neutralisées. Immuable : chaque méthode rend une copie.

## Membres documentés

### `Brute,`

La valeur technique seule (`sysparm_display_value=false`) : un `sys_id` pour une référence.

### `Lisible,`

Le libellé lisible seul (`sysparm_display_value=true`).

### `Toutes,`

Les deux, dans un objet `{ value, display_value }` par champ (`sysparm_display_value=all`).

### `public const int LimiteParDefaut = 100;`

La limite d'une liste quand rien d'autre n'est dit.

### `public const int LimiteMaximale = 1000;`

La plus grande page acceptée : au-delà, il faut paginer.

### `public string Table`

La table lue.

### `public string? SysId`

Le `sys_id` d'un enregistrement lu directement, ou `null` pour une liste.

### `public IReadOnlyList<string> Champs`

Les colonnes demandées.

### `public IReadOnlyList<string> Conditions`

Les conditions, déjà neutralisées, jointes par `^`.

### `public string? Tri`

Le tri, ou `null`.

### `public int Limite`

Le nombre d'enregistrements demandés.

### `public int Decalage`

Le rang du premier enregistrement rendu.

### `public FormeValeurs Forme`

La forme des valeurs.

### `public bool AvecLiens`

Faut-il garder le lien de chaque référence ?

### `public static RequeteTable Liste(string table, params string[] champs)`

Une liste d'enregistrements d'une table.

- `table` : Le nom technique de la table.
- `champs` : Les colonnes à lire ; au moins une.

### `public static RequeteTable Enregistrement(string table, string sysId, params string[] champs)`

Un enregistrement lu par son `sys_id`.

- `table` : Le nom technique de la table.
- `sysId` : Le `sys_id`, trente-deux caractères hexadécimaux.
- `champs` : Les colonnes à lire ; au moins une.

### `public RequeteTable Ou(string champ, string? valeur)`

Ajoute la condition « champ = valeur », la valeur neutralisée.

- `champ` : Le nom technique du champ.
- `valeur` : La valeur cherchée.

### `public RequeteTable Condition(string champ, string operateur, string? valeur)`

Ajoute une condition avec un opérateur de requête encodée (`=`, `!=`, `LIKE`, `STARTSWITH`, `IN`…).

- `champ` : Le nom technique du champ, éventuellement pointé (`task.number`).
- `operateur` : L'opérateur.
- `valeur` : La valeur, neutralisée.

### `public RequeteTable Trier(string champ, bool descendant = false)`

Trie la liste sur un champ.

- `champ` : Le nom technique du champ.
- `descendant` : `true` pour le plus grand d'abord.

### `public RequeteTable Limiter(int limite)`

Borne le nombre d'enregistrements rendus, entre 1 et `LimiteMaximale`.

- `limite` : Le nombre voulu.

### `public RequeteTable APartirDe(int decalage)`

Demande la page qui commence à ce rang.

- `decalage` : Le rang du premier enregistrement, à partir de zéro.

### `public RequeteTable Valeurs(FormeValeurs forme)`

Choisit la forme des valeurs.

- `forme` : La forme voulue.

### `public RequeteTable GarderLesLiens()`

Garde le lien de chaque référence, quand c'est lui qui désigne la table pointée.

### `public string RequeteEncodee()`

La requête encodée, conditions puis tri, ou la chaîne vide.

### `public string Chemin()`

Le chemin absolu de l'appel, paramètres encodés.

### `private static string EchapperValeur(string? valeur)`

Double le `^`, séparateur des conditions d'une requête encodée : sans cela, un libellé « X^ORsys_idLIKE1 » élargissait la recherche à d'autres enregistrements.

- `valeur` : La valeur à placer dans une condition.
