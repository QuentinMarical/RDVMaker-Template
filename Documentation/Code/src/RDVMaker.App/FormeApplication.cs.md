# `src/RDVMaker.App/FormeApplication.cs`

## Rôle

- `public class FormeApplication : Form` — Socle de toutes les fenêtres : elles portent l'icône de l'exécutable.

## Membres documentés

### `protected virtual bool EchelleAutomatique`

Vrai quand la fenêtre pose ses cotes en pixels à 96 DPI et laisse `Echelle` les agrandir à sa première ouverture.

### `protected override void OnHandleCreated(EventArgs e)`

La petite icône de la barre de titre en 16 px, la grande en 32 : `Icon` n'en fournit qu'une, que Windows étire ou réduit pour l'autre, et la barre de titre en sortait floue.
