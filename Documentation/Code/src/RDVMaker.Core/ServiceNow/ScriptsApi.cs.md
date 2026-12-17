# `src/RDVMaker.Core/ServiceNow/ScriptsApi.cs`

## Rôle

- `public static class ScriptsApi` — Les scripts que le navigateur intégré lance dans la page pour appeler l'API de ServiceNow avec la session ouverte.

## Membres documentés

### `public const int DelaiAppel = 18_000;`

Le délai d'un appel, en millisecondes : un peu moins que l'attente de la réponse côté application.

### `public static string Appeler(string variable, string methode, string chemin, string? corps, int delai = DelaiAppel)`

Le script qui appelle l'API avec la session et le jeton de la page, et dépose l'enveloppe `{statut, corps, total, reessayer, erreur}` dans une variable de la page.

- `variable` : La variable de `window` où le script dépose son enveloppe.
- `methode` : GET, ou une méthode d'écriture.
- `chemin` : Le chemin absolu, `/api/now/table/…`.
- `corps` : Le corps JSON d'une écriture, sinon `null`.
- `delai` : Le délai au-delà duquel l'appel est abandonné, en millisecondes.
