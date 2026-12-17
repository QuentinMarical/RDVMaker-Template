# `src/RDVMaker.App/Interface/DialogueConfirmation.cs`

## Rôle

- `public sealed class DialogueConfirmation : Form` — Une question à laquelle on répond par oui ou non, dans l'habillage de l'application, avec deux boutons nommés selon leur effet.

## Membres documentés

### `public static bool Demander(IWin32Window? proprietaire, string titre, string message, string oui, string non, bool parDefautNon = true)`

Pose la question et rend `true` quand la réponse est oui.

- `proprietaire` : La fenêtre qui pose la question.
- `titre` : Le titre.
- `message` : La question.
- `oui` : Le libellé qui accepte.
- `non` : Le libellé qui refuse.
- `parDefautNon` : `true` quand Entrée doit refuser : une écriture ou une suppression.
