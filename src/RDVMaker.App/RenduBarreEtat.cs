namespace RDVMaker.App;

/// <summary>Rendu de la barre d'état qui impose la couleur du thème au texte.</summary>
internal sealed class RenduBarreEtat : ToolStripProfessionalRenderer
{
    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        e.TextColor = Theme.TexteSecondaire;
        base.OnRenderItemText(e);
    }
}
