using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using RDVMaker.Core.Import;

namespace RDVMaker.Navigateur;

/// <summary>
/// Le choix de l'instance au lancement, et le garde-fou du changement de fiche.
/// </summary>
public sealed partial class PanneauNavigateur
{
    /// <summary>
    /// Le voile posé sur le navigateur tant qu'aucune instance n'est choisie : un bouton par
    /// instance connue du catalogue, à la couleur de son compte.
    /// </summary>
    private void ConstruireLeVoile()
    {
        _voile.Dock = DockStyle.Fill;
        _voile.BackColor = ThemeNavigateur.FondSection;
        _voile.AutoScroll = true;

        var titre = new Label
        {
            Text = "Où se trouve la fiche à traiter ?",
            Font = new Font(ThemeNavigateur.PoliceTitre.FontFamily, 12F, FontStyle.Bold),
            ForeColor = ThemeNavigateur.Texte,
            AutoSize = true,
        };

        var colonne = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            BackColor = ThemeNavigateur.FondSection,
        };

        colonne.Controls.Add(titre);
        titre.Margin = this.Px(new Padding(0, 0, 0, 16));

        foreach (var instance in _catalogue.Instances
                     .Where(i => !string.IsNullOrWhiteSpace(i.Compte)))
        {
            var compte = instance.Compte!;
            var couleur = _couleurDeCompte(compte) ?? ThemeNavigateur.Accent;
            var bouton = new Button
            {
                Size = this.Px(LargeurDeLaColonne, 64),
                Margin = this.Px(new Padding(0, 0, 0, 10)),
                FlatStyle = FlatStyle.Flat,
                BackColor = couleur,
                ForeColor = ThemeNavigateur.TexteLisibleSur(couleur),
                Font = new Font(ThemeNavigateur.PoliceTitre.FontFamily, 12F, FontStyle.Bold),
                Text = $"{compte}\n{instance.Hote}",
                Cursor = Cursors.Hand,
            };
            bouton.FlatAppearance.BorderSize = 0;
            bouton.FlatAppearance.MouseOverBackColor = ControlPaint.Light(couleur, 0.2F);
            bouton.Click += async (_, _) =>
            {
                InstanceChoisie?.Invoke(this, (compte, instance.Hote));
                await Ouvrir(string.IsNullOrWhiteSpace(instance.Accueil) ? $"https://{instance.Hote}/" : instance.Accueil);
            };

            colonne.Controls.Add(bouton);
        }

        AjouterLaSaisieDuTicket(colonne);

        var centre = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 3, BackColor = ThemeNavigateur.FondSection };
        centre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        centre.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        centre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        centre.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        centre.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        centre.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        centre.Controls.Add(colonne, 1, 1);

        _voile.Controls.Add(centre);
    }

    /// <summary>Détache la saisie du ticket de l'écran qu'on jette : elle sert à l'écran suivant, et la libérer avec lui la détruirait.</summary>
    private void RetirerLaSaisieDuTicket(Control racine)
    {
        foreach (var champ in new Control[] { _txtTicketVoile, _validationTicket })
        {
            champ.Parent?.Controls.Remove(champ);
        }
    }

    /// <summary>Ouvre cette adresse dans le navigateur : le formulaire s'en sert pour envoyer le navigateur vers une page précise.</summary>
    public async Task Aller(string adresse) => await Ouvrir(adresse);

    /// <summary>
    /// Remet le panneau comme à l'ouverture du programme : l'écran d'accueil à trois instances,
    /// aucune fiche chargée en arrière-plan.
    /// </summary>
    public void Reinitialiser()
    {
        _identiteTraitee = null;
        _demande = DemandeNavigateur.Aucune;
        CaptureRetenue = null;
        DerniereLecture = null;
        _txtTicketVoile.Clear();
        AfficherLaProgression(false);

        if (_pret && _navigateur.CoreWebView2 is not null)
        {
            _departVolontaire = true;
            _navigateur.CoreWebView2.Navigate("about:blank");
        }

        DerniereAdresse = null;
        _adresseEnAttente = null;
        _txtAdresse.Text = string.Empty;
        AfficherLeVoile(true);
    }

    private readonly TextBox _txtTicketVoile = new();
    private readonly FlowLayoutPanel _validationTicket = new();

    private const int LargeurDeLaColonne = 280;

    /// <summary>
    /// Sous les trois instances, un séparateur « OU » et le numéro de ticket : on va soit sur
    /// l'instance à la main, soit directement à la fiche.
    /// </summary>
    private void AjouterLaSaisieDuTicket(FlowLayoutPanel colonne)
    {
        var ou = new Label
        {
            Text = "─────────   OU   ─────────",
            ForeColor = ThemeNavigateur.TexteSecondaire,
            Font = new Font(ThemeNavigateur.PoliceBase.FontFamily, 9F, FontStyle.Bold),
            AutoSize = false,
            Size = this.Px(LargeurDeLaColonne, 26),
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = this.Px(new Padding(0, 4, 0, 6)),
        };

        var invite = new Label
        {
            Text = "Saisir un numéro de ticket",
            ForeColor = ThemeNavigateur.Texte,
            Font = new Font(ThemeNavigateur.PoliceTitre.FontFamily, 10F, FontStyle.Bold),
            AutoSize = true,
            Margin = this.Px(new Padding(0, 0, 0, 6)),
        };

        _txtTicketVoile.Width = this.Px(LargeurDeLaColonne);
        _txtTicketVoile.Font = new Font(ThemeNavigateur.PoliceBase.FontFamily, 11F);
        _txtTicketVoile.PlaceholderText = "eINC… / eSCTASK… / INC… / SCTASK…";
        _txtTicketVoile.BackColor = ThemeNavigateur.FondChamp;
        _txtTicketVoile.ForeColor = ThemeNavigateur.Texte;
        _txtTicketVoile.Margin = this.Px(new Padding(0, 0, 0, 8));
        _txtTicketVoile.TextChanged += (_, _) => ReconstruireLesBoutonsDeTicket();
        _txtTicketVoile.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.SuppressKeyPress = true;

            var comptes = ComptesDuTicket();

            if (comptes.Count == 1)
            {
                await OuvrirParTicket(comptes[0], _txtTicketVoile.Text.Trim());
            }
        };

        _validationTicket.FlowDirection = FlowDirection.LeftToRight;
        _validationTicket.WrapContents = false;
        _validationTicket.AutoSize = true;
        _validationTicket.BackColor = ThemeNavigateur.FondSection;
        _validationTicket.Margin = Padding.Empty;
        _validationTicket.MinimumSize = this.Px(LargeurDeLaColonne, 52);

        colonne.Controls.Add(ou);
        colonne.Controls.Add(invite);
        colonne.Controls.Add(_txtTicketVoile);
        colonne.Controls.Add(_validationTicket);
    }

    private IReadOnlyList<string> ComptesDuTicket() =>
        _comptes.ComptesPossibles(_txtTicketVoile.Text);

    /// <summary>Nom sous lequel les coordinateurs désignent l'instance : le premier élément de son hôte, à l'écriture usuelle.</summary>
    private string NomDeLInstance(string compte)
    {
        var hote = _catalogue.Instances
            .FirstOrDefault(i => string.Equals(i.Compte, compte, StringComparison.OrdinalIgnoreCase))?.Hote;
        var premier = hote?.Split('.')[0];

        return string.IsNullOrWhiteSpace(premier) ? compte : char.ToUpperInvariant(premier[0]) + premier[1..].ToLowerInvariant();
    }

    private void ReconstruireLesBoutonsDeTicket()
    {
        foreach (Control ancien in _validationTicket.Controls.Cast<Control>().ToArray())
        {
            _validationTicket.Controls.Remove(ancien);
            ancien.Dispose();
        }

        var comptes = ComptesDuTicket();
        const int ecart = 8;

        foreach (var compte in comptes)
        {
            var couleur = _couleurDeCompte(compte) ?? ThemeNavigateur.Accent;
            var bouton = new Button
            {
                Text = $"Ouvrir le ticket{Environment.NewLine}dans {NomDeLInstance(compte)}",
                Size = this.Px((LargeurDeLaColonne - (ecart * (comptes.Count - 1))) / comptes.Count, 52),
                Margin = new Padding(0, 0, comptes.Count > 1 && compte != comptes[^1] ? this.Px(ecart) : 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = couleur,
                ForeColor = ThemeNavigateur.TexteLisibleSur(couleur),
                Font = new Font(ThemeNavigateur.PoliceTitre.FontFamily, 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            bouton.FlatAppearance.BorderSize = 0;
            bouton.FlatAppearance.MouseOverBackColor = ControlPaint.Light(couleur, 0.2F);
            bouton.Click += async (_, _) => await OuvrirParTicket(compte, _txtTicketVoile.Text.Trim());

            _validationTicket.Controls.Add(bouton);
        }
    }

    /// <summary>Ouvre la fiche de ce ticket sur l'instance du compte choisi : la fiche s'importe seule dès qu'elle s'affiche.</summary>
    private async Task OuvrirParTicket(string compte, string ticket)
    {
        var instance = _catalogue.Instances.FirstOrDefault(i => string.Equals(i.Compte, compte, StringComparison.OrdinalIgnoreCase));
        var adresse = AdresseFiche.Construire(instance?.Hote, ticket);

        if (instance is null || adresse is null)
        {
            _lblEtat.Text = $"Aucune fiche connue pour « {ticket} » chez {compte}.";
            return;
        }

        _txtTicketVoile.Clear();
        InstanceChoisie?.Invoke(this, (compte, instance.Hote));
        await DemanderImport(adresse);
    }

    /// <summary>Montre ou retire le voile. Le navigateur est masqué dessous : une fenêtre native se dessine par-dessus ses voisines.</summary>
    private void AfficherLeVoile(bool afficher)
    {
        _voile.Visible = afficher;
        _navigateur.Visible = !afficher;

        if (afficher)
        {
            _voile.BringToFront();
            _lblEtat.Text = "Choisissez une instance ServiceNow.";
        }
    }
}
