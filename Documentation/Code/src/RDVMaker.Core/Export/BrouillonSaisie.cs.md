# `src/RDVMaker.Core/Export/BrouillonSaisie.cs`

## Rôle

- `public sealed class BrouillonSaisie` — Filet de sécurité de la saisie en cours.

## Membres documentés

### `private static readonly JsonSerializerOptions OptionsEmpreinte = new()`

Empreinte servant uniquement à repérer un changement : indentation inutile, et surtout pas l'en-tête de la fiche, dont la date d'écriture change à chaque appel et ferait paraître différente une saisie identique.

### `public bool Enregistrer(Intervention intervention)`

Écrit le brouillon si la saisie a changé. Retourne vrai si une écriture a eu lieu.

### `public Intervention? Lire(out DateTime interrompuLe)`

Relit le brouillon, ou `null` s'il n'y en a pas — ou s'il est illisible, auquel cas il est effacé : un brouillon qu'on ne sait pas relire ne servira jamais, et resterait sinon à réclamer une reprise à chaque démarrage.

- `interrompuLe` : Date d'écriture, à présenter au coordinateur.

### `public void Effacer()`

Efface le brouillon. Appelée dès que la saisie a trouvé sa fin — invitation générée, formulaire réinitialisé, application fermée normalement.
