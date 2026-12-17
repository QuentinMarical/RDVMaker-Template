using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace RDVMaker.Navigateur.Controles;

/// <summary>Un filet de chargement indéterminé : un segment qui court sur toute la largeur.</summary>
public sealed class BarreDeChargement : Control
{
    private const int PasEnPixels = 7;

    private readonly System.Windows.Forms.Timer _minuteur = new() { Interval = 16 };

    private bool _actif;
    private float _position;

    public BarreDeChargement()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
            | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor,
            true);

        Height = this.Px(4);
        TabStop = false;
        _minuteur.Tick += (_, _) =>
        {
            _position += PasEnPixels;

            if (_position > Width)
            {
                _position = -LargeurDuSegment();
            }

            Invalidate();
        };
    }

    /// <summary>Le chargement est en cours : le filet s'anime. Au repos il ne dessine rien.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Actif
    {
        get => _actif;
        set
        {
            if (_actif == value)
            {
                return;
            }

            _actif = value;
            _position = -LargeurDuSegment();
            _minuteur.Enabled = value;
            Invalidate();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _minuteur.Dispose();
        }

        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? ThemeNavigateur.FondSection);

        if (!_actif || Width <= 0)
        {
            return;
        }

        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var piste = new SolidBrush(ThemeNavigateur.Bordure))
        {
            g.FillRectangle(piste, 0, 0, Width, Height);
        }

        using var segment = new SolidBrush(ThemeNavigateur.Coordinateur);
        using var forme = Arrondi(new RectangleF(_position, 0, LargeurDuSegment(), Height));
        g.FillPath(segment, forme);
    }

    /// <summary>Le segment fait un tiers de la largeur : assez long pour se voir de loin, assez court pour qu'on voie qu'il avance.</summary>
    private float LargeurDuSegment() => Math.Max(60F, Width / 3F);

    private static GraphicsPath Arrondi(RectangleF zone)
    {
        var chemin = new GraphicsPath();
        var d = zone.Height;

        chemin.AddArc(zone.X, zone.Y, d, d, 90, 180);
        chemin.AddArc(zone.Right - d, zone.Y, d, d, 270, 180);
        chemin.CloseFigure();

        return chemin;
    }
}
