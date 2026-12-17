# `src/RDVMaker.Core/Export/OutlookInteropService.cs`

## Rôle

- `public sealed class OutlookInteropService` — Ouvre une convocation pré-remplie dans Outlook classique.

## Membres documentés

### `private static dynamic CreerDansCalendrierDedie(dynamic application)`

Crée le rendez-vous dans le calendrier « RDVMaker », rangé sous le calendrier de l'envoyeur. Ce calendrier se masque en décochant sa case, sans toucher au calendrier principal. Le rendez-vous reste une réunion : les invités reçoivent la vraie invitation.

- `application` : L'instance Outlook.

### `private const int WdCollapseEnd = 0;`

wdCollapseEnd : réduit une plage Word à son point final.

### `public int RappelMinutes`

Minutes de rappel avant le début du rendez-vous.

### `internal static readonly string[] ProgIdsOutlook`

Identifiants sous lesquels Outlook classique peut se présenter, du plus général au plus ancien.

### `internal Func<Type?> ResolveurOutlook`

Comment le service trouve Outlook.

### `internal Func<Type, object?> ActivateurCom`

Comment le service obtient l'objet `Application`.

### `internal Func<Type?, string?> LocalisateurOutlook`

Où trouver `OUTLOOK.EXE`, et comment le démarrer.

### `public Action<string>? Progression`

Prévient l'appelant de ce qui prend du temps : le démarrage d'Outlook dure plusieurs secondes, pendant lesquelles un bouton qui ne répond pas passe pour un blocage.

### `public int TentativesApresDemarrage`

Nombre de tentatives d'attachement après le démarrage d'Outlook.

### `public TimeSpan DelaiEntreTentatives`

Délai entre deux tentatives. Six fois trois secondes couvrent un démarrage lent.

### `public TimeSpan AttenteDemarrage`

Temps laissé à Outlook pour ouvrir sa fenêtre avant la première tentative.

### `public static bool OutlookDisponible`

Vrai si un Outlook pilotable par COM est présent sur le poste.

### `internal static Type? TypeOutlook()`

Premier ProgID Outlook qui se résout, ou `null` si aucun.

### `public void OuvrirInvitation(Intervention intervention, bool dansCalendrierDedie = false)`

Crée la convocation et l'affiche dans Outlook.

### `private dynamic ObtenirApplication(Type typeApplication)`

Obtient l'objet `Application` d'Outlook, en le démarrant s'il ne tourne pas.

### `private static void AppliquerCorpsHtml(`

Remplace le corps texte du rendez-vous par sa version mise en forme.

### `private static void JoindreFiche(dynamic rendezVous, Intervention intervention)`

Joint la fiche `.rdvi` de l'intervention à la convocation.

### `private static void AjouterImageSignature(dynamic rendezVous, string? chemin)`

Place l'image de signature à la fin du corps du rendez-vous.

### `private static void LibererComObject(object? comObject)`

Relâche une référence COM.

## Notes

- Outlook classique se pilote par COM ; le nouvel Outlook n'a pas d'interface COM et s'ouvre par un lien (`NouvelOutlookService`). Si Outlook classique est fermé, on le démarre plutôt que de le contourner (`DemarrageOutlook`).
- Les temporisations passent par une propriété `internal Func<>` (`Patienter`) pour que les tests n'attendent pas réellement.
