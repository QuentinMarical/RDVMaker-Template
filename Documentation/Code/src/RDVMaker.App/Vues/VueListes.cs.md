# `src/RDVMaker.App/Vues/VueListes.cs`

## Rôle

- `public sealed class VueListes : UserControl` — Les listes du poste : sites, techniciens et alias de service, une page chacune.

## Membres documentés

### `public VueListes(ReferentielsPartages listes)`

- `listes` : Les listes, partagées avec le bon.

### `public event EventHandler<string>? Annonce;`

Levé pour une phrase à afficher dans la barre d'état.

### `public event EventHandler? SitesModifies;`

Levé quand la liste des sites a changé, pour que le bon relise ses sites.

### `public void Rafraichir()`

Relit la page affichée : une liste a pu changer entre-temps.
