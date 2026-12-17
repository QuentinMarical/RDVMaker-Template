using System.Globalization;
using System.Text;

namespace RDVMaker.Core.Import;

/// <summary>Mises à plat appliquées avant toute comparaison de libellé.</summary>
public static class NormalisationTexte
{
    /// <summary>Espace de largeur nulle.</summary>
    private const char EspaceLargeurNulle = '\u200B';

    /// <summary>
    /// Ramène tous les blancs à l'espace ordinaire, réduit les suites d'espaces à une seule et
    /// retire celles des extrémités.
    /// </summary>
    public static string EspacesUnifies(string? texte)
    {
        if (string.IsNullOrEmpty(texte))
        {
            return string.Empty;
        }

        var resultat = new StringBuilder(texte.Length);
        var espaceEnAttente = false;

        foreach (var caractere in texte)
        {
            if (caractere == EspaceLargeurNulle)
            {
                continue;
            }

            if (char.IsWhiteSpace(caractere))
            {
                espaceEnAttente = resultat.Length > 0;
                continue;
            }

            if (espaceEnAttente)
            {
                resultat.Append(' ');
                espaceEnAttente = false;
            }

            resultat.Append(caractere);
        }

        return resultat.ToString();
    }

    /// <summary>Nettoie une valeur destinée au formulaire, en préservant ses retours à la ligne.</summary>
    public static string ValeurLisible(string? texte)
    {
        if (string.IsNullOrEmpty(texte))
        {
            return string.Empty;
        }

        var lignes = texte
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .Split('\n')
            .Select(EspacesUnifies);

        return string.Join(Environment.NewLine, lignes).Trim();
    }

    /// <summary>
    /// Forme de comparaison d'un libellé : espaces unifiés, sans diacritiques, en minuscules.
    /// </summary>
    public static string FormeDeComparaison(string? texte)
    {
        var unifie = EspacesUnifies(texte);

        if (unifie.Length == 0)
        {
            return string.Empty;
        }

        var decompose = unifie.Normalize(NormalizationForm.FormD);
        var resultat = new StringBuilder(decompose.Length);

        foreach (var caractere in decompose)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caractere) != UnicodeCategory.NonSpacingMark)
            {
                resultat.Append(caractere);
            }
        }

        return resultat
            .ToString()
            .Normalize(NormalizationForm.FormC)
            .ToLowerInvariant();
    }
}
