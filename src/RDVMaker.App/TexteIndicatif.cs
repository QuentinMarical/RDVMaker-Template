using System.Runtime.InteropServices;

namespace RDVMaker.App;

/// <summary>Filigrane d'une liste déroulante éditable.</summary>
internal static class TexteIndicatif
{
    private const int CbSetCueBanner = 0x1703;

    /// <summary>
    /// Pose le filigrane. Sans effet si le handle n'est pas encore créé : le message
    /// s'adresse à une fenêtre qui doit exister.
    /// </summary>
    public static void Appliquer(ComboBox liste, string texte)
    {
        ArgumentNullException.ThrowIfNull(liste);

        if (liste.IsHandleCreated)
        {
            SendMessage(liste.Handle, CbSetCueBanner, IntPtr.Zero, texte);
        }
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SendMessage(IntPtr fenetre, int message, IntPtr wParam, string lParam);
}
