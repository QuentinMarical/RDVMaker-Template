using RDVMaker.Core.Validation;

namespace RDVMaker.App.Interface;

/// <summary>La relecture avant de créer le rendez-vous : le résumé, les participants, et l'adresse du coordinateur à ajouter.</summary>
public sealed class DialogueInvitation : Form
{
    private readonly TextBox _obligatoires = Champs.Lignes(4);
    private readonly TextBox _facultatifs = Champs.Lignes(3);
    private readonly CheckBox _coordinateur = Champs.Case(string.Empty);
    private readonly CheckBox _calendrier = Champs.Case("Ranger l'invitation dans le calendrier « RDVMaker »");
    private readonly Label _erreur = new() { AutoSize = true, MaximumSize = new Size(560, 0), Margin = new Padding(0, 6, 0, 0) };
    private readonly string? _adresseCoordinateur;
    private bool _synchro;

    /// <param name="resume">L'objet, la date et le lieu, une ligne chacun.</param>
    /// <param name="obligatoires">Les participants obligatoires déjà saisis.</param>
    /// <param name="facultatifs">Les participants facultatifs déjà saisis.</param>
    /// <param name="adresseCoordinateur">L'adresse du coordinateur, ou <c>null</c>.</param>
    /// <param name="inclureCoordinateur">Le dernier choix pour l'adresse du coordinateur.</param>
    /// <param name="dansCalendrierDedie">Le dernier choix de calendrier.</param>
    public DialogueInvitation(
        string resume,
        string obligatoires,
        string facultatifs,
        string? adresseCoordinateur,
        bool inclureCoordinateur,
        bool dansCalendrierDedie)
    {
        _adresseCoordinateur = adresseCoordinateur;

        Text = "Créer le rendez-vous Outlook";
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

        Label Titre(string texte) => new() { Text = texte, AutoSize = true, Font = Jetons.CorpsGras, Margin = new Padding(0, 10, 0, 4) };

        pile.Controls.Add(Titre("Créer ce rendez-vous dans Outlook ?"));
        pile.Controls.Add(new Label { Text = resume, AutoSize = true, MaximumSize = new Size(560, 0), ForeColor = Jetons.EncreDouce });
        pile.Controls.Add(Titre("Participants obligatoires (une adresse par ligne)"));
        _obligatoires.Dock = DockStyle.None;
        _obligatoires.Width = 560;
        _obligatoires.Text = string.Join(Environment.NewLine, AdresseCourriel.Decouper(obligatoires));
        _obligatoires.AccessibleName = "Participants obligatoires";
        pile.Controls.Add(_obligatoires);
        pile.Controls.Add(Titre("Participants facultatifs"));
        _facultatifs.Dock = DockStyle.None;
        _facultatifs.Width = 560;
        _facultatifs.Text = string.Join(Environment.NewLine, AdresseCourriel.Decouper(facultatifs));
        _facultatifs.AccessibleName = "Participants facultatifs";
        pile.Controls.Add(_facultatifs);
        pile.Controls.Add(Titre("Vous inviter"));

        _coordinateur.Enabled = !string.IsNullOrWhiteSpace(adresseCoordinateur);
        _coordinateur.Text = _coordinateur.Enabled ? $"Mon adresse : {adresseCoordinateur} (facultatif)" : "Mon adresse : à saisir dans Réglages";
        pile.Controls.Add(_coordinateur);

        _calendrier.Checked = dansCalendrierDedie;
        _calendrier.Margin = new Padding(0, 10, 0, 0);
        pile.Controls.Add(_calendrier);
        _erreur.ForeColor = Jetons.Alerte;
        pile.Controls.Add(_erreur);

        var creer = new Bouton("Créer le rendez-vous", principal: true, Jetons.RendezVous);
        creer.Click += (_, _) => Valider();
        var annuler = new Bouton("Ne rien envoyer", principal: false, Jetons.RendezVous) { DialogResult = DialogResult.Cancel };
        var boutons = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 16, 0, 0) };
        boutons.Controls.Add(creer);
        boutons.Controls.Add(annuler);
        pile.Controls.Add(boutons);

        Controls.Add(pile);
        AcceptButton = creer;
        CancelButton = annuler;

        _coordinateur.Checked = _coordinateur.Enabled && (inclureCoordinateur || ListeParticipants.Contient(_facultatifs.Text, adresseCoordinateur));
        Appliquer();

        _coordinateur.CheckedChanged += (_, _) => Appliquer();
        _facultatifs.TextChanged += (_, _) => RecalerLaCase();
    }

    /// <summary>Les participants obligatoires retenus.</summary>
    public string Obligatoires => _obligatoires.Text;

    /// <summary>Les participants facultatifs retenus.</summary>
    public string Facultatifs => _facultatifs.Text;

    /// <summary>Le choix pour l'adresse du coordinateur, ou <c>null</c> quand la case n'était pas proposée.</summary>
    public bool? InclureCoordinateur => _coordinateur.Enabled ? _coordinateur.Checked : null;

    /// <summary>L'invitation va-t-elle dans le calendrier « RDVMaker » ?</summary>
    public bool DansCalendrierDedie => _calendrier.Checked;

    private void Appliquer()
    {
        if (_synchro || !_coordinateur.Enabled)
        {
            return;
        }

        _synchro = true;
        _facultatifs.Text = ListeParticipants.Basculer(_facultatifs.Text, _adresseCoordinateur, _coordinateur.Checked);
        _synchro = false;
    }

    private void RecalerLaCase()
    {
        if (_synchro || !_coordinateur.Enabled)
        {
            return;
        }

        _synchro = true;
        _coordinateur.Checked = ListeParticipants.Contient(_facultatifs.Text, _adresseCoordinateur);
        _synchro = false;
    }

    private void Valider()
    {
        var invalides = AdresseCourriel.Invalides(AdresseCourriel.Decouper(Obligatoires).Concat(AdresseCourriel.Decouper(Facultatifs)));

        if (invalides.Count > 0)
        {
            _erreur.Text = "Adresse(s) invalide(s) : " + string.Join(", ", invalides);
            return;
        }

        DialogResult = DialogResult.OK;
    }
}
