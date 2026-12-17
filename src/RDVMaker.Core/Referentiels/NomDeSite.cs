using System.Globalization;
using System.Text.RegularExpressions;
using RDVMaker.Core.Import;

namespace RDVMaker.Core.Referentiels;

/// <summary>Propose un nom de site à partir d'une adresse, quand la fiche n'en nomme aucun.</summary>
public static class NomDeSite
{
    private static readonly HashSet<string> MotsDeVoie = new(StringComparer.Ordinal)
    {
        "rue", "r", "avenue", "av", "ave", "boulevard", "bd", "bld", "boul", "chemin", "ch", "route", "rte",
        "place", "pl", "allee", "all", "impasse", "imp", "quai", "cours", "square", "sq", "passage",
        "cite", "zone", "za", "zi", "zac", "lotissement", "lot", "residence", "res", "parc", "esplanade",
        "de", "du", "des", "la", "le", "les", "l", "d", "et", "au", "aux", "en", "sur", "sous",
    };

    /// <param name="adresse">L'adresse retenue, avec au moins la ville.</param>
    /// <param name="nomsExistants">Les noms de sites déjà enregistrés.</param>
    /// <returns>Un nom inédit, ou <c>null</c> quand l'adresse ne porte pas de ville.</returns>
    public static string? Proposer(AdresseDecrite adresse, IEnumerable<string> nomsExistants)
    {
        ArgumentNullException.ThrowIfNull(adresse);
        ArgumentNullException.ThrowIfNull(nomsExistants);

        if (string.IsNullOrWhiteSpace(adresse.Ville))
        {
            return null;
        }

        var existants = nomsExistants.ToList();
        var cleVille = NormalisationTexte.FormeDeComparaison(adresse.Ville);
        var ville = EcritureDejaConnue(adresse.Ville, cleVille, existants) ?? Capitaliser(adresse.Ville);

        var memeVille = existants.Any(n =>
            NormalisationTexte.FormeDeComparaison(n).Contains(cleVille, StringComparison.Ordinal));

        var candidat = ville;

        if (memeVille && MotDeLaRue(adresse.Rue) is { } mot)
        {
            candidat = $"{ville} - {mot}";
        }

        var final = candidat;

        for (var i = 2; existants.Any(n => string.Equals(n, final, StringComparison.OrdinalIgnoreCase)); i++)
        {
            final = $"{candidat} {i}";
        }

        return final;
    }

    /// <summary>Le site déjà enregistré dans cette ville, quand il n'y a pas d'ambiguïté.</summary>
    /// <param name="adressesFiche">Les adresses candidates de la fiche, mises bout à bout.</param>
    public static SiteConnu? SiteDeLaVille(string? ville, string? adressesFiche, IEnumerable<SiteConnu> sites)
    {
        ArgumentNullException.ThrowIfNull(sites);

        if (string.IsNullOrWhiteSpace(ville))
        {
            return null;
        }

        var cleVille = NormalisationTexte.FormeDeComparaison(ville);

        var memeVille = sites
            .Where(s => NormalisationTexte.FormeDeComparaison(s.Nom).Contains(cleVille, StringComparison.Ordinal))
            .ToList();

        if (memeVille.Count <= 1)
        {
            return memeVille.FirstOrDefault();
        }

        if (string.IsNullOrWhiteSpace(adressesFiche))
        {
            return null;
        }

        var texte = NormalisationTexte.FormeDeComparaison(adressesFiche);

        var parNom = memeVille
            .Where(s => RepereDuNom(s.Nom, cleVille).Any(m => texte.Contains(m, StringComparison.Ordinal)))
            .ToList();

        if (parNom.Count == 1)
        {
            return parNom[0];
        }

        var exacts = memeVille
            .Where(s => NormalisationTexte.FormeDeComparaison(s.Nom) == cleVille)
            .ToList();

        return parNom.Count == 0 && exacts.Count == 1 ? exacts[0] : null;
    }

    /// <summary>
    /// Le site enregistré que la description cite, quand la fiche n'a aucun champ de lieu : «
    /// installation… sur le site de Bernay au 1er étage ».
    /// </summary>
    public static SiteConnu? SiteCiteDansLeTexte(string? texte, IEnumerable<SiteConnu> sites)
    {
        ArgumentNullException.ThrowIfNull(sites);

        var cle = NormalisationTexte.FormeDeComparaison(texte);

        if (cle.Length == 0)
        {
            return null;
        }

        var cites = sites
            .Where(s => s.Nom.Trim().Length >= 4)
            .Where(s => Regex.IsMatch(
                cle,
                @"\bsite\s+(?:de\s+|du\s+|d\W+)?" + Regex.Escape(NormalisationTexte.FormeDeComparaison(s.Nom)) + @"(?!\w)"))
            .ToList();

        return cites.Count == 1 ? cites[0] : null;
    }

    /// <summary>Les mots d'un nom de site qui ne sont ni la ville ni un mot de voie.</summary>
    private static IEnumerable<string> RepereDuNom(string nom, string cleVille) =>
        nom.Split(new[] { ' ', '\'', '’', '-', ',', '.', '/' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(NormalisationTexte.FormeDeComparaison)
            .Where(m => m.Length > 2
                        && !cleVille.Contains(m, StringComparison.Ordinal)
                        && !MotsDeVoie.Contains(m.ToLowerInvariant()));

    /// <summary>
    /// La ville d'un chemin de localisation : « /FR/VILLE-EXEMPLE/SITE A/ » donne
    /// « VILLE-EXEMPLE ».
    /// </summary>
    public static string? VilleDuChemin(string? site)
    {
        if (string.IsNullOrWhiteSpace(site) || !site.TrimStart().StartsWith('/'))
        {
            return null;
        }

        var segments = site.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return segments.Length >= 2 ? segments[1] : null;
    }

    /// <summary>
    /// La ville telle qu'un site enregistré l'écrit — « Évreux » avec son accent —, quand la fiche la donne en capitales sans accent
    /// (« EVREUX », comme un chemin de localisation la range).
    /// </summary>
    private static string? EcritureDejaConnue(string ville, string cleVille, IReadOnlyList<string> existants)
    {
        var motsDeLaVille = ville.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

        foreach (var nom in existants)
        {
            var mots = nom.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (mots.Length < motsDeLaVille)
            {
                continue;
            }

            var debut = string.Join(' ', mots.Take(motsDeLaVille));

            if (NormalisationTexte.FormeDeComparaison(debut) == cleVille)
            {
                return Capitaliser(debut);
            }
        }

        return null;
    }

    private static string? MotDeLaRue(string rue)
    {
        var mots = rue
            .Split(new[] { ' ', '\'', '’', '-', ',', '.' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(m => !m.All(char.IsDigit)
                        && !MotsDeVoie.Contains(NormalisationTexte.FormeDeComparaison(m).ToLowerInvariant()))
            .ToList();

        return mots.Count == 0 ? null : Capitaliser(mots[^1]);
    }

    private static string Capitaliser(string texte) =>
        CultureInfo.GetCultureInfo("fr-FR").TextInfo.ToTitleCase(texte.Trim().ToLower(CultureInfo.GetCultureInfo("fr-FR")));
}
