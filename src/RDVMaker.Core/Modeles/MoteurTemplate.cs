using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace RDVMaker.Core.Modeles;

/// <summary>
/// Moteur de gabarit minimal, sans dépendance externe (contrainte de publication mono-fichier).
/// </summary>
public static class MoteurTemplate
{
    private static readonly Regex RegexPlaceholder = new(
        @"\{\{(?<cle>[A-Za-z0-9_]+)(?::(?<format>[^}]*))?\}\}",
        RegexOptions.Compiled);

    private static readonly Regex RegexBloc = new(
        @"[ \t]*\{\{#(?<nom>[A-Za-z0-9_]+)\}\}[ \t]*\r?\n?(?<contenu>.*?)[ \t]*\{\{/\k<nom>\}\}[ \t]*\r?\n?",
        RegexOptions.Compiled | RegexOptions.Singleline);

    private static readonly Regex RegexLignesVides = new(@"(\r?\n){3,}", RegexOptions.Compiled);

    /// <summary>Applique le contexte au gabarit et renvoie le texte final, nettoyé.</summary>
    /// <param name="gabarit">Contenu du gabarit.</param>
    /// <param name="contexte">Valeurs et blocs actifs.</param>
    /// <param name="echapperHtml">Vrai pour un gabarit HTML : les valeurs sont encodées.</param>
    public static string Rendre(string gabarit, ContexteTemplate contexte, bool echapperHtml = false)
    {
        ArgumentNullException.ThrowIfNull(gabarit);
        ArgumentNullException.ThrowIfNull(contexte);

        var sansBlocs = ResoudreBlocs(gabarit, contexte);
        var substitue = SubstituerLignes(sansBlocs, contexte, echapperHtml);
        return Nettoyer(substitue);
    }

    private static string ResoudreBlocs(string gabarit, ContexteTemplate contexte)
    {
        string precedent;
        var courant = gabarit;

        do
        {
            precedent = courant;
            courant = RegexBloc.Replace(precedent, m =>
                contexte.BlocEstActif(m.Groups["nom"].Value)
                    ? m.Groups["contenu"].Value
                    : string.Empty);
        }
        while (!ReferenceEquals(precedent, courant) && precedent != courant);

        return courant;
    }

    private static string SubstituerLignes(string gabarit, ContexteTemplate contexte, bool echapperHtml)
    {
        var lignes = gabarit.Replace("\r\n", "\n").Split('\n');
        var resultat = new StringBuilder();

        foreach (var ligne in lignes)
        {
            var placeholders = 0;
            var resolus = 0;

            var rendu = RegexPlaceholder.Replace(ligne, m =>
            {
                placeholders++;
                var format = m.Groups["format"].Success ? m.Groups["format"].Value : null;
                var valeur = contexte.Resoudre(m.Groups["cle"].Value, format, out var estHtmlBrut);

                if (string.IsNullOrEmpty(valeur))
                {
                    return string.Empty;
                }

                resolus++;
                return echapperHtml && !estHtmlBrut ? EncoderHtml(valeur) : valeur;
            });

            if (placeholders > 0 && resolus == 0)
            {
                continue;
            }

            resultat.Append(rendu.TrimEnd()).Append('\n');
        }

        return resultat.ToString();
    }

    /// <summary>Encode le texte pour HTML en préservant les retours à la ligne saisis par l'utilisateur.</summary>
    private static string EncoderHtml(string valeur) =>
        WebUtility.HtmlEncode(valeur).Replace("\n", "<br />");

    private static string Nettoyer(string texte)
    {
        var normalise = RegexLignesVides.Replace(texte, "\n\n");
        return normalise.Trim('\n', ' ', '\t');
    }
}
