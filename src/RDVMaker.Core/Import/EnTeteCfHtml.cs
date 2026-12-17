namespace RDVMaker.Core.Import;

/// <summary>Contenu utile d'une capture HTML du presse-papiers, en-tête retiré.</summary>
/// <param name="Html">Le fragment sélectionné, ou la chaîne vide si rien n'est exploitable.</param>
/// <param name="AdresseSource">L'URL de la page d'origine, telle que le navigateur l'a déclarée.</param>
public sealed record ContenuCfHtml(string Html, string? AdresseSource)
{
    /// <summary>Vrai quand la capture ne contient aucun balisage exploitable.</summary>
    public bool EstVide => Html.Length == 0;
}

/// <summary>Retire l'en-tête que Windows place en tête du format <c>CF_HTML</c>.</summary>
public static class EnTeteCfHtml
{
    private const string DebutFragment = "<!--StartFragment-->";
    private const string FinFragment = "<!--EndFragment-->";
    private const string CleAdresseSource = "SourceURL:";

    /// <summary>Sépare l'en-tête du fragment.</summary>
    public static ContenuCfHtml Depouiller(string? brut)
    {
        if (string.IsNullOrWhiteSpace(brut))
        {
            return new ContenuCfHtml(string.Empty, null);
        }

        return new ContenuCfHtml(ExtraireFragment(brut), ExtraireAdresseSource(brut));
    }

    private static string ExtraireFragment(string brut)
    {
        var debut = brut.IndexOf(DebutFragment, StringComparison.OrdinalIgnoreCase);

        if (debut >= 0)
        {
            debut += DebutFragment.Length;
            var fin = brut.IndexOf(FinFragment, debut, StringComparison.OrdinalIgnoreCase);

            return fin >= 0 ? brut[debut..fin] : brut[debut..];
        }

        var premiereBalise = brut.IndexOf('<');

        return premiereBalise >= 0 ? brut[premiereBalise..] : string.Empty;
    }

    private static string? ExtraireAdresseSource(string brut)
    {
        var debut = brut.IndexOf(CleAdresseSource, StringComparison.OrdinalIgnoreCase);

        if (debut < 0)
        {
            return null;
        }

        debut += CleAdresseSource.Length;

        var fin = brut.IndexOfAny(['\r', '\n'], debut);
        var adresse = (fin >= 0 ? brut[debut..fin] : brut[debut..]).Trim();

        if (adresse.Length == 0 || adresse.Equals("about:blank", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return adresse;
    }

    /// <summary>Hôte de l'adresse source, en minuscules : « exemple.service-now.com ».</summary>
    public static string? Hote(string? adresseSource)
    {
        if (string.IsNullOrWhiteSpace(adresseSource))
        {
            return null;
        }

        return Uri.TryCreate(adresseSource, UriKind.Absolute, out var uri) && uri.Host.Length > 0
            ? uri.Host.ToLowerInvariant()
            : null;
    }
}
