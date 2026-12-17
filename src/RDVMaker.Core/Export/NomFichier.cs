namespace RDVMaker.Core.Export;

/// <summary>Nom de fichier proposé dans les boîtes d'enregistrement.</summary>
public static class NomFichier
{
    /// <summary>Nom retenu quand aucune partie n'est renseignée.</summary>
    public const string Repli = "intervention";

    private static readonly char[] Interdits = Path.GetInvalidFileNameChars();

    /// <summary>Compose un nom à partir des parties renseignées, séparées par un tiret bas.</summary>
    /// <param name="extension">Extension à ajouter, point compris.</param>
    /// <param name="parties">Parties du nom, dans l'ordre. Les vides sont ignorées.</param>
    public static string Composer(string extension, params string?[] parties)
    {
        var nom = string.Join(
            '_',
            (parties ?? Array.Empty<string?>())
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Select(p => p!.Trim()));

        if (string.IsNullOrWhiteSpace(nom))
        {
            nom = Repli;
        }

        foreach (var interdit in Interdits)
        {
            nom = nom.Replace(interdit, '-');
        }

        return nom + extension;
    }
}
