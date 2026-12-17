using System.ComponentModel;
using System.Text;
using RDVMaker.App;
using RDVMaker.Core.Export;
using RDVMaker.Core.Import;
using RDVMaker.Core.Infrastructure;
using RDVMaker.Core.Referentiels;
using RDVMaker.App.Interface;

namespace RDVMaker.App;

public sealed partial class FenetrePrincipale
{
    private RapportImport? _dernierRapport;

    private ToolStripMenuItem MenuOutils()
    {
        var outils = new ToolStripMenuItem("Outils");
        outils.DropDownItems.Add("Détail du dernier import", null, (_, _) => MontrerLeDetailDeLImport());
        outils.DropDownItems.Add("Copier le corps de l'invitation", null, (_, _) => CopierLeCorps());
        outils.DropDownItems.Add(new ToolStripSeparator());
        outils.DropDownItems.Add("Diagnostic…", null, (_, _) => MontrerLeDiagnostic());
        outils.DropDownItems.Add("Ouvrir le dossier des journaux", null, (_, _) => OuvrirLesJournaux());
        outils.DropDownItems.Add("Exporter le modèle d'invitation…", null, (_, _) => ExporterLeModele());
        outils.DropDownItems.Add("Exporter la liste des sites…", null, (_, _) => ExporterLesSites());
        outils.DropDownItems.Add("Importer une liste de sites…", null, (_, _) => ImporterLesSites());
        outils.DropDownItems.Add("Exporter la liste des techniciens…", null, (_, _) => ExporterLesTechniciens());
        outils.DropDownItems.Add("Importer une liste de techniciens…", null, (_, _) => ImporterDesTechniciens());
        outils.DropDownItems.Add("Lire l'agent affecté (ServiceNow)…", null, async (_, _) => await LireUnTechnicienDansServiceNow());
        outils.DropDownItems.Add("Enregistrer l'extension .rdvi…", null, (_, _) => EnregistrerLExtension());
        outils.DropDownItems.Add(new ToolStripSeparator());
        outils.DropDownItems.Add("À propos", null, (_, _) =>
        {
            using var fenetre = new FrmAPropos();
            fenetre.ShowDialog(this);
        });

        return outils;
    }

    private void MontrerLeDetailDeLImport()
    {
        if (_dernierRapport is null)
        {
            Annoncer("Aucun import n'a encore eu lieu dans cette session.");
            return;
        }

        DialogueTexte.Montrer(this, "Détail du dernier import", _dernierRapport.Detail());
    }

    private void CopierLeCorps()
    {
        var corps = _rendezVous.CorpsDeLInvitation;

        Annoncer(string.IsNullOrWhiteSpace(corps)
            ? "Rien à copier : le bon est vide."
            : PressePapiers.Copier(corps) ? "Corps de l'invitation copié." : "Le presse-papiers est tenu par une autre application.");
    }

    private void MontrerLeDiagnostic()
    {
        var catalogue = CatalogueTypes.Charger();
        var emplacement = CheminsApplication.StockageAcoteDeLExecutable
            ? "à côté de l'exécutable (mode portable)"
            : "dans %APPDATA% (dossier de l'exécutable en lecture seule)";

        var texte = new StringBuilder()
            .AppendLine($"Exécutable : {CheminsApplication.DossierApplication}")
            .AppendLine($"Gabarits externes : {CheminsApplication.DossierModeles}")
            .AppendLine($"Référentiels externes : {CheminsApplication.DossierReferentiels}")
            .AppendLine($"Données utilisateur : {CheminsApplication.DossierDonnees}")
            .AppendLine($"  → {emplacement}")
            .AppendLine($"Journaux : {CheminsApplication.DossierJournaux}")
            .AppendLine()
            .AppendLine("Niveaux de traitement chargés :")
            .AppendLine(string.Join(Environment.NewLine, catalogue.Comptes.Select(c => $"  • {c} : {catalogue.TypesPour(c).Count}")))
            .AppendLine($"Sites enregistrés : {_listes.Sites.Sites.Count}")
            .AppendLine($"Invitations au journal : {_journal.Entrees.Count}")
            .AppendLine($"Image de signature : {_parametres.CoordinateurImage ?? "aucune"}")
            .AppendLine($"Outlook classique détecté : {(OutlookInteropService.OutlookDisponible ? "oui" : "non")}")
            .AppendLine($"Extension .rdvi : {EtatDeLAssociation()}")
            .AppendLine()
            .AppendLine("Import ServiceNow :")
            .AppendLine(string.Join(Environment.NewLine, _import.Catalogue.Instances.Select(i => $"  • {i.Hote} ({i.Compte}) : {i.Modeles.Count} modèle(s)")))
            .AppendLine($"  Navigateur capturé : {string.Join(", ", _parametres.NavigateursCapture)}");

        if (ChargeurRessource.Avertissements.Count > 0)
        {
            texte.AppendLine().AppendLine("Avertissements :");

            foreach (var avertissement in ChargeurRessource.Avertissements)
            {
                texte.AppendLine($"  • {avertissement}");
            }
        }

        DialogueTexte.Montrer(this, "Diagnostic", texte.ToString());
    }

    private static string EtatDeLAssociation() =>
        AssociationExtension.EstObsolete
            ? "enregistrée pour un autre emplacement"
            : AssociationExtension.EstEnregistree ? "enregistrée" : "non enregistrée";

    private void OuvrirLesJournaux()
    {
        try
        {
            Directory.CreateDirectory(CheminsApplication.DossierJournaux);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(CheminsApplication.DossierJournaux) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Win32Exception)
        {
            RDVMaker.Core.Infrastructure.Journal.Erreur("Ouverture du dossier des journaux impossible.", ex);
            Annoncer($"Le dossier des journaux n'a pas pu être ouvert ({ex.Message}).");
        }
    }

    private void EnregistrerLExtension()
    {
        if (!DialogueConfirmation.Demander(
                this,
                "Enregistrer l'extension .rdvi",
                "L'extension .rdvi va être associée à RDVMaker pour votre compte Windows. Aucun droit d'administrateur n'est nécessaire et l'opération est réversible."
                + Environment.NewLine + Environment.NewLine
                + "Si vous déplacez ensuite RDVMaker dans un autre dossier, annulez d'abord l'enregistrement, déplacez l'application, puis réenregistrez depuis le nouvel emplacement : sans quoi le double-clic sur une fiche ne fonctionnera plus.",
                "Enregistrer",
                "Pas maintenant"))
        {
            return;
        }

        Annoncer(AssociationExtension.Enregistrer(out var erreur)
            ? "Extension .rdvi enregistrée : un double-clic sur une fiche ouvre RDVMaker."
            : $"L'extension .rdvi n'a pas pu être enregistrée ({erreur}).");
    }
}
