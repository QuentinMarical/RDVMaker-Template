# `src/RDVMaker.Core/Import/Capture/SequenceCapture.cs`

## Rôle

- `public enum EtatCapture` — Issue d'une tentative de capture.
- `public sealed record ResultatCapture(EtatCapture Etat, string? Html, string? Texte, string Message);` — Ce qu'une capture a ramené.
- `public interface IPilotageFenetre` — Fenêtres du poste. Implémentée côté application, où vit le P/Invoke.
- `public interface IPressePapiers` — Presse-papiers du poste.
- `public interface IClavier` — Synthèse de frappe.
- `public sealed class SequenceCapture` — Enchaînement « mettre le navigateur au premier plan, tout sélectionner, copier, relire ».

## Membres documentés

### `NavigateurAbsent,`

Aucun processus du navigateur n'a de fenêtre principale.

### `FocusRefuse,`

La fenêtre n'a pas pris le premier plan. Windows refuse le vol de focus à un processus qui ne l'a pas déjà, et il le refuse en silence.

### `PressePapiersIndisponible,`

Un autre processus détenait le presse-papiers.

### `AucuneCopie,`

La sentinelle n'a jamais été remplacée : le Ctrl+C n'a rien produit.

### `IReadOnlyList<nint> FenetresPrincipales(string nomProcessus);`

Fenêtres principales des processus portant ce nom. Jamais de poignée nulle.

### `bool Activer(nint fenetre);`

Restaure puis met au premier plan. Le retour ne fait pas foi, voir la remarque.

### `internal Func<string> Sentinelle`

Marqueur écrit avant la copie. C'est lui qui permet de savoir que le Ctrl+C a produit quelque chose, plutôt que de faire confiance à un délai fixe.

### `internal TimeSpan AttenteMaximaleCopie`

Une fiche ServiceNow pèse près d'un mégaoctet : la copie n'est pas instantanée.

### `public ResultatCapture Capturer(IReadOnlyList<string> processus)`

- `processus` : Noms à essayer dans l'ordre : « msedge », puis les replis.

### `private bool AttendreLaCopie(string sentinelle)`

Scrute jusqu'à ce que le presse-papiers cesse de porter la sentinelle.

### `private void Restaurer(string? anterieur)`

Repose ce que le presse-papiers portait avant la capture.
