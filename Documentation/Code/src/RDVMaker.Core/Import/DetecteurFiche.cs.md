# `src/RDVMaker.Core/Import/DetecteurFiche.cs`

## Rôle

- `public static class DetecteurFiche` — Reconnaît, à sa seule adresse, une page qui porte une fiche exploitable.

## Membres documentés

### `private static readonly string[] TablesConnues = ["incident", "sc_task", "sc_req_item"];`

Tables dont une fiche vaut la peine d'être importée. La liste vaut pour les deux instances, qui partagent le modèle de données de ServiceNow.

### `private static readonly Regex FormeDirecte = new(`

Adresse d'un enregistrement, sous ses deux formes : directe — `/incident.do?sys_id=…` — et via l'interface classique, où la cible est encodée dans le chemin.

### `public static string? TableAffichee(string? adresse)`

Table de l'enregistrement affiché, ou `null` si la page n'en montre pas un.

### `public static (string? SysId, string? Numero)? Identite(string? adresse)`

Identité de l'enregistrement affiché : son `sys_id` quand l'adresse en porte un, sinon son numéro — la requête `sysparm_query=number=…` dont on part avant que ServiceNow ne redirige vers la fiche.

### `public static bool MemeFiche((string? SysId, string? Numero) a, (string? SysId, string? Numero) b)`

Deux adresses désignent-elles la même fiche ?

### `public static bool FicheImportable(CatalogueExtraction catalogue, string? adresse)`

L'instance est-elle connue du catalogue, et la page montre-t-elle une fiche ?

### `public static string EnvelopperCommeCapture(string dom, string? adresse)`

Habille un DOM d'un en-tête de capture, pour qu'il emprunte le chemin d'import existant.
