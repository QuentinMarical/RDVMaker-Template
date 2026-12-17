using System.Text;
using RDVMaker.App;
using RDVMaker.Core.Export;
using RDVMaker.Core.Infrastructure;
using RDVMaker.Core.Modeles;
using RDVMaker.App.Interface;

namespace RDVMaker.App;

public sealed partial class FenetrePrincipale
{
    private readonly BrouillonSaisie _brouillon = new();
    private readonly System.Windows.Forms.Timer _minuteurBrouillon = new() { Interval = 1500 };
    private bool _repriseDejaTranchee;

    private void PlanifierLeBrouillon()
    {
        _minuteurBrouillon.Stop();
        _minuteurBrouillon.Start();
    }

    /// <inheritdoc />
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        _minuteurBrouillon.Stop();


        _brouillon.Effacer();
    }

    private void ProposerLaReprise()
    {
        if (_repriseDejaTranchee)
        {
            return;
        }

        _repriseDejaTranchee = true;

        if (_brouillon.Lire(out var interrompuLe) is not { } brouillon)
        {
            return;
        }

        var ticket = brouillon.Ticket?.Trim();
        var designation = string.IsNullOrEmpty(ticket) ? "Une saisie" : $"La saisie du ticket {ticket}";

        if (DialogueConfirmation.Demander(
                this,
                "Saisie interrompue",
                $"{designation} a été interrompue le {interrompuLe:dddd d MMMM yyyy} à {interrompuLe:HH'h'mm}." + Environment.NewLine + Environment.NewLine + "La reprendre ?",
                "Reprendre",
                "Repartir d'un bon vide",
                parDefautNon: false))
        {
            Basculer(Ecran.RendezVous);
            _rendezVous.Ecrire(brouillon);
            Annoncer("Saisie interrompue reprise : vérifiez-la avant d'ouvrir l'invitation.");
            return;
        }

        _brouillon.Effacer();
    }

    private void Reinitialiser()
    {
        if (!DialogueConfirmation.Demander(this, "Réinitialiser", "Effacer tous les champs du bon ?", "Effacer", "Garder le bon"))
        {
            return;
        }

        _rendezVous.Vider();
        _importPrecedent = null;
        _brouillon.Effacer();
        _rendezVous.Commencer();
        Annoncer("Bon réinitialisé.");
    }

    private void OuvrirDansLeNouvelOutlookDemande()
    {
        var intervention = _rendezVous.Lire();

        if (!Valide(intervention) || !ConfirmerLInvitation(intervention))
        {
            return;
        }

        OuvrirDansLeNouvelOutlook(_rendezVous.Lire());
    }

    private void EnregistrerLeSite()
    {
        var intervention = _rendezVous.Lire();

        if (string.IsNullOrWhiteSpace(intervention.Site))
        {
            Annoncer("Renseignez d'abord un code site.");
            return;
        }

        var nom = intervention.Site.Trim();
        var dejaConnu = _listes.Sites.Trouver(nom) is not null;
        var divergences = _listes.Sites.Divergences(intervention);

        if (divergences.Count > 0
            && !DialogueConfirmation.Demander(
                this,
                "Site déjà connu",
                $"Le site « {nom} » est déjà enregistré avec d'autres valeurs :" + Environment.NewLine + Environment.NewLine
                + string.Join(Environment.NewLine, divergences.Select(d => $"• {d.Champ} : « {d.Ancien} » → « {d.Nouveau} »"))
                + Environment.NewLine + Environment.NewLine + "Les remplacer ?",
                "Remplacer",
                "Laisser tel quel"))
        {
            Annoncer($"Site « {nom} » laissé tel quel.");
            return;
        }

        _listes.Sites.MemoriserDepuis(intervention);
        var ecrit = _listes.Sites.Enregistrer();
        _rendezVous.RafraichirSites();
        Annoncer(!ecrit
            ? $"Site « {nom} » retenu pour cette session seulement : la liste n'a pas pu être écrite sur disque."
            : dejaConnu ? $"Site « {nom} » mis à jour dans la liste." : $"Site « {nom} » ajouté à la liste.");
    }

    private void EnregistrerLeService()
    {
        var service = _rendezVous.Lire().Service?.Trim();

        if (string.IsNullOrEmpty(service))
        {
            Annoncer("Saisissez d'abord le nom du service à enregistrer.");
            return;
        }

        using var dialogue = new FrmAliasService(null, service, depuisLeFormulaire: false);

        if (dialogue.ShowDialog(this) != DialogResult.OK || !_listes.Alias.Definir(dialogue.Departement, dialogue.Alias))
        {
            return;
        }

        var ecrit = _listes.Alias.Enregistrer();
        _rendezVous.RafraichirServices();
        _rendezVous.FixerLeService(dialogue.Alias);
        Annoncer(ecrit
            ? $"Alias enregistré : « {dialogue.Departement} » s'écrira « {dialogue.Alias} »."
            : "Alias retenu pour cette session seulement : la liste n'a pas pu être écrite sur disque.");
    }

    private void ExporterLeModele()
    {
        try
        {
            var dossier = CheminsApplication.DossierModeles;
            Directory.CreateDirectory(dossier);
            File.WriteAllText(Path.Combine(dossier, "objet.txt"), ChargeurRessource.LireEmbarquee(ModeleInvitation.RessourceObjet), Encoding.UTF8);
            File.WriteAllText(Path.Combine(dossier, "corps.txt"), ChargeurRessource.LireEmbarquee(ModeleInvitation.RessourceCorpsTexte), Encoding.UTF8);
            File.WriteAllText(Path.Combine(dossier, "corps.html"), ChargeurRessource.LireEmbarquee(ModeleInvitation.RessourceCorpsHtml), Encoding.UTF8);
            Annoncer($"Gabarits écrits dans {dossier} : modifiez-les puis relancez RDVMaker.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Annoncer($"Les gabarits n'ont pas pu être écrits : {ex.Message}");
        }
    }

    private void ExporterLesSites()
    {
        using var dialogue = new SaveFileDialog { Filter = "Liste de sites RDVMaker (*.json)|*.json", FileName = "sites-rdvmaker.json", OverwritePrompt = true };

        if (dialogue.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        Annoncer(_listes.Sites.Exporter(dialogue.FileName)
            ? $"{_listes.Sites.Sites.Count} site(s) exporté(s) vers {dialogue.FileName}."
            : "La liste des sites n'a pas pu être exportée.");
    }

    private void ImporterLesSites()
    {
        using var dialogue = new OpenFileDialog { Filter = "Liste de sites RDVMaker (*.json)|*.json|Tous les fichiers (*.*)|*.*" };

        if (dialogue.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        if (!_listes.Sites.Importer(dialogue.FileName))
        {
            Annoncer("Ce fichier n'est pas une liste de sites RDVMaker exploitable.");
            return;
        }

        _listes.Sites.Enregistrer();
        _rendezVous.RafraichirSites();
        _vueListes.Rafraichir();
        Annoncer($"Liste importée : {_listes.Sites.Sites.Count} site(s) disponibles.");
    }
}
