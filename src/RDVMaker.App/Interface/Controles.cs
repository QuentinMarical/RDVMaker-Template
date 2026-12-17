using System.Drawing.Drawing2D;
using RDVMaker.Navigateur;

namespace RDVMaker.App.Interface;

/// <summary>Un bouton plat : plein pour l'action principale d'un écran, filaire pour les autres.</summary>
public sealed class Bouton : Button
{
    /// <param name="texte">Le libellé, qui dit ce que fait le bouton.</param>
    /// <param name="principal"><c>true</c> pour l'action principale.</param>
    /// <param name="accent">La couleur du mode courant.</param>
    public Bouton(string texte, bool principal, Color accent)
    {
        Text = texte;
        Principal = principal;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(14, 6, 14, 6);
        Margin = new Padding(0, 0, 8, 0);
        FlatStyle = FlatStyle.Flat;
        Cursor = Cursors.Hand;
        Font = principal ? Jetons.CorpsGras : Jetons.Corps;
        Colorer(accent);
    }

    /// <summary>Le bouton porte-t-il l'action principale ?</summary>
    public bool Principal { get; }

    /// <summary>Repeint le bouton dans la couleur du mode.</summary>
    /// <param name="accent">La couleur du mode courant.</param>
    public void Colorer(Color accent)
    {
        FlatAppearance.BorderSize = 1;
        FlatAppearance.BorderColor = Principal ? accent : Jetons.Trait;
        BackColor = Principal ? accent : Jetons.Surface;
        ForeColor = Principal ? Jetons.LisibleSur(accent) : Jetons.Encre;
        FlatAppearance.MouseOverBackColor = Principal ? ControlPaint.Dark(accent, 0.05F) : Jetons.Fond;
        _accent = accent;
        Invalidate();
    }

    private Color _accent;

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);

        if (Enabled)
        {
            Colorer(_accent);
            return;
        }

        FlatAppearance.BorderColor = Jetons.Trait;
        BackColor = Jetons.Fond;
        ForeColor = Jetons.EncreDouce;
    }

    private bool _survole;
    private bool _enfonce;

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _survole = true;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _survole = false;
        _enfonce = false;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        base.OnMouseDown(mevent);
        _enfonce = true;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        base.OnMouseUp(mevent);
        _enfonce = false;
        Invalidate();
    }

    /// <summary>Le bouton Fluent : coins de 4 px, trait d'un pixel et anneau de focus à la couleur du mode, dessinés lissés.</summary>
    private void PeindreFluent(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Jetons.Fond);

        var rayon = Math.Max(4, RDVMaker.Navigateur.Echelle.Px(this, 4));
        var zone = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
        var fond = !Enabled ? Jetons.Fond : _enfonce ? ControlPaint.Dark(BackColor, 0.1F) : _survole ? FlatAppearance.MouseOverBackColor : BackColor;
        var texte = Enabled ? ForeColor : Jetons.EncreDouce;

        using (var chemin = Arrondi(zone, rayon))
        using (var pinceau = new SolidBrush(fond))
        using (var trait = new Pen(Enabled ? FlatAppearance.BorderColor : Jetons.Trait, 1))
        {
            g.FillPath(pinceau, chemin);
            g.DrawPath(trait, chemin);
        }

        if (Focused && ShowFocusCues && Enabled)
        {
            var epaisseur = Math.Max(2, RDVMaker.Navigateur.Echelle.Px(this, 2));
            var anneau = RectangleF.Inflate(zone, -epaisseur / 2F, -epaisseur / 2F);

            using var chemin = Arrondi(anneau, Math.Max(2, rayon - 1));
            using var contour = new Pen(Principal ? Jetons.Encre : _accent, epaisseur);
            g.DrawPath(contour, chemin);
        }

        TextRenderer.DrawText(
            g,
            Text,
            Font,
            ClientRectangle,
            texte,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
    }

    private static GraphicsPath Arrondi(RectangleF zone, int rayon)
    {
        var d = rayon * 2F;
        var chemin = new GraphicsPath();
        chemin.AddArc(zone.X, zone.Y, d, d, 180, 90);
        chemin.AddArc(zone.Right - d, zone.Y, d, d, 270, 90);
        chemin.AddArc(zone.Right - d, zone.Bottom - d, d, d, 0, 90);
        chemin.AddArc(zone.X, zone.Bottom - d, d, d, 90, 90);
        chemin.CloseFigure();

        return chemin;
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs pevent)
    {
        if (Jetons.Fluent)
        {
            PeindreFluent(pevent.Graphics);

            return;
        }

        base.OnPaint(pevent);

        if (!Enabled)
        {
            using (var fond = new SolidBrush(Jetons.Fond))
            {
                pevent.Graphics.FillRectangle(fond, ClientRectangle);
            }

            using (var trait = new Pen(Jetons.Trait))
            {
                pevent.Graphics.DrawRectangle(trait, 0, 0, Width - 1, Height - 1);
            }

            TextRenderer.DrawText(
                pevent.Graphics,
                Text,
                Font,
                ClientRectangle,
                Jetons.EncreDouce,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

            return;
        }

        if (Focused && ShowFocusCues)
        {
            var epaisseur = Math.Max(2, RDVMaker.Navigateur.Echelle.Px(this, 2));
            using var contour = new Pen(Principal ? Jetons.Encre : _accent, epaisseur);
            pevent.Graphics.DrawRectangle(contour, epaisseur / 2, epaisseur / 2, Width - epaisseur, Height - epaisseur);
        }
    }

    /// <inheritdoc />
    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        Invalidate();
    }
}

/// <summary>Les écrans de l'application.</summary>
public enum Ecran
{
    RendezVous,
    Journal,
    Listes,
    Reglages,
}

/// <summary>Le rail des modes, sur le bord gauche : un onglet par mode, le mode actif marqué d'un liseré à sa couleur.</summary>
public sealed class RailDesModes : Control
{
    private const int HauteurOnglet = 92;

    private readonly (Ecran Mode, string Glyphe, string Libelle)[] _onglets =
    [
        (Ecran.RendezVous, "", "Rendez-vous"),
        (Ecran.Journal, "", "Journal"),
        (Ecran.Listes, "", "Listes"),
        (Ecran.Reglages, "", "Réglages"),
    ];

    private int _survole = -1;

    public RailDesModes()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.Selectable, true);
        Width = 88;
        Dock = DockStyle.Left;
        Cursor = Cursors.Hand;
        TabStop = true;
        AccessibleRole = AccessibleRole.PageTabList;
        AccessibleName = "Modes";
    }

    /// <summary>Le mode affiché.</summary>
    public Ecran Mode { get; private set; }

    /// <summary>Levé quand le technicien choisit un autre mode.</summary>
    public event EventHandler<Ecran>? ModeChoisi;

    /// <summary>Marque un mode comme actif sans lever l'événement.</summary>
    /// <param name="mode">Le mode à marquer.</param>
    public void Marquer(Ecran mode)
    {
        Mode = mode;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var mica = Jetons.MicaActif;

        if (mica)
        {
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.CompositingMode = CompositingMode.SourceCopy;
            g.Clear(Color.FromArgb(0, 0, 0, 0));
            g.CompositingMode = CompositingMode.SourceOver;
        }
        else
        {
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Jetons.Rail);
        }

        for (var i = 0; i < _onglets.Length; i++)
        {
            var (mode, glyphe, libelle) = _onglets[i];
            var zone = new Rectangle(0, this.Px(24) + (i * this.Px(HauteurOnglet)), Width, this.Px(HauteurOnglet));
            var actif = mode == Mode;
            var couleur = Jetons.RendezVous;

            if (actif || i == _survole)
            {
                using var fond = new SolidBrush(Color.FromArgb(actif ? 40 : 20, mica ? Jetons.Encre : Color.White));
                g.FillRectangle(fond, zone);
            }

            if (actif)
            {
                using var liseré = new SolidBrush(couleur);
                g.FillRectangle(liseré, zone.X, zone.Y, this.Px(4), zone.Height);
            }

            var texte = mica ? (actif ? Jetons.Encre : Jetons.EncreDouce) : (actif ? Jetons.TexteRailActif : Jetons.TexteRail);
            Ecrire(g, glyphe, Jetons.Icone, new Rectangle(zone.X, zone.Y + this.Px(16), zone.Width, this.Px(30)), texte, mica);
            Ecrire(g, libelle, Jetons.Petit, new Rectangle(zone.X, zone.Y + this.Px(54), zone.Width, this.Px(22)), texte, mica);

            if (Focused && actif)
            {
                ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(zone, -6, -6));
            }
        }
    }

    private static void Ecrire(Graphics g, string texte, Font police, Rectangle zone, Color couleur, bool gdiPlus)
    {
        if (!gdiPlus)
        {
            TextRenderer.DrawText(g, texte, police, zone, couleur, TextFormatFlags.HorizontalCenter);

            return;
        }

        using var pinceau = new SolidBrush(couleur);
        using var format = new StringFormat(StringFormat.GenericTypographic) { Alignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap };
        g.DrawString(texte, police, pinceau, zone, format);
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var survole = Rang(e.Y);

        if (survole != _survole)
        {
            _survole = survole;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _survole = -1;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);

        if (Rang(e.Y) is var rang and >= 0)
        {
            Choisir(_onglets[rang].Mode);
        }
    }

    /// <inheritdoc />
    protected override bool IsInputKey(Keys keyData) => keyData is Keys.Up or Keys.Down || base.IsInputKey(keyData);

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.KeyCode is Keys.Up or Keys.Down)
        {
            var rang = Array.FindIndex(_onglets, o => o.Mode == Mode) + (e.KeyCode == Keys.Down ? 1 : -1);
            Choisir(_onglets[(rang + _onglets.Length) % _onglets.Length].Mode);
        }
    }

    /// <inheritdoc />
    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        Invalidate();
    }

    private void Choisir(Ecran mode)
    {
        if (mode == Mode)
        {
            return;
        }

        Marquer(mode);
        AccessibleDescription = $"Écran {mode}";
        ModeChoisi?.Invoke(this, mode);
    }

    private int Rang(int y)
    {
        var rang = (y - this.Px(24)) / this.Px(HauteurOnglet);

        return y >= this.Px(24) && rang < _onglets.Length ? rang : -1;
    }
}

/// <summary>L'en-tête du bon : le numéro du ticket en grand, la pastille du compte et ce que le bon décrit.</summary>
public sealed class EnTeteDuBon : Panel
{
    private readonly Label _ticket = new() { AutoSize = true, Font = Jetons.Ticket, Text = "—", Margin = new Padding(0) };
    private readonly Label _compte = new() { AutoSize = true, Font = Jetons.CorpsGras, Padding = new Padding(8, 3, 8, 3), Margin = new Padding(14, 10, 0, 0) };
    private readonly Label _objet = new() { AutoSize = true, Font = Jetons.Corps, Margin = new Padding(0, 2, 0, 0) };
    private readonly FlowLayoutPanel _actions = new() { AutoSize = true, Dock = DockStyle.Right, WrapContents = false, Padding = new Padding(0, 18, 16, 0) };
    private Color _accent = Jetons.RendezVous;

    public EnTeteDuBon()
    {
        Dock = DockStyle.Top;
        Height = 86;
        Padding = new Padding(24, 14, 0, 4);

        var ligne = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
        ligne.Controls.Add(_ticket);
        ligne.Controls.Add(_compte);

        var pile = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        pile.Controls.Add(ligne);
        pile.Controls.Add(_objet);

        Controls.Add(pile);
        Controls.Add(_actions);
        _ticket.AccessibleName = "Numéro du ticket";
        Colorer(_accent);
    }

    /// <summary>La zone des actions de l'en-tête.</summary>
    public FlowLayoutPanel Actions => _actions;

    /// <summary>Affiche le ticket, son compte et son objet.</summary>
    /// <param name="ticket">Le numéro du ticket, ou <c>null</c>.</param>
    /// <param name="compte">Le compte client, ou <c>null</c>.</param>
    /// <param name="couleurCompte">La couleur du compte.</param>
    /// <param name="objet">La ligne qui dit ce que le bon décrit.</param>
    public void Afficher(string? ticket, string? compte, Color couleurCompte, string objet)
    {
        _ticket.Font = string.IsNullOrWhiteSpace(ticket) ? Jetons.Titre : Jetons.Ticket;
        _ticket.Text = string.IsNullOrWhiteSpace(ticket) ? "Nouveau ticket" : RDVMaker.Core.Import.AdresseFiche.NumeroLisible(ticket);
        _ticket.ForeColor = string.IsNullOrWhiteSpace(ticket) ? Jetons.EncreDouce : Jetons.Encre;
        _compte.Visible = !string.IsNullOrWhiteSpace(compte);
        _compte.Text = compte ?? string.Empty;
        _compte.BackColor = couleurCompte;
        _compte.ForeColor = Jetons.LisibleSur(couleurCompte);
        _objet.Text = objet;
    }

    /// <summary>Affiche un titre d'écran à la place du ticket.</summary>
    /// <param name="titre">Le titre de l'écran.</param>
    /// <param name="objet">La phrase qui dit à quoi il sert.</param>
    public void AfficherTitre(string titre, string objet)
    {
        _ticket.Font = Jetons.Titre;
        _ticket.Text = titre;
        _ticket.ForeColor = Jetons.Encre;
        _compte.Visible = false;
        _objet.Text = objet;
    }

    /// <summary>Repeint l'en-tête dans la couleur du mode.</summary>
    /// <param name="accent">La couleur du mode.</param>
    public void Colorer(Color accent)
    {
        _accent = accent;
        BackColor = Jetons.Surface;
        _objet.ForeColor = Jetons.EncreDouce;

        foreach (var bouton in _actions.Controls.OfType<Bouton>())
        {
            bouton.Colorer(accent);
        }

        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var accent = new SolidBrush(_accent);
        using var trait = new Pen(Jetons.Trait);
        e.Graphics.FillRectangle(accent, 0, Height - 3, Width, 3);
        e.Graphics.DrawLine(trait, 0, Height - 4, Width, Height - 4);
    }
}

/// <summary>
/// Une section du bon : son titre dans la marge de gauche, ses champs à droite sur deux colonnes. Une ligne fine la sépare de la suivante.
/// </summary>
public sealed class SectionDuBon : TableLayoutPanel
{
    private const int LargeurMarge = 150;

    private readonly TableLayoutPanel _champs;
    private int _colonne;

    /// <param name="titre">Le titre de la section.</param>
    /// <param name="aide">Une phrase qui dit à quoi sert la section, ou <c>null</c>.</param>
    public SectionDuBon(string titre, string? aide = null)
    {
        Dock = DockStyle.Top;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        ColumnCount = 2;
        RowCount = 1;
        Padding = new Padding(0, 18, 0, 18);
        ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LargeurMarge));
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        BackColor = Jetons.Papier;

        var marge = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Dock = DockStyle.Top, Margin = new Padding(0, 4, 12, 0) };
        marge.Controls.Add(new Label { Text = titre, AutoSize = true, Font = Jetons.Marge, ForeColor = Jetons.Encre, Margin = new Padding(0) });

        if (aide is not null)
        {
            marge.Controls.Add(new Label { Text = aide, AutoSize = false, Width = LargeurMarge - 16, Height = 52, Font = Jetons.Petit, ForeColor = Jetons.EncreDouce, Margin = new Padding(0, 4, 0, 0) });
        }

        _champs = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, Margin = new Padding(0) };
        _champs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _champs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        Controls.Add(marge, 0, 0);
        Controls.Add(_champs, 1, 0);
        AccessibleName = titre;
        AccessibleRole = AccessibleRole.Grouping;
    }

    /// <summary>Ajoute un champ, libellé au-dessus.</summary>
    /// <param name="libelle">Le libellé.</param>
    /// <param name="controle">Le contrôle de saisie.</param>
    /// <param name="large"><c>true</c> pour occuper les deux colonnes.</param>
    /// <returns>Le contrôle, pour chaîner.</returns>
    public T Ajouter<T>(string libelle, T controle, bool large = false)
        where T : Control
    {
        var bloc = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 16, 10) };
        var etiquette = new Label { Text = libelle, AutoSize = true, Font = Jetons.Petit, ForeColor = Jetons.EncreDouce, Margin = new Padding(0, 0, 0, 3) };

        if (libelle.Length > 0)
        {
            bloc.Controls.Add(etiquette);
        }

        Control hote = Jetons.Fluent && controle is TextBox or ComboBox ? new CadreDeSaisie(controle) : controle;
        bloc.Controls.Add(hote);

        if (libelle.Length > 0)
        {
            controle.AccessibleName ??= libelle;
        }

        controle.Margin = new Padding(0);
        bloc.Resize += (_, _) => hote.Width = Math.Max(80, bloc.ClientSize.Width);

        if (large && _colonne == 1)
        {
            _colonne = 0;
        }

        var rang = _champs.Controls.Count == 0 ? 0 : _champs.GetRow(_champs.Controls[^1]) + (_colonne == 0 ? 1 : 0);
        _champs.Controls.Add(bloc, _colonne, rang);

        if (large)
        {
            _champs.SetColumnSpan(bloc, 2);
            _colonne = 0;
        }
        else
        {
            _colonne = 1 - _colonne;
        }

        return controle;
    }

    /// <summary>Change le libellé d'un champ déjà ajouté.</summary>
    /// <param name="controle">Le contrôle de saisie.</param>
    /// <param name="libelle">Le nouveau libellé.</param>
    public static void Etiqueter(Control controle, string libelle)
    {
        if ((controle.Parent is CadreDeSaisie cadre ? cadre.Parent : controle.Parent)?.Controls[0] is Label etiquette && etiquette.Text != libelle)
        {
            etiquette.Text = libelle;
            controle.AccessibleName = libelle;
        }
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var trait = new Pen(Jetons.Trait);
        e.Graphics.DrawLine(trait, 0, Height - 1, Width, Height - 1);
    }
}

/// <summary>Les fabriques des contrôles de saisie, tous dans le même habillage.</summary>
public static class Champs
{
    /// <summary>Une zone de texte d'une ligne.</summary>
    public static TextBox Texte(string? indication = null) => Habiller(new TextBox { PlaceholderText = indication ?? string.Empty });

    /// <summary>Une zone de texte de plusieurs lignes.</summary>
    /// <param name="lignes">Le nombre de lignes visibles.</param>
    public static TextBox Lignes(int lignes) =>
        Habiller(new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, Height = (lignes * 18) + 8, AcceptsReturn = true });

    /// <summary>Une liste où l'on peut aussi saisir.</summary>
    public static ComboBox Liste() =>
        Habiller(new ComboBox { DropDownStyle = ComboBoxStyle.DropDown, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems, FlatStyle = FlatStyle.System });

    /// <summary>Une case à cocher.</summary>
    /// <param name="texte">Son libellé.</param>
    public static CheckBox Case(string texte) =>
        new() { Text = texte, AutoSize = true, Font = Jetons.Corps, ForeColor = Jetons.Encre, Margin = new Padding(0, 2, 18, 4) };

    private static T Habiller<T>(T controle)
        where T : Control
    {
        controle.Font = Jetons.Corps;
        controle.BackColor = Jetons.Surface;
        controle.ForeColor = Jetons.Encre;

        if (controle is TextBox zone)
        {
            zone.BorderStyle = BorderStyle.FixedSingle;
        }

        return controle;
    }
}
