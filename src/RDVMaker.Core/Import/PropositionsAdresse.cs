namespace RDVMaker.Core.Import;

/// <summary>Une adresse candidate et l'endroit d'où elle vient.</summary>
public sealed record PropositionAdresse(string Source, string Adresse, AdresseDecrite? Detail = null);

/// <summary>Les adresses qu'une fiche permet de retenir pour l'intervention.</summary>
public static class PropositionsAdresse
{
    public const string SourceFiche = "Adresse du bénéficiaire (fiche)";

    public const string SourceDescription = "Adresse d'intervention de la description";

    /// <summary>Les adresses distinctes, celle de la fiche en premier. Vide quand la fiche n'en porte aucune.</summary>
    public static IReadOnlyList<PropositionAdresse> Lister(string? adresseFiche, string? description)
    {
        var liste = new List<PropositionAdresse>();

        if (!string.IsNullOrWhiteSpace(adresseFiche))
        {
            liste.Add(new PropositionAdresse(SourceFiche, adresseFiche.Trim()));
        }

        if (LieuDescription.LireAdresse(description) is { } decrite
            && !liste.Any(p => Equivalentes(p.Adresse, decrite.Formater())))
        {
            liste.Add(new PropositionAdresse(SourceDescription, decrite.Formater(), decrite));
        }

        return liste;
    }

    /// <summary>
    /// Deux écritures de la même adresse : casse, accents, ponctuation et séparateurs ne comptent
    /// pas (« 4 R ST EXEMPLE 75000 - VILLE » ne se confond pas avec « 4 rue Saint Exemple » : les
    /// abréviations ne sont pas devinées, la fenêtre de choix tranchera).
    /// </summary>
    public static bool Equivalentes(string? a, string? b) =>
        Cle(a).Length > 0 && Cle(a) == Cle(b);

    private static string Cle(string? adresse) =>
        new(NormalisationTexte.FormeDeComparaison(adresse).Where(char.IsLetterOrDigit).ToArray());
}
