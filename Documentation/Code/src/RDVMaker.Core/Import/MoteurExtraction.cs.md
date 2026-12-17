# `src/RDVMaker.Core/Import/MoteurExtraction.cs`

## Rôle

- `public sealed class MoteurExtraction` — Applique un modèle à une fiche capturée.

## Membres documentés

### `private static readonly string[] PrefixesBlocVariable = ["variable_ni.VE", "element.ni.VE"];`

Préfixes des conteneurs de variables d'un article de catalogue.

### `public const string CibleHistorique = "_historique";`

Cible de travail qui porte le texte des notes de l'historique, la plus récente d'abord.

### `private static void SignalerLesChampsDelaisses(`

Énumère les champs de formulaire renseignés qu'aucune règle ne lit.

### `private static void AppliquerVariables(`

Relève les variables de l'article de catalogue.

### `private static bool MeriteMention(string libelle, string valeur)`

Ce champ mérite-t-il de figurer au relevé de mise au point ?

### `private static void AppliquerReplis(`

Dernier recours, pour les seules cibles restées vides.

### `private static void SignalerCompositions(`

Consigne ce que les recombinaisons ont produit et que personne n'a encore annoncé.

### `private static void SignalerManques(`

Énumère ce qu'aucun niveau n'a su remplir. Le silence sur un champ manquant est la seule façon dont un import à sélecteurs peut nuire.

### `private static PostTraitement Cibler(PostTraitement consigne, string cibleParDefaut)`

Rattache une consigne à la cible de sa règle quand elle n'en nomme pas.

## Notes

- Trois niveaux par cible, essayés dans cet ordre : identifiant technique du champ, libellé apparié dans son bloc de variable, repli par comptage de lignes. **Le niveau qui a répondu est consigné** dans `RapportImport` : un champ tombé au repli annonce qu'un sélecteur a cessé de répondre.
- Les recombinaisons (`Composition`) s'appliquent **deux fois**, avant et après le repli. Une opération qui construit ne doit donc jamais effacer sa cible lorsqu'elle ne trouve rien.
- Une cible qui commence par `_` est une variable de travail : elle ne figure jamais dans l'intervention.
