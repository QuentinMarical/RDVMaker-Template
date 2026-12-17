using System.Text.RegularExpressions;
using RDVMaker.Core.Referentiels;

namespace RDVMaker.Core.Import;

/// <summary>Construit l'adresse de la fiche correspondant à un numéro de ticket.</summary>
public static class AdresseFiche
{
    private static readonly (string Prefixe, string Table)[] Tables =
    [
        ("SCTASK", "sc_task"),
        ("RITM", "sc_req_item"),
        ("INC", "incident"),
        ("REQ", "sc_request"),
    ];

    private static readonly Regex FormeTicket = new(
        @"^[A-Z]+[0-9]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>Le numéro a-t-il la forme d'un ticket ServiceNow ?</summary>
    /// <param name="ticket">Le numéro saisi.</param>
    public static bool FormeReconnue(string? ticket) =>
        !string.IsNullOrWhiteSpace(ticket) && FormeTicket.IsMatch(ticket.Trim());

    /// <summary>
    /// Table portant ce ticket, ou <c>null</c> si le préfixe n'est pas connu. Les lettres de tête peuvent être précédées d'un préfixe
    /// propre à l'instance (« EXINC », « EXSCTASK ») : c'est leur fin qui désigne la table.
    /// </summary>
    /// <param name="ticket">Le numéro saisi.</param>
    public static string? TablePour(string? ticket)
    {
        if (string.IsNullOrWhiteSpace(ticket))
        {
            return null;
        }

        var lettres = new string(ticket.Trim().TakeWhile(char.IsLetter).ToArray());

        return Tables
            .OrderByDescending(entree => entree.Prefixe.Length)
            .FirstOrDefault(entree => lettres.EndsWith(entree.Prefixe, StringComparison.OrdinalIgnoreCase))
            .Table;
    }

    /// <summary>Adresse ouvrant directement la fiche de ce ticket sur cette instance.</summary>
    /// <param name="hote">L'hôte de l'instance.</param>
    /// <param name="ticket">Le numéro saisi.</param>
    public static string? Construire(string? hote, string? ticket)
    {
        var table = TablePour(ticket);

        if (string.IsNullOrWhiteSpace(hote) || table is null)
        {
            return null;
        }

        var numero = Uri.EscapeDataString(ticket!.Trim().Replace("^", "^^", StringComparison.Ordinal));

        return $"https://{hote.Trim()}/{table}.do?sysparm_query=number%3D{numero}";
    }

    /// <summary>
    /// Instance où chercher ce ticket : celle dont le compte correspond à celui que le préfixe désigne.
    /// </summary>
    /// <param name="catalogue">Le catalogue des instances.</param>
    /// <param name="comptes">Les comptes et leurs préfixes de ticket.</param>
    /// <param name="ticket">Le numéro saisi.</param>
    public static string? InstancePour(CatalogueExtraction catalogue, CatalogueComptes comptes, string? ticket)
    {
        ArgumentNullException.ThrowIfNull(catalogue);
        ArgumentNullException.ThrowIfNull(comptes);

        var possibles = comptes.ComptesPossibles(ticket);

        if (possibles.Count != 1)
        {
            return null;
        }

        return catalogue.Instances
            .FirstOrDefault(instance =>
                string.Equals(instance.Compte, possibles[0], StringComparison.OrdinalIgnoreCase))
            ?.Hote;
    }

    /// <summary>Le numéro tel qu'il s'affiche en grand : en capitales.</summary>
    /// <param name="ticket">Le numéro saisi.</param>
    public static string NumeroLisible(string? ticket) => ticket?.Trim().ToUpperInvariant() ?? string.Empty;
}
