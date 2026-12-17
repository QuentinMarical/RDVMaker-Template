# `src/RDVMaker.Navigateur/PanneauNavigateur.cs`

## Rôle

- `internal enum DemandeNavigateur` — Ce que le navigateur est en train de faire pour le formulaire.
- `public sealed class CaptureNavigateurEventArgs(string capture, string? lecture) : EventArgs` — La fiche lue, prête à passer par le chemin d'import habituel.
- `public sealed partial class PanneauNavigateur : UserControl` — Navigateur embarqué, fixé à droite de la prise de rendez-vous : le coordinateur ouvre sa fiche ici, et l'import lit le document directement, sans passer par le presse-papiers.
- `internal static class CheminsApplicationNavigateur` — Emplacement de la session du navigateur embarqué.

## Membres documentés

### `Aucune,`

Navigation libre : rien n'est lu ni écrit tant que le coordinateur ne le demande pas.

### `Import,`

Lire la fiche dès qu'elle s'affiche, pour remplir le formulaire.

### `private bool _departVolontaire;`

L'application quitte elle-même la page : la question « Quitter le site ? » de la page n'a pas lieu d'être posée.

### `private (string? SysId, string? Numero)? _identiteTraitee;`

Dernière fiche lue, que les données soient encore là ou non : c'est elle qui empêche l'import automatique de rejouer la même fiche.

### `private const int TentativesLecture = 24;`

Nombre de lectures tentées avant de renoncer, et délai qui les sépare.

### `private readonly List<CoreWebView2Frame> _cadres = new();`

Cadres vivants de la page, tenus à jour par le moteur. C'est là que vit la fiche sur l'interface Next Experience, hors d'atteinte du JavaScript de la page.

### `private string? _adresseEnAttente;`

Adresse à ouvrir dès que le moteur est prêt, quand la demande est arrivée avant lui.

### `private bool _lectureEnCours;`

Une lecture est en cours.

### `public event EventHandler<CaptureNavigateurEventArgs>? CapturePrete;`

La fiche lue est prête : le formulaire peut l'importer par le chemin habituel.

### `public event EventHandler<(string Compte, string Hote)>? InstanceChoisie;`

Le coordinateur a choisi l'instance à ouvrir : compte et hôte.

### `public string? CompteAffiche`

Le compte de l'instance affichée, déduit de son hôte, ou `null` hors d'une instance connue.

### `public string? CaptureRetenue`

Le document de la dernière fiche lue, prêt à passer par le chemin d'import habituel, et `null` tant que rien n'a été importé pour la demande en cours.

### `public string? DerniereAdresse`

Adresse de la page affichée, pour rouvrir au même endroit.

### `public string? DerniereLecture`

Volume réellement lu, à joindre au rapport quand l'import ne reconnaît rien.

### `public async Task DemanderImport(string? adresse)`

Ouvre la fiche indiquée et l'importe dès qu'elle s'affiche.

- `adresse` : La fiche à ouvrir, ou `null` pour lire celle qui est déjà affichée.

### `private async Task Ouvrir(string? adresse)`

Navigue vers l'adresse, en démarrant le moteur au premier usage.

### `private void AfficherLaProgression(bool enCours)`

Montre ou retire la barre « Importation en cours ». Le texte d'état la précède et s'efface avec elle.

### `private Panel BarreAdresse()`

Barre d'adresse.

### `private async Task Naviguer(string? adresse)`

Va à l'adresse saisie, en la complétant si elle est écrite sans protocole.

### `private string ArgumentsAuthentification()`

Réglages passés au moteur du navigateur pour qu'il négocie l'authentification avec le compte Windows déjà ouvert, au lieu de réclamer des identifiants.

### `private string PremiereInstance()`

Accueil de la première instance connue, faute d'adresse mémorisée.

### `private async void Reevaluer()`

Décide, à chaque changement de page, s'il y a une fiche à importer.

### `private const string ScriptDocumentComplet = """`

Rend le document du haut et celui de chaque cadre accessible.

### `private async Task<string> LireTousLesDocuments()`

Réunit le document principal et celui de chaque cadre.

### `private async Task Importer()`

Lit la fiche affichée dès qu'elle est vraiment là, puis lance le compte à rebours.

### `private async Task<string> AttendreLaStabilite(string dom)`

Laisse la fiche finir de se charger après qu'elle a été reconnue.

### `private const string ScriptProfilUtilisateur = """`

Lit le département, le téléphone et le courriel de l'utilisateur de la fiche par l'API de la page, avec la session déjà ouverte. L'utilisateur est celui du premier champ de référence connu : bénéficiaire d'une demande, demandeur d'une demande ou appelant d'un incident.

### `private async Task<string> AjouterLeProfilUtilisateur(string dom)`

Ajoute à la capture la fiche de l'utilisateur, sous les identifiants qu'elle porterait si on l'ouvrait : le catalogue la lit comme n'importe quel champ de formulaire (`sys_user.department`, `sys_user.tel_contact`, `sys_user.email`).

### `private const string ScriptAffectation = """`

Lit l'agent désigné par le champ « Affecté à » de la fiche, par l'API de la page et avec la session déjà ouverte.

### `public async Task<AffectationLue?> LireLAffectation()`

L'agent actuellement choisi dans « Affecté à » de la fiche affichée, ou `null` quand la page n'a pas ce champ ou qu'il est vide.

### `private bool Reconnue(string dom)`

Un modèle du catalogue reconnaît-il ce document ?

### `private static string? Deserialiser(string? json)`

Le script rend du JSON : une chaîne entre guillemets, échappements compris.

## Notes

- Sur l'interface Next Experience, la fiche est dans un cadre enfermé dans une **racine d'ombre fermée** : seuls les cadres du moteur y donnent accès, jamais le JavaScript de la page.
- Les identifiants d'authentification ne sont jamais gérés par l'application : la session est celle de l'utilisateur, dans le profil WebView2 de l'application.
