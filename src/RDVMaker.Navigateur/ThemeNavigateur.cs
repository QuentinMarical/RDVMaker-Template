namespace RDVMaker.Navigateur;

/// <summary>Les couleurs et polices du navigateur et de ses contrôles, renseignées par l'interface qui l'accueille.</summary>
public static class ThemeNavigateur
{
    /// <summary>Le fond de la fenêtre.</summary>
    public static Color Fond { get; set; } = ColorTranslator.FromHtml("#EDF0F6");

    /// <summary>Le fond des panneaux.</summary>
    public static Color FondSection { get; set; } = Color.White;

    /// <summary>Le fond des champs de saisie.</summary>
    public static Color FondChamp { get; set; } = Color.White;

    /// <summary>Les traits et pistes.</summary>
    public static Color Bordure { get; set; } = ColorTranslator.FromHtml("#D9DFE9");

    /// <summary>Le texte courant.</summary>
    public static Color Texte { get; set; } = ColorTranslator.FromHtml("#1F2430");

    /// <summary>Le texte d'appoint.</summary>
    public static Color TexteSecondaire { get; set; } = ColorTranslator.FromHtml("#5A6472");

    /// <summary>L'accent des boutons d'icône, de la barre de chargement et du champ actif.</summary>
    public static Color Coordinateur { get; set; } = ColorTranslator.FromHtml("#A02B93");

    /// <summary>L'accent des actions du navigateur.</summary>
    public static Color Accent { get; set; } = ColorTranslator.FromHtml("#156082");

    /// <summary>La police courante.</summary>
    public static Font PoliceBase { get; set; } = new("Segoe UI", 9F);

    /// <summary>La police des titres.</summary>
    public static Font PoliceTitre { get; set; } = new("Segoe UI Semibold", 9F);

    /// <summary>Noir ou blanc, selon celui qui se détache le mieux du fond.</summary>
    /// <param name="fond">La couleur du fond.</param>
    /// <returns>La couleur du texte posé dessus.</returns>
    public static Color TexteLisibleSur(Color fond)
    {
        var luminance = ((0.299 * fond.R) + (0.587 * fond.G) + (0.114 * fond.B)) / 255.0;
        return luminance > 0.5 ? ColorTranslator.FromHtml("#1F2430") : Color.White;
    }
}
