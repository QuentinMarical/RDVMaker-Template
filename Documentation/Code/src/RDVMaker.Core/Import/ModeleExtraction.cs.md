# `src/RDVMaker.Core/Import/ModeleExtraction.cs`

## Rôle

- `public sealed class CatalogueExtractionDto` — Racine du catalogue d'extraction, tel qu'il se lit dans le fichier.
- `public sealed class InstanceExtraction` — Sélecteurs d'une instance ServiceNow.
- `public sealed class ModeleExtraction` — Un type de fiche : incident, tâche de catalogue…
- `public sealed class RegleTexte` — Une valeur cherchée dans le texte brut, .
- `public sealed class RegleChamp` — Un champ de formulaire à relever.
- `public sealed class RegleVariable` — Une variable de catalogue, reconnue à son libellé.
- `public sealed class PostTraitement` — Une opération de recombinaison. Le remplaçant déclaratif des corrections qu'on recopierait sinon dans chaque règle d'extraction.

## Membres documentés

### `public string Hote`

Hôte, en minuscules : « exemple.service-now.com ».

### `public string? Compte`

Compte client de l'instance.

### `public string? ModelesDe`

Hôte dont cette instance reprend les modèles, quand elle n'en déclare aucun.

### `public string? Accueil`

Adresse complète à ouvrir quand on choisit l'instance, si la racine de l'hôte ne convient pas.

### `public string Libelle`

Ce que le rapport affiche : « Incident ».

### `public List<string> PrefixesTicket`

Préfixes que porte le numéro de ticket de ce type de fiche : « INC », « SCTASK ». Vide, tout numéro convient.

### `public List<RegleChamp> Champs`

Champs du formulaire, désignés par leur nom technique. Les identifiants d'éléments s'en déduisent — voir `Candidats`.

### `public List<RegleVariable> Variables`

Variables de l'article de catalogue, désignées par leur libellé affiché. Elles n'ont pas de nom technique lisible : leur conteneur ne porte qu'un `sys_id`.

### `public List<RegleTexte> ReplisTexte`

Dernier recours, pour les cibles qu'aucun sélecteur n'a su remplir : libellé cherché dans le texte, puis décalage de lignes.

### `public List<PostTraitement> Composition`

Recombinaisons appliquées après extraction, dans l'ordre du fichier.

### `public string Libelle`

Libellé tel qu'il apparaît dans le texte copié, espace initiale comprise.

### `public int Occurrence`

Occurrence visée quand le libellé apparaît plusieurs fois.

### `public bool SauterLignesVides`

Compte le décalage en lignes non vides.

### `public string Champ`

Nom technique : « incident.caller_id ».

### `public string Libelle`

Libellé affiché : « Date du rendez-vous ».

### `public List<string> Sources`

Cibles lues par l'opération, dans l'ordre.

### `public List<string> Arguments`

Paramètres littéraux : préfixes à refuser, séparateur, longueur maximale…

### `public string? Cible`

Cible écrite. Nulle pour une opération qui corrige la valeur d'une règle.

### `public string? Defaut`

Valeur posée quand l'opération ne produit rien.
