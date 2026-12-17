# `src/RDVMaker.Core/Infrastructure/AttenteBornee.cs`

## Rôle

- `public static class AttenteBornee` — Attend une tâche pendant un temps borné, sans laisser le minuteur d'expiration courir après elle.

## Membres documentés

### `public static async Task<bool> TermineeAvantAsync(Task tache, TimeSpan delai)`

Attend la tâche au plus `delai` ; rend `true` si elle s'est terminée dans ce délai.

- `tache` : La tâche attendue.
- `delai` : Le temps accordé.
