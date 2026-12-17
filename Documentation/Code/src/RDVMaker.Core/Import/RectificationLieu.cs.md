# `src/RDVMaker.Core/Import/RectificationLieu.cs`

## Rôle

- `public sealed record QuestionLieu(string Titre, string Question, IReadOnlyList<string> Options, string Valider, string? CaseACocher = null);` — Une question posée au technicien pendant la rectification du lieu.
- `public sealed record ReponseLieu(int Choix, bool CaseCochee);` — La réponse du technicien.
- `public sealed partial class RectificationLieu` — Rectifie le lieu d'une fiche importée : nomme le site, arbitre entre les adresses proposées et reprend bâtiment, étage et bureau de la description.

## Membres documentés

### `public RectificationLieu(ReferentielSites sites, Func<QuestionLieu, ReponseLieu?> demander)`

- `sites` : Les sites connus du poste.
- `demander` : Pose une question au technicien ; `null` quand il l'abandonne.

### `public event EventHandler? SitesModifies;`

Levé quand la liste des sites a changé.

### `public void NommerLeSite(Intervention importee, RapportImport rapport)`

Avant la fusion : remplace le chemin de localisation par un site connu, ou en crée un, et rectifie l'adresse.

- `importee` : L'intervention lue sur la fiche.
- `rapport` : Le rapport d'import.

### `public void ArbitrerLAdresse(Intervention fusionnee, Intervention importee, string? adresseSaisie, RapportImport rapport)`

Après la fusion : fixe l'adresse d'intervention, puis le bâtiment, l'étage et le bureau décrits.

- `fusionnee` : L'intervention qui sera écrite dans le bon.
- `importee` : L'intervention lue sur la fiche.
- `adresseSaisie` : L'adresse que le bon portait avant l'import.
- `rapport` : Le rapport d'import.
