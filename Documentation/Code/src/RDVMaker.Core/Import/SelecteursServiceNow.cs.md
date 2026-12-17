# `src/RDVMaker.Core/Import/SelecteursServiceNow.cs`

## Rôle

- `public static class SelecteursServiceNow` — Traduit un nom de champ ServiceNow — `incident.caller_id` — en identifiants d'éléments à chercher dans la capture.

## Membres documentés

### `private static readonly Regex Sysid = new("^[0-9a-f]`

Un `sys_id` : trente-deux caractères hexadécimaux.

### `public static IReadOnlyList<string> Candidats(string champ)`

Identifiants à essayer pour ce champ, du plus fiable au moins fiable.

### `public static string Libelle(string champ)`

Identifiant du libellé affiché en regard du champ.

### `private static readonly HashSet<string> NomsDeTables = new(StringComparer.OrdinalIgnoreCase)`

Noms de tables que ServiceNow range dans un champ voisin de chaque référence, pour dire où pointe le lien.

### `public static bool EstInexploitable(string? valeur)`

Vrai quand la valeur relevée n'est pas exploitable : vide, identifiant technique, ou nom de table.

### `public static (string? Valeur, string? Identifiant) Resoudre(DocumentHtml document, string champ)`

Première valeur exploitable parmi les candidats, avec l'identifiant qui l'a fournie.
