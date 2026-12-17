using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using RDVMaker.Core.Export;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.App;

/// <summary>Associe les fiches <c>.rdvi</c> à l'application, pour qu'un double-clic les ouvre.</summary>
public static class AssociationExtension
{
    private const string CleClasses = @"Software\Classes";
    private const string TypeFichier = "RDVMaker.FicheIntervention";
    private const string LibelleType = "Fiche d'intervention RDVMaker";
    private const string NomIcone = "fiche-rdvi.ico";
    private const string RessourceIcone = "RDVMaker.Ressources.fiche-rdvi.ico";

    private const uint ShcneAssocchanged = 0x08000000;
    private const uint ShcnfIdlist = 0x0000;

    /// <summary>Chemin de l'exécutable en cours, seul repère fiable en publication mono-fichier.</summary>
    private static string CheminExecutable =>
        Environment.ProcessPath ?? Path.Combine(AppContext.BaseDirectory, "RDVMaker.exe");

    /// <summary>Vrai si l'extension est associée à une application, quelle qu'elle soit.</summary>
    public static bool EstEnregistree => CheminEnregistre() is not null;

    /// <summary>
    /// Vrai si l'association existe mais désigne un autre exécutable que celui-ci — typiquement
    /// après un déplacement du dossier.
    /// </summary>
    public static bool EstObsolete
    {
        get
        {
            var enregistre = CheminEnregistre();

            return enregistre is not null
                   && !string.Equals(enregistre, CheminExecutable, StringComparison.OrdinalIgnoreCase);
        }
    }

    /// <summary>Associe l'extension à cette copie de l'application.</summary>
    public static bool Enregistrer(out string? erreur)
    {
        erreur = null;

        try
        {
            var icone = DeposerIcone();

            using (var extension = Registry.CurrentUser.CreateSubKey($@"{CleClasses}\{FicheIntervention.Extension}"))
            {
                extension.SetValue(string.Empty, TypeFichier);
            }

            using (var type = Registry.CurrentUser.CreateSubKey($@"{CleClasses}\{TypeFichier}"))
            {
                type.SetValue(string.Empty, LibelleType);
            }

            if (icone is not null)
            {
                using var cleIcone = Registry.CurrentUser.CreateSubKey($@"{CleClasses}\{TypeFichier}\DefaultIcon");
                cleIcone.SetValue(string.Empty, icone);
            }

            using (var commande = Registry.CurrentUser.CreateSubKey(
                       $@"{CleClasses}\{TypeFichier}\shell\open\command"))
            {
                commande.SetValue(string.Empty, $"\"{CheminExecutable}\" \"%1\"");
            }

            PrevenirExplorateur();
            return true;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException or System.Security.SecurityException)
        {
            erreur = ex.Message;
            return false;
        }
    }

    /// <summary>Retire l'association. Sans effet si elle n'existe pas.</summary>
    public static bool Retirer(out string? erreur)
    {
        erreur = null;

        try
        {
            Registry.CurrentUser.DeleteSubKeyTree($@"{CleClasses}\{FicheIntervention.Extension}", throwOnMissingSubKey: false);
            Registry.CurrentUser.DeleteSubKeyTree($@"{CleClasses}\{TypeFichier}", throwOnMissingSubKey: false);

            RetirerIcone();
            PrevenirExplorateur();
            return true;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException or System.Security.SecurityException)
        {
            erreur = ex.Message;
            return false;
        }
    }

    /// <summary>Exécutable actuellement associé à l'extension, ou <c>null</c> si elle est libre.</summary>
    private static string? CheminEnregistre()
    {
        try
        {
            using var commande = Registry.CurrentUser.OpenSubKey(
                $@"{CleClasses}\{TypeFichier}\shell\open\command");

            if (commande?.GetValue(string.Empty) is not string ligne || ligne.Length == 0)
            {
                return null;
            }

            var fin = ligne.StartsWith('"') ? ligne.IndexOf('"', 1) : -1;
            return fin > 1 ? ligne[1..fin] : null;
        }
        catch (Exception ex) when (ex is System.Security.SecurityException or IOException)
        {
            return null;
        }
    }

    /// <summary>
    /// Écrit l'icône des fiches à côté des données de l'application et retourne la valeur à
    /// inscrire dans <c>DefaultIcon</c>.
    /// </summary>
    private static string? DeposerIcone()
    {
        try
        {
            var chemin = Path.Combine(CheminsApplication.DossierDonnees, NomIcone);

            using (var flux = Assembly.GetExecutingAssembly().GetManifestResourceStream(RessourceIcone))
            {
                if (flux is null)
                {
                    return null;
                }

                Directory.CreateDirectory(CheminsApplication.DossierDonnees);

                using var fichier = File.Create(chemin);
                flux.CopyTo(fichier);
            }

            return $"\"{chemin}\",0";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ChargeurRessource.Avertir($"L'icône des fiches n'a pas pu être écrite ({ex.Message}).");
            return null;
        }
    }

    /// <summary>
    /// Efface l'icône déposée lors de l'enregistrement : l'avertissement promet une opération
    /// réversible, un fichier abandonné à côté de l'exécutable portable ne le serait pas.
    /// </summary>
    private static void RetirerIcone()
    {
        try
        {
            File.Delete(Path.Combine(CheminsApplication.DossierDonnees, NomIcone));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }

    /// <summary>
    /// Sans cette notification, l'Explorateur n'affiche la nouvelle icône qu'à la session
    /// suivante, ce qui donne l'impression que l'association a échoué.
    /// </summary>
    private static void PrevenirExplorateur() =>
        SHChangeNotify(ShcneAssocchanged, ShcnfIdlist, IntPtr.Zero, IntPtr.Zero);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern void SHChangeNotify(uint eventId, uint flags, IntPtr item1, IntPtr item2);
}
