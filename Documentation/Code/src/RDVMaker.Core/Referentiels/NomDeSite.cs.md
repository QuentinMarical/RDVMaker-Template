# `src/RDVMaker.Core/Referentiels/NomDeSite.cs`

## Rôle

- `public static class NomDeSite` — Propose un nom de site à partir d'une adresse, quand la fiche n'en nomme aucun.

## Membres documentés

### `public static string? Proposer(AdresseDecrite adresse, IEnumerable<string> nomsExistants)`

- `adresse` : L'adresse retenue, avec au moins la ville.
- `nomsExistants` : Les noms de sites déjà enregistrés.

Rend : Un nom inédit, ou `null` quand l'adresse ne porte pas de ville.

### `public static SiteConnu? SiteDeLaVille(string? ville, string? adressesFiche, IEnumerable<SiteConnu> sites)`

Le site déjà enregistré dans cette ville, quand il n'y a pas d'ambiguïté.

- `adressesFiche` : Les adresses candidates de la fiche, mises bout à bout.

### `public static SiteConnu? SiteCiteDansLeTexte(string? texte, IEnumerable<SiteConnu> sites)`

Le site enregistré que la description cite, quand la fiche n'a aucun champ de lieu : « installation… sur le site de Bernay au 1er étage ».

### `private static IEnumerable<string> RepereDuNom(string nom, string cleVille)`

Les mots d'un nom de site qui ne sont ni la ville ni un mot de voie.

### `public static string? VilleDuChemin(string? site)`

La ville d'un chemin de localisation : « /FR/VILLE-EXEMPLE/SITE A/ » donne « VILLE-EXEMPLE ».

### `private static string? EcritureDejaConnue(string ville, string cleVille, IReadOnlyList<string> existants)`

La ville telle qu'un site enregistré l'écrit — « Évreux » avec son accent —, quand la fiche la donne en capitales sans accent (« EVREUX », comme un chemin de localisation la range).
