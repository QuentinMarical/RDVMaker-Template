using System.ComponentModel;
using RDVMaker.Core.Import;

namespace RDVMaker.App.Interface;

/// <summary>Une liste du poste à tenir : les éléments à gauche, avec une recherche, et la fiche de l'élément choisi à droite.</summary>
public sealed class EditeurDeListe : UserControl
{
    private readonly TextBox _recherche = Champs.Texte("Rechercher…");
    private readonly ListBox _liste = new();
    private readonly Label _erreur = new();
    private readonly Bouton _supprimer;
    private readonly string _nouveau;
    private string? _courant;
    private bool _modifie;
    private bool _chargement;

    /// <param name="fiche">La section qui porte les champs de l'élément.</param>
    /// <param name="nouveau">Le libellé du bouton qui commence un nouvel élément : « Nouveau site ».</param>
    public EditeurDeListe(SectionDuBon fiche, string nouveau)
    {
        ArgumentNullException.ThrowIfNull(fiche);
        _nouveau = nouveau;
        Dock = DockStyle.Fill;
        BackColor = Jetons.Papier;

        _recherche.Dock = DockStyle.Top;
        _recherche.AccessibleName = "Rechercher dans la liste";
        _recherche.TextChanged += (_, _) => Remplir(_courant);

        _liste.Dock = DockStyle.Fill;
        _liste.BorderStyle = BorderStyle.None;
        _liste.IntegralHeight = false;
        _liste.Font = Jetons.Corps;
        _liste.BackColor = Jetons.Surface;
        _liste.ForeColor = Jetons.Encre;
        _liste.AccessibleName = "Éléments de la liste";
        _liste.SelectedIndexChanged += (_, _) => Choisir(_liste.SelectedItem as string);

        var gauche = new Panel { Dock = DockStyle.Left, Width = 300, Padding = new Padding(16, 16, 16, 16), BackColor = Jetons.Surface };
        gauche.Controls.Add(_liste);
        gauche.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Jetons.Surface });
        gauche.Controls.Add(_recherche);

        _erreur.Dock = DockStyle.Top;
        _erreur.AutoSize = true;
        _erreur.MaximumSize = new Size(640, 0);
        _erreur.ForeColor = Jetons.Alerte;
        _erreur.Padding = new Padding(150, 8, 0, 0);

        var enregistrer = new Bouton("Enregistrer", principal: true, Jetons.RendezVous);
        enregistrer.Click += (_, _) => Valider();
        var commencer = new Bouton(nouveau, principal: false, Jetons.RendezVous);
        commencer.Click += (_, _) => Choisir(null);
        _supprimer = new Bouton("Supprimer", principal: false, Jetons.RendezVous);
        _supprimer.Click += (_, _) => Retirer();

        var boutons = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(150, 14, 0, 0), BackColor = Jetons.Papier };
        boutons.Controls.AddRange([enregistrer, commencer, _supprimer]);

        fiche.Dock = DockStyle.Top;
        var droite = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(28, 4, 28, 24), BackColor = Jetons.Papier };
        droite.Controls.Add(boutons);
        droite.Controls.Add(_erreur);
        droite.Controls.Add(fiche);

        Controls.Add(droite);
        Controls.Add(new Panel { Dock = DockStyle.Left, Width = 1, BackColor = Jetons.Trait });
        Controls.Add(gauche);
        Suivre(fiche);
    }

    /// <summary>Les noms des éléments, dans l'ordre où les montrer.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<IReadOnlyList<string>> Noms { get; init; } = () => [];

    /// <summary>Remplit la fiche avec l'élément de ce nom, ou la vide pour un nouvel élément quand le nom est <c>null</c>.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Action<string?> Charger { get; init; } = _ => { };

    /// <summary>
    /// Enregistre la fiche à la place de l'élément de ce nom (<c>null</c> pour un nouvel élément). Rend le nom retenu et la phrase à
    /// annoncer, ou un nom <c>null</c> et l'erreur à afficher sous la fiche.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<string?, (string? Nom, string Message)> Enregistrer { get; init; } = _ => (null, string.Empty);

    /// <summary>Retire l'élément de ce nom ; rend la phrase à annoncer.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<string, string> Supprimer { get; init; } = nom => nom;

    /// <summary>Levé pour une phrase à afficher dans la barre d'état.</summary>
    public event EventHandler<string>? Annonce;

    /// <summary>Relit la liste, en gardant l'élément choisi quand il existe encore, et la fiche en cours de saisie.</summary>
    public void Rafraichir()
    {
        Remplir(_courant);

        if (!_modifie && (_courant is null || !Noms().Contains(_courant)))
        {
            Choisir(_liste.Items.Count > 0 ? _liste.Items[0] as string : null, sansQuestion: true);
        }
    }

    private void Suivre(Control parent)
    {
        foreach (Control enfant in parent.Controls)
        {
            if (enfant is TextBox champ)
            {
                champ.TextChanged += (_, _) => _modifie |= !_chargement;
            }

            Suivre(enfant);
        }
    }

    private void Remplir(string? garder)
    {
        var cle = NormalisationTexte.FormeDeComparaison(_recherche.Text);
        var noms = Noms().Where(n => cle.Length == 0 || NormalisationTexte.FormeDeComparaison(n).Contains(cle, StringComparison.Ordinal)).ToArray();

        _chargement = true;
        _liste.BeginUpdate();
        _liste.Items.Clear();
        _liste.Items.AddRange(noms);
        _liste.SelectedItem = garder is not null && noms.Contains(garder) ? garder : null;
        _liste.EndUpdate();
        _chargement = false;
    }

    private void Choisir(string? nom, bool sansQuestion = false)
    {
        if (_chargement || (nom is not null && nom == _courant && !_modifie))
        {
            return;
        }

        if (!sansQuestion && _modifie
            && !DialogueConfirmation.Demander(FindForm(), "Modifications en cours", "La fiche affichée a des modifications non enregistrées.", "Les abandonner", "Rester sur la fiche"))
        {
            _chargement = true;
            _liste.SelectedItem = _courant;
            _chargement = false;
            return;
        }

        _courant = nom;
        _chargement = true;
        Charger(nom);
        _chargement = false;
        _modifie = false;
        _erreur.Text = string.Empty;
        _supprimer.Enabled = nom is not null;

        if (nom is null)
        {
            _chargement = true;
            _liste.ClearSelected();
            _chargement = false;

            if (!sansQuestion)
            {
                Annonce?.Invoke(this, $"{_nouveau} : remplissez la fiche, puis enregistrez.");
            }
        }
    }

    private void Valider()
    {
        var (nom, message) = Enregistrer(_courant);
        _erreur.Text = nom is null ? message : string.Empty;

        if (nom is null)
        {
            return;
        }

        Annonce?.Invoke(this, message);

        _modifie = false;
        _courant = nom;
        Remplir(nom);
        _supprimer.Enabled = true;
    }

    private void Retirer()
    {
        if (_courant is not { } nom
            || !DialogueConfirmation.Demander(FindForm(), "Supprimer", $"Retirer « {nom} » de la liste ?", "Retirer", "Garder"))
        {
            return;
        }

        Annonce?.Invoke(this, Supprimer(nom));
        _modifie = false;
        _courant = null;
        Rafraichir();
    }
}
