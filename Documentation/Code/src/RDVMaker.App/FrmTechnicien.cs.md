# `src/RDVMaker.App/FrmTechnicien.cs`

## Rôle

- `public sealed class FrmTechnicien : FormeApplication` — Création ou modification d'un technicien de la liste.

## Membres documentés

### `public FrmTechnicien(Technicien? existant = null, Technicien? propose = null)`

- `existant` : Le technicien à modifier, ou `null` pour en créer un.
- `propose` : Valeurs à présenter dans les champs — un agent lu dans « Affecté à » —, qui prennent la place de celles de `existant`.

### `public Technicien Resultat`

Le technicien tel que saisi.
