using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Infrastructure;
using RDVMaker.Core.Modeles;

namespace RDVMaker.Core.Export;

/// <summary>Ouvre une convocation pré-remplie dans Outlook classique.</summary>
[SupportedOSPlatform("windows")]
public sealed class OutlookInteropService
{
    private const int OlAppointmentItem = 1;
    private const int OlFolderCalendrier = 9;
    private const string NomCalendrierDedie = "RDVMaker";

    /// <summary>
    /// Crée le rendez-vous dans le calendrier « RDVMaker », rangé sous le calendrier de l'envoyeur. Ce calendrier se masque en décochant
    /// sa case, sans toucher au calendrier principal. Le rendez-vous reste une réunion : les invités reçoivent la vraie invitation.
    /// </summary>
    /// <param name="application">L'instance Outlook.</param>
    private static dynamic CreerDansCalendrierDedie(dynamic application)
    {
        dynamic espace = application.GetNamespace("MAPI");
        dynamic calendrierPrincipal = espace.GetDefaultFolder(OlFolderCalendrier);
        dynamic? dossier = null;

        foreach (dynamic sousDossier in calendrierPrincipal.Folders)
        {
            if (string.Equals((string)sousDossier.Name, NomCalendrierDedie, StringComparison.OrdinalIgnoreCase))
            {
                dossier = sousDossier;
                break;
            }
        }

        if (dossier is null)
        {
            dossier = calendrierPrincipal.Folders.Add(NomCalendrierDedie, OlFolderCalendrier);
        }

        return dossier.Items.Add(OlAppointmentItem);
    }
    private const int OlMeeting = 1;
    private const int OlBusy = 2;
    private const int OlRequired = 1;
    private const int OlOptional = 2;

    /// <summary>wdCollapseEnd : réduit une plage Word à son point final.</summary>
    private const int WdCollapseEnd = 0;

    private readonly ModeleInvitation _modele;

    public OutlookInteropService(ModeleInvitation modele)
    {
        _modele = modele ?? throw new ArgumentNullException(nameof(modele));
    }

    /// <summary>Minutes de rappel avant le début du rendez-vous.</summary>
    public int RappelMinutes { get; set; } = 15;

    /// <summary>
    /// Identifiants sous lesquels Outlook classique peut se présenter, du plus général au plus
    /// ancien.
    /// </summary>
    internal static readonly string[] ProgIdsOutlook =
    [
        "Outlook.Application",
        "Outlook.Application.16",
        "Outlook.Application.15",
        "Outlook.Application.14",
    ];

    /// <summary>Comment le service trouve Outlook.</summary>
    internal Func<Type?> ResolveurOutlook { get; set; } = TypeOutlook;

    /// <summary>Comment le service obtient l'objet <c>Application</c>.</summary>
    internal Func<Type, object?> ActivateurCom { get; set; } = Activator.CreateInstance;

    /// <summary>Où trouver <c>OUTLOOK.EXE</c>, et comment le démarrer.</summary>
    internal Func<Type?, string?> LocalisateurOutlook { get; set; } = DemarrageOutlook.Localiser;

    internal Func<string, TimeSpan, bool> LanceurOutlook { get; set; } = DemarrageOutlook.Lancer;

    internal Action<TimeSpan> Patienter { get; set; } = Thread.Sleep;

    /// <summary>
    /// Prévient l'appelant de ce qui prend du temps : le démarrage d'Outlook dure plusieurs
    /// secondes, pendant lesquelles un bouton qui ne répond pas passe pour un blocage.
    /// </summary>
    public Action<string>? Progression { get; set; }

    /// <summary>Nombre de tentatives d'attachement après le démarrage d'Outlook.</summary>
    public int TentativesApresDemarrage { get; set; } = 6;

    /// <summary>Délai entre deux tentatives. Six fois trois secondes couvrent un démarrage lent.</summary>
    public TimeSpan DelaiEntreTentatives { get; set; } = TimeSpan.FromSeconds(3);

    /// <summary>Temps laissé à Outlook pour ouvrir sa fenêtre avant la première tentative.</summary>
    public TimeSpan AttenteDemarrage { get; set; } = TimeSpan.FromSeconds(20);

    /// <summary>Vrai si un Outlook pilotable par COM est présent sur le poste.</summary>
    public static bool OutlookDisponible => TypeOutlook() is not null;

    /// <summary>Premier ProgID Outlook qui se résout, ou <c>null</c> si aucun.</summary>
    internal static Type? TypeOutlook()
    {
        foreach (var progId in ProgIdsOutlook)
        {
            if (Type.GetTypeFromProgID(progId) is { } type)
            {
                return type;
            }
        }

        return null;
    }

    /// <summary>
    /// Crée la convocation et l'affiche dans Outlook.
    /// </summary>
    /// <exception cref="OutlookIndisponibleException">Outlook classique n'est pas pilotable.</exception>
    public void OuvrirInvitation(Intervention intervention, bool dansCalendrierDedie = false)
    {
        ArgumentNullException.ThrowIfNull(intervention);

        var typeApplication = ResolveurOutlook()
            ?? throw new OutlookIndisponibleException(
                "Aucun Outlook classique n'a été détecté sur ce poste. "
                + "Le « nouvel Outlook » et Outlook Web ne peuvent pas être pilotés : "
                + "utilisez l'enregistrement au format .ics.");

        dynamic? application = null;
        dynamic? rendezVous = null;

        try
        {
            application = ObtenirApplication(typeApplication);

            rendezVous = dansCalendrierDedie
                ? CreerDansCalendrierDedie(application)
                : application.CreateItem(OlAppointmentItem);

            rendezVous.MeetingStatus = OlMeeting;
            rendezVous.Subject = _modele.GenererObjet(intervention);
            rendezVous.Location = _modele.GenererLieu(intervention);
            rendezVous.Start = intervention.DateDebut;
            rendezVous.Duration = (int)intervention.Duree.TotalMinutes;
            rendezVous.BusyStatus = OlBusy;
            rendezVous.ReminderSet = true;
            rendezVous.ReminderMinutesBeforeStart = RappelMinutes;

            rendezVous.Body = _modele.GenererCorpsTexte(intervention);

            AjouterParticipants(rendezVous, intervention);
            JoindreFiche(rendezVous, intervention);

            rendezVous.Display(false);

            AppliquerCorpsHtml(rendezVous, intervention, _modele);
            AjouterImageSignature(rendezVous, intervention.Coordinateur.CheminImage);
        }
        catch (Exception ex) when (ex is COMException or RuntimeBinderException)
        {
            throw new OutlookIndisponibleException(
                $"Outlook a refusé la demande ({ex.Message}). "
                + "Utilisez le bouton « Nouvel Outlook » ou l'enregistrement au format .ics.",
                ex);
        }
        finally
        {
            LibererComObject(rendezVous);
            LibererComObject(application);
        }
    }

    /// <summary>Obtient l'objet <c>Application</c> d'Outlook, en le démarrant s'il ne tourne pas.</summary>
    private dynamic ObtenirApplication(Type typeApplication)
    {
        try
        {
            return ActivateurCom(typeApplication)
                ?? throw new OutlookIndisponibleException("Outlook n'a pas pu être démarré.");
        }
        catch (Exception premiere) when (DemarrageOutlook.MeriteUneRelance(premiere))
        {
            return DemarrerPuisReessayer(typeApplication, premiere);
        }
    }

    private dynamic DemarrerPuisReessayer(Type typeApplication, Exception premiere)
    {
        var chemin = LocalisateurOutlook(typeApplication);

        if (chemin is null)
        {
            throw new OutlookIndisponibleException(
                $"Outlook classique n'a pas pu être démarré ({premiere.Message}). "
                + "Utilisez le bouton « Nouvel Outlook » ou l'enregistrement au format .ics.",
                premiere);
        }

        Progression?.Invoke("Outlook est fermé : démarrage en cours, l'invitation suivra.");

        if (!LanceurOutlook(chemin, AttenteDemarrage))
        {
            throw new OutlookIndisponibleException(
                $"Outlook classique n'a pas pu être démarré ({premiere.Message}). "
                + "Ouvrez-le puis réessayez, ou utilisez l'enregistrement au format .ics.",
                premiere);
        }

        Exception derniere = premiere;

        for (var tentative = 1; tentative <= TentativesApresDemarrage; tentative++)
        {
            try
            {
                return ActivateurCom(typeApplication)
                    ?? throw new OutlookIndisponibleException("Outlook n'a pas pu être démarré.");
            }
            catch (Exception ex) when (DemarrageOutlook.MeriteUneRelance(ex))
            {
                derniere = ex;
                Patienter(DelaiEntreTentatives);
            }
        }

        throw new OutlookIndisponibleException(
            "Outlook classique a été démarré mais n'a pas répondu à temps "
            + $"({derniere.Message}). S'il vous demande un profil ou un mot de passe, "
            + "répondez-lui puis réessayez.",
            derniere);
    }

    /// <summary>Remplace le corps texte du rendez-vous par sa version mise en forme.</summary>
    private static void AppliquerCorpsHtml(
        dynamic rendezVous,
        Intervention intervention,
        ModeleInvitation modele)
    {
        var corps = modele.GenererCorpsHtml(intervention, imageEnPieceJointe: false, avecImage: false);

        var chemin = Path.Combine(Path.GetTempPath(), $"rdvmaker-corps-{Guid.NewGuid():N}.html");

        dynamic? inspecteur = null;
        dynamic? document = null;
        dynamic? plage = null;

        try
        {
            File.WriteAllText(
                chemin,
                "<html><head><meta charset=\"utf-8\" /></head><body>" + corps + "</body></html>",
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

            inspecteur = rendezVous.GetInspector;
            document = inspecteur.WordEditor;
            plage = document.Content;

            plage.Delete();

            plage.InsertFile(chemin, string.Empty, false, false, false);
        }
        catch (Exception ex) when (ex is COMException or RuntimeBinderException or IOException
                                   or UnauthorizedAccessException)
        {
            try
            {
                rendezVous.Body = modele.GenererCorpsTexte(intervention);
            }
            catch (Exception secondaire) when (secondaire is COMException or RuntimeBinderException)
            {
            }

            ChargeurRessource.Avertir(
                $"La mise en forme du corps n'a pas pu être appliquée ({ex.Message}) : "
                + "l'invitation part en texte brut.");
        }
        finally
        {
            LibererComObject((object?)plage);
            LibererComObject((object?)document);
            LibererComObject((object?)inspecteur);

            try
            {
                File.Delete(chemin);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
            }
        }
    }

    /// <summary>Joint la fiche <c>.rdvi</c> de l'intervention à la convocation.</summary>
    private static void JoindreFiche(dynamic rendezVous, Intervention intervention)
    {
        var chemin = Path.Combine(
            Path.GetTempPath(),
            FicheIntervention.NomFichierPropose(intervention));

        if (!FicheIntervention.Enregistrer(intervention, chemin))
        {
            ChargeurRessource.Avertir(
                "La fiche d'intervention n'a pas pu être écrite : elle n'accompagnera pas "
                + "l'invitation. Utilisez « Exporter la fiche » pour la joindre à la main.");
            return;
        }

        dynamic? piecesJointes = null;
        dynamic? ajoutee = null;

        try
        {
            piecesJointes = rendezVous.Attachments;
            ajoutee = piecesJointes.Add(chemin);
        }
        catch (Exception ex) when (ex is COMException or RuntimeBinderException)
        {
            ChargeurRessource.Avertir(
                $"La fiche d'intervention n'a pas pu être jointe ({ex.Message}).");
        }
        finally
        {
            LibererComObject((object?)ajoutee);
            LibererComObject((object?)piecesJointes);

            try
            {
                File.Delete(chemin);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
            }
        }
    }

    /// <summary>Place l'image de signature à la fin du corps du rendez-vous.</summary>
    private static void AjouterImageSignature(dynamic rendezVous, string? chemin)
    {
        if (string.IsNullOrWhiteSpace(chemin) || !File.Exists(chemin))
        {
            return;
        }

        dynamic? inspecteur = null;
        dynamic? document = null;
        dynamic? plage = null;
        dynamic? formes = null;

        try
        {
            inspecteur = rendezVous.GetInspector;
            document = inspecteur.WordEditor;
            plage = document.Content;

            plage.InsertParagraphAfter();
            plage.Collapse(WdCollapseEnd);

            formes = document.InlineShapes;
            formes.AddPicture(chemin, false, true, plage);
        }
        catch (Exception ex) when (ex is COMException or RuntimeBinderException)
        {
            JoindreImageEnPieceJointe(rendezVous, chemin, ex.Message);
        }
        finally
        {
            LibererComObject((object?)formes);
            LibererComObject((object?)plage);
            LibererComObject((object?)document);
            LibererComObject((object?)inspecteur);
        }
    }

    private static void JoindreImageEnPieceJointe(dynamic rendezVous, string chemin, string raison)
    {
        dynamic? piecesJointes = null;
        dynamic? ajoutee = null;

        try
        {
            piecesJointes = rendezVous.Attachments;
            ajoutee = piecesJointes.Add(chemin);

            ChargeurRessource.Avertir(
                $"L'image de signature n'a pas pu être insérée dans le corps ({raison}) : "
                + "elle a été ajoutée en pièce jointe.");
        }
        catch (Exception ex) when (ex is COMException or RuntimeBinderException)
        {
            ChargeurRessource.Avertir($"L'image de signature n'a pas pu être jointe ({ex.Message}).");
        }
        finally
        {
            LibererComObject((object?)ajoutee);
            LibererComObject((object?)piecesJointes);
        }
    }

    private static void AjouterParticipants(dynamic rendezVous, Intervention intervention)
    {
        dynamic? destinataires = null;

        try
        {
            destinataires = rendezVous.Recipients;

            foreach (var adresse in intervention.ParticipantsObligatoires)
            {
                AjouterDestinataire(destinataires, adresse, OlRequired);
            }

            foreach (var adresse in intervention.ParticipantsFacultatifs)
            {
                AjouterDestinataire(destinataires, adresse, OlOptional);
            }

            try
            {
                destinataires.ResolveAll();
            }
            catch (Exception ex) when (ex is COMException or RuntimeBinderException)
            {
            }
        }
        finally
        {
            LibererComObject((object?)destinataires);
        }
    }

    private static void AjouterDestinataire(dynamic destinataires, string adresse, int type)
    {
        if (string.IsNullOrWhiteSpace(adresse))
        {
            return;
        }

        dynamic? destinataire = null;

        try
        {
            destinataire = destinataires.Add(adresse.Trim());
            destinataire.Type = type;
        }
        catch (Exception ex) when (ex is COMException or RuntimeBinderException)
        {
            throw new OutlookIndisponibleException(
                $"Outlook a refusé l'adresse « {adresse.Trim()} » ({ex.Message}). "
                + "Corrigez-la dans la liste des participants.",
                ex);
        }
        finally
        {
            LibererComObject((object?)destinataire);
        }
    }

    /// <summary>Relâche une référence COM.</summary>
    private static void LibererComObject(object? comObject)
    {
        if (comObject is null || !Marshal.IsComObject(comObject))
        {
            return;
        }

        try
        {
            Marshal.ReleaseComObject(comObject);
        }
        catch (Exception ex) when (ex is COMException or InvalidComObjectException)
        {
        }
    }
}
