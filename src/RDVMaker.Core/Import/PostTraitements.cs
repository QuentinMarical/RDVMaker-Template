using System.Globalization;
using System.Text.RegularExpressions;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.Core.Import;

/// <summary>Les recombinaisons du catalogue, une par nom.</summary>
internal static class PostTraitements
{
    /// <summary>
    /// Applique une consigne. Rend la valeur à écrire dans <see cref="PostTraitement.Cible"/>,
    /// ou <c>null</c> pour effacer.
    /// </summary>
    internal delegate string? Operation(ChampsExtraits champs, PostTraitement consigne);

    internal static readonly IReadOnlyDictionary<string, Operation> Connues =
        new Dictionary<string, Operation>(StringComparer.OrdinalIgnoreCase)
        {
            ["PremierNonVide"] = PremierNonVide,
            ["Concatener"] = Concatener,
            ["ViderSiCommencePar"] = ViderSiCommencePar,
            ["ViderSiPlusLongQue"] = ViderSiPlusLongQue,
            ["Prefixer"] = Prefixer,
            ["Valeur"] = ValeurConstante,
            ["SiEgal"] = SiEgal,
            ["Etiqueter"] = Etiqueter,
            ["SiRenseigne"] = SiRenseigne,
            ["ViderSiRenseigne"] = ViderSiRenseigne,
            ["ExtraireMotif"] = ExtraireMotif,
            ["RetirerMotif"] = RetirerMotif,
            ["RemplacerMotif"] = RemplacerMotif,
        };

    /// <summary>
    /// Opérations qui <b>construisent</b> une valeur, par opposition à celles qui en écartent une.
    /// </summary>
    private static readonly HashSet<string> Constructives = new(StringComparer.OrdinalIgnoreCase)
    {
        "PremierNonVide", "Concatener", "Valeur", "Prefixer", "ExtraireMotif", "RemplacerMotif",
        "SiEgal", "Etiqueter", "SiRenseigne",
    };

    /// <summary>Applique la consigne si elle est connue.</summary>
    internal static void Appliquer(ChampsExtraits champs, PostTraitement consigne, RapportImport rapport)
    {
        if (!Connues.TryGetValue(consigne.Operation, out var operation))
        {
            ChargeurRessource.Avertir(
                $"Opération d'extraction inconnue : « {consigne.Operation} ». Elle est ignorée.");
            rapport.Anomalie($"Opération inconnue dans le catalogue : « {consigne.Operation} ».");
            return;
        }

        var cible = consigne.Cible ?? consigne.Sources.FirstOrDefault();

        if (string.IsNullOrEmpty(cible))
        {
            return;
        }

        var resultat = operation(champs, consigne) ?? consigne.Defaut;

        if (resultat is null && Constructives.Contains(consigne.Operation) && champs.Renseigne(cible))
        {
            return;
        }

        champs.Poser(cible, resultat);
    }

    /// <summary>Première source renseignée.</summary>
    private static string? PremierNonVide(ChampsExtraits champs, PostTraitement consigne) =>
        consigne.Sources.Select(source => champs[source]).FirstOrDefault(valeur => valeur is not null);

    /// <summary>Sources renseignées, jointes par le séparateur.</summary>
    private static string? Concatener(ChampsExtraits champs, PostTraitement consigne)
    {
        var separateur = consigne.Arguments.FirstOrDefault() ?? " / ";

        var parties = consigne.Sources
            .Select(source => champs[source])
            .Where(valeur => !string.IsNullOrWhiteSpace(valeur))
            .ToList();

        return parties.Count == 0 ? null : string.Join(separateur, parties);
    }

    /// <summary>Efface la valeur si elle commence par l'un des préfixes donnés.</summary>
    private static string? ViderSiCommencePar(ChampsExtraits champs, PostTraitement consigne)
    {
        var cible = consigne.Cible ?? consigne.Sources.FirstOrDefault();
        var valeur = cible is null ? null : champs[cible];

        if (valeur is null)
        {
            return null;
        }

        var comparable = NormalisationTexte.FormeDeComparaison(valeur);

        var rejete = consigne.Arguments.Any(prefixe =>
            comparable.StartsWith(NormalisationTexte.FormeDeComparaison(prefixe), StringComparison.Ordinal));

        return rejete ? null : valeur;
    }

    /// <summary>Efface la valeur au-delà d'une longueur.</summary>
    private static string? ViderSiPlusLongQue(ChampsExtraits champs, PostTraitement consigne)
    {
        var cible = consigne.Cible ?? consigne.Sources.FirstOrDefault();
        var valeur = cible is null ? null : champs[cible];

        if (valeur is null)
        {
            return null;
        }

        var argument = consigne.Arguments.FirstOrDefault();

        if (!int.TryParse(argument, NumberStyles.Integer, CultureInfo.InvariantCulture, out var maximum))
        {
            return valeur;
        }

        return valeur.Length > maximum ? null : valeur;
    }

    private static string? Prefixer(ChampsExtraits champs, PostTraitement consigne)
    {
        var cible = consigne.Cible ?? consigne.Sources.FirstOrDefault();
        var valeur = cible is null ? null : champs[cible];

        return valeur is null ? null : (consigne.Arguments.FirstOrDefault() ?? string.Empty) + valeur;
    }

    /// <summary>Produit un texte fixe quand la source vaut la valeur attendue, rien sinon.</summary>
    private static string? SiEgal(ChampsExtraits champs, PostTraitement consigne)
    {
        var source = consigne.Sources.FirstOrDefault();
        var valeur = source is null ? null : champs[source];

        if (valeur is null || consigne.Arguments.Count < 2)
        {
            return null;
        }

        return NormalisationTexte.FormeDeComparaison(valeur)
            == NormalisationTexte.FormeDeComparaison(consigne.Arguments[0])
            ? consigne.Arguments[1]
            : null;
    }

    /// <summary>Rend la seconde source quand la première est renseignée, rien sinon.</summary>
    private static string? SiRenseigne(ChampsExtraits champs, PostTraitement consigne)
    {
        if (consigne.Sources.Count < 2 || !champs.Renseigne(consigne.Sources[0]))
        {
            return null;
        }

        return champs[consigne.Sources[1]];
    }

    /// <summary>Efface la cible quand la source est renseignée, la laisse telle quelle sinon.</summary>
    private static string? ViderSiRenseigne(ChampsExtraits champs, PostTraitement consigne)
    {
        var cible = consigne.Cible ?? consigne.Sources.FirstOrDefault();
        var source = consigne.Sources.FirstOrDefault();

        if (cible is null)
        {
            return null;
        }

        return source is not null && champs.Renseigne(source) ? null : champs[cible];
    }

    /// <summary>Fait précéder la valeur de sa source d'un libellé, rien si la source est vide.</summary>
    private static string? Etiqueter(ChampsExtraits champs, PostTraitement consigne)
    {
        var source = consigne.Sources.FirstOrDefault();
        var valeur = source is null ? null : champs[source];

        return string.IsNullOrWhiteSpace(valeur)
            ? null
            : (consigne.Arguments.FirstOrDefault() ?? string.Empty) + valeur;
    }

    /// <summary>Pose une valeur littérale, quel que soit ce qui a été relevé.</summary>
    private static string? ValeurConstante(ChampsExtraits champs, PostTraitement consigne) =>
        consigne.Arguments.FirstOrDefault();

    /// <summary>Retire d'une valeur tout ce qui correspond à l'expression, et rend ce qui reste.</summary>
    private static string? RetirerMotif(ChampsExtraits champs, PostTraitement consigne)
    {
        var cible = consigne.Cible ?? consigne.Sources.FirstOrDefault();
        var valeur = cible is null ? null : champs[cible];

        if (valeur is null)
        {
            return null;
        }

        foreach (var motif in consigne.Arguments.Where(m => !string.IsNullOrEmpty(m)))
        {
            try
            {
                valeur = Regex.Replace(
                    valeur,
                    motif,
                    string.Empty,
                    RegexOptions.CultureInvariant | RegexOptions.Singleline,
                    TimeSpan.FromMilliseconds(250));
            }
            catch (Exception ex) when (ex is ArgumentException or RegexMatchTimeoutException)
            {
                ChargeurRessource.Avertir($"Motif de retrait inutilisable : « {motif} » ({ex.Message}).");
            }
        }

        var reste = NormalisationTexte.ValeurLisible(valeur);

        return reste.Length == 0 ? null : reste;
    }

    /// <summary>Remplace dans une valeur ce qui correspond à l'expression.</summary>
    private static string? RemplacerMotif(ChampsExtraits champs, PostTraitement consigne)
    {
        var cible = consigne.Cible ?? consigne.Sources.FirstOrDefault();
        var valeur = cible is null ? null : champs[cible];

        if (valeur is null || consigne.Arguments.Count < 2)
        {
            return valeur;
        }

        try
        {
            return Regex.Replace(
                valeur,
                consigne.Arguments[0],
                consigne.Arguments[1],
                RegexOptions.CultureInvariant,
                TimeSpan.FromMilliseconds(250));
        }
        catch (Exception ex) when (ex is ArgumentException or RegexMatchTimeoutException)
        {
            ChargeurRessource.Avertir(
                $"Motif de remplacement inutilisable : « {consigne.Arguments[0]} » ({ex.Message}).");

            return valeur;
        }
    }

    private static string? ExtraireMotif(ChampsExtraits champs, PostTraitement consigne)
    {
        var source = consigne.Sources.FirstOrDefault();
        var valeur = source is null ? null : champs[source];
        var motif = consigne.Arguments.FirstOrDefault();

        if (valeur is null || string.IsNullOrEmpty(motif))
        {
            return null;
        }

        try
        {
            var correspondance = Regex.Match(
                valeur,
                motif,
                RegexOptions.CultureInvariant,
                TimeSpan.FromMilliseconds(250));

            if (!correspondance.Success)
            {
                return null;
            }

            var groupe = correspondance.Groups.Count > 1
                ? correspondance.Groups[1].Value
                : correspondance.Value;

            return string.IsNullOrWhiteSpace(groupe) ? null : groupe.Trim();
        }
        catch (Exception ex) when (ex is ArgumentException or RegexMatchTimeoutException)
        {
            ChargeurRessource.Avertir(
                $"Motif d'extraction inutilisable : « {motif} » ({ex.Message}).");
            return null;
        }
    }
}
