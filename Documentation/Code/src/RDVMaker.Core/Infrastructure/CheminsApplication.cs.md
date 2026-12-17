# `src/RDVMaker.Core/Infrastructure/CheminsApplication.cs`

## Rôle

- `public static class CheminsApplication` — Emplacements utilisés par l'application portable.

## Membres documentés

### `private static readonly Lazy<string> DossierDonneesLazy`

`PublicationOnly` et non le mode par défaut : celui-ci mémorise l'exception et la relance à chaque appel suivant, si bien qu'un dossier momentanément indisponible — clé USB en cours de montage, partage réseau qui tarde — condamnerait toute la session.

### `public static string DossierApplication`

Dossier contenant l'exécutable.

### `public static string DossierModeles`

Gabarits externes qui, s'ils existent, remplacent les gabarits embarqués.

### `public static string DossierReferentiels`

Référentiels externes qui, s'ils existent, remplacent les référentiels embarqués.

### `public static string DossierDonnees`

Dossier d'écriture des paramètres et de la liste des sites.

### `public static string FichierTechniciens`

Liste des techniciens que le coordinateur peut inviter, éditable à la main.

### `public static string FichierAliasServices`

Alias de service, constitués au fil des imports et éditables à la main.

### `public static string DossierJournaux`

Les fichiers de journal de l'application, un par jour.

### `public static string FichierBrouillon`

Saisie en cours, réécrite en continu et effacée dès que la session se termine normalement. Sa seule présence au démarrage signale donc un arrêt anormal.

### `public static bool StockageAcoteDeLExecutable`

Vrai si le dossier de l'exécutable accepte l'écriture (mode réellement portable).

## Notes

- `Assembly.Location` rend la chaîne vide en publication mono-fichier : tout passe par `AppContext.BaseDirectory`.
- Les données sont rangées à côté de l'exécutable quand le dossier est inscriptible (mode portable), sinon dans `%APPDATA%\RDVMaker`.
