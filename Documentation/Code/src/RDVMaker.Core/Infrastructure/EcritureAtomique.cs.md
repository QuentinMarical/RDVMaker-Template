# `src/RDVMaker.Core/Infrastructure/EcritureAtomique.cs`

## Rôle

- `public static class EcritureAtomique` — Écrit un fichier sans jamais laisser sa version précédente à moitié remplacée.

## Membres documentés

### `public static void Ecrire(string chemin, string contenu, Encoding? encodage = null)`

Écrit `contenu` dans `chemin`, en créant le dossier au besoin.

- `encodage` : UTF-8 sans BOM par défaut, comme `File.WriteAllText`. L'export CSV impose le BOM, sans lequel Excel relit les accents dans la page de codes du poste.

## Notes

- Écrire dans un fichier temporaire puis le renommer évite qu'un arrêt en cours d'écriture ne laisse un JSON tronqué que l'application ne saurait plus relire.
