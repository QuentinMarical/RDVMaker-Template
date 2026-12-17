using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace RDVMaker.App.Controles;

/// <summary>
/// Donne des bords arrondis à tous les champs que l'on remplit — zones de texte, listes
/// déroulantes, compteurs, sélecteurs de date, listes —, sans jamais les déplacer ni les
/// envelopper.
/// </summary>
internal static class ChampsArrondis
{
    private const int EmSetMargins = 0xD3;
    private const int EcLeftMargin = 1;
    private const int EcRightMargin = 2;
    private const int Rayon = 6;
    private const int MargeTexte = 6;

    private static readonly ConditionalWeakTable<Control, object> Decores = new();
    private static readonly ConditionalWeakTable<Control, object> ParentsSuivis = new();

    /// <summary>Le champ est-il arrondi par ce mécanisme ? Le thème ne doit alors plus lui rendre sa bordure carrée.</summary>
    public static bool EstDecore(Control champ) => Decores.TryGetValue(champ, out _);

    /// <summary>Arrondit tous les champs de la descendance de <paramref name="racine"/> qui ne le sont pas encore.</summary>
    public static void Appliquer(Control racine)
    {
        foreach (Control enfant in racine.Controls)
        {
            if (EstChamp(enfant))
            {
                Decorer(enfant);
            }

            Appliquer(enfant);
        }
    }

    private static bool EstChamp(Control controle) =>
        controle.Parent is not null
        && controle.Parent is not ChampArrondi
        && controle.Parent is not ToolStrip
        && (controle is TextBox or ComboBox or NumericUpDown or DateTimePicker or ListBox or ListView)
        && !Decores.TryGetValue(controle, out _);

    private static void Decorer(Control champ)
    {
        Decores.Add(champ, new object());

        var tailleAvant = champ.Size;

        switch (champ)
        {
            case TextBox texte:
                texte.BorderStyle = BorderStyle.None;

                if (!texte.Multiline)
                {
                    texte.AutoSize = false;
                    texte.Size = tailleAvant;
                }

                break;
            case NumericUpDown compteur:
                compteur.BorderStyle = BorderStyle.None;
                compteur.AutoSize = false;
                compteur.Size = tailleAvant;
                break;
            case ListBox liste:
                liste.BorderStyle = BorderStyle.None;
                break;
            case ListView vue:
                vue.BorderStyle = BorderStyle.None;
                break;
        }

        champ.SizeChanged += (_, _) => Rogner(champ);
        champ.HandleCreated += (_, _) =>
        {
            Rogner(champ);
            PoserLesMarges(champ);
            Theme.AppliquerThemeNatif(champ);
        };
        champ.EnabledChanged += (_, _) => Redessiner(champ);
        champ.GotFocus += (_, _) => Redessiner(champ);
        champ.LostFocus += (_, _) => Redessiner(champ);
        champ.VisibleChanged += (_, _) => Redessiner(champ);
        champ.LocationChanged += (_, _) => Redessiner(champ);

        Rogner(champ);

        if (champ.IsHandleCreated)
        {
            PoserLesMarges(champ);
            Theme.AppliquerThemeNatif(champ);
        }

        Suivre(champ.Parent!);
        champ.Parent!.Invalidate();
    }

    /// <summary>L'épaisseur de la bordure native que la région doit couvrir : deux pixels sur une liste déroulante, un sur le reste.</summary>
    private static int Anneau(Control champ) => champ switch
    {
        ComboBox { DropDownStyle: ComboBoxStyle.DropDownList } => 2,
        ComboBox or DateTimePicker => 3,
        _ => 1,
    };

    private static void Rogner(Control champ)
    {
        var anneau = Anneau(champ);
        var largeur = champ.Width - (2 * anneau);
        var hauteur = champ.Height - (2 * anneau);

        if (largeur < 8 || hauteur < 8)
        {
            return;
        }

        var rayon = Math.Max(1, champ.DeviceDpi * Rayon / 96 - anneau);
        using var chemin = Chemin(new Rectangle(anneau, anneau, largeur, hauteur), rayon);
        champ.Region = new Region(chemin);
        champ.Parent?.Invalidate(Zone(champ));
    }

    /// <summary>Une marge de chaque côté du texte : sans elle, le texte colle au trait arrondi.</summary>
    private static void PoserLesMarges(Control champ)
    {
        if (champ is not TextBox texte)
        {
            return;
        }

        var marge = champ.DeviceDpi * MargeTexte / 96;
        SendMessage(texte.Handle, EmSetMargins, EcLeftMargin | EcRightMargin, (IntPtr)((marge << 16) | marge));
    }

    private static Rectangle Zone(Control champ)
    {
        var zone = champ.Bounds;
        zone.Inflate(3, 3);
        return zone;
    }

    private static void Redessiner(Control champ) => champ.Parent?.Invalidate(Zone(champ));

    private static void Suivre(Control parent)
    {
        if (ParentsSuivis.TryGetValue(parent, out _))
        {
            return;
        }

        ParentsSuivis.Add(parent, new object());

        typeof(Control)
            .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?.SetValue(parent, true);

        parent.Paint += (_, e) => Cadres(parent, e);
    }

    private static void Cadres(Control parent, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        foreach (Control enfant in parent.Controls)
        {
            if (!enfant.Visible || !Decores.TryGetValue(enfant, out _) || !Zone(enfant).IntersectsWith(e.ClipRectangle))
            {
                continue;
            }

            Cadre(g, enfant);
        }
    }

    private static void Cadre(Graphics g, Control champ)
    {
        var actif = champ.Enabled;
        var focus = actif && champ.ContainsFocus;
        var zone = new Rectangle(champ.Left, champ.Top, champ.Width - 1, champ.Height - 1);
        var rayon = Math.Max(2, champ.DeviceDpi * Rayon / 96);

        using var chemin = Chemin(zone, rayon);

        using (var fond = new SolidBrush(actif ? Theme.FondChamp : Theme.Fond))
        {
            g.FillPath(fond, chemin);
        }

        using var trait = new Pen(
            focus ? Theme.Coordinateur : Color.FromArgb(actif ? 140 : 80, Theme.TexteSecondaire),
            focus ? 1.6F : 1F);
        g.DrawPath(trait, chemin);
    }

    private static GraphicsPath Chemin(Rectangle zone, int rayon)
    {
        var d = Math.Min(rayon * 2, Math.Min(zone.Width, zone.Height));
        var chemin = new GraphicsPath();

        if (d < 1)
        {
            chemin.AddRectangle(new Rectangle(zone.X, zone.Y, Math.Max(zone.Width, 1), Math.Max(zone.Height, 1)));

            return chemin;
        }

        chemin.AddArc(zone.X, zone.Y, d, d, 180, 90);
        chemin.AddArc(zone.Right - d, zone.Y, d, d, 270, 90);
        chemin.AddArc(zone.Right - d, zone.Bottom - d, d, d, 0, 90);
        chemin.AddArc(zone.X, zone.Bottom - d, d, d, 90, 90);
        chemin.CloseFigure();

        return chemin;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr fenetre, int message, int parametreMot, IntPtr parametreLong);
}
