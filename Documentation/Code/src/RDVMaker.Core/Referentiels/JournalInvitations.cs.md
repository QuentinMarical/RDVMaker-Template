# `src/RDVMaker.Core/Referentiels/JournalInvitations.cs`

## Rôle

- `public enum CanalGeneration` — Voie par laquelle l'invitation a été produite.
- `public sealed class EntreeJournal` — Une invitation générée, conservée pour être retrouvée ou rejouée.
- `public sealed class JournalInvitations` — Journal des invitations générées.

## Membres documentés

### `public string CanalLibelle`

Libellé lisible du canal, pour l'affichage.

### `public const int NombreMaximal = 500;`

Le fichier accompagne l'exécutable, parfois sur une clé USB : au-delà de ce seuil, les entrées les plus anciennes sont évincées.

### `public void Consigner(Intervention intervention, CanalGeneration canal)`

Ajoute une invitation en tête et applique le plafond.

### `public bool Enregistrer()`

Écrit le journal sur disque. Un échec ne doit jamais interrompre l'utilisateur.

### `public EntreeJournal? DernierEnvoi(string? ticket)`

Dernière invitation générée pour ce ticket, ou `null` s'il est inédit.

### `public int NombreEnvois(string? ticket)`

Nombre d'invitations déjà générées pour ce ticket, tous canaux confondus.

### `public IReadOnlyList<EntreeJournal> Filtrer(string? recherche)`

Entrées dont le ticket, le site, le niveau, le compte ou l'une des personnes contient le texte cherché.

### `public string Recapitulatif()`

Récapitulatif lisible : total, répartition par compte, par site et par mois.

### `public bool ExporterCsv(string chemin)`

Exporte le journal en CSV, séparateur point-virgule pour Excel en français.

### `internal static string Champ(string? valeur)`

Neutralise ce qui casserait la structure du CSV : le séparateur, et surtout les fins de ligne.
