using System.Drawing.Drawing2D;

namespace RDVMaker.Navigateur.Controles;

/// <summary>
/// Un champ de saisie aux bords arrondis, qui se souligne de la couleur du rôle quand il a le
/// focus.
/// </summary>
public sealed class ChampArrondi : Control
{
    private readonly TextBox _texte;

    public ChampArrondi(TextBox texte)
    {
        _texte = texte;

        SetStyle(
            ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
            | ControlStyles.UserPaint | ControlStyles.ContainerControl,
            true);

        texte.BorderStyle = BorderStyle.None;
        texte.Dock = DockStyle.None;
        texte.BackColor = texte.Enabled ? ThemeNavigateur.FondChamp : ThemeNavigateur.Fond;
        texte.GotFocus += (_, _) => Invalidate();
        texte.LostFocus += (_, _) => Invalidate();
        texte.EnabledChanged += (_, _) =>
        {
            texte.BackColor = texte.Enabled ? ThemeNavigateur.FondChamp : ThemeNavigateur.Fond;
            Invalidate();
        };
        Controls.Add(texte);
        Height = 30;
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);

        var hauteur = _texte.PreferredHeight;
        _texte.SetBounds(12, Math.Max(0, (Height - hauteur) / 2), Math.Max(10, Width - 24), hauteur);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (Width < 4 || Height < 4)
        {
            return;
        }

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(FondEffectif.De(this));

        var zone = new Rectangle(0, 0, Width - 1, Height - 1);
        var d = Math.Min(zone.Height, 12);

        using var chemin = new GraphicsPath();
        chemin.AddArc(zone.X, zone.Y, d, d, 180, 90);
        chemin.AddArc(zone.Right - d, zone.Y, d, d, 270, 90);
        chemin.AddArc(zone.Right - d, zone.Bottom - d, d, d, 0, 90);
        chemin.AddArc(zone.X, zone.Bottom - d, d, d, 90, 90);
        chemin.CloseFigure();

        var actif = _texte.Enabled;

        using (var fond = new SolidBrush(actif ? ThemeNavigateur.FondChamp : ThemeNavigateur.Fond))
        {
            g.FillPath(fond, chemin);
        }

        using var trait = new Pen(
            actif && _texte.Focused ? ThemeNavigateur.Coordinateur : Color.FromArgb(actif ? 140 : 80, ThemeNavigateur.TexteSecondaire),
            actif && _texte.Focused ? 1.6F : 1F);
        g.DrawPath(trait, chemin);
    }
}
