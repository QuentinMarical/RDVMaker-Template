# `src/RDVMaker.Core/Import/AdresseFiche.cs`

## Rôle

- `public static class AdresseFiche` — Construit l'adresse de la fiche correspondant à un numéro de ticket.

## Membres documentés

### `public static bool FormeReconnue(string? ticket)`

Le numéro a-t-il la forme d'un ticket ServiceNow ?

- `ticket` : Le numéro saisi.

### `public static string? TablePour(string? ticket)`

Table portant ce ticket, ou `null` si le préfixe n'est pas connu. Les lettres de tête peuvent être précédées d'un préfixe propre à l'instance (« EXINC », « EXSCTASK ») : c'est leur fin qui désigne la table.

- `ticket` : Le numéro saisi.

### `public static string? Construire(string? hote, string? ticket)`

Adresse ouvrant directement la fiche de ce ticket sur cette instance.

- `hote` : L'hôte de l'instance.
- `ticket` : Le numéro saisi.

### `public static string? InstancePour(CatalogueExtraction catalogue, CatalogueComptes comptes, string? ticket)`

Instance où chercher ce ticket : celle dont le compte correspond à celui que le préfixe désigne.

- `catalogue` : Le catalogue des instances.
- `comptes` : Les comptes et leurs préfixes de ticket.
- `ticket` : Le numéro saisi.

### `public static string NumeroLisible(string? ticket)`

Le numéro tel qu'il s'affiche en grand : en capitales.

- `ticket` : Le numéro saisi.
