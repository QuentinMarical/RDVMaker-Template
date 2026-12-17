# RDVMaker

RDVMaker prépare les invitations de rendez-vous d'intervention à partir d'une fiche ServiceNow : le
technicien importe la fiche (ou remplit le bon à la main), relit l'invitation telle qu'elle partira,
puis l'ouvre dans Outlook. Ce dépôt est un **gabarit vierge** : il ne contient aucune instance
ServiceNow, aucun client et aucune donnée réelle. À vous de brancher la vôtre.

Application Windows (WinForms, .NET 10), publiée en un seul fichier `RDVMaker.exe`.

## Ce qu'elle fait

- **Le bon de rendez-vous** : ticket, compte, niveau de traitement, date et durée, lieu, utilisateur,
  contact, matériel, invités. L'aperçu de l'invitation suit chaque saisie.
- **Les sorties** : invitation dans Outlook classique (COM) ou dans le nouvel Outlook (lien), fichier
  `.ics`, fiche imprimable, fiche `.rdvi` (le bon enregistré, rouvrable par double-clic), brouillon
  repris après une interruption.
- **Le navigateur intégré** (WebView2) : on s'y connecte à ServiceNow avec sa propre session, et la
  fiche ouverte s'importe en un clic.
- **L'import ServiceNow générique** : trois sources (navigateur intégré, capture d'un navigateur,
  presse-papiers), **un seul** analyseur, des sélecteurs décrits en JSON, par instance.
- **Les listes** : sites, techniciens, alias de service. **Le journal** des invitations générées.
  **Les réglages** : coordonnées du coordinateur qui signe, calendrier Outlook dédié, apparence.

## Démarrage

```powershell
dotnet build --configuration Release
dotnet test --configuration Release
dotnet publish src/RDVMaker.App -c Release -o publish
```

L'exécutable est `publish\RDVMaker.exe`. Il demande le runtime WebView2 d'Edge (présent sur Windows
11 et sur la plupart des Windows 10 à jour). Outlook est facultatif : sans Outlook classique,
l'invitation s'ouvre dans le nouvel Outlook.

## Brancher votre instance ServiceNow

Rien n'est à recompiler : chaque fichier ci-dessous existe en version embarquée (exemple fictif) et
peut être remplacé par un fichier du même nom posé dans le dossier de l'exécutable. Un fichier illisible
est ignoré au profit de la version embarquée, et l'avertissement apparaît dans **Outils ▸ Diagnostic**.

| Pour… | Fichier à placer à côté de `RDVMaker.exe` | Exemple embarqué |
|---|---|---|
| décrire les champs de vos fiches | `Referentiels\extraction-servicenow.json` | `src/RDVMaker.Core/Import/Data/` |
| déclarer vos clients et leurs préfixes de ticket | `Referentiels\comptes.json` | `src/RDVMaker.Core/Referentiels/Data/` |
| lister vos niveaux de traitement | `Referentiels\types-intervention.json` | idem |
| proposer des alias de service | `Referentiels\alias-services.json` | idem |
| changer l'objet et le corps de l'invitation | `Modeles\objet.txt`, `corps.txt`, `corps.html`, `fiche.html` | `src/RDVMaker.Core/Modeles/Templates/` |

Le détail, pas à pas, est dans [Documentation/Brancher-son-instance.md](Documentation/Brancher-son-instance.md).
En bref :

1. **Instance et sélecteurs** — dans `extraction-servicenow.json`, remplacez `exemple.service-now.com`
   par l'hôte de votre instance et nommez les champs de vos formulaires. Le rapport d'import
   (**Outils ▸ Détail du dernier import**) énumère ce que la fiche porte et que le catalogue ignore :
   c'est l'outil de mise au point.
2. **Clients** — dans `comptes.json`, un compte par entité pour laquelle vous intervenez, avec sa
   couleur et les préfixes de ses numéros de ticket (qui sélectionnent le compte tout seuls). Le nom
   du compte est la clé qui relie les trois fichiers.
3. **Niveaux de traitement** — dans `types-intervention.json`, par compte : code court, libellé,
   durée proposée. Le code figure dans l'objet de l'invitation.
4. **Modèles d'invitation** — **Outils ▸ Exporter le modèle d'invitation** écrit les gabarits dans
   `Modeles\` ; modifiez-les puis relancez.
5. **Comptes de connexion** — l'application ne gère aucun mot de passe elle-même : on se connecte à ServiceNow
   dans le navigateur intégré, dont le profil est propre à l'application. Pour l'authentification
   Windows intégrée, renseignez `AuthentificationWindowsExplicite` et `DomainesAuthentificationWindows`
   dans `settings.json`.
6. **Sites et techniciens** — l'écran **Listes** les crée ; ils s'exportent et s'importent en JSON pour
   être partagés entre postes.

## Organisation du dépôt

| Projet | Rôle |
|---|---|
| `src/RDVMaker.Core` | Tout le métier (`net10.0`). Aucune référence à WinForms. |
| `src/RDVMaker.Navigateur` | Le navigateur intégré (WebView2) et les contrôles qu'il emploie. |
| `src/RDVMaker.App` | La fenêtre, le P/Invoke, le presse-papiers. Tout ce qui est propre à Windows. |
| `tests/RDVMaker.Tests` | Les tests, qui ne référencent que le Core. |
| `Documentation/` | Une page par fichier source (`Documentation/Code/`) et les guides. |

Les règles de contribution sont dans [CLAUDE.md](CLAUDE.md) (identique à [AGENTS.md](AGENTS.md)).

## Licence

[MIT](LICENSE). Les composants tiers (ZXing.Net, WebView2, .NET) et leurs licences sont dans
[docs/LICENCES-TIERCES.txt](docs/LICENCES-TIERCES.txt).
