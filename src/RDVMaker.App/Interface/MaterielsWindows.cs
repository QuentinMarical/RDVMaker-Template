using System.Runtime.InteropServices;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.App.Interface;

/// <summary>
/// Les matériaux de Windows 11 pour la barre de titre et, en Fluent, le fond de la fenêtre : mode sombre du cadre, couleur de la légende,
/// coins arrondis et Mica. Chaque attribut est un appel DWM dont l'échec est ignoré : sous Windows 10 ou sans transparence, la fenêtre garde
/// ses couleurs unies.
/// </summary>
internal static class MaterielsWindows
{
    private const int UtiliserModeSombre = 20;
    private const int PreferenceDesCoins = 33;
    private const int CouleurDeLaBordure = 34;
    private const int CouleurDeLaLegende = 35;
    private const int CouleurDuTexte = 36;
    private const int TypeDeFond = 38;
    private const int FondMica = 2;
    private const int CoinsArrondis = 2;
    private const int CouleurParDefaut = -1;
    private const int AucuneCouleur = -2;

    /// <summary>Windows 11 ou plus récent : les couleurs de la légende et des bordures sont prises en charge.</summary>
    public static bool CadreColorable => Environment.OSVersion.Version.Build >= 22000;

    /// <summary>Windows 11 22H2 ou plus récent : le matériau Mica est pris en charge par le gestionnaire de fenêtres.</summary>
    public static bool MicaDisponible => Environment.OSVersion.Version.Build >= 22621;

    /// <summary>
    /// Habille le cadre de la fenêtre aux couleurs de la palette courante. Avec <paramref name="mica"/>, la zone cliente s'ouvre au matériau :
    /// seuls les pixels que la fenêtre laisse noirs (ou dessine en transparence) le laissent voir.
    /// </summary>
    /// <param name="fenetre">La fenêtre, dont le handle doit exister.</param>
    /// <param name="sombre"><c>true</c> pour l'apparence sombre.</param>
    /// <param name="legende">La couleur de la barre de titre, ou <c>null</c> pour celle du système (le Mica la traverse alors).</param>
    /// <param name="texte">La couleur du titre, ou <c>null</c> pour celle du système.</param>
    /// <param name="mica">Poser le matériau Mica sur le fond de la fenêtre.</param>
    /// <param name="margeGauche">La largeur, en pixels, de la bande de gauche qui laisse voir le matériau : le reste de la zone cliente reste opaque, car le texte que GDI y dessine n'a pas de canal alpha et disparaîtrait sur du verre.</param>
    /// <returns><c>true</c> quand le Mica est posé.</returns>
    public static bool Appliquer(Form fenetre, bool sombre, Color? legende, Color? texte, bool mica, int margeGauche)
    {
        ArgumentNullException.ThrowIfNull(fenetre);

        if (!CadreColorable || !fenetre.IsHandleCreated)
        {
            return false;
        }

        Definir(fenetre, UtiliserModeSombre, sombre ? 1 : 0);
        Definir(fenetre, PreferenceDesCoins, CoinsArrondis);

        var micaPose = false;

        if (mica && MicaDisponible)
        {
            var marges = new Marges { Gauche = Math.Max(1, margeGauche) };
            var etendu = DwmExtendFrameIntoClientArea(fenetre.Handle, ref marges) == 0;
            var pose = Definir(fenetre, TypeDeFond, FondMica);
            micaPose = etendu && pose;

            Journal.Info($"Fluent : cadre étendu {(etendu ? "oui" : "non")}, Mica {(pose ? "posé" : "refusé")}.");
        }

        var sansCouleur = micaPose ? AucuneCouleur : CouleurParDefaut;
        Definir(fenetre, CouleurDeLaLegende, legende is { } l ? Colorref(l) : sansCouleur);
        Definir(fenetre, CouleurDuTexte, texte is { } t ? Colorref(t) : CouleurParDefaut);
        Definir(fenetre, CouleurDeLaBordure, legende is { } b ? Colorref(b) : sansCouleur);

        return micaPose;
    }

    private static bool Definir(Form fenetre, int attribut, int valeur)
    {
        try
        {
            return DwmSetWindowAttribute(fenetre.Handle, attribut, ref valeur, sizeof(int)) == 0;
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            return false;
        }
    }

    private static int Colorref(Color c) => c.R | (c.G << 8) | (c.B << 16);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(nint fenetre, int attribut, ref int valeur, int taille);

    [DllImport("dwmapi.dll")]
    private static extern int DwmExtendFrameIntoClientArea(nint fenetre, ref Marges marges);

    [StructLayout(LayoutKind.Sequential)]
    private struct Marges
    {
        public int Gauche;
        public int Droite;
        public int Haut;
        public int Bas;
    }
}
