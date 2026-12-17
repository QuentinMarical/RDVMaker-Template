using RDVMaker.Core.Domaine;
using RDVMaker.Core.Referentiels;
using RDVMaker.App.Interface;

namespace RDVMaker.App.Vues;

/// <summary>Le journal des invitations générées sur ce poste : chercher, reprendre un bon, exporter.</summary>
public sealed class VueJournal : UserControl
{
    private readonly JournalInvitations _journal;
    private readonly TextBox _recherche = Champs.Texte("Ticket, site, utilisateur…");
    private readonly ListView _liste = new() { View = View.Details, FullRowSelect = true, BorderStyle = BorderStyle.None, Dock = DockStyle.Fill, Font = Jetons.Corps, MultiSelect = false };
    private readonly Label _vide = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = Jetons.Corps, Visible = false };
    private readonly Bouton _reprendre;
    private readonly Bouton _exporter;

    /// <param name="journal">Le journal du poste.</param>
    public VueJournal(JournalInvitations journal)
    {
        _journal = journal;
        Dock = DockStyle.Fill;
        BackColor = Jetons.Papier;
        Padding = new Padding(28, 16, 28, 16);

        _liste.Columns.Add("Généré le", 140);
        _liste.Columns.Add("Ticket", 140);
        _liste.Columns.Add("Niveau", 260);
        _liste.Columns.Add("Site", 200);
        _liste.Columns.Add("Rendez-vous", 140);
        _liste.Columns.Add("Canal", 150);
        _liste.BackColor = Jetons.Surface;
        _liste.ForeColor = Jetons.Encre;
        _liste.AccessibleName = "Invitations consignées";
        _liste.DoubleClick += (_, _) => ReprendreLaSelection();
        _vide.ForeColor = Jetons.EncreDouce;
        _vide.BackColor = Jetons.Surface;

        _recherche.Width = 320;
        _recherche.Margin = new Padding(0, 4, 12, 0);
        _recherche.TextChanged += (_, _) => Actualiser();

        _reprendre = new Bouton("Reprendre ce bon", principal: true, Jetons.RendezVous) { Enabled = false };
        _reprendre.Click += (_, _) => ReprendreLaSelection();
        _exporter = new Bouton("Exporter en CSV…", principal: false, Jetons.RendezVous) { Enabled = false };
        _exporter.Click += (_, _) => Exporter();
        _liste.SelectedIndexChanged += (_, _) => _reprendre.Enabled = _liste.SelectedItems.Count > 0;

        var barre = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, WrapContents = false, BackColor = Jetons.Papier };
        barre.Controls.Add(_recherche);
        barre.Controls.Add(_reprendre);
        barre.Controls.Add(_exporter);

        var cadre = new Panel { Dock = DockStyle.Fill, BackColor = Jetons.Surface };
        cadre.Controls.Add(_liste);
        cadre.Controls.Add(_vide);

        Controls.Add(cadre);
        Controls.Add(barre);
    }

    /// <summary>Levé pour reprendre un bon du journal dans le mode Rendez-vous.</summary>
    public event EventHandler<Intervention>? Reprendre;

    /// <summary>Levé pour une phrase à afficher dans la barre d'état.</summary>
    public event EventHandler<string>? Annonce;

    /// <summary>Relit le journal avec le filtre saisi.</summary>
    public void Actualiser()
    {
        var entrees = _journal.Filtrer(_recherche.Text);
        _liste.BeginUpdate();
        _liste.Items.Clear();

        foreach (var entree in entrees)
        {
            var element = new ListViewItem(entree.Horodatage.ToString("dd/MM/yyyy HH:mm")) { Tag = entree };
            element.SubItems.Add(entree.Intervention.Ticket ?? "—");
            element.SubItems.Add(entree.Intervention.TypeCode ?? "—");
            element.SubItems.Add(entree.Intervention.Site ?? "—");
            element.SubItems.Add(entree.Intervention.DateDebut.ToString("dd/MM/yyyy HH:mm"));
            element.SubItems.Add(entree.CanalLibelle);
            _liste.Items.Add(element);
        }

        _liste.EndUpdate();
        _reprendre.Enabled = false;
        _exporter.Enabled = _journal.Entrees.Count > 0;
        _vide.Visible = entrees.Count == 0;
        _liste.Visible = entrees.Count > 0;
        _vide.Text = _journal.Entrees.Count == 0
            ? "Aucune invitation n'a encore été générée sur ce poste. Elles apparaîtront ici dès la première."
            : "Aucune invitation ne correspond à la recherche.";
    }

    private void ReprendreLaSelection()
    {
        if (_liste.SelectedItems.Count == 0 || _liste.SelectedItems[0].Tag is not EntreeJournal entree)
        {
            Annonce?.Invoke(this, "Choisissez d'abord une invitation dans la liste.");
            return;
        }

        Reprendre?.Invoke(this, entree.Intervention);
    }

    private void Exporter()
    {
        using var dialogue = new SaveFileDialog { Filter = "Tableau CSV (*.csv)|*.csv", FileName = $"journal-rdvmaker-{DateTime.Today:yyyy-MM-dd}.csv" };

        if (dialogue.ShowDialog(this) == DialogResult.OK)
        {
            Annonce?.Invoke(this, _journal.ExporterCsv(dialogue.FileName)
                ? $"Journal exporté : {dialogue.FileName}"
                : "Le journal n'a pas pu être exporté.");
        }
    }
}
