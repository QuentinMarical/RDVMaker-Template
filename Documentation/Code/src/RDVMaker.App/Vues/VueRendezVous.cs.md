# `src/RDVMaker.App/Vues/VueRendezVous.cs`

## Rôle

- `public sealed class VueRendezVous : UserControl` — Le mode Rendez-vous : le bon à remplir à gauche, l'invitation telle qu'elle partira à droite.

## Membres documentés

### `public VueRendezVous(CatalogueTypes types, CatalogueComptes comptes, ReferentielSites sites, ModeleInvitation modele, ParametresUtilisateur parametres, ReferentielTechniciens techniciens, AliasServices alias)`

- `types` : Le catalogue des niveaux de traitement.
- `comptes` : Les comptes clients.
- `sites` : Les sites connus.
- `modele` : Le modèle de l'invitation.
- `parametres` : Les paramètres, pour le coordinateur.
- `techniciens` : Les techniciens, pour inviter celui qui interviendra.
- `alias` : Les alias de service, proposés pour le service de l'utilisateur et celui du contact.

### `protected override void OnLayout(LayoutEventArgs e)`

### `public event EventHandler? ImportDemande;`

Levé quand le technicien demande l'import de la fiche à côté du numéro.

### `public bool BasculerApercu()`

Montre ou masque l'aperçu de l'invitation ; masqué au démarrage pour laisser toute la largeur au bon.

Rend : `true` quand l'aperçu est effectivement affiché, `false` quand il est masqué ou que la fenêtre est trop étroite pour le recevoir.

### `public bool ApercuDemande`

Vrai quand l'utilisateur a demandé l'aperçu.

### `public event EventHandler? Modifie;`

Levé à chaque modification du bon.

### `public string? Ticket`

Le numéro de ticket saisi.

### `public string? Compte`

Le compte choisi.

### `public string Obligatoires`

Les participants obligatoires saisis.

### `public string Facultatifs`

Les participants facultatifs saisis.

### `public string CorpsDeLInvitation`

Le texte du corps de l'invitation tel que l'aperçu le montre, ou vide tant que le bon n'a pas de ticket.

### `public void FixerLesParticipants(string obligatoires, string facultatifs)`

Reporte dans le bon les participants relus avant l'envoi.

- `obligatoires` : Les participants obligatoires.
- `facultatifs` : Les participants facultatifs.

### `public void RafraichirTechniciens()`

Relit la liste des techniciens, que l'écran Listes a pu changer.

### `public void RafraichirServices()`

Relit les alias de service, que l'écran Listes a pu changer.

### `public event EventHandler? EnregistrerLeSiteDemande;`

Levé quand le technicien demande d'enregistrer le site du bon dans la liste des sites.

### `public event EventHandler? EnregistrerLeServiceDemande;`

Levé quand le technicien demande d'enregistrer le service du bon comme alias.

### `public event EventHandler<string>? Annonce;`

Levé pour une phrase à afficher dans la barre d'état.

### `public void FixerLeService(string service)`

Pose le service de l'utilisateur.

- `service` : Le service.

### `public string? Bloquant`

Le premier constat bloquant, ou `null` quand le bon peut partir.

### `public void ProposerLesNotes(IReadOnlyList<CommentaireFiche>? notes)`

Propose les notes de l'historique lues par l'import ; la prochaine écriture du bon les efface.

- `notes` : Les notes lues.

### `public Intervention Lire()`

Lit le bon dans une intervention.

### `public void Ecrire(Intervention intervention)`

Écrit une intervention dans le bon.

- `intervention` : L'intervention à afficher.

### `public void RafraichirSites()`

Relit la liste des sites, après qu'un import en a créé ou complété un.

### `public void Commencer()`

Remonte en haut du bon et place le curseur dans le numéro du ticket.

### `public void PlacerLeCurseur()`

Place le curseur dans le numéro du ticket, sans toucher au défilement.

### `public void Vider()`

Vide le bon.
