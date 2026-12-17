# `src/RDVMaker.Core/Import/CatalogueExtraction.cs`

## Rôle

- `public sealed class CatalogueExtraction` — Sélecteurs d'import, par instance ServiceNow.

## Membres documentés

### `public IReadOnlyCollection<InstanceExtraction> Instances`

Instances connues, dans l'ordre du fichier.

### `public static CatalogueExtraction ChargerEmbarque()`

Charge les seuls sélecteurs embarqués, sans regarder le disque.

### `public InstanceExtraction? Instance(string? hote)`

Instance correspondant à cet hôte, ou `null`.

### `public IEnumerable<ModeleExtraction> TousLesModeles()`

Tous les modèles, toutes instances confondues. Sert aux vérifications.

### `internal static Dictionary<string, InstanceExtraction>? Deserialiser(string json)`

Interne plutôt que privée : le fichier étant documenté comme éditable à la main, c'est la tolérance de cette méthode qui protège le démarrage.

### `private static void Assainir(ModeleExtraction modele)`

Rétablit les listes qu'une désérialisation a pu laisser nulles.

## Notes

- Les sélecteurs sont indexés par instance, car deux instances ne nomment pas leurs champs pareil.
- Le fichier est surchargeable à côté de l'exécutable (`Referentiels\extraction-servicenow.json`) pour qu'un champ renommé se corrige sans recompiler. Il est édité à la main : JSON malformé, liste nulle ou entrée nulle se replient sur la ressource embarquée et le disent par `ChargeurRessource.Avertir`.
- Le lecteur JSON accepte les commentaires et les virgules finales, pour que le fichier reste documenté sur place.
