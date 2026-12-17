# `src/RDVMaker.Core/Import/RapportImport.cs`

## Rôle

- `public enum OrigineValeur` — Par quel moyen une valeur a été obtenue. Le rapport le dit toujours.
- `public readonly record struct ChampImporte(string Cible, string Valeur, OrigineValeur Origine, string? Detail);` — Un champ rempli par l'import.
- `public sealed class RapportImport` — Ce que l'import a fait, et ce qu'il n'a pas su faire.

## Membres documentés

### `ChampTechnique,`

Identifiant technique de l'élément. Le chemin nominal, celui qui ne ment pas.

### `VariableParLibelle,`

Libellé apparié dans son bloc, pour les variables de catalogue.

### `RepliTexte,`

Libellé cherché dans le texte, puis décalage de lignes.

### `Composition,`

Produite par une recombinaison, et non relevée telle quelle.

### `public string? Modele`

Modèle reconnu, ou `null` quand la fiche n'a pas été identifiée.

### `public string? Instance`

Instance d'où vient la capture.

### `public IReadOnlyList<string> Introuvables`

Cibles dont aucun sélecteur n'a répondu.

### `public IReadOnlyList<string> Ignores`

Valeurs relevées mais sans emploi, ou écartées. Elles ne disparaissent pas.

### `public IReadOnlyList<string> Anomalies`

Ce qui mérite l'attention du coordinateur avant l'envoi.

### `public IReadOnlyList<string> NonExploites`

Variables que la fiche porte et qu'aucune règle ne lit.

### `public int NombreDeReplis`

Champs obtenus autrement que par leur identifiant technique.

### `public void Completer(string champ, string valeur, string detail)`

Consigne un champ que l'appelant a complété lui-même, après l'extraction.

### `public void Signaler(string message)`

Ajoute un constat que l'appelant est seul à connaître.

### `private static string Abreger(string valeur)`

Valeur écourtée : le rapport sert à reconnaître un champ, pas à le recopier.

### `public string Resume()`

Une ligne pour la barre d'état.

### `public string Detail()`

Le texte complet de la boîte « Détails de l'import ».
