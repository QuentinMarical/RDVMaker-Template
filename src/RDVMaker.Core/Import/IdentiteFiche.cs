using RDVMaker.Core.Domaine;

namespace RDVMaker.Core.Import;

/// <summary>Décide si une capture est la fiche déjà chargée ou une autre.</summary>
public static class IdentiteFiche
{
    /// <summary>Compare la capture à la dernière fiche importée plutôt qu'au numéro du formulaire, que l'on peut retaper à la main.</summary>
    /// <param name="precedente">La dernière fiche importée avec succès, ou <c>null</c>.</param>
    /// <param name="importee">La fiche qui vient d'être capturée.</param>
    /// <param name="ticketDuFormulaire">Le numéro affiché, utilisé seulement sans fiche précédente.</param>
    public static bool EstLaMeme(Intervention? precedente, Intervention importee, string? ticketDuFormulaire)
    {
        ArgumentNullException.ThrowIfNull(importee);

        var ticket = importee.Ticket?.Trim();

        if (string.IsNullOrEmpty(ticket))
        {
            return false;
        }

        if (precedente is null)
        {
            return string.Equals(ticketDuFormulaire?.Trim(), ticket, StringComparison.OrdinalIgnoreCase);
        }

        return string.Equals(precedente.Ticket?.Trim(), ticket, StringComparison.OrdinalIgnoreCase)
               && ComptesCompatibles(precedente.Compte, importee.Compte);
    }

    private static bool ComptesCompatibles(string? a, string? b) =>
        string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b)
        || string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
}
