using RDVMaker.Core.Domaine;

namespace RDVMaker.App.Interface;

/// <summary>Le choix, parmi les notes de l'historique d'une fiche, de celles qui partent dans l'invitation, dans l'habillage de l'application.</summary>
public sealed class DialogueNotes : Form
{
    private readonly IReadOnlyList<CommentaireFiche> _notes;
    private readonly CheckedListBox _liste = new();
    private readonly TextBox _texte = new();
    private readonly Label _compteur = new();

    /// <param name="proposees">Les notes lues par le dernier import.</param>
    /// <param name="retenues">Les notes déjà retenues.</param>
    public DialogueNotes(IEnumerable<CommentaireFiche> proposees, IEnumerable<CommentaireFiche> retenues)
    {
        var dejaRetenues = retenues.Select(c => c.Cle).ToHashSet(StringComparer.Ordinal);
        _notes = NotesDeLaFiche.Disponibles(proposees, retenues);

        Text = "Notes de la fiche";
        Font = Jetons.Corps;
        BackColor = Jetons.Surface;
        ForeColor = Jetons.Encre;
        FormBorderStyle = FormBorderStyle.Sizable;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = MaximizeBox = ShowInTaskbar = false;
        ClientSize = new Size(720, 520);
        MinimumSize = new Size(560, 420);
        Padding = new Padding(24, 20, 24, 16);

        var question = new Label
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            MaximumSize = new Size(660, 0),
            Font = Jetons.CorpsGras,
            Padding = new Padding(0, 0, 0, 12),
            Text = "Quelles notes de l'historique reporter dans l'invitation ? Elles s'y suivent de la plus ancienne à la plus récente.",
        };

        _liste.Dock = DockStyle.Top;
        _liste.Height = 200;
        _liste.CheckOnClick = true;
        _liste.IntegralHeight = false;
        _liste.HorizontalScrollbar = true;
        _liste.BorderStyle = BorderStyle.FixedSingle;
        _liste.BackColor = Jetons.Papier;
        _liste.ForeColor = Jetons.Encre;
        _liste.AccessibleName = "Notes de l'historique";

        foreach (var note in _notes)
        {
            _liste.Items.Add(NotesDeLaFiche.Libelle(note), dejaRetenues.Contains(note.Cle));
        }

        _liste.SelectedIndexChanged += (_, _) => MontrerLaNote();
        _liste.ItemCheck += (_, _) => BeginInvoke(Compter);

        _compteur.Dock = DockStyle.Top;
        _compteur.AutoSize = true;
        _compteur.ForeColor = Jetons.EncreDouce;
        _compteur.Padding = new Padding(0, 8, 0, 8);

        _texte.Dock = DockStyle.Fill;
        _texte.Multiline = true;
        _texte.ReadOnly = true;
        _texte.ScrollBars = ScrollBars.Vertical;
        _texte.BorderStyle = BorderStyle.None;
        _texte.BackColor = Jetons.Fond;
        _texte.ForeColor = Jetons.Encre;
        _texte.AccessibleName = "Texte de la note choisie";

        var retenir = new Bouton("Retenir ces notes", principal: true, Jetons.RendezVous) { DialogResult = DialogResult.OK };
        var annuler = new Bouton("Ne rien changer", principal: false, Jetons.RendezVous) { DialogResult = DialogResult.Cancel };
        var tout = new Bouton("Tout cocher", principal: false, Jetons.RendezVous);
        var rien = new Bouton("Tout décocher", principal: false, Jetons.RendezVous);
        tout.Click += (_, _) => Cocher(true);
        rien.Click += (_, _) => Cocher(false);

        var boutons = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(0, 14, 0, 0) };
        boutons.Controls.AddRange([retenir, annuler, tout, rien]);

        Controls.Add(_texte);
        Controls.Add(_compteur);
        Controls.Add(_liste);
        Controls.Add(question);
        Controls.Add(boutons);

        AcceptButton = retenir;
        CancelButton = annuler;
        RDVMaker.Navigateur.Echelle.Appliquer(this);

        if (_liste.Items.Count > 0)
        {
            _liste.SelectedIndex = 0;
        }

        Compter();
    }

    /// <summary>Les notes cochées à la validation.</summary>
    public IReadOnlyList<CommentaireFiche> Retenues => [.. _liste.CheckedIndices.Cast<int>().Select(i => _notes[i])];

    private void MontrerLaNote()
    {
        _texte.Text = _liste.SelectedIndex >= 0 ? (_notes[_liste.SelectedIndex].Texte ?? string.Empty).ReplaceLineEndings(Environment.NewLine) : string.Empty;
        _texte.Select(0, 0);
    }

    private void Cocher(bool etat)
    {
        for (var i = 0; i < _liste.Items.Count; i++)
        {
            _liste.SetItemChecked(i, etat);
        }
    }

    private void Compter() =>
        _compteur.Text = _notes.Count == 0
            ? "Aucune note dans l'historique de cette fiche."
            : $"{_liste.CheckedItems.Count} note(s) retenue(s) sur {_notes.Count}.";
}
