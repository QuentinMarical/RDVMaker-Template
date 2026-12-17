namespace RDVMaker.App.Interface;

/// <summary>
/// Une question à choix, dans l'habillage de l'application : une phrase, des options à cocher, une case facultative et deux boutons nommés
/// selon leur effet.
/// </summary>
public sealed class DialogueChoix : Form
{
    private readonly List<RadioButton> _options = [];
    private readonly CheckBox? _case;

    /// <param name="titre">Le titre de la fenêtre.</param>
    /// <param name="question">La phrase qui pose la question.</param>
    /// <param name="options">Les réponses possibles ; la première est cochée.</param>
    /// <param name="valider">Le libellé du bouton qui applique le choix.</param>
    /// <param name="caseACocher">Le libellé d'une case facultative, ou <c>null</c>.</param>
    public DialogueChoix(string titre, string question, IReadOnlyList<string> options, string valider, string? caseACocher = null)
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
        pile.Controls.Add(new Label { Text = question, AutoSize = true, MaximumSize = new Size(560, 0), Font = Jetons.CorpsGras, Margin = new Padding(0, 0, 0, 12) });

        for (var i = 0; i < options.Count; i++)
        {
            var option = new RadioButton { Text = options[i], AutoSize = true, MaximumSize = new Size(560, 0), Checked = i == 0, Margin = new Padding(0, 0, 0, 6) };
            _options.Add(option);
            pile.Controls.Add(option);
        }

        if (caseACocher is not null)
        {
            _case = Champs.Case(caseACocher);
            _case.Margin = new Padding(0, 8, 0, 0);
            pile.Controls.Add(_case);
        }

        var ok = new Bouton(valider, principal: true, Jetons.RendezVous) { DialogResult = DialogResult.OK };
        var annuler = new Bouton("Ne rien changer", principal: false, Jetons.RendezVous) { DialogResult = DialogResult.Cancel };
        var boutons = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 18, 0, 0) };
        boutons.Controls.Add(ok);
        boutons.Controls.Add(annuler);
        pile.Controls.Add(boutons);

        Controls.Add(pile);
        AcceptButton = ok;
        CancelButton = annuler;
    }

    /// <summary>Le rang de l'option cochée.</summary>
    public int Choix => _options.FindIndex(o => o.Checked);

    /// <summary>La case facultative est-elle cochée ?</summary>
    public bool CaseCochee => _case?.Checked ?? false;
}
