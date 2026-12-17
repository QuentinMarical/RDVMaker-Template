using System.Text.RegularExpressions;

namespace RDVMaker.Core.Referentiels;

/// <summary>Lecture des numéros de ticket : découpage d'une saisie multiple et reconnaissance du format.</summary>
public static class NumerosDeTicket
{
    private static readonly char[] SeparateursTickets = { '+', ';', ',' };

    /// <summary>Un numéro de ticket ServiceNow : un préfixe de lettres suivi de chiffres (INC0012345, SCTASK0001234...).</summary>
    private static readonly Regex FormeTicket = new(
        @"^[A-Za-z]{2,12}\d{4,}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <summary>Vrai si le ticket correspond à une forme connue : préfixe de lettres puis chiffres.</summary>
    /// <param name="ticket">La saisie, éventuellement multiple.</param>
    public static bool FormatReconnu(string? ticket)
    {
        var tickets = Decouper(ticket).ToList();

        return tickets.Count > 0 && tickets.All(t => FormeTicket.IsMatch(t));
    }

    /// <summary>Tickets d'une saisie éventuellement multiple, dans l'ordre de saisie.</summary>
    /// <param name="ticket">La saisie.</param>
    public static IEnumerable<string> Decouper(string? ticket) =>
        (ticket ?? string.Empty)
        .Split(SeparateursTickets, StringSplitOptions.RemoveEmptyEntries)
        .Select(t => t.Trim())
        .Where(t => t.Length > 0);

    /// <summary>Premier ticket de la saisie : c'est lui qui détermine le compte.</summary>
    /// <param name="ticket">La saisie.</param>
    public static string PremierTicket(string? ticket) =>
        Decouper(ticket).FirstOrDefault() ?? string.Empty;
}
