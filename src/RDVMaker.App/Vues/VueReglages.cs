using RDVMaker.App;
using RDVMaker.App.Parametres;
using RDVMaker.Core.Parametres;
using RDVMaker.App.Interface;

namespace RDVMaker.App.Vues;

/// <summary>Les réglages : le coordinateur qui signe les invitations, leur rangement dans Outlook et l'apparence.</summary>
public sealed class VueReglages : UserControl
{
    private readonly ParametresUtilisateur _parametres;
    private readonly TextBox _nom = Champs.Texte();
    private readonly TextBox _prenom = Champs.Texte();
    private readonly TextBox _telephone = Champs.Texte();
    private readonly TextBox _svi = Champs.Texte();
    private readonly TextBox _courriel = Champs.Texte();
    private readonly TextBox _siteWeb = Champs.Texte();
    private readonly CheckBox _calendrier = Champs.Case("Ranger les invitations dans un calendrier dédié d'Outlook");
    private readonly ComboBox _apparence = Champs.Liste();
    private readonly CheckBox _materiaux = Champs.Case("Matériaux de Windows 11 (Mica, coins arrondis), au prochain démarrage");
    private readonly Label _image = new() { AutoSize = true, Margin = new Padding(0, 10, 12, 0) };
    private string? _nomImage;

    /// <param name="parametres">Les paramètres du poste.</param>
    public VueReglages(ParametresUtilisateur parametres)
    {
        _parametres = parametres;
        Dock = DockStyle.Fill;
        BackColor = Jetons.Papier;

        var coordinateur = new SectionDuBon("Le coordinateur", "Ces coordonnées signent chaque invitation.");
        coordinateur.Ajouter("Nom", _nom);
        coordinateur.Ajouter("Prénom", _prenom);
        coordinateur.Ajouter("Téléphone", _telephone);
        coordinateur.Ajouter("SVI", _svi);
        coordinateur.Ajouter("Courriel", _courriel);
        coordinateur.Ajouter("Site web", _siteWeb);

        _image.ForeColor = Jetons.EncreDouce;
        var choisir = new Bouton("Choisir une image…", principal: false, Jetons.RendezVous);
        choisir.Click += (_, _) => ChoisirLImage();
        var retirer = new Bouton("Retirer l'image", principal: false, Jetons.RendezVous);
        retirer.Click += (_, _) => PorterLImage(null);
        var ligneImage = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        ligneImage.Controls.AddRange([choisir, retirer, _image]);
        coordinateur.Ajouter("Image de signature", ligneImage, large: true);

        var outlook = new SectionDuBon("Outlook", "Où les invitations sont rangées.");
        outlook.Ajouter(string.Empty, _calendrier, large: true);

        _apparence.DropDownStyle = ComboBoxStyle.DropDownList;
        _apparence.Items.AddRange(["Clair", "Sombre"]);
        var apparence = new SectionDuBon("Apparence", "Appliquée dès l'enregistrement.");
        apparence.Ajouter("Thème", _apparence);
        apparence.Ajouter(string.Empty, _materiaux, large: true);

        var enregistrer = new Bouton("Enregistrer les réglages", principal: true, Jetons.RendezVous);
        enregistrer.Click += (_, _) => Enregistrer();
        var bas = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(28, 12, 0, 12), BackColor = Jetons.Surface };
        bas.Controls.Add(enregistrer);

        var onglets = new OngletsDuBon { Dock = DockStyle.Fill };
        onglets.Ajouter("Coordinateur", coordinateur);
        onglets.Ajouter("Poste", outlook, apparence);
        Controls.Add(onglets);
        Controls.Add(bas);
        Relire();
    }

    /// <summary>Levé pour une phrase à afficher dans la barre d'état.</summary>
    public event EventHandler<string>? Annonce;

    private void Relire()
    {
        (_nom.Text, _prenom.Text) = _parametres.IdentiteCoordinateur;
        _telephone.Text = _parametres.CoordinateurTelephone ?? string.Empty;
        _svi.Text = _parametres.CoordinateurSvi ?? string.Empty;
        _courriel.Text = _parametres.CoordinateurEmail ?? string.Empty;
        _siteWeb.Text = _parametres.CoordinateurSiteWeb ?? string.Empty;
        _calendrier.Checked = _parametres.InvitationsDansCalendrierDedie;
        _apparence.SelectedIndex = string.Equals(_parametres.Apparence, "Sombre", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        _materiaux.Checked = _parametres.MateriauxWindows;
        PorterLImage(_parametres.CoordinateurImage);
    }

    private void ChoisirLImage()
    {
        using var dialogue = new OpenFileDialog { Filter = "Images (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp" };

        if (dialogue.ShowDialog(FindForm()) != DialogResult.OK)
        {
            return;
        }

        if (GestionnaireImage.Importer(dialogue.FileName) is { } nom)
        {
            PorterLImage(nom);
            Annonce?.Invoke(this, "Image copiée : enregistrez les réglages pour l'utiliser.");
        }
        else
        {
            Annonce?.Invoke(this, "L'image n'a pas pu être copiée.");
        }
    }

    private void PorterLImage(string? nom)
    {
        _nomImage = nom;
        _image.Text = string.IsNullOrWhiteSpace(nom) ? "Aucune image" : nom;
    }

    private void Enregistrer()
    {
        _parametres.IdentiteCoordinateur = (Valeur(_nom) ?? string.Empty, Valeur(_prenom) ?? string.Empty);
        _parametres.CoordinateurTelephone = Valeur(_telephone);
        _parametres.CoordinateurSvi = Valeur(_svi);
        _parametres.CoordinateurEmail = Valeur(_courriel);
        _parametres.CoordinateurSiteWeb = Valeur(_siteWeb);
        _parametres.InvitationsDansCalendrierDedie = _calendrier.Checked;
        _parametres.Apparence = _apparence.SelectedIndex == 1 ? "Sombre" : "Clair";
        _parametres.CoordinateurImage = _nomImage;
        _parametres.MateriauxWindows = _materiaux.Checked;
        var ecrits = _parametres.Enregistrer();
        Annonce?.Invoke(this, ecrits ? "Réglages enregistrés." : "Les réglages n'ont pas pu être enregistrés.");
        ApparenceChoisie?.Invoke(this, _apparence.SelectedIndex == 1);
    }

    /// <summary>Levé à l'enregistrement, avec <c>true</c> pour l'apparence sombre.</summary>
    public event EventHandler<bool>? ApparenceChoisie;

    private static string? Valeur(Control controle) =>
        string.IsNullOrWhiteSpace(controle.Text) ? null : controle.Text.Trim();
}
