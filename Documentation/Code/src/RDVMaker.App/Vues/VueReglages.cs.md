# `src/RDVMaker.App/Vues/VueReglages.cs`

## Rôle

- `public sealed class VueReglages : UserControl` — Les réglages : le coordinateur qui signe les invitations, leur rangement dans Outlook et l'apparence.

## Membres documentés

### `public VueReglages(ParametresUtilisateur parametres)`

- `parametres` : Les paramètres du poste.

### `public event EventHandler<string>? Annonce;`

Levé pour une phrase à afficher dans la barre d'état.

### `public event EventHandler<bool>? ApparenceChoisie;`

Levé à l'enregistrement, avec `true` pour l'apparence sombre.
