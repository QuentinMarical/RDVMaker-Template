namespace RDVMaker.Core.Infrastructure;

/// <summary>Emplacements utilisés par l'application portable.</summary>
public static class CheminsApplication
{
    /// <summary>
    /// <c>PublicationOnly</c> et non le mode par défaut : celui-ci mémorise l'exception et la
    /// relance à chaque appel suivant, si bien qu'un dossier momentanément indisponible — clé
    /// USB en cours de montage, partage réseau qui tarde — condamnerait toute la session.
    /// </summary>
    private static readonly Lazy<string> DossierDonneesLazy =
        new(DeterminerDossierDonnees, LazyThreadSafetyMode.PublicationOnly);

    /// <summary>Dossier contenant l'exécutable.</summary>
    public static string DossierApplication => AppContext.BaseDirectory;

    /// <summary>Gabarits externes qui, s'ils existent, remplacent les gabarits embarqués.</summary>
    public static string DossierModeles => Path.Combine(DossierApplication, "Modeles");

    /// <summary>Référentiels externes qui, s'ils existent, remplacent les référentiels embarqués.</summary>
    public static string DossierReferentiels => Path.Combine(DossierApplication, "Referentiels");

    /// <summary>Dossier d'écriture des paramètres et de la liste des sites.</summary>
    public static string DossierDonnees => DossierDonneesLazy.Value;

    public static string FichierParametres => Path.Combine(DossierDonnees, "settings.json");

    public static string FichierSites => Path.Combine(DossierDonnees, "sites.json");

    /// <summary>Liste des techniciens que le coordinateur peut inviter, éditable à la main.</summary>
    public static string FichierTechniciens => Path.Combine(DossierDonnees, "techniciens.json");

    /// <summary>Alias de service, constitués au fil des imports et éditables à la main.</summary>
    public static string FichierAliasServices => Path.Combine(DossierDonnees, "alias-services.json");

    /// <summary>Les fichiers de journal de l'application, un par jour.</summary>
    public static string DossierJournaux => Path.Combine(DossierDonnees, "journaux");

    public static string FichierJournal => Path.Combine(DossierDonnees, "journal.json");

    /// <summary>
    /// Saisie en cours, réécrite en continu et effacée dès que la session se termine
    /// normalement. Sa seule présence au démarrage signale donc un arrêt anormal.
    /// </summary>
    public static string FichierBrouillon => Path.Combine(DossierDonnees, "brouillon.rdvi");

    /// <summary>Vrai si le dossier de l'exécutable accepte l'écriture (mode réellement portable).</summary>
    public static bool StockageAcoteDeLExecutable =>
        string.Equals(
            Path.TrimEndingDirectorySeparator(DossierDonnees),
            Path.TrimEndingDirectorySeparator(DossierApplication),
            StringComparison.OrdinalIgnoreCase);

    private static string DeterminerDossierDonnees()
    {
        if (DossierEstInscriptible(DossierApplication))
        {
            return DossierApplication;
        }

        var profil = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        if (string.IsNullOrWhiteSpace(profil))
        {
            return DossierApplication;
        }

        var repli = Path.Combine(profil, "RDVMaker");

        try
        {
            Directory.CreateDirectory(repli);
            return repli;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            return DossierApplication;
        }
    }

    private static bool DossierEstInscriptible(string dossier)
    {
        try
        {
            var sonde = Path.Combine(dossier, $".rdvmaker-{Guid.NewGuid():N}.tmp");
            using (File.Create(sonde, 1, FileOptions.DeleteOnClose))
            {
                return true;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            return false;
        }
    }
}
