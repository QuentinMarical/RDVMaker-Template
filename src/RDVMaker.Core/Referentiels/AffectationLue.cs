using System.Globalization;

namespace RDVMaker.Core.Referentiels;

/// <summary>
/// L'agent que le champ « Affecté à » de la fiche désigne : de quoi créer un technicien sans que le coordinateur ait à fouiller
/// l'annuaire pour son matricule.
/// </summary>
/// <param name="Nom">Nom de famille.</param>
/// <param name="Prenom">Prénom.</param>
/// <param name="Matricule">Ce que l'instance écrit après « - » ou « | » dans le champ.</param>
/// <param name="Courriel">L'adresse de la fiche d'utilisateur.</param>
public sealed record AffectationLue(string Nom, string Prenom, string? Matricule, string? Courriel)
{
    private static readonly CultureInfo Fr = CultureInfo.GetCultureInfo("fr-FR");

    /// <summary>
    /// Reconstitue ce qu'on peut du texte affiché dans le champ — « DUPONT MARIE - AB1234 » ou
    /// « DUPONT Marie | AB1234 » — quand la fiche d'utilisateur n'a pas pu être lue.
    /// </summary>
    /// <param name="affiche">Le texte du champ.</param>
    public static AffectationLue? DepuisAffichage(string? affiche)
    {
        if (string.IsNullOrWhiteSpace(affiche))
        {
            return null;
        }

        var separateur = affiche.Contains('|') ? affiche.LastIndexOf('|') : affiche.LastIndexOf(" - ", StringComparison.Ordinal);
        var longueur = affiche.Contains('|') ? 1 : 3;
        var identite = separateur >= 0 ? affiche[..separateur].Trim() : affiche.Trim();
        var matricule = separateur >= 0 ? affiche[(separateur + longueur)..].Trim() : null;
        var mots = identite.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return mots.Length == 0
            ? null
            : new AffectationLue(mots[0], string.Join(' ', mots.Skip(1)), string.IsNullOrWhiteSpace(matricule) ? null : matricule, null);
    }

    /// <summary>Nom en capitales.</summary>
    public string NomNormalise => Nom.Trim().ToUpper(Fr);

    /// <summary>Prénom à l'initiale capitale.</summary>
    public string PrenomNormalise => Fr.TextInfo.ToTitleCase(Prenom.Trim().ToLower(Fr));
}
