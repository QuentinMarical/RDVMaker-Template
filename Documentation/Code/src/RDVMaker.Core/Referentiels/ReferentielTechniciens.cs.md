# `src/RDVMaker.Core/Referentiels/ReferentielTechniciens.cs`

## Rôle

- `public sealed class Technicien` — Un technicien que le coordinateur peut inviter à une intervention.
- `public sealed class ReferentielTechniciens` — La liste des techniciens, écrite en JSON à côté de l'exécutable.

## Membres documentés

### `public string? Matricule`

Matricule ou identifiant interne, tel que la fiche ServiceNow l'écrit dans « Affecté à ».

### `public string? Courriel`

Adresse professionnelle : elle reçoit les invitations.

### `public IReadOnlyList<string> Courriels()`

Les adresses à inviter pour ce technicien : une seule, ou aucune quand elle n'est pas saisie.

### `public IReadOnlyList<string> CourrielsManquants()`

Ce qu'il manque pour inviter ce technicien.

### `public Technicien Copie()`

Une copie indépendante, à éditer sans toucher à celui de la liste tant qu'on n'a pas validé.

### `public Technicien Completer(AffectationLue lue)`

Complète ce technicien avec l'agent lu dans « Affecté à ».

### `public string Cle`

Identité sans casse ni accent : deux saisies du même agent ne font pas deux techniciens.

### `public bool Enregistrer()`

Écrit la liste. Un échec ne doit jamais interrompre le coordinateur : il est signalé.

### `public bool Exporter(string chemin)`

Écrit la liste dans un fichier à partager, par exemple pour les techniciens d'une même équipe.

### `public int Importer(string chemin)`

Fusionne une liste exportée.

### `public Technicien? TrouverParAffectation(string? affecte)`

Le technicien dont le matricule figure dans le champ « Affecté à » de la tâche.

### `public bool Ajouter(Technicien technicien)`

Ajoute un technicien. Retourne `false` sans nom, ou quand il figure déjà dans la liste.

### `public bool Modifier(string? affichageActuel, Technicien modifie)`

Remplace un technicien par sa version modifiée. Le nom peut changer — une faute à corriger — pourvu qu'il ne tombe pas sur un autre technicien de la liste.

### `public static bool CourrielValide(string? adresse)`

Une adresse électronique plausible : un arobase entouré de texte, sans espace.
