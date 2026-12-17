# `src/RDVMaker.App/Interface/DialogueChoix.cs`

## Rôle

- `public sealed class DialogueChoix : Form` — Une question à choix, dans l'habillage de l'application : une phrase, des options à cocher, une case facultative et deux boutons nommés selon leur effet.

## Membres documentés

### `public DialogueChoix(string titre, string question, IReadOnlyList<string> options, string valider, string? caseACocher = null)`

- `titre` : Le titre de la fenêtre.
- `question` : La phrase qui pose la question.
- `options` : Les réponses possibles ; la première est cochée.
- `valider` : Le libellé du bouton qui applique le choix.
- `caseACocher` : Le libellé d'une case facultative, ou `null`.

### `public int Choix`

Le rang de l'option cochée.

### `public bool CaseCochee`

La case facultative est-elle cochée ?
