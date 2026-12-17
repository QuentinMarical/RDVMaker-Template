# `src/RDVMaker.Core/Infrastructure/CommandeShell.cs`

## Rôle

- `public static class CommandeShell` — Décodage des lignes de commande telles que le registre Windows les enregistre pour l'ouverture d'un type de fichier ou d'un protocole.

## Membres documentés

### `public static string? ExtraireExecutable(string? ligne)`

Extrait le chemin de l'exécutable d'une ligne de commande du registre. Retourne `null` si la ligne ne permet pas de l'identifier.
