using System.Globalization;
using System.Net;
using System.Text;
using ZXing.OneD;

namespace RDVMaker.Core.Modeles;

/// <summary>Générateur de codes-barres Code 128 rendus en SVG inline.</summary>
public static class CodeBarres
{
    /// <summary>
    /// Largeur du module le plus fin, en millimètres : 0,42 mm tombe sur 5 points d'une imprimante à 300 ppp et 10 à 600 ppp, là où 0,30 mm
    /// (3,5 points) laissait chaque barre sortir de 3 ou de 4 points selon sa position, et la douchette lire de travers.
    /// </summary>
    public const double LargeurModuleMm = 0.42;

    /// <summary>Hauteur des barres, en millimètres.</summary>
    public const double HauteurMm = 5.0;

    /// <summary>Marge silencieuse, en modules, de part et d'autre du code.</summary>
    public const int MargeSilencieuseModules = 10;

    /// <summary>Largeur au-delà de laquelle le code ne tient plus sur la feuille (A4, marges de 14 mm et marge de sécurité à droite) : il n'est pas tracé.</summary>
    public const double LargeurMaxMm = 160;

    /// <summary>
    /// Code-barres de <paramref name="valeur"/>, prêt à être inséré dans la fiche, ou <c>null</c>
    /// si la valeur est vide ou ne peut pas être encodée.
    /// </summary>
    /// <param name="valeur">Contenu à encoder ; seuls les caractères ASCII imprimables le sont.</param>
    /// <param name="description">Texte lu par les lecteurs d'écran, à défaut la valeur elle-même.</param>
    public static HtmlBrut? Svg(string? valeur, string? description = null)
    {
        var contenu = valeur?.Trim() ?? string.Empty;

        if (contenu.Length == 0 || !EstEncodable(contenu))
        {
            return null;
        }

        int[] modules;

        try
        {
            modules = Modules(contenu);
        }
        catch (ArgumentException)
        {
            return null;
        }

        var largeurTotale = (modules.Sum() + (2 * MargeSilencieuseModules)) * LargeurModuleMm;

        if (largeurTotale > LargeurMaxMm)
        {
            return null;
        }

        var svg = new StringBuilder();

        svg.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" class=\"cb\" role=\"img\"")
           .Append(" aria-label=\"").Append(WebUtility.HtmlEncode(description ?? contenu)).Append('"')
           .Append(" width=\"").Append(Nombre(largeurTotale)).Append("mm\"")
           .Append(" height=\"").Append(Nombre(HauteurMm)).Append("mm\"")
           .Append(" viewBox=\"0 0 ").Append(Nombre(largeurTotale)).Append(' ')
           .Append(Nombre(HauteurMm)).Append("\" preserveAspectRatio=\"xMidYMid meet\">");

        svg.Append("<rect width=\"").Append(Nombre(largeurTotale)).Append("\" height=\"")
           .Append(Nombre(HauteurMm)).Append("\" fill=\"#ffffff\"/>");

        var x = MargeSilencieuseModules * LargeurModuleMm;
        var indice = 0;

        while (indice < modules.Length)
        {
            var largeur = modules[indice];

            if (indice % 2 == 0)
            {
                svg.Append("<rect x=\"").Append(Nombre(x)).Append("\" y=\"0\" width=\"")
                   .Append(Nombre(largeur * LargeurModuleMm)).Append("\" height=\"")
                   .Append(Nombre(HauteurMm)).Append("\" fill=\"#000000\"/>");
            }

            x += largeur * LargeurModuleMm;
            indice++;
        }

        svg.Append("</svg>");

        return new HtmlBrut(svg.ToString());
    }

    /// <summary>Vrai si tous les caractères sont de l'ASCII imprimable (32 à 126).</summary>
    public static bool EstEncodable(string? valeur) =>
        !string.IsNullOrWhiteSpace(valeur) && valeur.Trim().All(c => c >= ' ' && c <= '~');

    /// <summary>
    /// Suite des largeurs, en modules, en partant d'une barre : les modules noirs et blancs que ZXing produit, regroupés par plages de même couleur.
    /// </summary>
    private static int[] Modules(string contenu)
    {
        var bits = new Code128Writer().encode(contenu);
        var largeurs = new List<int>();
        var courant = true;
        var longueur = 0;

        foreach (var noir in bits)
        {
            if (noir == courant)
            {
                longueur++;
                continue;
            }

            largeurs.Add(longueur);
            courant = noir;
            longueur = 1;
        }

        largeurs.Add(longueur);

        return [.. largeurs];
    }

    /// <summary>
    /// Nombre écrit avec un point décimal quelle que soit la culture du poste : « 0,3 » dans un
    /// attribut SVG couperait la barre en deux valeurs et le code deviendrait illisible.
    /// </summary>
    private static string Nombre(double valeur) =>
        Math.Round(valeur, 3).ToString(CultureInfo.InvariantCulture);
}
