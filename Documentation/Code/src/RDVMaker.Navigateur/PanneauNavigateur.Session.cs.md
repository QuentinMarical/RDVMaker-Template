# `src/RDVMaker.Navigateur/PanneauNavigateur.Session.cs`

## Rôle

- `public sealed partial class PanneauNavigateur` — La session ServiceNow de la page : où vit le jeton, et comment lancer un script là où il est.

## Membres documentés

### `private CoreWebView2Frame? _cadreDuJeton;`

Le cadre où vit le jeton de session : la page elle-même, ou le cadre de la fiche quand l'interface l'enferme.

### `private async Task<bool> JetonPresent()`

Cherche le jeton de session — `g_ck` — dans la page, puis dans ses cadres : sur l'interface Next Experience, la page d'accueil n'en porte pas, et c'est le cadre de la fiche classique qui le définit. Le cadre trouvé sert ensuite aux appels de l'API.
