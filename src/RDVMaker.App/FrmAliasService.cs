using RDVMaker.Core.Referentiels;

namespace RDVMaker.App;

/// <summary>Ce que le coordinateur a décidé de faire de l'alias d'un département.</summary>
public enum ChoixAlias
{
    /// <summary>Retenir cet alias, et l'ajouter à la liste.</summary>
    Enregistrer,

    /// <summary>Laisser le département tel que l'annuaire l'écrit, sans toucher à la liste.</summary>
    Ignorer,

    /// <summary>Retirer l'alias de la liste, et laisser le département.</summary>
    Supprimer,
}

/// <summary>Création, modification ou mise de côté de l'alias d'un département.</summary>
public sealed class FrmAliasService : FormeApplication
{
    private readonly TextBox _departement = new();
    private readonly TextBox _alias = new();
    private readonly Label _erreur = new() { AutoSize = true, ForeColor = Theme.Statut };

    /// <param name="departement">Le département de l'annuaire, ou vide pour en saisir un.</param>
    /// <param name="alias">L'alias déjà connu ou proposé.</param>
    /// <param name="depuisLeFormulaire">Vrai depuis le formulaire : le département est imposé, et on peut l'ignorer.</param>
    /// <param name="aliasConnu">Vrai quand l'alias figure déjà dans la liste : il peut alors en être retiré.</param>
    public FrmAliasService(string? departement, string? alias, bool depuisLeFormulaire, bool aliasConnu = false)
    {
        Text = depuisLeFormulaire ? "Alias du service" : "Alias de service";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(520, depuisLeFormulaire ? 262 : 232);
        BackColor = Theme.FondSection;
        ForeColor = Theme.Texte;
        Font = Theme.PoliceBase;

        Controls.Add(new Label { Location = new Point(16, 22), AutoSize = true, Text = "Département de l'annuaire :" });
        _departement.Location = new Point(210, 18);
        _departement.Width = 292;
        _departement.Text = departement ?? string.Empty;
        _departement.ReadOnly = depuisLeFormulaire;
        Controls.Add(_departement);

        Controls.Add(new Label { Location = new Point(16, 58), AutoSize = true, Text = "Service à saisir :" });
        _alias.Location = new Point(210, 54);
        _alias.Width = 292;
        _alias.Text = alias ?? string.Empty;
        Controls.Add(_alias);

        Controls.Add(new Label
        {
            Location = new Point(16, 94),
            Size = new Size(488, 62),
            ForeColor = Theme.TexteSecondaire,
            Text = depuisLeFormulaire
                ? "Le département est un code d'annuaire. Saisissez le nom de service qu'il faut écrire à sa place : il sera "
                  + "proposé pour toutes les fiches de ce département. Si vous ne le connaissez pas, ignorez l'alias : "
                  + "le département reste dans le champ."
                : "Le nom de service remplacera le département de l'annuaire à chaque import d'une fiche de ce département.",
        });

        _erreur.Location = new Point(16, 160);
        _erreur.MaximumSize = new Size(488, 0);
        Controls.Add(_erreur);

        var y = ClientSize.Height - 46;

        var ok = new Button { Location = new Point(depuisLeFormulaire ? 14 : 288, y), Size = new Size(116, 32), Text = "&Enregistrer" };
        Theme.StyliserBoutonPrincipal(ok);
        ok.Click += (_, _) => Valider();
        Controls.Add(ok);
        AcceptButton = ok;

        var annuler = new Button { DialogResult = DialogResult.Cancel, Location = new Point(depuisLeFormulaire ? 436 : 418, y), Size = new Size(70, 32), Text = "Annuler" };
        Theme.StyliserBoutonSecondaire(annuler);
        Controls.Add(annuler);
        CancelButton = annuler;

        if (depuisLeFormulaire)
        {
            var ignorer = new Button { Location = new Point(136, y), Size = new Size(132, 32), Text = "&Ignorer l'alias" };
            Theme.StyliserBoutonSecondaire(ignorer);
            ignorer.Click += (_, _) => Terminer(ChoixAlias.Ignorer);
            Controls.Add(ignorer);

            if (aliasConnu)
            {
                var supprimer = new Button { Location = new Point(274, y), Size = new Size(156, 32), Text = "&Supprimer l'alias" };
                Theme.StyliserBoutonSecondaire(supprimer);
                supprimer.Click += (_, _) => Terminer(ChoixAlias.Supprimer);
                Controls.Add(supprimer);
            }
        }

        ActiveControl = _alias;
    }

    public ChoixAlias Choix { get; private set; } = ChoixAlias.Enregistrer;

    public string Departement => _departement.Text.Trim();

    public string Alias => _alias.Text.Trim();

    private void Terminer(ChoixAlias choix)
    {
        Choix = choix;
        DialogResult = DialogResult.OK;
    }

    private void Valider()
    {
        if (ControleListes.Alias(Departement, Alias) is { } erreur)
        {
            _erreur.Text = erreur;
            return;
        }

        Terminer(ChoixAlias.Enregistrer);
    }
}
