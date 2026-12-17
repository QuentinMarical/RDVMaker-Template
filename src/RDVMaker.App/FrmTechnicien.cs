using RDVMaker.Core.Referentiels;

namespace RDVMaker.App;

/// <summary>Création ou modification d'un technicien de la liste.</summary>
public sealed class FrmTechnicien : FormeApplication
{
    private readonly TextBox _nom = new();
    private readonly TextBox _prenom = new();
    private readonly TextBox _matricule = new();
    private readonly TextBox _courriel = new();
    private readonly Label _erreur = new() { AutoSize = true, ForeColor = Theme.Statut };

    /// <param name="existant">Le technicien à modifier, ou <c>null</c> pour en créer un.</param>
    /// <param name="propose">Valeurs à présenter dans les champs — un agent lu dans « Affecté à » —, qui prennent la place de celles de <paramref name="existant"/>.</param>
    public FrmTechnicien(Technicien? existant = null, Technicien? propose = null)
    {
        Text = existant is null ? "Nouveau technicien" : "Modifier un technicien";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(500, 300);
        BackColor = Theme.FondSection;
        ForeColor = Theme.Texte;
        Font = Theme.PoliceBase;

        Ligne(0, "Nom :", _nom);
        Ligne(1, "Prénom :", _prenom);
        Ligne(2, "Matricule :", _matricule);
        Ligne(3, "Courriel :", _courriel);

        var aide = new Label
        {
            Location = new Point(16, 170),
            Size = new Size(470, 56),
            ForeColor = Theme.TexteSecondaire,
            Text = "Le courriel est obligatoire : il reçoit toutes les invitations où ce technicien est désigné. Le matricule est facultatif.",
        };

        _erreur.Location = new Point(16, 228);
        _erreur.MaximumSize = new Size(470, 0);

        var ok = new Button { Location = new Point(288, 256), Size = new Size(110, 32), Text = "&Enregistrer" };
        Theme.StyliserBoutonPrincipal(ok);
        ok.Click += (_, _) => Valider();

        var annuler = new Button { DialogResult = DialogResult.Cancel, Location = new Point(404, 256), Size = new Size(84, 32), Text = "Annuler" };
        Theme.StyliserBoutonSecondaire(annuler);

        Controls.AddRange([aide, _erreur, ok, annuler]);
        AcceptButton = ok;
        CancelButton = annuler;

        if ((propose ?? existant) is { } source)
        {
            _nom.Text = source.Nom;
            _prenom.Text = source.Prenom;
            _matricule.Text = source.Matricule ?? string.Empty;
            _courriel.Text = source.Courriel ?? string.Empty;
        }
    }

    /// <summary>Le technicien tel que saisi.</summary>
    public Technicien Resultat => new()
    {
        Nom = _nom.Text.Trim(),
        Prenom = _prenom.Text.Trim(),
        Matricule = _matricule.Text.Trim(),
        Courriel = _courriel.Text.Trim(),
    };

    private void Ligne(int rang, string libelle, TextBox champ)
    {
        var y = 18 + (rang * 36);
        Controls.Add(new Label { Location = new Point(16, y + 4), AutoSize = true, Text = libelle });
        champ.Location = new Point(170, y);
        champ.Width = 314;
        Controls.Add(champ);
    }

    private void Valider()
    {
        if (ControleListes.Technicien(Resultat) is { } erreur)
        {
            _erreur.Text = erreur;
            return;
        }

        DialogResult = DialogResult.OK;
    }
}
