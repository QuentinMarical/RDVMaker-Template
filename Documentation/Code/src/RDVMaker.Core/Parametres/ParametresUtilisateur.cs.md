# `src/RDVMaker.Core/Parametres/ParametresUtilisateur.cs`

## Rôle

- `public sealed class ParametresUtilisateur` — Préférences mémorisées d'une session à l'autre.

## Membres documentés

### `public string? Apparence`

« Clair » ou « Sombre ». Absent ou inconnu : clair, l'apparence d'origine.

### `public bool MateriauxWindows`

Active Mica, les coins arrondis et les couches de Windows 11 quand le système les propose.

### `public string? CoordinateurNom`

Nom complet de la signature, « NOM Prénom ».

### `public string? CoordinateurPrenom`

Le prénom seul ; `null` quand la signature n'en porte pas.

### `public (string Nom, string Prenom) IdentiteCoordinateur`

Le nom et le prénom du coordinateur, séparés. Une seule porte d'entrée sur les deux champs enregistrés : le fichier garde « NOM Prénom » et le prénom seul, et aucun écran ne recolle ou ne sépare à sa façon.

### `public bool InviterCoordinateur`

Dernier choix de la confirmation d'invitation : s'inviter avec son adresse professionnelle.

### `public bool InvitationsDansCalendrierDedie`

Les invitations sont rangées dans le calendrier « RDVMaker », masquable. Coché par défaut ; le dernier choix est retenu.

### `public string? CoordinateurImage`

Nom du fichier image de signature, dans le sous-dossier géré par `GestionnaireImage`. Seul le nom est stocké : le fichier vit avec l'application.

### `public string? DossierExportIcs`

Dernier dossier utilisé pour enregistrer un .ics.

### `public List<string> NavigateursCapture`

Processus dont la fenêtre est mise au premier plan avant le Ctrl+A / Ctrl+C de l'import.

### `public List<string> DomainesAuthentificationWindows`

Domaines auxquels le navigateur intégré peut s'authentifier par le compte Windows, sans rien demander.

### `public bool AuthentificationWindowsExplicite`

Impose au navigateur intégré la négociation avec le compte Windows pour les domaines de `DomainesAuthentificationWindows`.

### `public bool Enregistrer()`

Enregistre les préférences.
