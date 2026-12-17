# `src/RDVMaker.Core/Domaine/Coordinateur.cs`

## Rôle

- `public sealed class Coordinateur` — Coordinateur signataire de l'invitation.

## Membres documentés

### `public string? Nom`

Nom complet tel qu'il se signe, « NOM Prénom ».

### `public string? Prenom`

Le prénom seul, quand il a été saisi à part.

### `public string? Svi`

Numéro de serveur vocal interactif du plateau.

### `public string? Email`

Courriel professionnel du coordinateur : il figure dans la signature et sert d'organisateur dans le fichier .ics.

### `public string? SiteWeb`

Site web affiché en toutes lettres et rendu cliquable dans l'invitation.

### `public static string? Composer(string? nom, string? prenom)`

Assemble le nom complet signé, « NOM Prénom » ; `null` quand les deux sont vides.

### `public static (string Nom, string Prenom) Separer(string? nomComplet, string? prenom)`

Défait `Composer` pour réafficher les deux champs. Quand le prénom est connu et termine le nom complet, le nom est ce qui le précède : un nom composé en minuscules (« De la Fontaine Éloïse ») ne se devine pas. Sinon — signature enregistrée avant que le prénom ait son champ —, la règle de `DecouperLeNom` s'applique.

### `public static (string Prenom, string Nom) DecouperLeNom(string? nomComplet)`

Sépare « NOM Prénom » : les mots entièrement en capitales forment le nom, les autres le prénom ; sans cette marque (« Marie Dupont », ou tout en capitales), le premier mot est le nom, comme dans le champ « Affecté à ».

### `public string? CheminImage`

Chemin complet de l'image jointe à la signature, résolu depuis le dossier de l'application où elle a été recopiée — un déplacement de l'original ne la fait donc pas disparaître.

### `public bool EstVide`

Calculée : elle se déduit des autres champs, l'écrire sur disque n'apprend rien.

### `public string LigneContact()`

Coordonnées téléphoniques condensées sur une ligne, sous la forme « 06 00 00 00 00 / SVI : 01 00 00 00 00 ».
