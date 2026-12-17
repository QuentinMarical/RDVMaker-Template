using System.Drawing.Text;
using System.Runtime.CompilerServices;

namespace RDVMaker.Navigateur.Controles;

/// <summary>La seule famille d'icônes de l'interface : Segoe Fluent Icons, ou Segoe MDL2 Assets aux mêmes points de code.</summary>
public static class Icones
{
    /// <summary>Enregistrer (disquette).</summary>
    public const string Enregistrer = "";

    /// <summary>Notes, commentaires.</summary>
    public const string Notes = "";

    /// <summary>Lire, télécharger depuis la fiche.</summary>
    public const string Lire = "";

    /// <summary>Ouvrir le volet latéral.</summary>
    public const string OuvrirVolet = "";

    /// <summary>Fermer le volet latéral.</summary>
    public const string FermerVolet = "";

    /// <summary>Coche.</summary>
    public const string Coche = "";

    /// <summary>Avertissement.</summary>
    public const string Alerte = "";

    /// <summary>Page précédente.</summary>
    public const string Retour = "";

    /// <summary>Page suivante.</summary>
    public const string Avance = "";

    /// <summary>Accueil.</summary>
    public const string Accueil = "";

    private static readonly ConditionalWeakTable<ButtonBase, string> Glyphes = new();

    /// <summary>Le nom de la police d'icônes installée, ou <c>null</c> quand le poste n'en a aucune.</summary>
    public static string? Famille { get; } = Trouver();

    /// <summary>La police d'icônes à cette taille, ou <c>null</c> sans police d'icônes.</summary>
    /// <param name="taille">La taille en points.</param>
    public static Font? Police(float taille) => Famille is null ? null : new Font(Famille, taille);

    /// <summary>Pose une icône à côté du texte d'un bouton, redessinée à chaque changement de couleur, d'état ou d'échelle.</summary>
    /// <param name="bouton">Le bouton.</param>
    /// <param name="glyphe">Le point de code de l'icône.</param>
    public static void Poser(ButtonBase bouton, string glyphe)
    {
        if (Famille is null)
        {
            return;
        }

        bouton.TextImageRelation = TextImageRelation.ImageBeforeText;
        var nouveau = !Glyphes.TryGetValue(bouton, out _);
        Glyphes.AddOrUpdate(bouton, glyphe);
        Peindre(bouton);

        if (nouveau)
        {
            bouton.ForeColorChanged += (_, _) => Peindre(bouton);
            bouton.EnabledChanged += (_, _) => Peindre(bouton);
            bouton.DpiChangedAfterParent += (_, _) => Peindre(bouton);
        }
    }

    /// <summary>Pose une icône seule sur un bouton ; le texte de repli reste sur un poste sans police d'icônes.</summary>
    /// <param name="bouton">Le bouton.</param>
    /// <param name="glyphe">Le point de code de l'icône.</param>
    /// <param name="nom">Ce que le bouton fait, pour l'info-bulle et les lecteurs d'écran.</param>
    public static void PoserSeule(ButtonBase bouton, string glyphe, string nom)
    {
        bouton.AccessibleName = nom;

        if (Famille is null)
        {
            return;
        }

        bouton.Text = string.Empty;
        bouton.ImageAlign = ContentAlignment.MiddleCenter;
        Poser(bouton, glyphe);
    }

    /// <summary>Dessine une icône à la taille du texte du contrôle.</summary>
    /// <param name="g">La surface.</param>
    /// <param name="glyphe">Le point de code de l'icône.</param>
    /// <param name="zone">Le rectangle où la centrer.</param>
    /// <param name="couleur">L'encre.</param>
    /// <param name="taille">La taille en points.</param>
    /// <returns><c>false</c> sans police d'icônes : à l'appelant d'écrire son repli.</returns>
    public static bool Dessiner(Graphics g, string glyphe, Rectangle zone, Color couleur, float taille)
    {
        using var police = Police(taille);

        if (police is null)
        {
            return false;
        }

        TextRenderer.DrawText(g, glyphe, police, zone, couleur, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        return true;
    }

    private static void Peindre(ButtonBase bouton)
    {
        if (!Glyphes.TryGetValue(bouton, out var glyphe) || Famille is null)
        {
            return;
        }

        var cote = (int)Math.Round(16 * bouton.DeviceDpi / 96.0);
        var image = new Bitmap(cote, cote);

        using (var g = Graphics.FromImage(image))
        using (var police = new Font(Famille, cote * 0.75F, GraphicsUnit.Pixel))
        using (var encre = new SolidBrush(bouton.Enabled ? bouton.ForeColor : SystemColors.GrayText))
        using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
        {
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.DrawString(glyphe, police, encre, new RectangleF(0, 0, cote, cote), format);
        }

        var ancienne = bouton.Image;
        bouton.Image = image;
        ancienne?.Dispose();
    }

    private static string? Trouver()
    {
        using var installees = new InstalledFontCollection();

        foreach (var nom in new[] { "Segoe Fluent Icons", "Segoe MDL2 Assets" })
        {
            if (installees.Families.Any(f => string.Equals(f.Name, nom, StringComparison.OrdinalIgnoreCase)))
            {
                return nom;
            }
        }

        return null;
    }
}
