# RDVMaker — consignes de contribution

## Langue

Tout est en français : identifiants, commentaires, documentation XML, messages d'interface,
messages de commit. Les sujets de commit sont à l'infinitif et **sans accents** ; le code, lui,
porte ses accents (`GenererFiche`, `EcrireFormulaire`).

## Noms à ne pas changer

L'application s'appelle RDVMaker. Ne renommez ni `RDVMaker.sln`, ni `AssemblyName`, ni les
namespaces `RDVMaker.*`, ni les `LogicalName` `RDVMaker.Ressources.*`, ni l'extension `.rdvi` et son
ProgID, ni `%APPDATA%\RDVMaker` : y toucher romprait l'association de fichiers déjà enregistrée et la
relecture des données existantes des utilisateurs.

## Architecture

- `RDVMaker.Core` (`net10.0`) : tout le métier. **Aucune référence à WinForms.** C'est le seul projet
  que `RDVMaker.Tests` référence — une règle qui n'a de valeur que si on la tient.
- `RDVMaker.App` (`net10.0-windows`) : formulaire, P/Invoke, presse-papiers, `SendKeys`. Tout ce qui
  est propre à Windows vit ici, à une exception près :
- `RDVMaker.Navigateur` (`net10.0-windows`, bibliothèque) : le navigateur intégré (WebView2), `Echelle`
  et les contrôles dessinés qu'il emploie. Il ne référence que le Core et ne connaît pas `Theme` : ses
  couleurs sont dans `ThemeNavigateur`, que l'interface qui l'accueille renseigne.
- Pas de MVVM, pas d'injection de dépendances, pas de conteneur, pas d'interfaces décoratives. Les
  services sont des classes scellées instanciées à la main.
- Testabilité : propriétés `internal Func<>` / `Action<>` injectables portant leur valeur réelle par
  défaut — voir `OutlookInteropService.Patienter` — avec `InternalsVisibleTo` vers `RDVMaker.Tests`.
  Aucun cadriciel de simulacre.

## Règles non négociables

- `TreatWarningsAsErrors=true` dans tous les projets. Un avertissement fait échouer la CI.
- Publication mono-fichier : **jamais** de `CopyToOutputDirectory`. Toute ressource est un
  `EmbeddedResource` avec un `LogicalName` explicite, surchargeable par un fichier externe via
  `ChargeurRessource.Lire`.
- `Assembly.Location` rend la chaîne vide en mono-fichier : passer par `AppContext.BaseDirectory`,
  c'est-à-dire par `CheminsApplication`.
- Tout fichier lu depuis le disque est documenté comme éditable à la main. Sa désérialisation doit
  donc survivre à un JSON malformé, à une liste nulle et à une entrée nulle, se replier sur la
  ressource embarquée et le dire par `ChargeurRessource.Avertir`. Jamais d'exception qui remonte.
- Jamais de `catch (Exception)` nu : toujours `when (ex is X or Y)`. La dégradation est gracieuse et
  se signale dans la barre d'état.

## L'import ServiceNow

Trois sources — navigateur intégré, capture d'un navigateur, presse-papiers — et **un seul**
analyseur. Chacune produit un document HTML habillé d'un en-tête de capture, puis le chemin est
commun : `EnTeteCfHtml` → `DocumentHtml` → `CatalogueExtraction` → `MoteurExtraction` →
`ProjecteurIntervention` → `FusionImport`. Une source de plus n'est jamais un extracteur de plus.

Trois niveaux par cible, essayés dans cet ordre : identifiant technique du champ, libellé apparié dans
son bloc de variable, repli par comptage de lignes. **Le niveau qui a répondu est consigné** — un champ
tombé au repli annonce qu'un sélecteur a cessé de répondre, et c'est le seul garde-fou contre un
extracteur qui se met à remplir de travers en silence.

Les sélecteurs vivent dans `Import/Data/extraction-servicenow.json`, indexés par instance : deux
instances ne nomment pas leurs champs pareil. Le fichier est surchargeable à côté de l'exécutable.

Pièges connus :

- le navigateur **n'exporte pas les champs cachés** quand on copie, alors qu'ils sont là quand on lit
  le DOM ;
- sur l'interface Next Experience, la fiche est dans un cadre enfermé dans une **racine d'ombre
  fermée** : seuls les cadres du moteur y donnent accès, jamais le JavaScript de la page ;
- une variable de type référence porte **trois** valeurs — le `sys_id`, le nom de la table visée, et
  le libellé lisible ; c'est le dernier qu'il faut ;
- les recombinaisons s'appliquent **deux fois**, avant et après le repli. Une opération qui construit
  ne doit donc jamais effacer sa cible lorsqu'elle ne trouve rien.

Le rapport d'import énumère ce que la fiche porte et que le catalogue ignore : c'est l'outil de mise
au point.

## Commentaires

Le source ne garde que des résumés XML courts (`<summary>` d'une phrase, `<param>`, `<returns>`), pour
IntelliSense, et aucun commentaire `//`. Les raisons, les pièges et les essais abandonnés sont dans
`Documentation/Code/`, un fichier Markdown par fichier source. Écrire la raison d'une ligne là-bas, pas
dans le `.cs`.

## Documentation

Tout le Markdown de documentation est dans `Documentation/` (seuls `README.md`, `CLAUDE.md` et
`AGENTS.md` restent à la racine). **Avant de modifier une fonction, lire la page de son fichier** :
`src/X/Y/Z.cs` → `Documentation/Code/src/X/Y/Z.cs.md` (index : `Documentation/Code/INDEX.md`). Après
une modification, mettre cette page à jour dans le même commit.

## Données personnelles

Aucune donnée réelle n'entre dans le dépôt : ni capture ServiceNow brute, ni `journal.json`,
`sites.json`, `settings.json` ou fiche `.rdvi`. Les fiches ServiceNow portent des noms d'agents, des
matricules, des téléphones et des courriels. Les jeux de test sont **inventés** (voir
`Documentation/Donnees-de-test.md`) et respectent la structure d'une vraie fiche au caractère près :
le repli texte de l'import compte les lignes.

## Vérification avant commit

    dotnet build --configuration Release
    dotnet test --configuration Release
