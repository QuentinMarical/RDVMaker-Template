# `src/RDVMaker.Core/Export/FicheImprimable.cs`

## Rôle

- `public static class FicheImprimable` — La fiche d'intervention à imprimer : une page HTML que le navigateur imprime ou enregistre en PDF.

## Membres documentés

### `public static string DossierParDefaut`

Le dossier temporaire où les fiches à imprimer sont écrites.

### `public static string Resume(ModeleInvitation modele, Intervention intervention)`

Ce que le technicien relit avant d'imprimer : l'objet, la date et le lieu, une ligne chacun.

- `modele` : Le modèle de l'invitation.
- `intervention` : L'intervention.

Rend : Les lignes non vides, séparées par des fins de ligne.

### `public static string Ecrire(ModeleInvitation modele, Intervention intervention, string? dossier = null)`

Écrit la fiche dans un dossier et rend son chemin.

- `modele` : Le modèle de l'invitation.
- `intervention` : L'intervention.
- `dossier` : Le dossier ; `DossierParDefaut` quand il est omis.

Rend : Le chemin du fichier HTML écrit.
