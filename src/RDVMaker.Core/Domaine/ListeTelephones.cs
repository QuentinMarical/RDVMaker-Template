namespace RDVMaker.Core.Domaine;

/// <summary>Une saisie pouvant contenir plusieurs numéros, ramenée à une écriture unique.</summary>
public static class ListeTelephones
{
    /// <summary>Séparateur retenu à la recomposition.</summary>
    public const string Separateur = " / ";

    private static readonly char[] Separateurs = { ',', ';', '/', '\r', '\n' };

    /// <summary>Numéros d'une saisie éventuellement multiple, dans leur ordre de saisie.</summary>
    public static IEnumerable<string> Decouper(string? saisie) =>
        (saisie ?? string.Empty)
        .Split(Separateurs, StringSplitOptions.RemoveEmptyEntries)
        .Select(numero => numero.Trim())
        .Where(numero => numero.Length > 0);

    /// <summary>Chaque numéro au format courant, doublons retirés.</summary>
    public static string Normaliser(string? saisie) =>
        string.Join(
            Separateur,
            Decouper(saisie)
                .Select(NumeroTelephone.Normaliser)
                .Where(numero => numero.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase));

    /// <summary>
    /// Recompose une liste à partir de champs séparés. Sert à relire les journaux et les fiches
    /// antérieurs, où les numéros vivaient dans deux propriétés distinctes.
    /// </summary>
    public static string Recomposer(params string?[] numeros) =>
        Normaliser(string.Join(
            Separateur,
            numeros.Where(numero => !string.IsNullOrWhiteSpace(numero))));
}
