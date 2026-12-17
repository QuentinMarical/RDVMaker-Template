# `src/RDVMaker.Core/Import/ProjecteurIntervention.cs`

## Rôle

- `public sealed class ProjecteurIntervention` — Verse les valeurs relevées dans une intervention.

## Membres documentés

### `private const string SeparateurServiceNow = "|";`

Séparateur d'identité de ServiceNow.

### `private void AppliquerCompte(Intervention intervention, string? compteInstance, RapportImport rapport)`

Le préfixe du ticket a le dernier mot sur le compte annoncé par l'instance.

### `private void AppliquerType(Intervention intervention, string? uo, RapportImport rapport)`

Le niveau de traitement passe par le catalogue, qui a le dernier mot sur le libellé et la durée.

### `private static void AppliquerDate(Intervention intervention, string? date, RapportImport rapport)`

Une date illisible laisse celle du formulaire — demain 9 h — et se signale.

### `private static void AppliquerPersonnes(`

Répartit identités et téléphones entre l'utilisateur du poste et le contact.

### `private static bool MemePersonne(string? premiere, string? seconde)`

Deux identités désignent-elles la même personne ?

### `private static string? Identite(string? valeur)`

Ramène le séparateur de ServiceNow à celui des fiches, et écarte les comptes de service.

### `private static bool EstCompteDeService(string identite)`

Un compte de service se reconnaît à son identifiant : un agent porte un matricule court et sans blanc soulignement — « AB1234 », « C56789 » —, une automatisation un nom de service — « sys_request_dotation », « genesys.user ».

### `private static void AppliquerCorrespondant(Intervention intervention, RapportImport rapport)`

Le correspondant que la description désigne remplace un contact vide : la fiche est ouverte par un agent du support, et la personne à joindre sur le site visé n'est ni lui ni le bénéficiaire.

### `private static void SignalerLesInutilises(ChampsExtraits champs, RapportImport rapport)`

Ce qui a été relevé sans avoir où aller.

## Notes

- Dernière étape de la chaîne `EnTeteCfHtml` → `DocumentHtml` → `CatalogueExtraction` → `MoteurExtraction` → `ProjecteurIntervention` → `FusionImport`. Une source de plus n'est jamais un extracteur de plus.
