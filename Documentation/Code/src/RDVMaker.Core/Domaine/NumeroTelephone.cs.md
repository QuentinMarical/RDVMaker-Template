# `src/RDVMaker.Core/Domaine/NumeroTelephone.cs`

## Rôle

- `public static class NumeroTelephone` — Met les numéros de téléphone au format le plus répandu du corpus : `06 12 34 56 78`.

## Membres documentés

### `public static string Normaliser(string? numero)`

Retourne le numéro par groupes de deux chiffres. Une saisie non reconnue est rendue intacte : mieux vaut un format inhabituel qu'un numéro mutilé.

### `private static string? RamenerAuFormatNational(string chiffres, string saisie)`

Convertit les écritures internationales en numéro national à dix chiffres, ou retourne `null` si la saisie n'est pas un numéro français reconnaissable.
