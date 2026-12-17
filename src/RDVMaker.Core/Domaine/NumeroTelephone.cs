using System.Text;

namespace RDVMaker.Core.Domaine;

/// <summary>
/// Met les numéros de téléphone au format le plus répandu du corpus : <c>06 12 34 56 78</c>.
/// </summary>
public static class NumeroTelephone
{
    private const int LongueurNationale = 10;

    /// <summary>
    /// Retourne le numéro par groupes de deux chiffres. Une saisie non reconnue est rendue
    /// intacte : mieux vaut un format inhabituel qu'un numéro mutilé.
    /// </summary>
    public static string Normaliser(string? numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
        {
            return string.Empty;
        }

        var saisie = numero.Trim();
        var chiffres = new string(saisie.Where(char.IsDigit).ToArray());

        if (saisie.Any(c => char.IsLetter(c)))
        {
            return saisie;
        }

        var national = RamenerAuFormatNational(chiffres, saisie);

        return national is null ? saisie : GrouperParDeux(national);
    }

    /// <summary>
    /// Convertit les écritures internationales en numéro national à dix chiffres,
    /// ou retourne <c>null</c> si la saisie n'est pas un numéro français reconnaissable.
    /// </summary>
    private static string? RamenerAuFormatNational(string chiffres, string saisie)
    {
        if (chiffres.Length == LongueurNationale && chiffres[0] == '0')
        {
            return chiffres;
        }

        var indicatif = saisie.StartsWith('+') ? "33" : "0033";

        if (chiffres.StartsWith(indicatif, StringComparison.Ordinal))
        {
            var reste = chiffres[indicatif.Length..];
            if (reste.Length == LongueurNationale - 1)
            {
                return "0" + reste;
            }
        }

        return null;
    }

    private static string GrouperParDeux(string chiffres)
    {
        var resultat = new StringBuilder(chiffres.Length + 4);

        for (var i = 0; i < chiffres.Length; i += 2)
        {
            if (i > 0)
            {
                resultat.Append(' ');
            }

            resultat.Append(chiffres, i, 2);
        }

        return resultat.ToString();
    }
}
