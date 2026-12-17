namespace RDVMaker.App.Interface;

/// <summary>Une question à laquelle on répond par oui ou non, dans l'habillage de l'application, avec deux boutons nommés selon leur effet.</summary>
public sealed class DialogueConfirmation : Form
{
    private DialogueConfirmation(string titre, string message, string oui, string non, bool parDefautNon)
    {
        Text = titre;
        Font = Jetons.Corps;
        BackColor = Jetons.Surface;
        ForeColor = Jetons.Encre;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = MaximizeBox = ShowInTaskbar = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(24, 20, 24, 16);

        var pile = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, Dock = DockStyle.Fill };
        pile.Controls.Add(new Label { Text = message, AutoSize = true, MaximumSize = new Size(560, 0) });

        var accepter = new Bouton(oui, principal: true, Jetons.RendezVous) { DialogResult = DialogResult.Yes };
        var refuser = new Bouton(non, principal: false, Jetons.RendezVous) { DialogResult = DialogResult.No };
        var boutons = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 18, 0, 0) };
        boutons.Controls.Add(accepter);
        boutons.Controls.Add(refuser);
        pile.Controls.Add(boutons);

        Controls.Add(pile);
        AcceptButton = parDefautNon ? refuser : accepter;
        CancelButton = refuser;
        ActiveControl = parDefautNon ? refuser : accepter;
    }

    /// <summary>Pose la question et rend <c>true</c> quand la réponse est oui.</summary>
    /// <param name="proprietaire">La fenêtre qui pose la question.</param>
    /// <param name="titre">Le titre.</param>
    /// <param name="message">La question.</param>
    /// <param name="oui">Le libellé qui accepte.</param>
    /// <param name="non">Le libellé qui refuse.</param>
    /// <param name="parDefautNon"><c>true</c> quand Entrée doit refuser : une écriture ou une suppression.</param>
    public static bool Demander(IWin32Window? proprietaire, string titre, string message, string oui, string non, bool parDefautNon = true)
    {
        using var dialogue = new DialogueConfirmation(titre, message, oui, non, parDefautNon);

        return dialogue.ShowDialog(proprietaire) == DialogResult.Yes;
    }
}
