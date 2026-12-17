using System.Drawing.Drawing2D;

namespace RDVMaker.App.Interface;

/// <summary>Le cadre arrondi d'un champ de saisie en Fluent : un filet de 1 px aux coins de 4 px, et un trait d'accent de 2 px en bas quand le champ a le focus.</summary>
public sealed class CadreDeSaisie : Panel
{
    private const int Rayon = 4;
    private const int Marge = 5;

    private readonly Control _champ;
    private readonly bool _liste;
    private readonly Panel? _decoupe;
    private bool _survol;

    /// <param name="champ">La zone de texte ou la liste à entourer.</param>
    public CadreDeSaisie(Control champ)
    {
        ArgumentNullException.ThrowIfNull(champ);
        _champ = champ;
        _liste = champ is ComboBox;
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        BackColor = Color.Transparent;
        Margin = new Padding(0);
        if (_liste)
        {
            _decoupe = new Panel { BackColor = Jetons.Surface };
            Controls.Add(_decoupe);
            _decoupe.Controls.Add(champ);
        }
        else
        {
            Controls.Add(champ);
        }


        if (champ is TextBox zone)
        {
            zone.BorderStyle = BorderStyle.None;
        }

        champ.BackColor = Jetons.Surface;
        champ.Enter += (_, _) => Invalidate();
        champ.Leave += (_, _) => Invalidate();
        champ.MouseEnter += (_, _) => Survoler(true);
        champ.MouseLeave += (_, _) => Survoler(false);
        MouseEnter += (_, _) => Survoler(true);
        MouseLeave += (_, _) => Survoler(false);
        Click += (_, _) => champ.Focus();
        Disposed += (_, _) => champ.Dispose();
        Height = champ is TextBox { Multiline: true } ? champ.Height + (2 * Marge) : 24;
        Ajuster();
    }

    /// <summary>Le champ entouré.</summary>
    public Control Champ => _champ;

    /// <inheritdoc />
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        Ajuster();
    }

    /// <inheritdoc />
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        Ajuster();
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var graphique = e.Graphics;
        graphique.SmoothingMode = SmoothingMode.AntiAlias;
        var zone = new Rectangle(0, 0, Width - 1, Height - 1);
        using var contour = Arrondi(zone, LogicalToDeviceUnits(Rayon));
        using var fond = new SolidBrush(_champ.BackColor);
        graphique.FillPath(fond, contour);
        var actif = _champ.Focused || _champ.ContainsFocus || (FindForm()?.ActiveControl == _champ);
        using var filet = new Pen(_survol && !actif ? Jetons.EncreDouce : Jetons.Trait);
        graphique.DrawPath(filet, contour);

        if (!actif)
        {
            return;
        }

        graphique.SetClip(contour);
        using var accent = new SolidBrush(Jetons.RendezVous);
        graphique.FillRectangle(accent, 0, Height - LogicalToDeviceUnits(3), Width, LogicalToDeviceUnits(2));
        graphique.ResetClip();
    }

    private void Ajuster()
    {
        var marge = LogicalToDeviceUnits(Marge);
        var bord = LogicalToDeviceUnits(2);

        if (_decoupe is not null)
        {
            var cible = _champ.PreferredSize.Height + (2 * bord) - 2;

            if (Height != cible)
            {
                Height = cible;
            }

            _decoupe.SetBounds(bord, bord, Math.Max(1, Width - (2 * bord)), Math.Max(1, Height - (2 * bord)));
            _champ.SetBounds(-1, -1, _decoupe.Width + 2, _champ.Height);
            return;
        }

        if (_champ is TextBox { Multiline: false })
        {
            var cible = _champ.PreferredSize.Height + (2 * marge);

            if (Height != cible)
            {
                Height = cible;
            }
        }

        var libre = Math.Max(1, Height - (2 * marge));
        var utile = _champ is TextBox { Multiline: false } ? Math.Min(libre, _champ.PreferredSize.Height) : libre;
        _champ.SetBounds(LogicalToDeviceUnits(8), (Height - utile) / 2, Math.Max(1, Width - (2 * LogicalToDeviceUnits(8))), utile);
    }

    private void Survoler(bool dessus)
    {
        if (_survol == dessus)
        {
            return;
        }

        _survol = dessus;
        Invalidate();
    }

    private static GraphicsPath Arrondi(Rectangle zone, int rayon)
    {
        var diametre = rayon * 2;
        var chemin = new GraphicsPath();
        chemin.AddArc(zone.X, zone.Y, diametre, diametre, 180, 90);
        chemin.AddArc(zone.Right - diametre, zone.Y, diametre, diametre, 270, 90);
        chemin.AddArc(zone.Right - diametre, zone.Bottom - diametre, diametre, diametre, 0, 90);
        chemin.AddArc(zone.X, zone.Bottom - diametre, diametre, diametre, 90, 90);
        chemin.CloseFigure();
        return chemin;
    }
}
