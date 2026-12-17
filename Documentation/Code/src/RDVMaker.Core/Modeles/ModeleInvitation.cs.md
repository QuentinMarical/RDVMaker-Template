# `src/RDVMaker.Core/Modeles/ModeleInvitation.cs`

## Rôle

- `public sealed class ModeleInvitation` — Modèle unique d'invitation, valable pour tous les comptes.

## Membres documentés

### `public const string IdentifiantImageSignature = "rdvmaker-signature";`

Identifiant de l'image de signature dans le corps HTML. Outlook le résout vers la pièce jointe correspondante ; les autres clients reçoivent l'image en clair.

### `public static ModeleInvitation Charger()`

Charge les gabarits : un fichier posé dans `&lt;dossier de l'exe&gt;\Modeles\` remplace la version embarquée, ce qui permet d'adapter la mise en forme sans recompiler.

### `public static ModeleInvitation ChargerEmbarque()`

Charge uniquement les gabarits embarqués, sans regarder le disque (utilisé par les tests).

### `public string GenererObjet(Intervention intervention)`

Objet de l'invitation : « SITE | TYPE | TICKET », séparateurs orphelins retirés.

### `public string GenererLieu(Intervention intervention)`

Champ « Lieu » de l'élément Outlook : site puis localisation dans le bâtiment.

### `public string GenererFiche(Intervention intervention)`

Fiche imprimable, destinée au technicien qui se déplace sans accès à sa messagerie.

### `public string GenererCorpsHtml(`

- `avecImage` : Faux pour omettre l'image de signature du corps.

### `public static string? SiteAbrege(string? site)`

Le site pour l'objet : la commune d'un chemin de localisation (« /FR/VILLE-EXEMPLE/SITE A/ »), sinon le nom tel quel.

- `site` : Le site du bon.

### `private static string? TexteCommentaires(Intervention i)`

Les entrées retenues, de la plus ancienne à la plus récente : l'historique ServiceNow s'affiche en ordre inverse, et une consigne lue à l'envers se contredit.

### `private static void AjouterCodesBarres(ContexteTemplate contexte, Intervention i)`

Ajoute les codes-barres de la fiche imprimée : numéro de demande, matricule de l'utilisateur, étiquettes de l'ancien et du nouveau matériel.

### `private static string? NomSansMatricule(Personne personne)`

L'identité sans son matricule — « DUPONT Camille - AB1234 » donne « DUPONT Camille » : le coupon rappelle le nom, le code porte le matricule.

### `private static HtmlBrut? LienSiteWeb(string? siteWeb)`

Le site web est affiché en toutes lettres, et rendu cliquable.

### `internal static string NettoyerSeparateurs(string ligne, char separateur)`

Supprime les segments vides d'une ligne à séparateurs, pour éviter les objets du genre « | INT03 | » quand le site n'est pas renseigné.
