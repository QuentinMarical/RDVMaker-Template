using System.Text.RegularExpressions;

namespace RDVMaker.Core.Validation;

/// <summary>Contrôle sommaire des adresses de messagerie.</summary>
public static class AdresseCourriel
{
    private static readonly Regex Motif = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s.]+$",
        RegexOptions.Compiled);

    /// <summary>Séparateurs acceptés dans une zone de saisie de participants.</summary>
    private static readonly char[] Separateurs = { '\r', '\n', ';', ',' };

    public static bool EstValide(string? adresse) =>
        !string.IsNullOrWhiteSpace(adresse) && Motif.IsMatch(adresse.Trim());

    /// <summary>Adresses d'une saisie libre, dans leur ordre de saisie.</summary>
    public static IEnumerable<string> Decouper(string? saisie) =>
        (saisie ?? string.Empty)
            .Split(Separateurs, StringSplitOptions.RemoveEmptyEntries)
            .Select(adresse => adresse.Trim())
            .Where(adresse => adresse.Length > 0);

    /// <summary>Adresses de la liste qui ne passent pas le contrôle, dans l'ordre de saisie.</summary>
    public static IReadOnlyList<string> Invalides(IEnumerable<string> adresses) =>
        adresses
            .Select(a => a.Trim())
            .Where(a => a.Length > 0 && !EstValide(a))
            .ToList();
}
