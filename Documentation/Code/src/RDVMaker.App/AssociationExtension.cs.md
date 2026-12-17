# `src/RDVMaker.App/AssociationExtension.cs`

## Rôle

- `public static class AssociationExtension` — Associe les fiches `.rdvi` à l'application, pour qu'un double-clic les ouvre.

## Membres documentés

### `private static string CheminExecutable`

Chemin de l'exécutable en cours, seul repère fiable en publication mono-fichier.

### `public static bool EstEnregistree`

Vrai si l'extension est associée à une application, quelle qu'elle soit.

### `public static bool EstObsolete`

Vrai si l'association existe mais désigne un autre exécutable que celui-ci — typiquement après un déplacement du dossier.

### `public static bool Enregistrer(out string? erreur)`

Associe l'extension à cette copie de l'application.

### `public static bool Retirer(out string? erreur)`

Retire l'association. Sans effet si elle n'existe pas.

### `private static string? CheminEnregistre()`

Exécutable actuellement associé à l'extension, ou `null` si elle est libre.

### `private static string? DeposerIcone()`

Écrit l'icône des fiches à côté des données de l'application et retourne la valeur à inscrire dans `DefaultIcon`.

### `private static void RetirerIcone()`

Efface l'icône déposée lors de l'enregistrement : l'avertissement promet une opération réversible, un fichier abandonné à côté de l'exécutable portable ne le serait pas.

### `private static void PrevenirExplorateur()`

Sans cette notification, l'Explorateur n'affiche la nouvelle icône qu'à la session suivante, ce qui donne l'impression que l'association a échoué.

## Notes

- L'association de `.rdvi` s'écrit sous `HKCU\Software\Classes`, sans droit d'administrateur. Elle mémorise le chemin de l'exécutable : si le dossier est déplacé, elle devient obsolète et doit être réenregistrée.
