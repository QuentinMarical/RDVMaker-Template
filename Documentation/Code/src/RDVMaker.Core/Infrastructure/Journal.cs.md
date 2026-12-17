# `src/RDVMaker.Core/Infrastructure/Journal.cs`

## Rôle

- `public enum NiveauJournal` — Gravité d'une ligne du journal.
- `public static class Journal` — Le journal de l'application : un fichier texte par jour dans `journaux`, à côté des données. Il ne lève jamais : un journal qui échoue ne doit pas faire échouer l'action qu'il observe.

## Membres documentés

### `public static string? Dossier`

Le dossier des fichiers de journal ; `null` tant qu'on ne l'a pas fixé, le journal est alors muet.

### `public static string DossierParDefaut`

Le dossier par défaut : `journaux` dans le dossier des données.

### `public static string? FichierDuJour`

Le fichier du jour.

### `internal static Func<DateTime> Maintenant`

Remplace l'horloge, pour les tests.

### `public static void Demarrer(string? dossier = null)`

Choisit le dossier du journal et purge les fichiers trop anciens.

- `dossier` : Le dossier ; `null` pour le dossier par défaut.

### `public static void Arreter()`

Coupe le journal : plus rien n'est écrit.

### `public static void Info(string message)`

Consigne une information.

- `message` : Le message.

### `public static void Avertir(string message)`

Consigne un incident non bloquant.

- `message` : Le message.

### `public static void Erreur(string message, Exception? exception = null)`

Consigne une erreur, avec sa pile et ses causes.

- `message` : Ce qui était en cours.
- `exception` : L'exception rattrapée.

### `internal static string Formater(DateTime moment, NiveauJournal niveau, string message, Exception? exception)`

La mise en forme d'une ligne : heure, niveau, fil, message, puis l'exception indentée.

- `moment` : L'heure.
- `niveau` : La gravité.
- `message` : Le message.
- `exception` : L'exception éventuelle.
