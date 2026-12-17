# `src/RDVMaker.Core/Import/IdentiteFiche.cs`

## Rôle

- `public static class IdentiteFiche` — Décide si une capture est la fiche déjà chargée ou une autre.

## Membres documentés

### `public static bool EstLaMeme(Intervention? precedente, Intervention importee, string? ticketDuFormulaire)`

Compare la capture à la dernière fiche importée plutôt qu'au numéro du formulaire, que l'on peut retaper à la main.

- `precedente` : La dernière fiche importée avec succès, ou `null`.
- `importee` : La fiche qui vient d'être capturée.
- `ticketDuFormulaire` : Le numéro affiché, utilisé seulement sans fiche précédente.
