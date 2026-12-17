namespace RDVMaker.Navigateur;

/// <summary>Les dimensions écrites en pixels sont celles d'un écran à 96 points par pouce.</summary>
public static class Echelle
{
    /// <summary>
    /// Un facteur imposé, pour les essais hors écran : un poste de développement à 100 % ne montre pas les défauts d'un portable à 125 %.
    /// <c>null</c> en usage normal.
    /// </summary>
    public static float? Imposee { get; set; }

    /// <summary>Le rapport entre le DPI du contrôle et 96 : 1 à 100 %, 1,25 à 125 %.</summary>
    public static float Facteur(this Control controle) => Imposee ?? (controle.DeviceDpi / 96F);

    /// <summary>Une cote en pixels à 96 DPI, ramenée au DPI du contrôle.</summary>
    public static int Px(this Control controle, int valeur) => (int)Math.Round(valeur * controle.Facteur());

    public static Size Px(this Control controle, int largeur, int hauteur) => new(controle.Px(largeur), controle.Px(hauteur));

    public static Padding Px(this Control controle, Padding marges) =>
        new(controle.Px(marges.Left), controle.Px(marges.Top), controle.Px(marges.Right), controle.Px(marges.Bottom));

    /// <summary>
    /// Agrandit un contrôle et tout ce qu'il contient du facteur du poste : positions, tailles,
    /// lignes et colonnes de tableaux.
    /// </summary>
    public static void Appliquer(Control racine)
    {
        var facteur = racine.Facteur();

        if (Math.Abs(facteur - 1F) < 0.01F)
        {
            return;
        }

        racine.Scale(new SizeF(facteur, facteur));
    }
}
