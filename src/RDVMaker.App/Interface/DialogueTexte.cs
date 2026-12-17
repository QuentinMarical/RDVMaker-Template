namespace RDVMaker.App.Interface;

/// <summary>Un long texte en lecture seule, qui défile et tient dans l'écran, avec un bouton pour le copier.</summary>
public sealed class DialogueTexte : Form
{
    private DialogueTexte(string titre, string texte)
    {
        var zoneDeTravail = Screen.FromPoint(Cursor.Position).WorkingArea;

        Text = titre;
        Font = Jetons.Corps;
        BackColor = Jetons.Surface;
        ForeColor = Jetons.Encre;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowIcon = false;
        ShowInTaskbar = false;
        Size = new Size(Math.Min(900, (int)(zoneDeTravail.Width * 0.8)), (int)(zoneDeTravail.Height * 0.8));
        Padding = new Padding(16);

        var zone = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            Font = Jetons.Code,
            BackColor = Jetons.Papier,
            ForeColor = Jetons.Encre,
            BorderStyle = BorderStyle.None,
            AccessibleName = titre,
            Text = texte.Replace("\r\n", "\n", StringComparison.Ordinal).Replace("\n", Environment.NewLine, StringComparison.Ordinal),
        };

        var copier = new Bouton("Copier", principal: false, Jetons.RendezVous);
        copier.Click += (_, _) => PressePapiers.Copier(zone.Text);
        var fermer = new Bouton("Fermer", principal: true, Jetons.RendezVous) { DialogResult = DialogResult.OK };
        var boutons = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 12, 0, 0) };
        boutons.Controls.Add(fermer);
        boutons.Controls.Add(copier);

        Controls.Add(zone);
        Controls.Add(boutons);
        AcceptButton = fermer;
        CancelButton = fermer;
        ActiveControl = fermer;
    }

    /// <summary>Montre le texte dans une fenêtre modale.</summary>
    /// <param name="proprietaire">La fenêtre qui le montre.</param>
    /// <param name="titre">Le titre.</param>
    /// <param name="texte">Le texte.</param>
    public static void Montrer(IWin32Window? proprietaire, string titre, string texte)
    {
        using var dialogue = new DialogueTexte(titre, texte);
        dialogue.ShowDialog(proprietaire);
    }
}
