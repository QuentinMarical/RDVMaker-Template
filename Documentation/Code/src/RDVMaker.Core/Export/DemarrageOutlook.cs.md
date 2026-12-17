# `src/RDVMaker.Core/Export/DemarrageOutlook.cs`

## Rôle

- `internal static class DemarrageOutlook` — Localise Outlook classique sur le poste et le démarre quand il ne tourne pas.

## Membres documentés

### `private static readonly int[] CodesRetenter`

Codes que renvoie COM tant qu'Outlook n'est pas en mesure de répondre.

### `public static bool MeriteUneRelance(Exception exception)`

Vrai si l'échec traduit un Outlook indisponible sur l'instant, et non absent.

### `public static string? Localiser(Type? typeOutlook)`

Chemin de `OUTLOOK.EXE`, ou `null` si Outlook classique n'est pas installé.

### `internal static string? Retenir(string? inscription)`

Ramène une inscription de registre à un chemin de fichier existant.

### `public static bool Lancer(string chemin, TimeSpan attenteInitiale)`

Démarre Outlook et attend qu'il ait fini de s'initialiser. Retourne `false` si le processus n'a pas pu être lancé.

- `chemin` : Exécutable, tel que `Localiser` l'a trouvé.
- `attenteInitiale` : Temps laissé à Outlook pour ouvrir sa fenêtre.
