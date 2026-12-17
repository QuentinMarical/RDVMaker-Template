namespace RDVMaker.Core.ServiceNow;

/// <summary>Le résultat d'une lecture paginée : les enregistrements lus et, s'il y en a un, l'échec qui l'a interrompue.</summary>
/// <param name="Enregistrements">Les enregistrements lus, dans l'ordre des pages.</param>
/// <param name="Echec">La réponse qui a arrêté la lecture, ou <c>null</c> quand toutes les pages sont arrivées.</param>
/// <param name="Tronquee">La lecture s'est arrêtée au plafond alors que la table en annonçait davantage.</param>
public sealed record ResultatPagine(IReadOnlyList<Enregistrement> Enregistrements, ReponseTable? Echec, bool Tronquee)
{
    /// <summary>Toutes les pages sont arrivées.</summary>
    public bool Complete => Echec is null && !Tronquee;
}

/// <summary>
/// Lit une liste de l'API de table page par page, par <c>sysparm_offset</c>, jusqu'au total annoncé par <c>X-Total-Count</c>, à une page
/// incomplète, ou au plafond.
/// </summary>
public static class LecturePaginee
{
    /// <summary>Le nombre d'enregistrements au-delà duquel la lecture s'arrête, quand rien d'autre n'est dit.</summary>
    public const int PlafondParDefaut = 2000;

    /// <summary>Lit toutes les pages d'une requête.</summary>
    /// <param name="requete">La première page : colonnes, conditions, tri et taille de page.</param>
    /// <param name="appeler">Le transport, qui rend une réponse pour une requête.</param>
    /// <param name="plafond">Le nombre maximal d'enregistrements lus.</param>
    /// <returns>Les enregistrements lus ; une page en échec arrête la lecture et garde ce qui précède.</returns>
    public static async Task<ResultatPagine> Tout(RequeteTable requete, Func<RequeteTable, Task<ReponseTable>> appeler, int plafond = PlafondParDefaut)
    {
        ArgumentNullException.ThrowIfNull(requete);
        ArgumentNullException.ThrowIfNull(appeler);

        if (requete.SysId is not null)
        {
            throw new ArgumentException("Un enregistrement lu par son sys_id ne se pagine pas.", nameof(requete));
        }

        var lus = new List<Enregistrement>();
        var decalage = requete.Decalage;

        while (lus.Count < plafond)
        {
            var page = requete.APartirDe(decalage).Limiter(Math.Min(requete.Limite, plafond - lus.Count));
            var reponse = await appeler(page).ConfigureAwait(false);

            if (!reponse.Reussie)
            {
                return new ResultatPagine(lus, reponse, false);
            }

            var enregistrements = reponse.Enregistrements();
            lus.AddRange(enregistrements);
            decalage += enregistrements.Count;

            var finAnnoncee = reponse.Total is { } total && decalage >= total;

            if (enregistrements.Count < page.Limite || finAnnoncee)
            {
                return new ResultatPagine(lus, null, false);
            }
        }

        return new ResultatPagine(lus, null, true);
    }
}
