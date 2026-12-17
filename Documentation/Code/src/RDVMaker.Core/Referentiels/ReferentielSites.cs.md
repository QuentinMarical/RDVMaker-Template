# `src/RDVMaker.Core/Referentiels/ReferentielSites.cs`

## Rôle

- `public readonly record struct DivergenceSite(string Champ, string Ancien, string Nouveau)` — Ce qu'un enregistrement remplacerait dans un site déjà connu.
- `public sealed class SiteConnu` — Site enregistré, mémorisé avec son adresse pour éviter de la ressaisir.
- `public sealed class ReferentielSites` — Liste personnelle de sites, alimentée sur action explicite de l'utilisateur (bouton « Enregistrer le site »).

## Membres documentés

### `public List<string>? Alias`

Les autres noms sous lesquels les fiches désignent ce site : le chemin de localisation de l'instance, le nom court d'une autre instance...

### `public bool Enregistrer()`

Écrit le référentiel sur disque. Un échec ne doit jamais interrompre l'utilisateur.

### `public bool Importer(string chemin)`

Fusionne une liste exportée, par exemple préparée par une équipe pour ses techniciens.

### `public bool MemoriserDepuis(Intervention intervention)`

Enregistre le site de l'intervention en cours avec l'adresse saisie. Retourne `false` si aucun site n'est renseigné.

### `public bool MemoriserAdresse(string? nom, string? adresse)`

Enregistre l'adresse d'un site sans toucher à son bâtiment, son étage ni son bureau.

### `public IReadOnlyList<DivergenceSite> Divergences(Intervention intervention)`

Ce que l'enregistrement de cette intervention remplacerait dans un site déjà connu.

### `public static bool ChampLibre(string? actuelle, string? deposee)`

Un champ de lieu peut-il recevoir la valeur du site que l'on vient de retenir ?

- `actuelle` : Ce que le champ contient à l'instant.
- `deposee` : Ce que la sélection de site précédente avait mis dans ce champ, ou `null` quand le contenu ne vient pas d'un site — formulaire réinitialisé, fiche rechargée.

### `public bool Ajouter(SiteConnu site)`

Ajoute un site saisi à la main.

### `public bool Modifier(string? nomActuel, SiteConnu modifie)`

Remplace le contenu d'un site par sa version modifiée.

### `public bool Oublier(string? nom)`

Retire un site de la liste. Retourne `false` s'il n'y figurait pas.

### `public bool AjouterAlias(string? nomDuSite, string? alias)`

Rattache un nom de fiche à un site enregistré.

### `public SiteConnu? CreerSite(string? nom, string? alias)`

Crée un site vide désigné par un nom de fiche, ou rattache ce nom s'il existe déjà.

### `public IReadOnlyList<string> Noms()`

Noms de sites, les plus récemment enregistrés en tête.
