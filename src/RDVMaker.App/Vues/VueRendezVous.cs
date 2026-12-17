using RDVMaker.Core.Domaine;
using RDVMaker.Core.Infrastructure;
using RDVMaker.Core.Modeles;
using RDVMaker.Core.Parametres;
using RDVMaker.Core.Referentiels;
using RDVMaker.Core.Validation;
using RDVMaker.App.Interface;

namespace RDVMaker.App.Vues;

/// <summary>Le mode Rendez-vous : le bon à remplir à gauche, l'invitation telle qu'elle partira à droite.</summary>
public sealed class VueRendezVous : UserControl
{
    private readonly CatalogueTypes _types;
    private readonly ReferentielSites _sites;
    private readonly ModeleInvitation _modele;
    private readonly ParametresUtilisateur _parametres;

    private readonly TextBox _ticket = Champs.Texte("eINC… / eSCTASK…");
    private readonly ComboBox _compte = Champs.Liste();
    private readonly ComboBox _type = Champs.Liste();
    private readonly DateTimePicker _dateHeure = new RDVMaker.App.Controles.DateTimePickerSombre { Format = DateTimePickerFormat.Custom, CustomFormat = "ddd d MMM yyyy  HH:mm", Font = Jetons.Corps };
    private readonly ComboBox _statut = Champs.Liste();
    private readonly ComboBox _serviceContact = Champs.Liste();
    private readonly ComboBox _technicien = Champs.Liste();
    private readonly ReferentielTechniciens _techniciens;
    private readonly List<string> _technicienObligatoires = [];
    private readonly CatalogueComptes _comptes;
    private readonly NumericUpDown _duree = new() { Minimum = 5, Maximum = 960, Increment = 15, Value = 60, Font = Jetons.Corps };
    private readonly TextBox _info = Champs.Texte();
    private readonly ComboBox _site = Champs.Liste();
    private readonly TextBox _adresse = Champs.Texte();
    private readonly ComboBox _batiment = Champs.Liste();
    private readonly ComboBox _etage = Champs.Liste();
    private readonly TextBox _bureau = Champs.Texte();
    private readonly TextBox _utilisateur = Champs.Texte("NOM Prénom (matricule)");
    private readonly TextBox _telUtilisateur = Champs.Texte();
    private readonly ComboBox _service = Champs.Liste();
    private readonly CheckBox _contactIdentique = Champs.Case("Identique à l'utilisateur");
    private readonly TextBox _contact = Champs.Texte();
    private readonly TextBox _telContact = Champs.Texte();
    private readonly TextBox _retirer = Champs.Texte("Étiquette du poste retiré");
    private readonly TextBox _installer = Champs.Texte("Étiquette du poste installé");
    private readonly TextBox _mission = Champs.Lignes(4);
    private readonly TextBox _obligatoires = Champs.Lignes(2);
    private readonly TextBox _facultatifs = Champs.Lignes(2);
    private readonly Bouton _notes = new(NotesDeLaFiche.LibelleBouton(0, 0), principal: false, Jetons.RendezVous) { AccessibleName = "Choisir les notes de la fiche à reporter dans l'invitation" };

    private readonly Label _objetApercu = new() { Dock = DockStyle.Top, AutoSize = false, Height = 54, Font = Jetons.CorpsGras, Padding = new Padding(20, 16, 20, 0) };
    private readonly Label _lieuApercu = new() { Dock = DockStyle.Top, AutoSize = false, Height = 26, Font = Jetons.Petit, Padding = new Padding(20, 0, 20, 0) };
    private readonly TextBox _corpsApercu = new() { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, BorderStyle = BorderStyle.None, ScrollBars = ScrollBars.Vertical, Font = Jetons.Corps };
    private readonly Label _constats = new() { Dock = DockStyle.Fill, AutoSize = false, Font = Jetons.Petit, Padding = new Padding(28, 8, 8, 0), AccessibleRole = AccessibleRole.StatusBar };

    private readonly Bouton _enregistrerSite = new("Enregistrer ce site", principal: false, Jetons.RendezVous);
    private readonly Bouton _enregistrerService = new("Enregistrer ce service", principal: false, Jetons.RendezVous);
    private readonly AliasServices _alias;
    private readonly OngletsDuBon _saisie;
    private readonly Panel? _panneauApercu;
    private readonly Panel? _separationApercu;

    private bool _ecriture;

    private Intervention _base = new();

    private IReadOnlyList<CommentaireFiche> _notesProposees = [];

    /// <param name="types">Le catalogue des niveaux de traitement.</param>
    /// <param name="comptes">Les comptes clients.</param>
    /// <param name="sites">Les sites connus.</param>
    /// <param name="modele">Le modèle de l'invitation.</param>
    /// <param name="parametres">Les paramètres, pour le coordinateur.</param>
    /// <param name="techniciens">Les techniciens, pour inviter celui qui interviendra.</param>
    /// <param name="alias">Les alias de service, proposés pour le service de l'utilisateur et celui du contact.</param>
    public VueRendezVous(CatalogueTypes types, CatalogueComptes comptes, ReferentielSites sites, ModeleInvitation modele, ParametresUtilisateur parametres, ReferentielTechniciens techniciens, AliasServices alias)
    {
        _alias = alias;
        _techniciens = techniciens;
        _types = types;
        _comptes = comptes;
        _sites = sites;
        _modele = modele;
        _parametres = parametres;
        Dock = DockStyle.Fill;
        BackColor = Jetons.Fond;

        _compte.DropDownStyle = ComboBoxStyle.DropDownList;
        _compte.Items.AddRange([.. comptes.Noms()]);
        _site.Items.AddRange([.. sites.Noms()]);
        _contactIdentique.Checked = true;
        _dateHeure.Value = DateTime.Today.AddDays(1).AddHours(9);
        _statut.Items.AddRange([.. ListesSaisie.Statuts]);
        _technicien.DropDownStyle = ComboBoxStyle.DropDownList;
        _batiment.Items.AddRange([.. ListesLieu.Batiments]);
        _etage.Items.AddRange([.. ListesLieu.Etages]);
        RafraichirServices();
        RafraichirTechniciens();
        _enregistrerSite.Click += (_, _) => EnregistrerLeSiteDemande?.Invoke(this, EventArgs.Empty);
        _enregistrerService.Click += (_, _) => EnregistrerLeServiceDemande?.Invoke(this, EventArgs.Empty);

        _saisie = new OngletsDuBon { Dock = DockStyle.Fill };
        Composer();

        var apercu = _panneauApercu = new Panel { Dock = DockStyle.Right, Width = 440, BackColor = Jetons.Surface };
        var titreApercu = new Label { Dock = DockStyle.Top, Height = 34, Text = "L'invitation telle qu'elle partira", Font = Jetons.Petit, ForeColor = Jetons.EncreDouce, Padding = new Padding(20, 12, 0, 0), BackColor = Jetons.Fond };
        var corps = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 6, 16, 6), BackColor = Jetons.Surface };
        _corpsApercu.BackColor = Jetons.Surface;
        _corpsApercu.ForeColor = Jetons.Encre;
        _corpsApercu.AccessibleName = "Corps de l'invitation";
        corps.Controls.Add(_corpsApercu);
        apercu.Controls.Add(corps);
        apercu.Controls.Add(_lieuApercu);
        apercu.Controls.Add(_objetApercu);
        apercu.Controls.Add(titreApercu);
        _objetApercu.ForeColor = Jetons.Encre;
        _lieuApercu.ForeColor = Jetons.EncreDouce;

        var separation = _separationApercu = new Panel { Dock = DockStyle.Right, Width = 1, BackColor = Jetons.Trait };

        Controls.Add(_saisie);
        Controls.Add(separation);
        Controls.Add(apercu);
        _constats.Dock = DockStyle.Fill;
        _basculeApercu.Dock = DockStyle.Right;
        _basculeApercu.Click += (_, _) =>
        {
            var affiche = BasculerApercu();

            Annonce?.Invoke(this, affiche
                ? "Aperçu de l'invitation affiché."
                : _apercuDemande
                    ? "La fenêtre est trop étroite pour l'aperçu : agrandissez-la ou fermez le navigateur."
                    : "Aperçu de l'invitation masqué.");
        };
        var bas = new Panel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(0, 6, 28, 6) };
        bas.Controls.Add(_constats);
        bas.Controls.Add(_basculeApercu);
        Controls.Add(bas);

        _ticket.TextChanged += (_, _) => DeduireLeCompte();
        _compte.SelectedIndexChanged += (_, _) =>
        {
            RemplirLesTypes();
            InviterLeTechnicien();
        };
        _technicien.SelectedIndexChanged += (_, _) => InviterLeTechnicien();
        _type.SelectedIndexChanged += (_, _) => AppliquerLaDureeDuType();
        _site.SelectedIndexChanged += (_, _) => CompleterDepuisLeSite();
        _contactIdentique.CheckedChanged += (_, _) => _contact.Enabled = _telContact.Enabled = _serviceContact.Enabled = !_contactIdentique.Checked;
        _contact.Enabled = _telContact.Enabled = _serviceContact.Enabled = false;
        Brancher(_saisie);

        if (_compte.Items.Count > 0)
        {
            _compte.SelectedIndex = 0;
        }

        Actualiser();
    }

    /// <inheritdoc />
    protected override void OnLayout(LayoutEventArgs e)
    {
        if (_panneauApercu is not null && _separationApercu is not null && Width > 0)
        {
            var large = _apercuDemande && Width >= _panneauApercu.Width + RDVMaker.Navigateur.Echelle.Px(this, LargeurMinimaleDuBon);

            if (_panneauApercu.Visible != large)
            {
                _panneauApercu.Visible = _separationApercu.Visible = large;
            }
        }

        base.OnLayout(e);
    }

    private const int LargeurMinimaleDuBon = 600;

    private bool _apercuDemande;

    private readonly Bouton _basculeApercu = new("Afficher l'aperçu", principal: false, Jetons.RendezVous);

    /// <summary>Levé quand le technicien demande l'import de la fiche à côté du numéro.</summary>
    public event EventHandler? ImportDemande;

    /// <summary>Montre ou masque l'aperçu de l'invitation ; masqué au démarrage pour laisser toute la largeur au bon.</summary>
    /// <returns><c>true</c> quand l'aperçu est effectivement affiché, <c>false</c> quand il est masqué ou que la fenêtre est trop étroite pour le recevoir.</returns>
    public bool BasculerApercu()
    {
        _apercuDemande = !_apercuDemande;
        PerformLayout();
        _basculeApercu.Text = _apercuDemande ? "Masquer l'aperçu" : "Afficher l'aperçu";

        return _panneauApercu?.Visible == true;
    }

    /// <summary>Vrai quand l'utilisateur a demandé l'aperçu.</summary>
    public bool ApercuDemande => _apercuDemande;

    /// <summary>Levé à chaque modification du bon.</summary>
    public event EventHandler? Modifie;

    /// <summary>Le numéro de ticket saisi.</summary>
    public string? Ticket => Valeur(_ticket);

    /// <summary>Le compte choisi.</summary>
    public string? Compte => Valeur(_compte);

    /// <summary>Les participants obligatoires saisis.</summary>
    public string Obligatoires => _obligatoires.Text;

    /// <summary>Les participants facultatifs saisis.</summary>
    public string Facultatifs => _facultatifs.Text;

    /// <summary>Le texte du corps de l'invitation tel que l'aperçu le montre, ou vide tant que le bon n'a pas de ticket.</summary>
    public string CorpsDeLInvitation => string.IsNullOrWhiteSpace(Ticket) ? string.Empty : _corpsApercu.Text;

    /// <summary>Reporte dans le bon les participants relus avant l'envoi.</summary>
    /// <param name="obligatoires">Les participants obligatoires.</param>
    /// <param name="facultatifs">Les participants facultatifs.</param>
    public void FixerLesParticipants(string obligatoires, string facultatifs)
    {
        _obligatoires.Text = obligatoires;
        _facultatifs.Text = facultatifs;
    }

    /// <summary>Relit la liste des techniciens, que l'écran Listes a pu changer.</summary>
    public void RafraichirTechniciens()
    {
        var choisi = _technicien.SelectedItem as string;
        var ecriture = _ecriture;
        _ecriture = true;
        _technicien.Items.Clear();
        _technicien.Items.Add(AucunTechnicien);
        _technicien.Items.AddRange([.. _techniciens.Techniciens.Select(t => t.Affichage).Order(StringComparer.CurrentCultureIgnoreCase)]);
        _technicien.SelectedItem = choisi is not null && _technicien.Items.Contains(choisi) ? choisi : AucunTechnicien;
        _ecriture = ecriture;
    }

    private const string AucunTechnicien = "(aucun)";

    private static DateTimePicker DateFacultative(string nom) =>
        new RDVMaker.App.Controles.DateTimePickerSombre { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false, Font = Jetons.Corps, AccessibleName = nom };

    private void InviterLeTechnicien()
    {
        if (_ecriture)
        {
            return;
        }

        var technicien = _technicien.SelectedItem is string nom && nom != AucunTechnicien ? _techniciens.Trouver(nom) : null;
        Poser(_obligatoires, _technicienObligatoires, technicien?.Courriel);
    }

    private static void Poser(TextBox zone, List<string> posees, string? adresse)
    {
        if (posees.Count == 0 && string.IsNullOrWhiteSpace(adresse))
        {
            return;
        }

        var dejaSaisie = ListeParticipants.Contient(zone.Text, adresse) && !posees.Contains(adresse!.Trim(), StringComparer.OrdinalIgnoreCase);
        zone.Text = ListeParticipants.Remplacer(zone.Text, posees, [adresse]);
        posees.Clear();

        if (!dejaSaisie && !string.IsNullOrWhiteSpace(adresse))
        {
            posees.Add(adresse.Trim());
        }
    }

    private void DeduireLeCompte()
    {
        if (_ecriture || _comptes.CompteDeduit(_ticket.Text, Compte) is not { } deduit)
        {
            return;
        }

        var rang = _compte.Items.Cast<string>().ToList().FindIndex(c => string.Equals(c, deduit, StringComparison.OrdinalIgnoreCase));

        if (rang >= 0)
        {
            _compte.SelectedIndex = rang;
            Annonce?.Invoke(this, $"Compte basculé sur {deduit} d'après le numéro de ticket.");
        }
    }

    /// <summary>Relit les alias de service, que l'écran Listes a pu changer.</summary>
    public void RafraichirServices()
    {
        var service = _service.Text;
        var contact = _serviceContact.Text;
        var alias = _alias.Liste.Select(a => a.Alias).Distinct(StringComparer.OrdinalIgnoreCase).ToArray<object>();

        foreach (var liste in new[] { _service, _serviceContact })
        {
            liste.Items.Clear();
            liste.Items.AddRange(alias);
        }

        _service.Text = service;
        _serviceContact.Text = contact;
    }

    /// <summary>Levé quand le technicien demande d'enregistrer le site du bon dans la liste des sites.</summary>
    public event EventHandler? EnregistrerLeSiteDemande;

    /// <summary>Levé quand le technicien demande d'enregistrer le service du bon comme alias.</summary>
    public event EventHandler? EnregistrerLeServiceDemande;

    /// <summary>Levé pour une phrase à afficher dans la barre d'état.</summary>
    public event EventHandler<string>? Annonce;

    /// <summary>Pose le service de l'utilisateur.</summary>
    /// <param name="service">Le service.</param>
    public void FixerLeService(string service) => _service.Text = service;

    /// <summary>Le premier constat bloquant, ou <c>null</c> quand le bon peut partir.</summary>
    public string? Bloquant =>
        InterventionValidator.Valider(Lire()).FirstOrDefault(e => e.Niveau == NiveauValidation.Erreur) is { Message.Length: > 0 } erreur ? erreur.Message : null;

    /// <summary>Propose les notes de l'historique lues par l'import ; la prochaine écriture du bon les efface.</summary>
    /// <param name="notes">Les notes lues.</param>
    public void ProposerLesNotes(IReadOnlyList<CommentaireFiche>? notes)
    {
        _notesProposees = notes ?? [];
        ActualiserLesNotes();
    }

    /// <summary>Lit le bon dans une intervention.</summary>
    public Intervention Lire()
    {
        var intervention = new Intervention
        {
            Ticket = Valeur(_ticket),
            Compte = Valeur(_compte),
            InfoSupplementaire = Valeur(_info),
            Duree = TimeSpan.FromMinutes((double)_duree.Value),
            Site = Valeur(_site),
            Adresse = Valeur(_adresse),
            Batiment = Valeur(_batiment),
            Etage = Valeur(_etage),
            Bureau = Valeur(_bureau),
            Service = Valeur(_service),
            MaterielARetirer = Valeur(_retirer),
            MaterielAInstaller = Valeur(_installer),
            DescriptionMission = Valeur(_mission),
        };

        CompositionBon.ReprendreLeNonAffiche(intervention, _base);

        intervention.DateDebut = _dateHeure.Value.Date.AddHours(_dateHeure.Value.Hour).AddMinutes(_dateHeure.Value.Minute);
        intervention.Statut = Valeur(_statut);

        var type = _types.Resoudre(intervention.Compte, _type.SelectedItem as TypeIntervention, _type.Text);
        intervention.TypeCode = type?.Code ?? Valeur(_type);
        intervention.TypeLibelle = type?.Libelle;

        intervention.Utilisateur.Identite = Valeur(_utilisateur);
        intervention.Utilisateur.Telephones = Valeur(_telUtilisateur);
        CompositionBon.PorterLeContact(intervention, _contactIdentique.Checked, Valeur(_contact), Valeur(_telContact), Valeur(_serviceContact));
        CompositionBon.PorterLeCoordinateur(intervention, _parametres, RDVMaker.App.Parametres.GestionnaireImage.CheminComplet(_parametres.CoordinateurImage));

        foreach (var adresse in AdresseCourriel.Decouper(_obligatoires.Text))
        {
            intervention.ParticipantsObligatoires.Add(adresse);
        }

        foreach (var adresse in AdresseCourriel.Decouper(_facultatifs.Text))
        {
            intervention.ParticipantsFacultatifs.Add(adresse);
        }

        return intervention;
    }

    /// <summary>Écrit une intervention dans le bon.</summary>
    /// <param name="intervention">L'intervention à afficher.</param>
    public void Ecrire(Intervention intervention)
    {
        _ecriture = true;
        _base = intervention;
        _notesProposees = [];
        ActualiserLesNotes();

        try
        {
            _ticket.Text = intervention.Ticket ?? string.Empty;

            if (intervention.Compte is { } compte && _compte.Items.IndexOf(compte) is var rang and >= 0)
            {
                _compte.SelectedIndex = rang;
            }

            RemplirLesTypes();
            _type.SelectedItem = _types.Trouver(intervention.Compte, intervention.TypeCode);

            if (_type.SelectedItem is null)
            {
                _type.Text = intervention.TypeCode ?? string.Empty;
            }

            Dater(_dateHeure, intervention.DateDebut);
            _statut.Text = intervention.Statut ?? string.Empty;
            _serviceContact.Text = intervention.ServiceContact ?? string.Empty;
            _technicienObligatoires.Clear();
            _technicien.SelectedItem = AucunTechnicien;
            _duree.Value = Math.Clamp((decimal)intervention.Duree.TotalMinutes, _duree.Minimum, _duree.Maximum);
            _info.Text = intervention.InfoSupplementaire ?? string.Empty;
            _site.Text = intervention.Site ?? string.Empty;
            _adresse.Text = intervention.Adresse ?? string.Empty;
            _batiment.Text = intervention.Batiment ?? string.Empty;
            _etage.Text = intervention.Etage ?? string.Empty;
            _bureau.Text = intervention.Bureau ?? string.Empty;
            _utilisateur.Text = intervention.Utilisateur.Identite ?? string.Empty;
            _telUtilisateur.Text = intervention.Utilisateur.Telephones ?? string.Empty;
            _service.Text = intervention.Service ?? string.Empty;
            _contactIdentique.Checked = string.IsNullOrWhiteSpace(intervention.Contact.Identite);
            _contact.Text = intervention.Contact.Identite ?? string.Empty;
            _telContact.Text = intervention.Contact.Telephones ?? string.Empty;
            _retirer.Text = intervention.MaterielARetirer ?? string.Empty;
            _installer.Text = intervention.MaterielAInstaller ?? string.Empty;
            _mission.Text = intervention.DescriptionMission ?? string.Empty;
            _obligatoires.Text = string.Join("; ", intervention.ParticipantsObligatoires);
            _facultatifs.Text = string.Join("; ", intervention.ParticipantsFacultatifs);
        }
        finally
        {
            _ecriture = false;
        }

        Actualiser();
    }

    /// <summary>Relit la liste des sites, après qu'un import en a créé ou complété un.</summary>
    public void RafraichirSites()
    {
        var saisi = _site.Text;
        _site.Items.Clear();
        _site.Items.AddRange([.. _sites.Noms()]);
        _site.Text = saisi;
    }

    /// <summary>Remonte en haut du bon et place le curseur dans le numéro du ticket.</summary>
    public void Commencer()
    {
        _saisie.Choisir(0);
        PlacerLeCurseur();

        if (IsHandleCreated)
        {
            BeginInvoke(PlacerLeCurseur);
        }
    }

    /// <summary>Place le curseur dans le numéro du ticket, sans toucher au défilement.</summary>
    public void PlacerLeCurseur()
    {
        if (!_ticket.Visible)
        {
            return;
        }

        if (ParentForm is { } fenetre)
        {
            fenetre.ActiveControl = _ticket;
        }
        else
        {
            _ticket.Focus();
        }
    }

    /// <summary>Vide le bon.</summary>
    public void Vider() => Ecrire(new Intervention { Compte = Compte });

    private static void Dater(DateTimePicker champ, DateTime? date)
    {
        if (date is { } valeur && valeur >= champ.MinDate && valeur <= champ.MaxDate)
        {
            champ.Value = valeur;
            champ.Checked = true;
        }
        else if (champ.ShowCheckBox)
        {
            champ.Checked = false;
        }
    }

    private void Composer()
    {
        var ticket = new SectionDuBon("Le ticket", "Ce que la fiche ServiceNow demande.");
        var ligneTicket = new Panel { Height = Jetons.Fluent ? _ticket.PreferredSize.Height + (2 * LogicalToDeviceUnits(5)) : _ticket.Height + 2 };
        var importer = new Bouton("Importer la fiche", principal: false, Jetons.RendezVous) { Dock = DockStyle.Right, AutoSize = false, Width = 140, Padding = new Padding(0), Margin = new Padding(0) };
        importer.Click += (_, _) => ImportDemande?.Invoke(this, EventArgs.Empty);
        Control champTicket = Jetons.Fluent ? new CadreDeSaisie(_ticket) : _ticket;
        champTicket.Dock = DockStyle.Fill;
        ligneTicket.Controls.Add(champTicket);
        ligneTicket.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 8 });
        ligneTicket.Controls.Add(importer);
        ligneTicket.AccessibleName = "Numéro";
        _ticket.SizeChanged += (_, _) =>
        {
            var hauteur = Jetons.Fluent ? _ticket.PreferredSize.Height + (2 * LogicalToDeviceUnits(5)) : _ticket.Height + 2;

            if (ligneTicket.Height != hauteur)
            {
                ligneTicket.Height = hauteur;
            }
        };
        ticket.Ajouter("Numéro", ligneTicket, large: true);
        ticket.Ajouter("Compte client", _compte);
        ticket.Ajouter("Niveau de traitement", _type, large: true);
        ticket.Ajouter("Information supplémentaire", _info, large: true);

        var quand = new SectionDuBon("Le rendez-vous", "Date, heure et durée prévues.");
        quand.Ajouter("Date et heure", _dateHeure);
        quand.Ajouter("Durée (minutes)", _duree);

        var lieu = new SectionDuBon("Le lieu", "Choisir un site connu complète l'adresse.");
        lieu.Ajouter("Site", _site, large: true);
        lieu.Ajouter("Adresse", _adresse, large: true);
        lieu.Ajouter("Bâtiment", _batiment);
        lieu.Ajouter("Étage", _etage);
        lieu.Ajouter("Bureau", _bureau);
        lieu.Ajouter(string.Empty, _enregistrerSite, large: true);

        var beneficiaire = new SectionDuBon("Le bénéficiaire", "Qui a demandé l'intervention et en profite.");
        beneficiaire.Ajouter("Utilisateur (nom, prénom, matricule)", _utilisateur);
        beneficiaire.Ajouter("Téléphones", _telUtilisateur);
        beneficiaire.Ajouter("Service", _service);
        beneficiaire.Ajouter("Statut", _statut);
        beneficiaire.Ajouter(string.Empty, _enregistrerService, large: true);

        var contact = new SectionDuBon("Le contact", "Qui joindre sur place.");
        contact.Ajouter(string.Empty, _contactIdentique, large: true);
        contact.Ajouter("Contact sur place", _contact);
        contact.Ajouter("Téléphones du contact", _telContact);
        contact.Ajouter("Service du contact", _serviceContact);

        var materiel = new SectionDuBon("Le matériel", "Les postes échangés.");
        materiel.Ajouter("À retirer", _retirer);
        materiel.Ajouter("À installer", _installer);

        var mission = new SectionDuBon("La mission", "Le détail lu par le technicien.");
        mission.Ajouter("Description", _mission, large: true);
        mission.Ajouter("Historique", _notes);
        _notes.AutoSize = true;
        _notes.Click += (_, _) => ChoisirLesNotes();

        var invites = new SectionDuBon("Les invités", "Qui reçoit l'invitation.");
        invites.Ajouter("Technicien invité", _technicien, large: true);
        invites.Ajouter("Participants obligatoires", _obligatoires);
        invites.Ajouter("Participants facultatifs", _facultatifs);

        _saisie.Ajouter("Demande", ticket, mission);
        _saisie.Ajouter("Personnes", beneficiaire, contact);
        _saisie.Ajouter("Lieu", lieu);
        _saisie.Ajouter("Matériel", materiel);
        _saisie.Ajouter("Rendez-vous", quand, invites);
    }

    private void ChoisirLesNotes()
    {
        using var dialogue = new DialogueNotes(_notesProposees, _base.Commentaires);

        if (dialogue.ShowDialog(FindForm()) != DialogResult.OK)
        {
            return;
        }

        _base.Commentaires = [.. dialogue.Retenues];
        ActualiserLesNotes();
        Actualiser();
    }

    private void ActualiserLesNotes()
    {
        var disponibles = NotesDeLaFiche.Disponibles(_notesProposees, _base.Commentaires).Count;
        _notes.Enabled = disponibles > 0;
        _notes.Text = NotesDeLaFiche.LibelleBouton(_base.Commentaires.Count, disponibles);
    }

    private void Brancher(Control parent)
    {
        foreach (Control enfant in parent.Controls)
        {
            switch (enfant)
            {
                case TextBox or ComboBox:
                    enfant.TextChanged += (_, _) => Actualiser();
                    break;
                case CheckBox coche:
                    coche.CheckedChanged += (_, _) => Actualiser();
                    break;
                case DateTimePicker date:
                    date.ValueChanged += (_, _) => Actualiser();
                    break;
                case NumericUpDown nombre:
                    nombre.ValueChanged += (_, _) => Actualiser();
                    break;
            }

            Brancher(enfant);
        }
    }

    private void RemplirLesTypes()
    {
        var saisi = _type.Text;
        _type.BeginUpdate();
        _type.Items.Clear();
        _type.Items.AddRange([.. _types.TypesPour(Compte)]);
        _type.EndUpdate();
        _type.Text = saisi;
        Actualiser();
    }

    private void AppliquerLaDureeDuType()
    {
        if (!_ecriture && _type.SelectedItem is TypeIntervention type)
        {
            _duree.Value = Math.Clamp(type.DureeMinutes, (int)_duree.Minimum, (int)_duree.Maximum);
        }
    }

    private void CompleterDepuisLeSite()
    {
        if (_ecriture || _sites.Trouver(_site.Text) is not { } site)
        {
            return;
        }

        _adresse.Text = site.Adresse ?? _adresse.Text;
        _batiment.Text = site.Batiment ?? _batiment.Text;
        _etage.Text = site.Etage ?? _etage.Text;
        _bureau.Text = site.Bureau ?? _bureau.Text;
    }

    private void Actualiser()
    {
        if (_ecriture)
        {
            return;
        }

        var intervention = Lire();
        _objetApercu.Text = string.IsNullOrWhiteSpace(intervention.Ticket)
            ? "Commencez par « Importer la fiche » depuis le navigateur : le bon se remplit seul."
            : _modele.GenererObjet(intervention);
        _lieuApercu.Text = _modele.GenererLieu(intervention);
        _corpsApercu.Text = _modele.GenererCorpsTexte(intervention).ReplaceLineEndings(Environment.NewLine);

        
        var constats = InterventionValidator.Valider(intervention);
        _constats.BackColor = constats.Any(c => c.Niveau == NiveauValidation.Erreur) ? Color.FromArgb(28, Jetons.Alerte) : Jetons.Fond;
        _constats.ForeColor = constats.Count > 0 ? Jetons.Alerte : Jetons.Succes;
        _constats.Text = constats.Count == 0
            ? "Le bon est complet : l'invitation peut partir."
            : constats.Count == 1 ? constats[0].Message : $"{constats[0].Message} ({constats.Count - 1} autre(s) point(s) à revoir)";
        _constats.AccessibleDescription = string.Join(" ", constats.Select(c => c.Message));

        Modifie?.Invoke(this, EventArgs.Empty);
    }

    private static string? Valeur(Control controle) =>
        string.IsNullOrWhiteSpace(controle.Text) ? null : controle.Text.Trim();
}
