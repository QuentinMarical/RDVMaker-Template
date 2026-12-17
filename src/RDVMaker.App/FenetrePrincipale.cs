using System.Diagnostics;
using RDVMaker.Navigateur;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Export;
using RDVMaker.Core.Import;
using RDVMaker.Core.Modeles;
using RDVMaker.Core.Parametres;
using RDVMaker.Core.Referentiels;
using RDVMaker.App.Interface;
using RDVMaker.App.Vues;

namespace RDVMaker.App;

/// <summary>La fenêtre unique : le rail des écrans, l'en-tête du bon, la vue de l'écran et, à droite, le tiroir du navigateur.</summary>
public sealed partial class FenetrePrincipale : Form
{
    private readonly ModeleInvitation _modele = ModeleInvitation.Charger();
    private readonly CatalogueComptes _comptes = CatalogueComptes.Charger();
    private readonly JournalInvitations _journal = JournalInvitations.Charger();
    private readonly ParametresUtilisateur _parametres = ParametresUtilisateur.Charger();
    private readonly ImportServiceNow _import = ImportServiceNow.Charger();
    private readonly ReferentielsPartages _listes = ReferentielsPartages.Charger();
    private readonly RectificationLieu _lieu;

    private readonly RailDesModes _rail = new();
    private readonly EnTeteDuBon _entete = new();
    private readonly Panel _hote = new() { Dock = DockStyle.Fill };
    private readonly Panel _tiroir = new() { Dock = DockStyle.Right, Width = 620, Visible = false };
    private readonly Splitter _poignee = new() { Dock = DockStyle.Right, Width = 5, Visible = false };
    private readonly Label _etat = new() { Dock = DockStyle.Bottom, Height = 28, Font = Jetons.Petit, Padding = new Padding(28, 6, 14, 0) };
    private readonly VueRendezVous _rendezVous;
    private readonly VueJournal _vueJournal;
    private readonly VueReglages _reglages;
    private readonly VueListes _vueListes;
    private readonly List<Bouton> _actionsRendezVous = [];
    private readonly Bouton _basculerNavigateur;
    private bool _navigateurDemande;

    private PanneauNavigateur? _navigateur;
    private Intervention? _importPrecedent;
    private Ecran _ecran;

    /// <param name="ficheAOuvrir">Une fiche <c>.rdvi</c> à ouvrir au démarrage, ou <c>null</c>.</param>
    public FenetrePrincipale(string? ficheAOuvrir)
    {
        Text = "RDVMaker";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        MinimumSize = new Size(1100, 700);
        Size = new Size(1440, 920);
        StartPosition = FormStartPosition.CenterScreen;
        Font = Jetons.Corps;
        KeyPreview = true;

        _rendezVous = new VueRendezVous(CatalogueTypes.Charger(), _comptes, _listes.Sites, _modele, _parametres, _listes.Techniciens, _listes.Alias);
        _lieu = new RectificationLieu(_listes.Sites, question =>
        {
            using var dialogue = new DialogueChoix(question.Titre, question.Question, question.Options, question.Valider, question.CaseACocher);

            return dialogue.ShowDialog(this) == DialogResult.OK ? new ReponseLieu(dialogue.Choix, dialogue.CaseCochee) : null;
        });
        _lieu.SitesModifies += (_, _) => _rendezVous.RafraichirSites();
        _rendezVous.Modifie += (_, _) => ActualiserLEntete();
        _rendezVous.Modifie += (_, _) => PlanifierLeBrouillon();
        _minuteurBrouillon.Tick += (_, _) =>
        {
            _minuteurBrouillon.Stop();
            _brouillon.Enregistrer(_rendezVous.Lire());
        };
        _rendezVous.Annonce += (_, texte) => Annoncer(texte);
        _rendezVous.EnregistrerLeSiteDemande += (_, _) => EnregistrerLeSite();
        _rendezVous.EnregistrerLeServiceDemande += (_, _) => EnregistrerLeService();
        _vueJournal = new VueJournal(_journal);
        _vueJournal.Annonce += (_, texte) => Annoncer(texte);
        _vueJournal.Reprendre += (_, intervention) =>
        {
            Basculer(Ecran.RendezVous);
            _rendezVous.Ecrire(intervention);
            Annoncer($"Bon repris du journal : {intervention.Ticket}. Vérifiez la date avant de renvoyer l'invitation.");
        };
        _vueListes = new VueListes(_listes);
        _vueListes.Annonce += (_, texte) => Annoncer(texte);
        _vueListes.SitesModifies += (_, _) => _rendezVous.RafraichirSites();
        _reglages = new VueReglages(_parametres);
        _reglages.Annonce += (_, texte) => Annoncer(texte);
        _reglages.ApparenceChoisie += (_, sombre) =>
        {
            Jetons.Repeindre(this, sombre, new Control[] { _rendezVous, _vueJournal, _reglages, _vueListes }.Where(v => v.Parent is null).ToArray());
            RDVMaker.App.Theme.Definir(sombre);
            Jetons.AlignerLeNavigateur();
            AppliquerLesMateriaux();
        };

        _basculerNavigateur = new Bouton("Navigateur", principal: false, Jetons.RendezVous);
        _basculerNavigateur.Click += (_, _) => MontrerLeNavigateur(!_navigateurDemande);

        _rendezVous.ImportDemande += async (_, _) => await ImporterDepuisLeNavigateur();
        _entete.Actions.Controls.Add(_basculerNavigateur);

        var menu = new ContextMenuStrip { Font = Jetons.Corps };
        menu.Items.Add("Ouvrir une fiche .rdvi…", null, (_, _) => OuvrirUneFiche());
        ToolStripItem[] actionsDuBon =
        [
            menu.Items.Add("Enregistrer la fiche…", null, (_, _) => EnregistrerLaFiche()),
            menu.Items.Add("Enregistrer un fichier .ics…", null, (_, _) => EnregistrerIcs()),
            menu.Items.Add("Imprimer la fiche…", null, (_, _) => ImprimerLaFiche()),
            menu.Items.Add("Ouvrir l'invitation dans le nouvel Outlook", null, (_, _) => OuvrirDansLeNouvelOutlookDemande()),
            menu.Items.Add("Réinitialiser le bon…", null, (_, _) => Reinitialiser()),
        ];
        menu.Opening += (_, _) =>
        {
            foreach (var action in actionsDuBon)
            {
                action.Available = _ecran == Ecran.RendezVous;
            }
        };
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(MenuOutils());
        var plus = new Bouton("Plus ▾", principal: false, Jetons.RendezVous) { ContextMenuStrip = menu };
        plus.Click += (_, _) => menu.Show(plus, new Point(0, plus.Height));
        _entete.Actions.Controls.Add(plus);
        AjouterActionRendezVous("Ouvrir l'invitation dans Outlook", true, OuvrirDansOutlook);

        Controls.Add(_hote);
        Controls.Add(_poignee);
        Controls.Add(_tiroir);
        Controls.Add(_entete);
        Controls.Add(_etat);
        Controls.Add(_rail);
        MettreALEchelle();

        _rail.ModeChoisi += (_, ecran) => Basculer(ecran);
        Basculer(Ecran.RendezVous);
        Peindre();

        if (ficheAOuvrir is not null)
        {
            _repriseDejaTranchee = true;
            ChargerLaFiche(ficheAOuvrir);
        }
    }

    /// <inheritdoc />
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AppliquerLesMateriaux();
    }

    private void AppliquerLesMateriaux()
    {
        var fluent = Jetons.Fluent;
        Jetons.MicaActif = MaterielsWindows.Appliquer(this, Jetons.EstSombre, fluent ? null : Jetons.Fond, fluent ? null : Jetons.Encre, fluent, _rail.Width);
        Peindre();
    }

    /// <inheritdoc />
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        AppliquerLesMateriaux();
        _rendezVous.Commencer();
        BeginInvoke(ProposerLaReprise);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Control && e.KeyCode == Keys.Enter && _ecran == Ecran.RendezVous)
        {
            OuvrirDansOutlook();
            e.Handled = true;
        }
    }

    private void AjouterActionRendezVous(string texte, bool principal, Action action)
    {
        var bouton = new Bouton(texte, principal, Jetons.RendezVous);
        bouton.Click += (_, _) => action();
        _actionsRendezVous.Add(bouton);
        _entete.Actions.Controls.Add(bouton);
    }

    private void Basculer(Ecran ecran)
    {
        _ecran = ecran;
        _rail.Marquer(ecran);
        _hote.Controls.Clear();
        _hote.Controls.Add(ecran switch
        {
            Ecran.Journal => _vueJournal,
            Ecran.Reglages => _reglages,
            Ecran.Listes => _vueListes,
            _ => (Control)_rendezVous,
        });

        foreach (var bouton in _actionsRendezVous)
        {
            bouton.Visible = ecran == Ecran.RendezVous;
        }

        _basculerNavigateur.Visible = ecran == Ecran.RendezVous;
        PlacerLeTiroir();

        if (ecran == Ecran.RendezVous)
        {
            _rendezVous.RafraichirTechniciens();
            _rendezVous.RafraichirServices();

            if (IsHandleCreated)
            {
                _rendezVous.PlacerLeCurseur();
            }
        }

        if (ecran == Ecran.Journal)
        {
            _vueJournal.Actualiser();
        }

        if (ecran == Ecran.Listes)
        {
            _vueListes.Rafraichir();
        }

        _entete.Colorer(Accent);
        ActualiserLEntete();
        Annoncer(ecran switch
        {
            Ecran.Journal => "Journal : les invitations déjà générées sur ce poste.",
            Ecran.Reglages => "Réglages : vos coordonnées de coordinateur et l'apparence.",
            Ecran.Listes => "Listes : les sites, techniciens et alias de service de ce poste.",
            _ => "Rendez-vous : importez la fiche ou remplissez le bon, l'aperçu suit chaque saisie.",
        });
    }

    private void MettreALEchelle()
    {
        var (taille, minimum) = (Size, MinimumSize);
        RDVMaker.Navigateur.Echelle.Appliquer(this);

        foreach (Control vue in new Control[] { _rendezVous, _vueJournal, _vueListes, _reglages })
        {
            RDVMaker.Navigateur.Echelle.Appliquer(vue);
        }

        var ecran = Screen.FromPoint(Cursor.Position).WorkingArea.Size;
        MinimumSize = new Size(Math.Min(this.Px(minimum.Width), ecran.Width), Math.Min(this.Px(minimum.Height), ecran.Height));
        Size = new Size(Math.Min(this.Px(taille.Width), ecran.Width), Math.Min(this.Px(taille.Height), ecran.Height));
    }

    private static Color Accent => Jetons.RendezVous;

    private void ActualiserLEntete()
    {
        switch (_ecran)
        {
            case Ecran.Journal:
                _entete.AfficherTitre("Journal des invitations", $"{_journal.Entrees.Count} invitation(s) consignée(s) sur ce poste");
                return;
            case Ecran.Reglages:
                _entete.AfficherTitre("Réglages", "Ce qui signe vos invitations, et l'apparence de RDVMaker");
                return;
            case Ecran.Listes:
                _entete.AfficherTitre("Listes du poste", "Sites, techniciens et alias de service");
                return;
        }

        var intervention = _rendezVous.Lire();
        var objet = intervention.TypeCode is null ? "Niveau de traitement à choisir" : intervention.TypeComplet();
        _entete.Afficher(intervention.Ticket, intervention.Compte, Jetons.Lire(_comptes.CouleurDe(intervention.Compte), Jetons.EncreDouce), objet);
    }

    private void Peindre()
    {
        BackColor = Jetons.Fond;
        _etat.BackColor = Jetons.Fond;
        _etat.ForeColor = Jetons.EncreDouce;
        _tiroir.BackColor = Jetons.Surface;
        _poignee.BackColor = Jetons.Trait;
        _entete.Colorer(Accent);
        _rail.Invalidate();
    }

    /// <summary>Montre le navigateur, ou le range hors de l'écran : un panneau masqué n'a pas de fenêtre native et le moteur ne démarre pas.</summary>
    private void PlacerLeTiroir()
    {
        if (_navigateurDemande && _basculerNavigateur.Visible)
        {
            _tiroir.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _tiroir.Dock = DockStyle.Right;
            _tiroir.Width = Math.Max(_tiroir.Width, 620);
            _tiroir.Visible = _poignee.Visible = true;

            return;
        }

        _poignee.Visible = false;

        if (_navigateur is null)
        {
            _tiroir.Visible = false;

            return;
        }

        _tiroir.Dock = DockStyle.None;
        _tiroir.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        _tiroir.SetBounds(-4000, 0, _tiroir.Width, ClientSize.Height);
        _tiroir.Visible = true;
    }

    private void Annoncer(string texte) => _etat.Text = texte;

    private PanneauNavigateur Navigateur()
    {
        if (_navigateur is not null)
        {
            return _navigateur;
        }

        _navigateur = new PanneauNavigateur(
            _import.Catalogue,
            _comptes,
            _parametres.AuthentificationWindowsExplicite ? _parametres.DomainesAuthentificationWindows : [],
            compte => _comptes.CouleurDe(compte) is { } html ? Jetons.Lire(html, Jetons.EncreDouce) : null)
        {
            Dock = DockStyle.Fill,
        };
        _navigateur.CapturePrete += (_, e) =>
        {
            if (_ecran == Ecran.RendezVous)
            {
                Importer(e.Capture, null);
            }
        };
        _tiroir.Controls.Add(_navigateur);
        PlacerLeTiroir();

        return _navigateur;
    }

    private void MontrerLeNavigateur(bool montrer)
    {
        if (montrer)
        {
            Navigateur();
        }

        _navigateurDemande = montrer;
        PlacerLeTiroir();
        _basculerNavigateur.Text = montrer ? "Fermer le navigateur" : "Navigateur";
    }

    private async Task ImporterDepuisLeNavigateur()
    {
        var ticket = _rendezVous.Ticket;

        if (ticket is null)
        {
            Annoncer("Saisissez d'abord le numéro du ticket à importer.");
            return;
        }

        MontrerLeNavigateur(true);
        var adresse = AdresseFiche.Construire(AdresseFiche.InstancePour(_import.Catalogue, _comptes, ticket), ticket);

        Annoncer(adresse is null
            ? $"« {ticket} » ne ressemble à aucun ticket connu : ouvrez la fiche dans le navigateur, elle sera importée dès qu'elle s'affiche."
            : "Lecture de la page en cours…");
        await Navigateur().DemanderImport(adresse);
    }

    private void Importer(string? html, string? texte)
    {
        var resultat = _import.Analyser(html, texte);
        _dernierRapport = resultat.Rapport;

        if (!resultat.Reconnu || resultat.Intervention is null)
        {
            Annoncer($"Fiche non reconnue : {resultat.Rapport.Resume()}");
            return;
        }

        AppliquerLesAlias(resultat);
        var saisie = _rendezVous.Lire();
        _lieu.NommerLeSite(resultat.Intervention, resultat.Rapport);
        var fusion = FusionImport.Appliquer(saisie, resultat.Intervention, _importPrecedent);

        if (fusion.Conserves.Count > 0
            && !DialogueConfirmation.Demander(
                this,
                "Import",
                "La fiche importée contredit votre saisie :" + Environment.NewLine + string.Join(Environment.NewLine, fusion.Conserves.Select(c => $"• {c}"))
                + Environment.NewLine + Environment.NewLine + "Garder votre saisie pour ces champs et importer le reste ?",
                "Importer le reste",
                "Ne rien importer",
                parDefautNon: false))
        {
            Annoncer("Import abandonné : le bon n'a pas été modifié.");
            return;
        }

        _lieu.ArbitrerLAdresse(fusion.Fusionnee, resultat.Intervention, saisie.Adresse, resultat.Rapport);
        fusion.Fusionnee.Commentaires = NotesDeLaFiche.ApresImport(IdentiteFiche.EstLaMeme(_importPrecedent, resultat.Intervention, saisie.Ticket), saisie.Commentaires);
        _rendezVous.Ecrire(fusion.Fusionnee);
        _rendezVous.ProposerLesNotes(resultat.Notes);
        _importPrecedent = resultat.Intervention;
        Annoncer(resultat.Rapport.Resume());
    }

    private bool Valide(Intervention intervention)
    {
        if (_rendezVous.Bloquant is { } bloquant)
        {
            Annoncer($"Le bon ne peut pas partir : {bloquant}");
            return false;
        }

        if (_journal.DernierEnvoi(intervention.Ticket) is { } precedent)
        {
            return DialogueConfirmation.Demander(
                this,
                "Ticket déjà traité",
                $"Une invitation a déjà été générée pour {intervention.Ticket} le {precedent.Horodatage:dd/MM/yyyy à HH:mm} ({precedent.CanalLibelle}).",
                "Générer quand même",
                "Ne rien faire");
        }

        return true;
    }

    private void OuvrirDansOutlook()
    {
        var intervention = _rendezVous.Lire();

        if (!Valide(intervention))
        {
            return;
        }

        if (!ConfirmerLInvitation(intervention))
        {
            return;
        }

        intervention = _rendezVous.Lire();

        if (!OutlookInteropService.OutlookDisponible)
        {
            OuvrirDansLeNouvelOutlook(intervention);
            return;
        }

        try
        {
            UseWaitCursor = true;
            new OutlookInteropService(_modele) { Progression = Annoncer }.OuvrirInvitation(intervention, _parametres.InvitationsDansCalendrierDedie);
            Consigner(intervention, CanalGeneration.OutlookClassique);
            Annoncer("Invitation ouverte dans Outlook : relisez-la, puis envoyez-la.");
        }
        catch (OutlookIndisponibleException ex)
        {
            Annoncer($"Outlook classique a refusé la demande ({ex.Message}) : passage au nouvel Outlook.");
            OuvrirDansLeNouvelOutlook(intervention);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private bool ConfirmerLInvitation(Intervention intervention)
    {
        using var dialogue = new DialogueInvitation(
            FicheImprimable.Resume(_modele, intervention),
            _rendezVous.Obligatoires,
            _rendezVous.Facultatifs,
            string.IsNullOrWhiteSpace(intervention.Coordinateur.Email) ? null : intervention.Coordinateur.Email.Trim(),
            _parametres.InviterCoordinateur,
            _parametres.InvitationsDansCalendrierDedie);

        if (dialogue.ShowDialog(this) != DialogResult.OK)
        {
            Annoncer("Création du rendez-vous abandonnée : rien n'a été envoyé.");
            return false;
        }

        _rendezVous.FixerLesParticipants(dialogue.Obligatoires, dialogue.Facultatifs);
        _parametres.InviterCoordinateur = dialogue.InclureCoordinateur ?? _parametres.InviterCoordinateur;
        _parametres.InvitationsDansCalendrierDedie = dialogue.DansCalendrierDedie;
        _parametres.Enregistrer();

        return true;
    }

    private void OuvrirDansLeNouvelOutlook(Intervention intervention)
    {
        var lien = new NouvelOutlookService(_modele).ConstruireLien(intervention);

        var corpsCopie = lien.CorpsTronque && PressePapiers.Copier(_modele.GenererCorpsTexte(intervention).ReplaceLineEndings(Environment.NewLine));

        try
        {
            Process.Start(new ProcessStartInfo(lien.Url) { UseShellExecute = true });
            Consigner(intervention, CanalGeneration.NouvelOutlook);
            Annoncer(lien.CorpsTronque && !corpsCopie
                ? "Événement ouvert dans le nouvel Outlook, corps abrégé : le presse-papiers était occupé, copiez le corps depuis l'aperçu."
                : lien.CorpsTronque
                ? "Événement ouvert dans le nouvel Outlook. Le corps complet est dans le presse-papiers : collez-le à la place de la version abrégée."
                : "Événement ouvert dans le nouvel Outlook : relisez-le, puis enregistrez-le.");
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            Annoncer($"Le lien vers le nouvel Outlook n'a pas pu s'ouvrir : {ex.Message}");
        }
    }

    private void EnregistrerIcs()
    {
        var intervention = _rendezVous.Lire();

        if (!Valide(intervention))
        {
            return;
        }

        using var dialogue = new SaveFileDialog
        {
            Filter = "Rendez-vous iCalendar (*.ics)|*.ics",
            FileName = NomFichier.Composer(".ics", intervention.Ticket, intervention.TypeCode),
            InitialDirectory = _parametres.DossierExportIcs ?? string.Empty,
        };

        if (dialogue.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            new IcsExportService(_modele).Enregistrer(intervention, dialogue.FileName, _journal.NombreEnvois(intervention.Ticket));
            _parametres.DossierExportIcs = Path.GetDirectoryName(dialogue.FileName);
            _parametres.Enregistrer();
            Consigner(intervention, CanalGeneration.FichierIcs);
            Annoncer($"Fichier .ics enregistré : {dialogue.FileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Annoncer($"Le fichier .ics n'a pas pu être écrit : {ex.Message}");
        }
    }

    private void ImprimerLaFiche()
    {
        var intervention = _rendezVous.Lire();

        if (!DialogueConfirmation.Demander(this, "Imprimer cette fiche d'intervention ?", FicheImprimable.Resume(_modele, intervention), "Imprimer", "Ne pas imprimer", parDefautNon: false))
        {
            Annoncer("Impression abandonnée.");
            return;
        }

        try
        {
            NavigateurParDefaut.Ouvrir(FicheImprimable.Ecrire(_modele, intervention));
            Annoncer("Fiche ouverte dans le navigateur : imprimez-la ou enregistrez-la en PDF.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
        {
            Annoncer($"La fiche n'a pas pu être ouverte : {ex.Message}");
        }
    }

    private void OuvrirUneFiche()
    {
        using var dialogue = new OpenFileDialog { Filter = $"Fiche RDVMaker (*{FicheIntervention.Extension})|*{FicheIntervention.Extension}" };

        if (dialogue.ShowDialog(this) == DialogResult.OK)
        {
            ChargerLaFiche(dialogue.FileName);
        }
    }

    private void ChargerLaFiche(string chemin)
    {
        var intervention = FicheIntervention.Lire(chemin, out var erreur);

        if (intervention is null)
        {
            Annoncer($"La fiche n'a pas pu être lue : {erreur}");
            return;
        }

        Basculer(Ecran.RendezVous);
        _rendezVous.Ecrire(intervention);
        Annoncer($"Fiche ouverte : {Path.GetFileName(chemin)}");
    }

    private void EnregistrerLaFiche()
    {
        var intervention = _rendezVous.Lire();
        using var dialogue = new SaveFileDialog
        {
            Filter = $"Fiche RDVMaker (*{FicheIntervention.Extension})|*{FicheIntervention.Extension}",
            FileName = FicheIntervention.NomFichierPropose(intervention),
        };

        if (dialogue.ShowDialog(this) == DialogResult.OK)
        {
            Annoncer(FicheIntervention.Enregistrer(intervention, dialogue.FileName)
                ? $"Fiche enregistrée : {dialogue.FileName}"
                : "La fiche n'a pas pu être enregistrée.");
        }
    }

    private void Consigner(Intervention intervention, CanalGeneration canal)
    {
        _journal.Consigner(intervention, canal);
        _journal.Enregistrer();
        _brouillon.Effacer();
    }
}
