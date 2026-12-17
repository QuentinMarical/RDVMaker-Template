# `src/RDVMaker.Core/Import/LieuDescription.cs`

## Rôle

- `public sealed record AdresseDecrite(string Rue, string? CodePostal, string? Ville)` — Adresse d'intervention telle que la description de la fiche l'écrit.
- `public static class LieuDescription` — Ce que la description d'une fiche dit du lieu : l'adresse d'intervention, l'étage et le bureau.

## Membres documentés

### `public string Formater()`

« 12 Rue de l'Exemple, 75001 VILLE-EXEMPLE ».

### `public static AdresseDecrite? LireAdresse(string? description)`

L'adresse d'intervention, ou `null` quand la ligne « Numéro et rue » est absente ou vide : le code postal et la ville seuls ne dessinent pas une adresse.

### `public static (string? Etage, string? Bureau) LireEtageEtBureau(string? description)`

L'étage et le bureau décrits, sans le bâtiment : voir `LireLieu`.

### `public static (string? Etage, string? Batiment, string? Bureau) LireLieu(string? description)`

L'étage dans le vocabulaire de la liste du formulaire (RDJ, RDC, 1er, 2ème…), le bâtiment — une lettre, comme la liste du formulaire — et le reste du texte comme bureau.

### `public static (string Nom, string? Telephone, string? Courriel)? LireCorrespondant(string? description)`

La personne à joindre sur place, quand la description la désigne : « Correspondant sur site : » puis son nom, son téléphone et son courriel, chacun sur sa ligne.

### `public static (string Nom, string? Telephone, string? Courriel)? LireContactSurSite(string? description)`

Le contact sur site du formulaire d'ouverture : « Contact sur site : » puis, à la ligne, « Téléphone : ». Distinct de `LireCorrespondant`, car ce contact est le plus souvent le bénéficiaire lui-même.
