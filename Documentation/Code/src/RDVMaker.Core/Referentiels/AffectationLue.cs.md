# `src/RDVMaker.Core/Referentiels/AffectationLue.cs`

## Rôle

- `public sealed record AffectationLue(string Nom, string Prenom, string? Matricule, string? Courriel)` — L'agent que le champ « Affecté à » de la fiche désigne : de quoi créer un technicien sans que le coordinateur ait à fouiller l'annuaire pour son matricule.

## Membres documentés

### `public static AffectationLue? DepuisAffichage(string? affiche)`

Reconstitue ce qu'on peut du texte affiché dans le champ — « DUPONT MARIE - AB1234 » ou « DUPONT Marie | AB1234 » — quand la fiche d'utilisateur n'a pas pu être lue.

- `affiche` : Le texte du champ.

### `public string NomNormalise`

Nom en capitales.

### `public string PrenomNormalise`

Prénom à l'initiale capitale.
