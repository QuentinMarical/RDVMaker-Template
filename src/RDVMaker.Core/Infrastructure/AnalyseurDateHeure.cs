using System.Globalization;

namespace RDVMaker.Core.Infrastructure;

/// <summary>Lit une date et une heure saisies en un seul champ, au format « JJ/MM/AAAA hh:mm:ss ».</summary>
public static class AnalyseurDateHeure
{
    /// <summary>Format de référence, celui qu'affiche le champ.</summary>
    public const string FormatAffichage = "dd/MM/yyyy HH:mm:ss";

    private static readonly string[] FormatsAcceptes =
    {
        "dd/MM/yyyy HH:mm:ss",
        "dd/MM/yyyy HH:mm",
        "dd/MM/yyyy H:mm:ss",
        "dd/MM/yyyy H:mm",
        "dd/MM/yyyy",
        "dd-MM-yyyy HH:mm:ss",
        "dd-MM-yyyy HH:mm",
        "yyyy-MM-dd HH:mm:ss",
        "yyyy-MM-dd HH:mm",
        "dd/MM/yy HH:mm:ss",
        "dd/MM/yy HH:mm",
    };

    private static readonly CultureInfo CultureFr = CultureInfo.GetCultureInfo("fr-FR");

    /// <summary>Formate une date pour l'affichage dans le champ de saisie.</summary>
    public static string Formater(DateTime date) => date.ToString(FormatAffichage, CultureFr);

    /// <summary>
    /// Tente de lire la saisie. Retourne <c>false</c> si elle est vide ou incompréhensible.
    /// </summary>
    public static bool TryAnalyser(string? saisie, out DateTime date)
    {
        date = default;

        if (string.IsNullOrWhiteSpace(saisie))
        {
            return false;
        }

        var nettoyee = string.Join(
            ' ',
            saisie.Replace(' ', ' ').Split(' ', StringSplitOptions.RemoveEmptyEntries));

        return DateTime.TryParseExact(
                   nettoyee,
                   FormatsAcceptes,
                   CultureFr,
                   DateTimeStyles.None,
                   out date)
               || DateTime.TryParse(nettoyee, CultureFr, DateTimeStyles.None, out date);
    }
}
