using RDVMaker.App.Controles;

namespace RDVMaker.App;

/// <summary>
/// Donne un nom accessible à chaque champ de saisie, en reprenant le libellé qui le précède.
/// </summary>
internal static class AccessibiliteFormulaire
{
    /// <summary>Applique les noms accessibles à toute la descendance de <paramref name="racine"/>.</summary>
    public static void Appliquer(Control racine)
    {
        ArgumentNullException.ThrowIfNull(racine);

        foreach (Control enfant in racine.Controls)
        {
            Nommer(enfant);
            Appliquer(enfant);
        }
    }

    private static void Nommer(Control champ)
    {
        if (!EstChampDeSaisie(champ)
            || string.IsNullOrEmpty(champ.Name)
            || !string.IsNullOrEmpty(champ.AccessibleName))
        {
            return;
        }

        champ.AccessibleName = LibelleVoisin(champ)
                               ?? Filigrane(champ)
                               ?? TitreDeSection(champ);
    }

    /// <summary>
    /// Les cases à cocher et les boutons portent leur propre texte : le leur remplacer par celui
    /// de la cellule voisine dirait autre chose que ce qui est écrit dessus.
    /// </summary>
    private static bool EstChampDeSaisie(Control champ) =>
        champ is TextBox or ComboBox or NumericUpDown or DateTimePicker;

    /// <summary>
    /// Texte de la cellule qui désigne le champ : celle de gauche d'abord, comme sur la majorité
    /// des lignes, puis celle du dessus — c'est ainsi que sont posés les deux champs de
    /// participants, dont le titre de section ne distinguerait pas les obligatoires des
    /// facultatifs.
    /// </summary>
    private static string? LibelleVoisin(Control champ)
    {
        if (champ.Parent is not TableLayoutPanel tableau)
        {
            return null;
        }

        var position = tableau.GetPositionFromControl(champ);

        return Texte(position.Column - 1, position.Row) ?? LibelleAuDessus(position);

        string? Texte(int colonne, int ligne)
        {
            if (colonne < 0 || ligne < 0)
            {
                return null;
            }

            var voisin = tableau.GetControlFromPosition(colonne, ligne);

            return voisin is Label or CheckBox && !string.IsNullOrWhiteSpace(voisin.Text)
                ? Nettoyer(voisin.Text)
                : null;
        }

        string? LibelleAuDessus(TableLayoutPanelCellPosition position)
        {
            var ligne = position.Row - 1;

            if (ligne < 0)
            {
                return null;
            }

            var aDroiteDuLibelle = tableau.GetControlFromPosition(position.Column + 1, ligne);

            return aDroiteDuLibelle is not null && EstChampDeSaisie(aDroiteDuLibelle)
                ? null
                : Texte(position.Column, ligne);
        }
    }

    /// <summary>
    /// Filigrane du champ, seule indication de certains d'entre eux. Il disparaît dès la première
    /// frappe, alors que le nom accessible, lui, demeure.
    /// </summary>
    private static string? Filigrane(Control champ) => champ switch
    {
        TextBox zone when !string.IsNullOrWhiteSpace(zone.PlaceholderText) => Nettoyer(zone.PlaceholderText),
        _ => null,
    };

    /// <summary>
    /// À défaut, le titre du cadre qui contient le champ : « Description de la mission » vaut mieux
    /// que rien pour une zone qui occupe seule sa section, et situe au moins l'endroit où se trouve
    /// le curseur.
    /// </summary>
    private static string? TitreDeSection(Control champ)
    {
        for (var parent = champ.Parent; parent is not null; parent = parent.Parent)
        {
            var titre = parent switch
            {
                GroupBox groupe => groupe.Text,
                _ => null,
            };

            if (!string.IsNullOrWhiteSpace(titre))
            {
                return CasseDePhrase(Nettoyer(titre));
            }
        }

        return null;
    }

    /// <summary>Ramène un titre de section à une casse ordinaire.</summary>
    private static string CasseDePhrase(string titre)
    {
        var lettres = titre.Where(char.IsLetter).ToArray();

        if (lettres.Length == 0 || !lettres.All(char.IsUpper))
        {
            return titre;
        }

        return string.Concat(titre[..1], titre[1..].ToLower(System.Globalization.CultureInfo.CurrentCulture));
    }

    /// <summary>Retire le deux-points final et les caractères d'accès rapide.</summary>
    private static string Nettoyer(string texte) =>
        texte.Replace("&", string.Empty, StringComparison.Ordinal)
            .TrimEnd()
            .TrimEnd(':', '…')
            .TrimEnd();
}
