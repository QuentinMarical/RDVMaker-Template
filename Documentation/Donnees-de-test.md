# Données de test

Les tests n'emploient **aucune donnée réelle**, pas même anonymisée : toutes les fiches, tous les noms,
tous les sites et tous les numéros sont inventés.

- Instance : `exemple.service-now.com` (et `entite.exemple.service-now.com` pour la seconde).
- Comptes : « Société Exemple » et « Entité Exemple ».
- Numéros : `INC0000001`, `SCTASK0000201`, `EXINC0000001`…
- Personnes : `MARTIN Claire - A12345`, `LEROY Alex`, `DURAND Camille`.
- Sites : `/00 - REGION A/VILLE A/SITE A/`.

Une capture synthétique se construit dans le test lui-même (voir `ImportSyntheticTests`) : un en-tête
CF_HTML dont le `SourceURL` désigne l'hôte, puis un fragment HTML où chaque champ porte l'identifiant
que le catalogue attend (`sys_readonly.incident.number`, `sys_display.incident.caller_id`…) et chaque
variable de catalogue un bloc `variable_ni.VE…` contenant un libellé et un champ.

Si vous ajoutez un fichier HTML sous `tests/RDVMaker.Tests/Donnees/`, il est embarqué avec le nom
logique `RDVMaker.Tests.Donnees.<fichier>` ; ne l'obtenez jamais d'une vraie fiche.
