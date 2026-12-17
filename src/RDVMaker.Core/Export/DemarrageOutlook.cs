using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Microsoft.Win32;

namespace RDVMaker.Core.Export;

/// <summary>Localise Outlook classique sur le poste et le démarre quand il ne tourne pas.</summary>
[SupportedOSPlatform("windows")]
internal static class DemarrageOutlook
{
    /// <summary>Codes que renvoie COM tant qu'Outlook n'est pas en mesure de répondre.</summary>
    private static readonly int[] CodesRetenter =
    [
        unchecked((int)0x80080005),
        unchecked((int)0x800401E3),
        unchecked((int)0x80010001),
        unchecked((int)0x8001010A),
        unchecked((int)0x80040154),
    ];

    /// <summary>Vrai si l'échec traduit un Outlook indisponible sur l'instant, et non absent.</summary>
    public static bool MeriteUneRelance(Exception exception) =>
        exception is COMException com && CodesRetenter.Contains(com.HResult);

    /// <summary>
    /// Chemin de <c>OUTLOOK.EXE</c>, ou <c>null</c> si Outlook classique n'est pas installé.
    /// </summary>
    public static string? Localiser(Type? typeOutlook)
    {
        if (typeOutlook?.GUID is { } clsid && CheminDepuisClsid(clsid) is { } parClsid)
        {
            return parClsid;
        }

        foreach (var racine in new[] { Registry.LocalMachine, Registry.CurrentUser })
        {
            var chemin = Lire(
                racine,
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\OUTLOOK.EXE",
                null);

            if (Retenir(chemin) is { } trouve)
            {
                return trouve;
            }
        }

        return null;
    }

    private static string? CheminDepuisClsid(Guid clsid)
    {
        using var cle = Registry.ClassesRoot.OpenSubKey($@"CLSID\{clsid:B}\LocalServer32");

        return Retenir(cle?.GetValue(null) as string);
    }

    private static string? Lire(RegistryKey racine, string chemin, string? valeur)
    {
        using var cle = racine.OpenSubKey(chemin);
        return cle?.GetValue(valeur) as string;
    }

    /// <summary>Ramène une inscription de registre à un chemin de fichier existant.</summary>
    internal static string? Retenir(string? inscription)
    {
        if (string.IsNullOrWhiteSpace(inscription))
        {
            return null;
        }

        var valeur = inscription.Trim();

        if (valeur.StartsWith('"'))
        {
            var fin = valeur.IndexOf('"', 1);
            valeur = fin > 0 ? valeur[1..fin] : valeur.Trim('"');
        }
        else if (valeur.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) is false)
        {
            var fin = valeur.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
            if (fin > 0)
            {
                valeur = valeur[..(fin + 4)];
            }
        }

        return File.Exists(valeur) ? valeur : null;
    }

    /// <summary>
    /// Démarre Outlook et attend qu'il ait fini de s'initialiser. Retourne <c>false</c> si le
    /// processus n'a pas pu être lancé.
    /// </summary>
    /// <param name="chemin">Exécutable, tel que <see cref="Localiser"/> l'a trouvé.</param>
    /// <param name="attenteInitiale">Temps laissé à Outlook pour ouvrir sa fenêtre.</param>
    public static bool Lancer(string chemin, TimeSpan attenteInitiale)
    {
        try
        {
            var processus = Process.Start(new ProcessStartInfo(chemin, "/recycle")
            {
                UseShellExecute = true,
            });

            if (processus is null)
            {
                return false;
            }

            try
            {
                processus.WaitForInputIdle((int)attenteInitiale.TotalMilliseconds);
            }
            catch (Exception ex) when (ex is InvalidOperationException or PlatformNotSupportedException)
            {
            }

            return true;
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception
                                   or InvalidOperationException
                                   or ObjectDisposedException)
        {
            return false;
        }
    }
}
