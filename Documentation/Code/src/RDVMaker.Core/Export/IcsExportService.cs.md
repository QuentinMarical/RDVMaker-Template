# `src/RDVMaker.Core/Export/IcsExportService.cs`

## Rôle

- `public sealed class IcsExportService` — Génère un fichier iCalendar (RFC 5545) sans dépendance externe.

## Membres documentés

### `public string Generer(Intervention intervention, int sequence = 0)`

- `sequence` : Numéro de révision du rendez-vous (`SEQUENCE`).

### `public void Enregistrer(Intervention intervention, string chemin, int sequence = 0)`

Écrit le fichier en UTF-8 sans BOM, conformément à l'usage des clients de messagerie.

### `private static IEnumerable<string> BlocFuseauParis()`

Définition du fuseau Europe/Paris. L'inclure évite que le destinataire voie l'horaire décalé selon le fuseau de son poste.

### `private static bool EstConvocation(Intervention intervention)`

Une convocation suppose un organisateur identifiable et au moins un participant. À défaut, le fichier décrit un simple événement à ajouter à son propre agenda.

### `internal static string Identifiant(Intervention intervention)`

Identifiant stable du rendez-vous, dérivé du ticket.

### `internal static string ValeurParametre(string valeur)`

Valeur d'un paramètre de propriété, comme `CN=` (RFC 5545, § 3.1).

### `internal static string Echapper(string valeur)`

Échappement des caractères réservés (RFC 5545, § 3.3.11).

### `internal static string Plier(string ligne)`

Pliage des lignes longues (RFC 5545, § 3.1). La limite porte sur les octets : couper à 75 caractères casserait un accent encodé sur deux octets en UTF-8.
