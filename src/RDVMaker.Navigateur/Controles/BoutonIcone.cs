using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace RDVMaker.Navigateur.Controles;

/// <summary>L'aspect d'un <see cref="BoutonIcone"/>.</summary>
public enum StyleBouton
{
    Discret,
    Contour,
    Plein,
}

/// <summary>Un bouton d'icône à plat : un glyphe seul, dans un rond qui n'apparaît qu'au survol.</summary>
public sealed class BoutonIcone : Control
{
    private bool _survol;
    private bool _enfonce;

    /// <summary>La couleur du bouton ; <c>null</c> pour la couleur d accent.</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color? Accent { get; set; }

    public BoutonIcone()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
            | ControlStyles.UserPaint | ControlStyles.Selectable | ControlStyles.StandardClick,
            true);

        Size = new Size(34, 30);
        TabStop = false;
        Cursor = Cursors.Hand;
    }

    /// <summary>Le glyphe de la police d'icônes de Windows.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Glyphe { get; set; } = string.Empty;

    /// <summary>Le caractère qui le remplace sur un poste sans cette police : sans lui, le bouton montrerait un carré vide.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Repli { get; set; } = string.Empty;

    /// <summary>Le style d'un bouton rond : <see cref="StyleBouton.Discret"/> sans fond au repos, <see cref="StyleBouton.Contour"/> cerclé comme une pastille d'étape à venir, <see cref="StyleBouton.Plein"/> rempli comme l'étape en cours.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public StyleBouton Style { get; set; } = StyleBouton.Discret;

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        Cursor = Enabled ? Cursors.Hand : Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _survol = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _survol = false;
        _enfonce = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        _enfonce = true;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _enfonce = false;
        Invalidate();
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

        var diametre = Math.Min(Width, Height) - 2;
        var rond = new Rectangle((Width - diametre) / 2, (Height - diametre) / 2, diametre, diametre);

        var accent = Accent ?? ThemeNavigateur.Coordinateur;
        var couleur = Enabled ? accent : ThemeNavigateur.Bordure;
        var plein = Style == StyleBouton.Plein;

        if (plein || (Enabled && (_survol || _enfonce)))
        {
            var opacite = plein ? (_enfonce ? 255 : _survol ? 225 : 255) : (_enfonce ? 70 : 38);
            using var fond = new SolidBrush(plein ? Color.FromArgb(opacite, couleur) : Color.FromArgb(opacite, accent));
            g.FillEllipse(fond, rond);
        }

        if (Style != StyleBouton.Discret)
        {
            using var contour = new Pen(couleur, 2F);
            g.DrawEllipse(contour, rond);
        }

        var encre = !Enabled
            ? Color.FromArgb(150, ThemeNavigateur.TexteSecondaire)
            : plein ? ThemeNavigateur.TexteLisibleSur(couleur) : _survol || Style == StyleBouton.Contour ? accent : ThemeNavigateur.Texte;
        if (!Icones.Dessiner(g, Glyphe, rond, encre, 11F))
        {
            using var police = new Font("Segoe UI", 12F, FontStyle.Bold);
            TextRenderer.DrawText(g, Repli, police, rond, encre, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }
    }
}
