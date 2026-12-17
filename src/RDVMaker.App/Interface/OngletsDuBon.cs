using System.ComponentModel;
using RDVMaker.Navigateur;

namespace RDVMaker.App.Interface;

/// <summary>Des onglets par type de champs : chaque page tient à l'écran, le bon ne se parcourt plus à la molette.</summary>
public sealed class OngletsDuBon : Panel
{
    private readonly BandeDOnglets _bande = new();
    private readonly Panel _corps = new() { Dock = DockStyle.Fill };
    private readonly List<Panel> _pages = [];

    public OngletsDuBon()
    {
        BackColor = Jetons.Papier;
        _corps.BackColor = Jetons.Papier;
        Controls.Add(_corps);
        Controls.Add(_bande);
        _bande.Choisi += (_, rang) => Choisir(rang);
    }

    /// <summary>Le rang de l'onglet affiché, ou -1 tant qu'il n'y en a pas.</summary>
    public int Index { get; private set; } = -1;

    /// <summary>Levé quand un autre onglet s'affiche.</summary>
    public event EventHandler? OngletChoisi;

    /// <summary>La couleur du mode, pour le liseré de l'onglet choisi ; <c>null</c> pour celle du rendez-vous.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color? Accent
    {
        get => _bande.Accent;
        set
        {
            _bande.Accent = value;
            _bande.Invalidate();
        }
    }

    /// <summary>Ajoute un onglet dont la page empile des sections.</summary>
    /// <param name="titre">Le titre de l'onglet.</param>
    /// <param name="sections">Les sections de la page, de haut en bas.</param>
    public void Ajouter(string titre, params Control[] sections)
    {
        var page = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Jetons.Papier, Padding = new Padding(28, 4, 28, 24), Visible = false, AccessibleName = titre };

        for (var i = sections.Length - 1; i >= 0; i--)
        {
            page.Controls.Add(sections[i]);
        }

        _pages.Add(page);
        _corps.Controls.Add(page);
        _bande.Titres.Add(titre);

        if (Index < 0)
        {
            Choisir(0);
        }
    }

    /// <summary>Affiche un onglet, remonté en haut de sa page.</summary>
    /// <param name="rang">Le rang de l'onglet.</param>
    public void Choisir(int rang)
    {
        if (rang < 0 || rang >= _pages.Count)
        {
            return;
        }

        var change = rang != Index;
        Index = rang;
        _bande.Rang = rang;

        for (var i = 0; i < _pages.Count; i++)
        {
            _pages[i].Visible = i == rang;
        }

        _pages[rang].AutoScrollPosition = Point.Empty;
        _bande.Invalidate();

        if (change)
        {
            RDVMaker.Core.Infrastructure.Journal.Info($"Action | onglet | « {_bande.Titres[rang]} »");
            OngletChoisi?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <inheritdoc />
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData is (Keys.Control | Keys.PageDown) or (Keys.Control | Keys.PageUp) && _pages.Count > 1)
        {
            var pas = keyData.HasFlag(Keys.PageDown) ? 1 : -1;
            Choisir((Index + pas + _pages.Count) % _pages.Count);
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private sealed class BandeDOnglets : Control
    {
        private const int Precedent = -2;
        private const int Suivant = -3;
        private const string GlypheGauche = "\uE76B";
        private const string GlypheDroite = "\uE76C";

        private int _survole = -1;

        public BandeDOnglets()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.Selectable, true);
            Dock = DockStyle.Top;
            Height = 52;
            TabStop = true;
            AccessibleRole = AccessibleRole.PageTabList;
            AccessibleName = "Étapes du bon";
        }

        public List<string> Titres { get; } = [];

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Rang { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color? Accent { get; set; }

        public event EventHandler<int>? Choisi;

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Jetons.Surface);
            var accent = Accent ?? Jetons.RendezVous;

            using (var trait = new Pen(Jetons.Trait))
            {
                g.DrawLine(trait, 0, Height - 1, Width, Height - 1);
            }

            DessinerFleche(g, ZoneFleche(Precedent), GlypheGauche, Precedent, Rang > 0);
            DessinerFleche(g, ZoneFleche(Suivant), GlypheDroite, Suivant, Rang < Titres.Count - 1);

            var zones = Zones();

            for (var i = 0; i < zones.Count; i++)
            {
                if (i != Rang)
                {
                    DessinerOnglet(g, zones[i], Titres[i], false, i == _survole, accent);
                }
            }

            if (Rang >= 0 && Rang < zones.Count)
            {
                DessinerOnglet(g, zones[Rang], Titres[Rang], true, false, accent);
            }
        }

        protected override bool IsInputKey(Keys keyData) => keyData is Keys.Left or Keys.Right or Keys.Home or Keys.End || base.IsInputKey(keyData);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            var cible = e.KeyCode switch
            {
                Keys.Right => Rang + 1,
                Keys.Left => Rang - 1,
                Keys.Home => 0,
                Keys.End => Titres.Count - 1,
                _ => Rang,
            };

            if (cible != Rang && cible >= 0 && cible < Titres.Count)
            {
                Choisi?.Invoke(this, cible);
                e.Handled = true;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            var survole = Cible(e.Location);

            Cursor = Actionnable(survole) ? Cursors.Hand : Cursors.Default;

            if (survole != _survole)
            {
                _survole = survole;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _survole = -1;
            Cursor = Cursors.Default;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            var cible = Cible(e.Location);

            if (cible == -1)
            {
                return;
            }

            Focus();

            if (!Actionnable(cible))
            {
                return;
            }

            Choisi?.Invoke(this, cible switch { Precedent => Rang - 1, Suivant => Rang + 1, _ => cible });
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            Invalidate();
        }

        private bool Actionnable(int cible) => cible switch
        {
            Precedent => Rang > 0,
            Suivant => Rang < Titres.Count - 1,
            >= 0 => true,
            _ => false,
        };

        private int Cible(Point point)
        {
            if (ZoneFleche(Precedent).Contains(point))
            {
                return Precedent;
            }

            if (ZoneFleche(Suivant).Contains(point))
            {
                return Suivant;
            }

            return Zones().FindIndex(z => z.Contains(point));
        }

        private void DessinerFleche(Graphics g, Rectangle zone, string glyphe, int cible, bool actif)
        {
            using var chemin = Arrondi(zone, this.Px(6), fermer: true);

            if (actif && cible == _survole)
            {
                using var fond = new SolidBrush(Jetons.Fond);
                g.FillPath(fond, chemin);
            }

            using (var contour = new Pen(actif ? Jetons.Trait : Color.FromArgb(70, Jetons.Trait)))
            {
                g.DrawPath(contour, chemin);
            }

            var couleur = actif ? Jetons.Encre : Melanger(Jetons.EncreDouce, Jetons.Surface, 0.55);
            TextRenderer.DrawText(g, glyphe, Jetons.Icone, zone, couleur, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void DessinerOnglet(Graphics g, Rectangle zone, string titre, bool actif, bool survole, Color accent)
        {
            using var chemin = Arrondi(zone, this.Px(9), fermer: false);

            using (var fond = new SolidBrush(actif ? Jetons.Papier : survole ? Jetons.Surface : Jetons.Fond))
            {
                g.FillPath(fond, chemin);
            }

            using (var contour = new Pen(Jetons.Trait))
            {
                g.DrawPath(contour, chemin);
            }

            if (actif)
            {
                using var liseré = new Pen(accent, this.Px(3));
                g.DrawLine(liseré, zone.X + this.Px(9), zone.Y + (liseré.Width / 2), zone.Right - this.Px(9), zone.Y + (liseré.Width / 2));
            }

            TextRenderer.DrawText(g, titre, actif ? Jetons.CorpsGras : Jetons.Corps, zone, actif ? accent : Jetons.EncreDouce, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);

            if (actif && Focused)
            {
                ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(zone, -this.Px(6), -this.Px(8)));
            }
        }

        private static Color Melanger(Color devant, Color fond, double part) => Color.FromArgb(
            (int)((devant.R * (1 - part)) + (fond.R * part)),
            (int)((devant.G * (1 - part)) + (fond.G * part)),
            (int)((devant.B * (1 - part)) + (fond.B * part)));

        private System.Drawing.Drawing2D.GraphicsPath Arrondi(Rectangle zone, int rayon, bool fermer)
        {
            var chemin = new System.Drawing.Drawing2D.GraphicsPath();
            var d = rayon * 2;

            if (fermer)
            {
                chemin.AddArc(zone.X, zone.Y, d, d, 180, 90);
                chemin.AddArc(zone.Right - d, zone.Y, d, d, 270, 90);
                chemin.AddArc(zone.Right - d, zone.Bottom - d, d, d, 0, 90);
                chemin.AddArc(zone.X, zone.Bottom - d, d, d, 90, 90);
                chemin.CloseFigure();
            }
            else
            {
                chemin.AddLine(zone.X, zone.Bottom, zone.X, zone.Y + rayon);
                chemin.AddArc(zone.X, zone.Y, d, d, 180, 90);
                chemin.AddArc(zone.Right - d, zone.Y, d, d, 270, 90);
                chemin.AddLine(zone.Right, zone.Y + rayon, zone.Right, zone.Bottom);
            }

            return chemin;
        }

        private int Depart()
        {
            var remplissage = Remplissage();
            var total = Fixe() + (Titres.Count * remplissage);

            return Math.Max(this.Px(28), (Width - total) / 2);
        }

        private int Fixe()
        {
            var fixe = (2 * (this.Px(34) + this.Px(14))) - this.Px(5) + (Titres.Count * this.Px(5));

            foreach (var titre in Titres)
            {
                fixe += TextRenderer.MeasureText(titre, Jetons.CorpsGras).Width;
            }

            return fixe;
        }

        private int Remplissage()
        {
            if (Titres.Count == 0)
            {
                return 0;
            }

            var disponible = Width - (2 * this.Px(28));

            return Math.Clamp((disponible - Fixe()) / Titres.Count, this.Px(20), this.Px(52));
        }

        private Rectangle ZoneFleche(int cible)
        {
            var cote = this.Px(34);
            var y = (Height - cote) / 2;

            if (cible == Precedent)
            {
                return new Rectangle(Depart(), y, cote, cote);
            }

            var zones = Zones();
            var x = zones.Count > 0 ? zones[^1].Right + this.Px(14) : Depart() + cote + this.Px(14);

            return new Rectangle(x, y, cote, cote);
        }

        private List<Rectangle> Zones()
        {
            var zones = new List<Rectangle>(Titres.Count);
            var x = Depart() + this.Px(34) + this.Px(14);
            var remplissage = Remplissage();

            for (var i = 0; i < Titres.Count; i++)
            {
                var largeur = TextRenderer.MeasureText(Titres[i], Jetons.CorpsGras).Width + remplissage;
                var haut = i == Rang ? this.Px(7) : this.Px(13);
                var bas = i == Rang ? Height : Height - 1;
                zones.Add(new Rectangle(x, haut, largeur, bas - haut));
                x += largeur + this.Px(5);
            }

            return zones;
        }
    }
}
