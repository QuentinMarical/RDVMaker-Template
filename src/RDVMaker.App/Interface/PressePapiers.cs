using System.Runtime.InteropServices;

namespace RDVMaker.App.Interface;

/// <summary>La copie dans le presse-papiers, qui ne lève jamais : une autre application peut le tenir ouvert.</summary>
public static class PressePapiers
{
    /// <summary>Copie un texte.</summary>
    /// <param name="texte">Le texte à copier.</param>
    /// <returns><c>true</c> quand le texte est copié.</returns>
    public static bool Copier(string texte)
    {
        try
        {
            Clipboard.SetText(texte);
            return true;
        }
        catch (Exception ex) when (ex is ExternalException or ThreadStateException)
        {
            RDVMaker.Core.Infrastructure.Journal.Info($"Presse-papiers indisponible : {ex.Message}");
            return false;
        }
    }
}
