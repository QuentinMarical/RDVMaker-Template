# `src/RDVMaker.Core/Referentiels/ControleListes.cs`

## Rôle

- `public static class ControleListes` — Les règles de saisie des listes du poste : sites, techniciens et alias de service.

## Membres documentés

### `public static string? Site(SiteConnu site)`

Ce qui empêche d'enregistrer un site.

- `site` : Le site saisi.

Rend : Le message à afficher, ou `null` quand le site peut être enregistré.

### `public static string? Technicien(Technicien technicien)`

Ce qui empêche d'enregistrer un technicien.

- `technicien` : Le technicien saisi.

Rend : Le message à afficher, ou `null` quand le technicien peut être enregistré.

### `public static string? Alias(string? departement, string? alias)`

Ce qui empêche d'enregistrer un alias de service.

- `departement` : Le département de l'annuaire.
- `alias` : Le service à saisir à sa place.

Rend : Le message à afficher, ou `null` quand l'alias peut être enregistré.
