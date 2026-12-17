# `src/RDVMaker.Core/ServiceNow/AccesFormulaire.cs`

## Rôle

- `public static class AccesFormulaire` — La seule porte des scripts injectés vers `g_form` hors de `getValue` et `setValue` : chaque méthode propre à l'interface classique y est essayée, puis remplacée par une lecture du DOM quand elle manque.

## Membres documentés

### `public const string MessageIndisponible = "API de formulaire indisponible";`

Le message que donne un script quand `g_form` n'offre pas même `getValue`.

### `public const string Fonctions = """`

Le JavaScript qui déclare `__rdvForm` : `disponible`, `existe(champ)`, `estReference(champ)`, `affiche(champ)`, `controle(champ)` et `elementFormulaire()`.
