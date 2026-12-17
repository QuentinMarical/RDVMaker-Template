namespace RDVMaker.Core.Referentiels;

/// <summary>
/// Valeurs proposées pour situer l'intervention dans le bâtiment. Les listes restent
/// éditables : un site atypique peut avoir un repère qui n'y figure pas.
/// </summary>
public static class ListesLieu
{
    /// <summary>Bâtiments de A à Z.</summary>
    public static IReadOnlyList<string> Batiments { get; } =
        Enumerable.Range('A', 26).Select(c => ((char)c).ToString()).ToArray();

    /// <summary>Rez-de-jardin, rez-de-chaussée, puis les étages jusqu'au 15ème.</summary>
    public static IReadOnlyList<string> Etages { get; } = ConstruireEtages();

    private static string[] ConstruireEtages()
    {
        var etages = new List<string> { "RDJ", "RDC", "1er" };
        etages.AddRange(Enumerable.Range(2, 14).Select(n => $"{n}ème"));
        return etages.ToArray();
    }
}
