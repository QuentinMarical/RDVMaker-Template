using RDVMaker.Core.Infrastructure;

namespace RDVMaker.App.Parametres;

/// <summary>Gère l'image de signature.</summary>
public static class GestionnaireImage
{
    private const string NomDossier = "Signature";

    public static string Dossier => Path.Combine(CheminsApplication.DossierDonnees, NomDossier);

    /// <summary>Chemin complet de l'image, ou <c>null</c> si aucune n'est enregistrée.</summary>
    public static string? CheminComplet(string? nomFichier) =>
        string.IsNullOrWhiteSpace(nomFichier) ? null : Path.Combine(Dossier, nomFichier);

    /// <summary>
    /// Copie l'image dans le dossier de l'application et retourne son nom de fichier,
    /// ou <c>null</c> si la copie a échoué.
    /// </summary>
    public static string? Importer(string cheminSource)
    {
        try
        {
            Directory.CreateDirectory(Dossier);

            var nomFichier = Path.GetFileName(cheminSource);
            var destination = Path.Combine(Dossier, nomFichier);

            if (!string.Equals(cheminSource, destination, StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(cheminSource, destination, overwrite: true);
            }

            return nomFichier;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            ChargeurRessource.Avertir($"L'image de signature n'a pas pu être copiée ({ex.Message}).");
            return null;
        }
    }
}
