namespace RDVMaker.Core.Validation;

/// <summary>La liste des participants d'une invitation, telle qu'on la saisit : une adresse par ligne, ou séparées par des points-virgules.</summary>
public static class ListeParticipants
{
    /// <summary>L'adresse figure-t-elle dans la liste ?</summary>
    /// <param name="liste">La saisie.</param>
    /// <param name="adresse">L'adresse cherchée.</param>
    public static bool Contient(string? liste, string? adresse) =>
        !string.IsNullOrWhiteSpace(adresse) && AdresseCourriel.Decouper(liste).Contains(adresse.Trim(), StringComparer.OrdinalIgnoreCase);

    /// <summary>Retire de la liste des adresses posées plus tôt, puis y ajoute les nouvelles, sans doublon.</summary>
    /// <param name="liste">La saisie.</param>
    /// <param name="aRetirer">Les adresses à retirer.</param>
    /// <param name="aAjouter">Les adresses à ajouter ; les vides sont ignorées.</param>
    /// <returns>La liste, une adresse par ligne.</returns>
    public static string Remplacer(string? liste, IEnumerable<string?> aRetirer, IEnumerable<string?> aAjouter)
    {
        var retraits = aRetirer.Where(a => !string.IsNullOrWhiteSpace(a)).Select(a => a!.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var adresses = AdresseCourriel.Decouper(liste).Where(a => !retraits.Contains(a)).ToList();

        foreach (var adresse in aAjouter)
        {
            if (!string.IsNullOrWhiteSpace(adresse) && !adresses.Contains(adresse.Trim(), StringComparer.OrdinalIgnoreCase))
            {
                adresses.Add(adresse.Trim());
            }
        }

        return string.Join(Environment.NewLine, adresses);
    }

    /// <summary>Ajoute l'adresse à la liste ou l'en retire.</summary>
    /// <param name="liste">La saisie.</param>
    /// <param name="adresse">L'adresse.</param>
    /// <param name="presente"><c>true</c> pour l'ajouter.</param>
    /// <returns>La liste, une adresse par ligne.</returns>
    public static string Basculer(string? liste, string? adresse, bool presente) =>
        Remplacer(liste, [adresse], presente ? [adresse] : []);
}
