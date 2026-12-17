using System.Text;

namespace RDVMaker.Core.Infrastructure;

/// <summary>Écrit un fichier sans jamais laisser sa version précédente à moitié remplacée.</summary>
public static class EcritureAtomique
{
    /// <summary>
    /// Écrit <paramref name="contenu"/> dans <paramref name="chemin"/>, en créant le dossier au
    /// besoin.
    /// </summary>
    /// <param name="encodage">
    /// UTF-8 sans BOM par défaut, comme <c>File.WriteAllText</c>. L'export CSV impose le BOM,
    /// sans lequel Excel relit les accents dans la page de codes du poste.
    /// </param>
    /// <exception cref="IOException">L'écriture ou la substitution a échoué.</exception>
    /// <exception cref="UnauthorizedAccessException">Le dossier refuse l'écriture.</exception>
    public static void Ecrire(string chemin, string contenu, Encoding? encodage = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(chemin);

        var dossier = Path.GetDirectoryName(chemin);
        if (!string.IsNullOrEmpty(dossier))
        {
            Directory.CreateDirectory(dossier);
        }

        var temporaire = chemin + $".{Guid.NewGuid():N}.tmp";

        var reussi = false;

        try
        {
            File.WriteAllText(temporaire, contenu, encodage ?? new UTF8Encoding(false));
            File.Move(temporaire, chemin, overwrite: true);
            reussi = true;
        }
        finally
        {
            if (!reussi)
            {
                Supprimer(temporaire);
            }
        }
    }

    private static void Supprimer(string chemin)
    {
        try
        {
            File.Delete(chemin);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }
}
