using RDVMaker.App.Controles;

namespace RDVMaker.App;

/// <summary>Palette et réglages visuels de l'application.</summary>
public static class Theme
{
    /// <summary>Les couleurs d'un thème.</summary>
    private sealed record Palette(
        Color Lieu,
        Color Personnes,
        Color Statut,
        Color Coordinateur,
        Color Neutre,
        Color Fond,
        Color FondSection,
        Color FondChamp,
        Color Bordure,
        Color Texte,
        Color TexteSecondaire,
        Color Succes,
        Color Danger);

    private static readonly Palette Claire = new(
        Lieu: ColorTranslator.FromHtml("#156082"),
        Personnes: ColorTranslator.FromHtml("#2F7D1A"),
        Statut: ColorTranslator.FromHtml("#C62828"),
        Coordinateur: ColorTranslator.FromHtml("#A02B93"),
        Neutre: ColorTranslator.FromHtml("#4A5568"),
        Fond: ColorTranslator.FromHtml("#EDF0F6"),
        FondSection: Color.White,
        FondChamp: Color.White,
        Bordure: ColorTranslator.FromHtml("#D9DFE9"),
        Texte: ColorTranslator.FromHtml("#1F2430"),
        TexteSecondaire: ColorTranslator.FromHtml("#5A6472"),
        Succes: ColorTranslator.FromHtml("#1E7B45"),
        Danger: ColorTranslator.FromHtml("#B3261E"));

    private static readonly Palette Sombre = new(
        Lieu: ColorTranslator.FromHtml("#A8DCFF"),
        Personnes: ColorTranslator.FromHtml("#B4F09A"),
        Statut: ColorTranslator.FromHtml("#FF6B6B"),
        Coordinateur: ColorTranslator.FromHtml("#E8BEFF"),
        Neutre: ColorTranslator.FromHtml("#E4E9F2"),
        Fond: ColorTranslator.FromHtml("#0F1218"),
        FondSection: ColorTranslator.FromHtml("#1A1E26"),
        FondChamp: ColorTranslator.FromHtml("#12151B"),
        Bordure: ColorTranslator.FromHtml("#343B49"),
        Texte: ColorTranslator.FromHtml("#E8ECF4"),
        TexteSecondaire: ColorTranslator.FromHtml("#A9B3C6"),
        Succes: ColorTranslator.FromHtml("#5FD08F"),
        Danger: ColorTranslator.FromHtml("#FF8A80"));

    private static Palette _palette = Claire;

    /// <summary>Le thème sombre est-il actif ?</summary>
    public static bool EstSombre => ReferenceEquals(_palette, Sombre);

    /// <summary>Choisit le thème. Les contrôles déjà affichés se recolorent par <see cref="Recolorer"/>.</summary>
    public static void Definir(bool sombre)
    {
        _palette = sombre ? Sombre : Claire;
        ThemeNavigateur.Fond = _palette.Fond;
        ThemeNavigateur.FondSection = _palette.FondSection;
        ThemeNavigateur.FondChamp = _palette.FondChamp;
        ThemeNavigateur.Bordure = _palette.Bordure;
        ThemeNavigateur.Texte = _palette.Texte;
        ThemeNavigateur.TexteSecondaire = _palette.TexteSecondaire;
        ThemeNavigateur.Coordinateur = _palette.Coordinateur;
        ThemeNavigateur.Accent = Accent;
        ThemeNavigateur.PoliceBase = PoliceBase;
        ThemeNavigateur.PoliceTitre = PoliceTitre;
    }

    /// <summary>
    /// Fait suivre au système de contrôles de Windows Forms le thème choisi : zones de saisie,
    /// listes déroulantes, sélecteurs de date, barres de défilement et boîtes de message.
    /// </summary>
    public static void AppliquerModeNatif(bool sombre)
    {
        try
        {
#pragma warning disable WFO5001
            Application.SetColorMode(sombre ? SystemColorMode.Dark : SystemColorMode.Classic);
#pragma warning restore WFO5001
        }
        catch (Exception ex) when (ex is InvalidOperationException or NotSupportedException)
        {
        }
    }

    /// <summary>Bloc « Lieu ».</summary>
    public static Color Lieu => _palette.Lieu;

    /// <summary>Blocs « Utilisateur » et « Contact sur site ».</summary>
    public static Color Personnes => _palette.Personnes;

    /// <summary>Champ « Statut », mis en évidence car il conditionne les droits sur le poste.</summary>
    public static Color Statut => _palette.Statut;

    /// <summary>Bloc « Coordinateur ».</summary>
    public static Color Coordinateur => _palette.Coordinateur;

    /// <summary>Sections neutres : intervention, matériel, mission.</summary>
    public static Color Neutre => _palette.Neutre;

    public static Color Fond => _palette.Fond;

    public static Color FondSection => _palette.FondSection;

    /// <summary>Fond des zones de saisie : légèrement distinct de celui du cadre en thème sombre.</summary>
    public static Color FondChamp => _palette.FondChamp;

    public static Color Bordure => _palette.Bordure;

    public static Color Texte => _palette.Texte;

    public static Color TexteSecondaire => _palette.TexteSecondaire;

    /// <summary>Texte d'un champ ou d'un libellé inactif : le gris du système disparaît sur le fond des cadres en thème sombre.</summary>
    public static Color TexteDesactive => EstSombre ? ColorTranslator.FromHtml("#8E98AB") : SystemColors.GrayText;

    /// <summary>Réussite : un travail confirmé. Un vert de texte, assez sombre sur fond blanc, éclairci en thème sombre.</summary>
    public static Color Succes => _palette.Succes;

    /// <summary>Échec ou refus : un rouge de texte qui tient 4,5:1 sur le fond des cadres dans les deux thèmes.</summary>
    public static Color Danger => _palette.Danger;

    /// <summary>Un fond teinté : l'accent dilué dans le fond du cadre, pour signaler un état sans qu'un aplat de couleur écrase le texte.</summary>
    /// <param name="accent">La couleur de l'état.</param>
    /// <param name="part">La part d'accent, entre 0 et 1.</param>
    public static Color Teinte(Color accent, double part) => Color.FromArgb(
        (int)Math.Round((FondSection.R * (1 - part)) + (accent.R * part)),
        (int)Math.Round((FondSection.G * (1 - part)) + (accent.G * part)),
        (int)Math.Round((FondSection.B * (1 - part)) + (accent.B * part)));

    /// <summary>Le vert d'Excel, celui du bouton qui copie la cellule du tableau de suivi.</summary>
    public static readonly Color Excel = ColorTranslator.FromHtml("#217346");

    public static readonly Color Accent = ColorTranslator.FromHtml("#156082");

    public static readonly Color AccentSurvol = ColorTranslator.FromHtml("#1B7BA5");

    public static readonly Font PoliceBase = new("Segoe UI", 9F);

    public static readonly Font PoliceTitre = new("Segoe UI Semibold", 9F);

    /// <summary>Titre d'une section : capitales espacées, discrètes mais lisibles.</summary>
    public static readonly Font PoliceTitreSection = new("Segoe UI Semibold", 9.5F);

    public static readonly Font PoliceApercu = new("Consolas", 9.5F);

    /// <summary>
    /// Teinte la barre de menus à la couleur du compte client, avec un texte dont la clarté est
    /// déduite du fond.
    /// </summary>
    /// <param name="couleurHtml">Couleur du compte, ou <c>null</c> pour revenir au fond neutre.</param>
    public static void TeinterBarreMenus(MenuStrip barre, string? couleurHtml)
    {
        var parDefaut = EstSombre ? FondSection : Neutre;
        Color fond;

        try
        {
            fond = string.IsNullOrWhiteSpace(couleurHtml)
                ? parDefaut
                : ColorTranslator.FromHtml(couleurHtml);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            fond = parDefaut;
        }

        barre.BackColor = fond;
        barre.ForeColor = TexteLisibleSur(fond);

        foreach (ToolStripItem element in barre.Items)
        {
            element.ForeColor = barre.ForeColor;
        }
    }

    /// <summary>
    /// Noir ou blanc, selon celui qui se détache le mieux du fond. Le seuil suit la luminance
    /// perçue, l'œil étant bien plus sensible au vert qu'au bleu.
    /// </summary>
    public static Color TexteLisibleSur(Color fond) => ThemeNavigateur.TexteLisibleSur(fond);

    /// <summary>Donne à un bouton l'aspect d'une action principale.</summary>
    public static void StyliserBoutonPrincipal(Button bouton)
    {
        bouton.FlatStyle = FlatStyle.Flat;
        bouton.FlatAppearance.BorderSize = 0;
        bouton.FlatAppearance.MouseOverBackColor = AccentSurvol;
        bouton.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#0F4A63");
        bouton.BackColor = Accent;
        bouton.ForeColor = Color.White;
        bouton.Font = PoliceTitre;
        bouton.Cursor = Cursors.Hand;
    }

    /// <summary>Donne à un bouton l'aspect d'une action secondaire.</summary>
    public static void StyliserBoutonSecondaire(Button bouton)
    {
        bouton.FlatStyle = FlatStyle.Flat;
        bouton.FlatAppearance.BorderColor = Bordure;
        bouton.FlatAppearance.BorderSize = 1;
        bouton.FlatAppearance.MouseOverBackColor = Fond;
        bouton.FlatAppearance.MouseDownBackColor = Bordure;
        bouton.BackColor = FondSection;
        bouton.ForeColor = Texte;
        bouton.Font = PoliceBase;
        bouton.Cursor = Cursors.Hand;
    }

    /// <summary>Fait passer un écran déjà construit d'un thème à l'autre.</summary>
    public static void Recolorer(Control racine, bool versSombre)
    {
        var de = versSombre ? Claire : Sombre;
        var vers = versSombre ? Sombre : Claire;

        RecolorerUn(racine, de, vers);

        foreach (var controle in Descendants(racine))
        {
            RecolorerUn(controle, de, vers);
        }
    }

    [System.Runtime.InteropServices.DllImport("uxtheme.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr fenetre, string? nomApplication, string? listeIdentifiants);

    /// <summary>
    /// Donne aux barres de défilement natives d'une zone de texte multiligne ou d'une liste le thème du mode choisi :
    /// sans cela elles restaient d'un blanc éclatant dans un cadre sombre.
    /// </summary>
    public static void AppliquerThemeNatif(Control controle)
    {
        if (!controle.IsHandleCreated || controle is not (TextBox { Multiline: true } or ListBox or ListView or TreeView))
        {
            return;
        }

        try
        {
            SetWindowTheme(controle.Handle, EstSombre ? "DarkMode_Explorer" : "Explorer", null);
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
        }
    }

    private static void RecolorerUn(Control controle, Palette de, Palette vers)
    {
        if (controle is Button { FlatStyle: FlatStyle.Flat } principal
            && (principal.BackColor.ToArgb() == Accent.ToArgb() || principal.FlatAppearance.BorderSize == 0))
        {
            return;
        }

        if (controle is TextBoxBase or ComboBox or NumericUpDown or ListBox or DateTimePicker)
        {
            controle.BackColor = vers.FondChamp;
            controle.ForeColor = vers.Texte;
        }
        else
        {
            controle.BackColor = Traduire(controle.BackColor, de, vers);
            controle.ForeColor = Traduire(controle.ForeColor, de, vers);
        }

        if (controle is Button { FlatStyle: FlatStyle.Flat } bouton && bouton.FlatAppearance.BorderSize > 0)
        {
            bouton.FlatAppearance.BorderColor = vers.Bordure;
            bouton.FlatAppearance.MouseOverBackColor = vers.Fond;
        }

        AppliquerThemeNatif(controle);
        controle.Invalidate();
    }

    /// <summary>Traduit une couleur du thème que l'on quitte vers celle du même rôle dans le thème d'arrivée.</summary>
    private static Color Traduire(Color couleur, Palette de, Palette vers)
    {
        (Color Ancienne, Color Nouvelle)[] roles =
        [
            (de.FondSection, vers.FondSection), (de.Fond, vers.Fond),
            (de.Texte, vers.Texte), (de.TexteSecondaire, vers.TexteSecondaire),
            (de.Lieu, vers.Lieu), (de.Personnes, vers.Personnes), (de.Coordinateur, vers.Coordinateur),
            (de.Neutre, vers.Neutre), (de.Statut, vers.Statut), (de.Succes, vers.Succes), (de.Danger, vers.Danger),
        ];

        foreach (var (ancienne, nouvelle) in roles)
        {
            if (couleur.ToArgb() == ancienne.ToArgb())
            {
                return nouvelle;
            }
        }

        return couleur;
    }

    private static IEnumerable<Control> Descendants(Control parent)
    {
        foreach (Control controle in parent.Controls)
        {
            yield return controle;

            foreach (var descendant in Descendants(controle))
            {
                yield return descendant;
            }
        }
    }
}
