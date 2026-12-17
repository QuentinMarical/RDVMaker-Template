using System.Diagnostics;
using Microsoft.Win32;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.App;

/// <summary>
/// Ouvre un fichier HTML dans le navigateur, et non dans l'application associée à l'extension.
/// </summary>
public static class NavigateurParDefaut
{
    private const string CleUserChoice =
        @"Software\Microsoft\Windows\Shell\Associations\UrlAssociations\http\UserChoice";

    /// <summary>Ouvre <paramref name="cheminFichier"/> dans le navigateur.</summary>
    public static void Ouvrir(string cheminFichier)
    {
        var navigateur = Localiser();

        if (navigateur is not null)
        {
            try
            {
                Process.Start(new ProcessStartInfo(navigateur, cheminFichier) { UseShellExecute = false });
                return;
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
            {
            }
        }

        Process.Start(new ProcessStartInfo(cheminFichier) { UseShellExecute = true });
    }

    /// <summary>Chemin de l'exécutable du navigateur par défaut, ou <c>null</c> s'il est introuvable.</summary>
    private static string? Localiser()
    {
        try
        {
            using var choix = Registry.CurrentUser.OpenSubKey(CleUserChoice);
            if (choix?.GetValue("ProgId") is not string progId || progId.Length == 0)
            {
                return null;
            }

            using var commande = Registry.ClassesRoot.OpenSubKey($@"{progId}\shell\open\command");
            var executable = CommandeShell.ExtraireExecutable(commande?.GetValue(null) as string);

            return executable is not null && File.Exists(executable) ? executable : null;
        }
        catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException
                                       or IOException)
        {
            return null;
        }
    }
}
