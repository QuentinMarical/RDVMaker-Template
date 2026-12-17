namespace RDVMaker.Core.Referentiels;

/// <summary>Les règles de saisie des listes du poste : sites, techniciens et alias de service.</summary>
public static class ControleListes
{
    /// <summary>Ce qui empêche d'enregistrer un site.</summary>
    /// <param name="site">Le site saisi.</param>
    /// <returns>Le message à afficher, ou <c>null</c> quand le site peut être enregistré.</returns>
    public static string? Site(SiteConnu site)
    {
        ArgumentNullException.ThrowIfNull(site);

        return string.IsNullOrWhiteSpace(site.Nom) ? "Le nom du site est obligatoire." : null;
    }

    /// <summary>Ce qui empêche d'enregistrer un technicien.</summary>
    /// <param name="technicien">Le technicien saisi.</param>
    /// <returns>Le message à afficher, ou <c>null</c> quand le technicien peut être enregistré.</returns>
    public static string? Technicien(Technicien technicien)
    {
        ArgumentNullException.ThrowIfNull(technicien);

        if (string.IsNullOrWhiteSpace(technicien.Nom))
        {
            return "Le nom est obligatoire.";
        }

        if (!ReferentielTechniciens.CourrielValide(technicien.Courriel))
        {
            return "Le courriel est obligatoire, sous la forme prenom.nom@domaine.";
        }

        return null;
    }

    /// <summary>Ce qui empêche d'enregistrer un alias de service.</summary>
    /// <param name="departement">Le département de l'annuaire.</param>
    /// <param name="alias">Le service à saisir à sa place.</param>
    /// <returns>Le message à afficher, ou <c>null</c> quand l'alias peut être enregistré.</returns>
    public static string? Alias(string? departement, string? alias)
    {
        if (string.IsNullOrWhiteSpace(departement))
        {
            return "Le département est obligatoire.";
        }

        return string.IsNullOrWhiteSpace(alias) ? "Saisissez le nom du service, ou ignorez l'alias." : null;
    }
}
