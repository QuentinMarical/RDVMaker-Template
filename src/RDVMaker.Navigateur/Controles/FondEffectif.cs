namespace RDVMaker.Navigateur.Controles;

/// <summary>La couleur réellement visible derrière un contrôle dessiné à la main.</summary>
public static class FondEffectif
{
    public static Color De(Control controle)
    {
        for (var parent = controle.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent.BackColor.A == 255)
            {
                return parent.BackColor;
            }
        }

        return ThemeNavigateur.FondSection;
    }
}
