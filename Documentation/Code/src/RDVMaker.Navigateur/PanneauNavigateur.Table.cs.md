# `src/RDVMaker.Navigateur/PanneauNavigateur.Table.cs`

## Rôle

- `public sealed partial class PanneauNavigateur` — Le transport unique vers l'API de ServiceNow : un appel lancé dans la page, avec sa session et son jeton, et son enveloppe relue.

## Membres documentés

### `public ReponseTable? DernierEchec`

Le dernier appel qui n'a pas abouti, pour dire au technicien pourquoi ; `null` après un succès.

### `public Task<ReponseTable> AppelerTable(RequeteTable requete)`

Lit l'API de table avec la session de la page.

- `requete` : La lecture, colonnes et volume bornés.

Rend : La réponse, jamais `null` : son motif dit pourquoi elle a échoué.

### `public async Task<ResultatPagine> LireTout(RequeteTable requete, int plafond = LecturePaginee.PlafondParDefaut)`

Lit toutes les pages d'une liste avec la session de la page.

- `requete` : La première page.
- `plafond` : Le nombre maximal d'enregistrements lus.

Rend : Ce qui a été lu ; une page en échec garde ce qui précède et renseigne `DernierEchec`.

### `private async Task<ReponseTable> AppelerApi(string variable, string methode, string chemin, string? corps)`

Lance un appel dans la page et lit sa réponse.

- `variable` : La variable de `window` où le script dépose son enveloppe.
- `methode` : GET ou PATCH.
- `chemin` : Le chemin absolu.
- `corps` : Le corps d'une écriture, sinon `null`.

### `private async Task<string?> Enveloppe(string variable, string methode, string chemin, string? corps)`

L'enveloppe brute `{ statut, corps, total, reessayer, erreur }`, ou `null` quand rien n'est arrivé à temps.

### `private const string FonctionsDePage = """`

Les fonctions communes aux scripts de page : `__rdvLire` lit l'API de table en asynchrone, avec la session et le jeton de la page, un délai et les en-têtes du transport, et rend `result` ou `null` ; `__rdvEchapper` double les `^`.

### `private async Task<string?> PremierResultatAsynchrone(string script, Func<string?, bool> accepte)`

Exécute un script asynchrone dans la page puis dans chaque cadre, et rend le premier résultat accepté. Le script est une expression `(async () => { … })()` qui rend une chaîne ; il dispose de `FonctionsDePage`. Le résultat est déposé dans la page puis relu : `ExecuteScriptAsync` n'attend pas une promesse.
