using RDVMaker.Navigateur;

namespace RDVMaker.App.Interface;

/// <summary>Les jetons de la nouvelle interface : couleurs, polices et espacements, en clair et en sombre.</summary>
public static class Jetons
{
    private sealed record Palette(
        Color Fond,
        Color Surface,
        Color Papier,
        Color Trait,
        Color Encre,
        Color EncreDouce,
        Color RendezVous,
        Color Succes,
        Color Alerte,
        Color Rail);

    private static readonly Palette Claire = new(
        Fond: Hex("#ECEEEA"),
        Surface: Hex("#FFFFFF"),
        Papier: Hex("#FBFBF8"),
        Trait: Hex("#D3D8D1"),
        Encre: Hex("#1E2730"),
        EncreDouce: Hex("#5D6870"),
        RendezVous: Hex("#285E7D"),
        Succes: Hex("#477335"),
        Alerte: Hex("#A8432C"),
        Rail: Hex("#1E2730"));

    private static readonly Palette Sombre = new(
        Fond: Hex("#15191D"),
        Surface: Hex("#1D2328"),
        Papier: Hex("#232A30"),
        Trait: Hex("#323B42"),
        Encre: Hex("#E4E7E3"),
        EncreDouce: Hex("#9AA5AC"),
        RendezVous: Hex("#5E9EC2"),
        Succes: Hex("#83B36C"),
        Alerte: Hex("#E07A5F"),
        Rail: Hex("#0E1114"));

    private static readonly Palette FluentClaire = new(
        Fond: Hex("#F3F3F3"),
        Surface: Hex("#FFFFFF"),
        Papier: Hex("#FBFBFB"),
        Trait: Hex("#E0E0E0"),
        Encre: Hex("#1A1A1A"),
        EncreDouce: Hex("#5C5C5C"),
        RendezVous: Hex("#0067C0"),
        Succes: Hex("#0F7B0F"),
        Alerte: Hex("#C42B1C"),
        Rail: Hex("#F3F3F3"));

    private static readonly Palette FluentSombre = new(
        Fond: Hex("#202020"),
        Surface: Hex("#2B2B2B"),
        Papier: Hex("#272727"),
        Trait: Hex("#3D3D3D"),
        Encre: Hex("#FFFFFF"),
        EncreDouce: Hex("#C5C5C5"),
        RendezVous: Hex("#60CDFF"),
        Succes: Hex("#6CCB5F"),
        Alerte: Hex("#FF99A4"),
        Rail: Hex("#202020"));

    private static Palette _palette = Claire;
    private static bool _sombre;
    private static bool _fluent;

    /// <summary>L'apparence sombre est-elle active ?</summary>
    public static bool EstSombre => _sombre;

    /// <summary>La variante Fluent est-elle active ? Le fond de la fenêtre et du rail laisse alors voir le matériau Mica.</summary>
    public static bool Fluent
    {
        get => _fluent;
        set
        {
            _fluent = value;
            Definir(_sombre);
            ChargerLesPolices();
        }
    }

    /// <summary>Le matériau Mica est-il posé sur la fenêtre ? Faux sous Windows 10, ou quand le gestionnaire de fenêtres le refuse : les fonds restent unis.</summary>
    public static bool MicaActif { get; set; }

    /// <summary>Choisit l'apparence.</summary>
    /// <param name="sombre"><c>true</c> pour l'apparence sombre.</param>
    public static void Definir(bool sombre)
    {
        _sombre = sombre;
        _palette = Choisir(sombre);
    }

    private static Palette Choisir(bool sombre) => _fluent ? (sombre ? FluentSombre : FluentClaire) : (sombre ? Sombre : Claire);

    /// <summary>Change d'apparence à chaud : chaque couleur de l'ancienne palette posée sur un contrôle devient sa correspondante.</summary>
    /// <param name="racine">La fenêtre à repeindre.</param>
    /// <param name="sombre"><c>true</c> pour l'apparence sombre.</param>
    /// <param name="autres">Les écrans que la fenêtre ne porte pas en ce moment : ils sont retirés de la fenêtre tant qu'on n'y va pas, donc la
    /// descente depuis la racine ne les atteint pas et ils reviendraient dans l'ancienne apparence.</param>
    public static void Repeindre(Control racine, bool sombre, params Control[] autres)
    {
        ArgumentNullException.ThrowIfNull(racine);
        var avant = _palette;
        var apres = Choisir(sombre);

        if (ReferenceEquals(avant, apres))
        {
            return;
        }

        var correspondances = new Dictionary<int, Color>();

        foreach (var (ancienne, nouvelle) in new[]
                 {
                     (avant.Encre, apres.Encre), (avant.Fond, apres.Fond), (avant.Surface, apres.Surface), (avant.Papier, apres.Papier),
                     (avant.Trait, apres.Trait), (avant.EncreDouce, apres.EncreDouce), (avant.RendezVous, apres.RendezVous),
                     (avant.Succes, apres.Succes), (avant.Alerte, apres.Alerte), (avant.Rail, apres.Rail),
                 })
        {
            correspondances.TryAdd(ancienne.ToArgb(), nouvelle);
        }

        Color Traduire(Color c) => correspondances.TryGetValue(c.ToArgb(), out var n) ? n : c;

        void Parcourir(Control controle)
        {
            controle.BackColor = Traduire(controle.BackColor);
            controle.ForeColor = Traduire(controle.ForeColor);

            if (controle is ButtonBase { FlatStyle: FlatStyle.Flat } bouton)
            {
                bouton.FlatAppearance.BorderColor = Traduire(bouton.FlatAppearance.BorderColor);
                bouton.FlatAppearance.MouseOverBackColor = Traduire(bouton.FlatAppearance.MouseOverBackColor);
            }

            if (controle is ListView liste)
            {
                foreach (ListViewItem element in liste.Items)
                {
                    foreach (ListViewItem.ListViewSubItem sous in element.SubItems)
                    {
                        sous.ForeColor = Traduire(sous.ForeColor);
                        sous.BackColor = Traduire(sous.BackColor);
                    }
                }
            }

            foreach (Control enfant in controle.Controls)
            {
                Parcourir(enfant);
            }
        }

        _palette = apres;
        _sombre = sombre;
        Parcourir(racine);

        foreach (var ecran in autres)
        {
            Parcourir(ecran);
        }

        racine.Refresh();
    }

    /// <summary>
    /// Donne au navigateur intégré les couleurs de cette palette. <c>Theme.Definir</c> de l'ancienne interface les lui impose à chaque changement
    /// d'apparence : sans cet alignement, le navigateur s'affichait avec une autre palette que la fenêtre.
    /// </summary>
    public static void AlignerLeNavigateur()
    {
        ThemeNavigateur.Fond = _palette.Fond;
        ThemeNavigateur.FondSection = _palette.Surface;
        ThemeNavigateur.FondChamp = _palette.Surface;
        ThemeNavigateur.Bordure = _palette.Trait;
        ThemeNavigateur.Texte = _palette.Encre;
        ThemeNavigateur.TexteSecondaire = _palette.EncreDouce;
        ThemeNavigateur.Coordinateur = _palette.Succes;
        ThemeNavigateur.Accent = _palette.RendezVous;
    }

    public static Color Fond => _palette.Fond;

    public static Color Surface => _palette.Surface;

    public static Color Papier => _palette.Papier;

    public static Color Trait => _palette.Trait;

    public static Color Encre => _palette.Encre;

    public static Color EncreDouce => _palette.EncreDouce;

    public static Color RendezVous => _palette.RendezVous;

    public static Color Succes => _palette.Succes;

    public static Color Alerte => _palette.Alerte;

    public static Color Rail => _palette.Rail;

    /// <summary>Le rail est-il clair ? Seulement en Fluent clair : le Mica ou, à défaut, le fond uni y est clair, donc le texte y est foncé.</summary>
    public static bool RailClair => _fluent && !_sombre;

    /// <summary>Le texte posé sur le rail : clair sur le rail sombre, foncé sur le rail clair.</summary>
    public static Color TexteRail => RailClair ? EncreDouce : Hex("#C9D1D6");

    /// <summary>Le texte du mode actif sur le rail.</summary>
    public static Color TexteRailActif => RailClair ? Encre : Color.White;

    public static Font Corps { get; private set; } = new("Segoe UI", 9.75F);

    public static Font CorpsGras { get; private set; } = new("Segoe UI Semibold", 9.75F);

    public static Font Marge { get; private set; } = new("Segoe UI Semibold", 10.5F);

    public static Font Titre { get; private set; } = new("Segoe UI Semibold", 15F);

    public static Font Petit { get; private set; } = new("Segoe UI", 8.5F);

    /// <summary>
    /// Les polices de la variante choisie. Fluent emploie Segoe UI Variable quand le poste l'a (Windows 11) ; les contrôles déjà créés gardent la
    /// leur, donc la bascule se fait avant la construction de la fenêtre.
    /// </summary>
    private static void ChargerLesPolices()
    {
        using var installees = new System.Drawing.Text.InstalledFontCollection();
        var familles = installees.Families.Select(f => f.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

        string Famille(string fluent, string repli) => _fluent && familles.Contains(fluent) ? fluent : repli;

        var texte = Famille("Segoe UI Variable Text", "Segoe UI");
        var semiGras = Famille("Segoe UI Variable Text Semibold", "Segoe UI Semibold");
        var affichage = Famille("Segoe UI Variable Display Semibold", "Segoe UI Semibold");

        Corps = new Font(texte, 9.75F);
        CorpsGras = new Font(semiGras, 9.75F);
        Marge = new Font(semiGras, 10.5F);
        Titre = new Font(affichage, 15F);
        Petit = new Font(texte, 8.5F);
    }

    public static readonly Font Ticket = new("Cascadia Mono", 20F, FontStyle.Bold);

    public static readonly Font Code = new("Cascadia Mono", 9.5F);

    public static readonly Font Icone = PoliceIcones(16F);

    /// <summary>La police d'icônes du poste : Segoe Fluent Icons sous Windows 11, Segoe MDL2 Assets sous Windows 10, aux mêmes points de code.</summary>
    /// <param name="taille">La taille en points.</param>
    public static Font PoliceIcones(float taille)
    {
        using var installees = new System.Drawing.Text.InstalledFontCollection();
        var fluent = installees.Families.Any(f => string.Equals(f.Name, "Segoe Fluent Icons", StringComparison.OrdinalIgnoreCase));

        return new Font(fluent ? "Segoe Fluent Icons" : "Segoe MDL2 Assets", taille);
    }

    /// <summary>Le texte lisible sur un fond donné : encre foncée ou blanc.</summary>
    /// <param name="fond">La couleur du fond.</param>
    public static Color LisibleSur(Color fond) =>
        (0.299 * fond.R) + (0.587 * fond.G) + (0.114 * fond.B) > 150 ? Hex("#1E2730") : Color.White;

    /// <summary>Lit une couleur HTML, ou rend la couleur de repli quand elle est illisible.</summary>
    /// <param name="html">La couleur, au format <c>#RRGGBB</c>.</param>
    /// <param name="repli">La couleur rendue quand la valeur est illisible.</param>
    public static Color Lire(string? html, Color repli)
    {
        try
        {
            return string.IsNullOrWhiteSpace(html) ? repli : ColorTranslator.FromHtml(html);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            return repli;
        }
    }

    private static Color Hex(string html) => ColorTranslator.FromHtml(html);
}
