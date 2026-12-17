# `src/RDVMaker.Core/Referentiels/CatalogueComptes.cs`

## Rôle

- `public sealed class CompteClient` — Un compte (client, entité ou instance) et ce qui le distingue : couleur, préfixes de tickets, nom de l'identifiant des agents.
- `public sealed class CatalogueComptes` — Les comptes et leur couleur, servant à teinter l'interface.

## Membres documentés

### `public string Couleur`

Couleur de la charte, au format `#RRGGBB`.

### `public List<string> PrefixesTicket`

Préfixes des numéros de ticket du compte, sans tenir compte de la casse. Vide : le compte ne se déduit pas du ticket.

### `public string LibelleIdentifiant`

Comment le compte nomme l'identifiant d'un agent : « Matricule », « Login »...

### `public IReadOnlyList<CompteClient> Comptes`

Comptes disponibles, dans l'ordre du fichier.

### `public static CatalogueComptes ChargerEmbarque()`

Charge uniquement la liste embarquée, sans regarder le disque (utilisé par les tests).

### `public string? CouleurDe(string? compte)`

Couleur du compte, ou `null` si le compte est inconnu.

### `public string? CompteAuDemarrage(string? memorise)`

Retrouve un compte du référentiel d'après un nom lu ailleurs (journal, import), sans tenir compte de la casse.

Rend : Le nom tel qu'il figure dans le référentiel, et non tel qu'il a été mémorisé : `ComboBox.Items.IndexOf` compare par égalité stricte, si bien qu'un « société exemple » mémorisé ne retrouverait jamais l'entrée « Société Exemple ».

### `public string LibelleIdentifiantDe(string? compte)`

Libellé de l'identifiant d'un agent pour ce compte ; « Matricule » quand le compte est inconnu.

- `compte` : Le compte.

### `public string LibelleIdentite(string? compte)`

Libellé du champ d'identité : « Nom, prénom et Matricule ».

- `compte` : Le compte.

### `public IReadOnlyList<string> ComptesPossibles(string? ticket)`

Les comptes que ce numéro de ticket peut désigner, d'après leurs préfixes.

- `ticket` : Le numéro, éventuellement multiple : le premier compte.

### `public string? CompteDeduit(string? ticket, string? compteActuel)`

Le compte à appliquer d'après le ticket, ou `null` quand rien ne doit changer : ticket vide, préfixe inconnu, ambigu, ou compte déjà sélectionné.

- `ticket` : Saisie du champ ticket, éventuellement multiple.
- `compteActuel` : Le compte sélectionné dans le formulaire.

### `internal static List<CompteClient>? Deserialiser(string json)`

Interne plutôt que privée : le fichier étant documenté comme éditable à la main, c'est la robustesse de cette méthode face à un JSON malformé qui protège le démarrage.

## Notes

- Un compte est une entité pour laquelle on intervient. Il porte ses préfixes de ticket : le plus long préfixe qui correspond au numéro désigne le compte, et une égalité (ambiguïté) ne désigne personne.
