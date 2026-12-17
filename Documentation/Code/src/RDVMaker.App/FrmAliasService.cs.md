# `src/RDVMaker.App/FrmAliasService.cs`

## Rôle

- `public enum ChoixAlias` — Ce que le coordinateur a décidé de faire de l'alias d'un département.
- `public sealed class FrmAliasService : FormeApplication` — Création, modification ou mise de côté de l'alias d'un département.

## Membres documentés

### `Enregistrer,`

Retenir cet alias, et l'ajouter à la liste.

### `Ignorer,`

Laisser le département tel que l'annuaire l'écrit, sans toucher à la liste.

### `Supprimer,`

Retirer l'alias de la liste, et laisser le département.

### `public FrmAliasService(string? departement, string? alias, bool depuisLeFormulaire, bool aliasConnu = false)`

- `departement` : Le département de l'annuaire, ou vide pour en saisir un.
- `alias` : L'alias déjà connu ou proposé.
- `depuisLeFormulaire` : Vrai depuis le formulaire : le département est imposé, et on peut l'ignorer.
- `aliasConnu` : Vrai quand l'alias figure déjà dans la liste : il peut alors en être retiré.
