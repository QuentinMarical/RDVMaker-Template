using System.Globalization;
using System.Net;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Infrastructure;
using RDVMaker.Core.Referentiels;

namespace RDVMaker.Core.Modeles;

/// <summary>Modèle unique d'invitation, valable pour tous les comptes.</summary>
public sealed class ModeleInvitation
{
    public const string RessourceObjet = "RDVMaker.Ressources.objet.txt";
    public const string RessourceCorpsTexte = "RDVMaker.Ressources.corps.txt";
    public const string RessourceCorpsHtml = "RDVMaker.Ressources.corps.html";
    public const string RessourceFiche = "RDVMaker.Ressources.fiche.html";

    /// <summary>
    /// Identifiant de l'image de signature dans le corps HTML. Outlook le résout vers la
    /// pièce jointe correspondante ; les autres clients reçoivent l'image en clair.
    /// </summary>
    public const string IdentifiantImageSignature = "rdvmaker-signature";

    private static readonly CultureInfo CultureFr = CultureInfo.GetCultureInfo("fr-FR");

    private readonly string _gabaritObjet;
    private readonly string _gabaritCorpsTexte;
    private readonly string _gabaritCorpsHtml;
    private readonly string _gabaritFiche;

    private ModeleInvitation(
        string gabaritObjet,
        string gabaritCorpsTexte,
        string gabaritCorpsHtml,
        string gabaritFiche)
    {
        _gabaritObjet = gabaritObjet;
        _gabaritCorpsTexte = gabaritCorpsTexte;
        _gabaritCorpsHtml = gabaritCorpsHtml;
        _gabaritFiche = gabaritFiche;
    }

    /// <summary>
    /// Charge les gabarits : un fichier posé dans <c>&lt;dossier de l'exe&gt;\Modeles\</c> remplace
    /// la version embarquée, ce qui permet d'adapter la mise en forme sans recompiler.
    /// </summary>
    public static ModeleInvitation Charger()
    {
        var dossier = CheminsApplication.DossierModeles;

        return new ModeleInvitation(
            ChargeurRessource.Lire(Path.Combine(dossier, "objet.txt"), RessourceObjet),
            ChargeurRessource.Lire(Path.Combine(dossier, "corps.txt"), RessourceCorpsTexte),
            ChargeurRessource.Lire(Path.Combine(dossier, "corps.html"), RessourceCorpsHtml),
            ChargeurRessource.Lire(Path.Combine(dossier, "fiche.html"), RessourceFiche));
    }

    /// <summary>Charge uniquement les gabarits embarqués, sans regarder le disque (utilisé par les tests).</summary>
    public static ModeleInvitation ChargerEmbarque() =>
        new(
            ChargeurRessource.LireEmbarquee(RessourceObjet),
            ChargeurRessource.LireEmbarquee(RessourceCorpsTexte),
            ChargeurRessource.LireEmbarquee(RessourceCorpsHtml),
            ChargeurRessource.LireEmbarquee(RessourceFiche));

    /// <summary>Objet de l'invitation : « SITE | TYPE | TICKET », séparateurs orphelins retirés.</summary>
    public string GenererObjet(Intervention intervention)
    {
        var brut = MoteurTemplate.Rendre(_gabaritObjet, ConstruireContexte(intervention));
        return NettoyerSeparateurs(brut, '|');
    }

    /// <summary>Champ « Lieu » de l'élément Outlook : site puis localisation dans le bâtiment.</summary>
    public string GenererLieu(Intervention intervention)
    {
        var segments = new[] { intervention.Site, intervention.LocalisationPrecise() };
        return string.Join(
            " | ",
            segments.Select(s => s?.Trim()).Where(s => !string.IsNullOrEmpty(s)));
    }

    public string GenererCorpsTexte(Intervention intervention) =>
        MoteurTemplate.Rendre(_gabaritCorpsTexte, ConstruireContexte(intervention));

    /// <summary>Fiche imprimable, destinée au technicien qui se déplace sans accès à sa messagerie.</summary>
    public string GenererFiche(Intervention intervention) =>
        MoteurTemplate.Rendre(
            _gabaritFiche,
            ConstruireContexte(intervention, pourHtml: true),
            echapperHtml: true);

    /// <param name="avecImage">Faux pour omettre l'image de signature du corps.</param>
    public string GenererCorpsHtml(
        Intervention intervention,
        bool imageEnPieceJointe = false,
        bool avecImage = true) =>
        MoteurTemplate.Rendre(
            _gabaritCorpsHtml,
            ConstruireContexte(intervention, pourHtml: true, imageEnPieceJointe, avecImage),
            echapperHtml: true);

    private static ContexteTemplate ConstruireContexte(
        Intervention i,
        bool pourHtml = false,
        bool imageEnPieceJointe = false,
        bool avecImage = true)
    {
        ArgumentNullException.ThrowIfNull(i);

        var contexte = new ContexteTemplate()
            .Ajouter("Ticket", i.Ticket)
            .Ajouter("Compte", i.Compte)
            .Ajouter("TypeCode", i.TypeCode)
            .Ajouter("TypeLibelle", i.TypeLibelle)
            .Ajouter("TypeComplet", i.TypeComplet())
            .Ajouter("InfoSupplementaire", i.InfoSupplementaire)
            .Ajouter("DateDebut", i.DateDebut)
            .Ajouter("HeureDebut", i.DateDebut.ToString("HH'h'mm", CultureFr))
            .Ajouter("HeureFin", i.DateFin.ToString("HH'h'mm", CultureFr))
            .Ajouter("Site", i.Site)
            .Ajouter("SiteObjet", SiteAbrege(i.Site))
            .Ajouter("Adresse", i.Adresse)
            .Ajouter("Batiment", i.Batiment)
            .Ajouter("Etage", i.Etage)
            .Ajouter("Bureau", i.Bureau)
            .Ajouter("LocalisationPrecise", i.LocalisationPrecise())
            .Ajouter("Utilisateur", i.Utilisateur.Identite)
            .Ajouter("Statut", i.Statut)
            .Ajouter("Service", i.Service)
            .Ajouter("UtilisateurTelephones", i.Utilisateur.Telephones)
            .Ajouter("Contact", i.Contact.Identite)
            .Ajouter("ContactTelephones", i.Contact.Telephones)
            .Ajouter("ServiceContact", i.ServiceContact)
            .Ajouter("MaterielARetirer", i.MaterielARetirer)
            .Ajouter("MaterielAInstaller", i.MaterielAInstaller)
            .Ajouter("DescriptionMission", i.DescriptionMission)
            .Ajouter("Commentaires", TexteCommentaires(i))
            .Ajouter("CoordinateurNom", i.Coordinateur.Nom)
            .Ajouter("CoordinateurPrenom", i.Coordinateur.Prenom)
            .Ajouter("CoordinateurContact", i.Coordinateur.LigneContact())
            .Ajouter("CoordinateurTelephone", i.Coordinateur.Telephone)
            .Ajouter("CoordinateurSvi", i.Coordinateur.Svi)
            .Ajouter("CoordinateurEmail", i.Coordinateur.Email)
            .Ajouter("CoordinateurSiteWeb", i.Coordinateur.SiteWeb);

        if (pourHtml)
        {
            contexte
                .Ajouter("CoordinateurEmailLien", LienCourriel(i.Coordinateur.Email))
                .Ajouter("CoordinateurSiteWebLien", LienSiteWeb(i.Coordinateur.SiteWeb))
                .Ajouter(
                    "ImageSignature",
                    avecImage ? BaliseImage(i.Coordinateur.CheminImage, imageEnPieceJointe) : null);

            AjouterCodesBarres(contexte, i);
        }

        contexte
            .ActiverBloc("Lieu", AuMoinsUn(i.Site, i.Adresse, i.LocalisationPrecise()))
            .ActiverBloc("Utilisateur", !i.Utilisateur.EstVide || AuMoinsUn(i.Statut, i.Service))
            .ActiverBloc("Contact", !i.Contact.EstVide || AuMoinsUn(i.ServiceContact))

            .ActiverBloc(
                "Personnes",
                !i.Utilisateur.EstVide || !i.Contact.EstVide || AuMoinsUn(i.Statut, i.Service))
            .ActiverBloc("Materiel", AuMoinsUn(i.MaterielARetirer, i.MaterielAInstaller))
            .ActiverBloc("Mission", AuMoinsUn(i.DescriptionMission))
            .ActiverBloc("Commentaires", i.Commentaires.Count > 0)
            .ActiverBloc("Signature", !i.Coordinateur.EstVide);

        return contexte;
    }

    /// <summary>Le site pour l'objet : la commune d'un chemin de localisation (« /FR/VILLE-EXEMPLE/SITE A/ »), sinon le nom tel quel.</summary>
    /// <param name="site">Le site du bon.</param>
    public static string? SiteAbrege(string? site)
    {
        if (site?.TrimStart().StartsWith('/') != true)
        {
            return site;
        }

        var segments = site.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return segments.Length >= 2 ? segments[1] : site;
    }

    /// <summary>
    /// Les entrées retenues, de la plus ancienne à la plus récente : l'historique ServiceNow
    /// s'affiche en ordre inverse, et une consigne lue à l'envers se contredit.
    /// </summary>
    private static string? TexteCommentaires(Intervention i)
    {
        if (i.Commentaires.Count == 0)
        {
            return null;
        }

        return string.Join(
            "\n\n",
            i.Commentaires
                .OrderBy(c => c.Date ?? DateTime.MaxValue)
                .Select(c => $"{c.Entete()}\n{c.Texte?.Trim()}"));
    }

    /// <summary>
    /// Ajoute les codes-barres de la fiche imprimée : numéro de demande, matricule de
    /// l'utilisateur, étiquettes de l'ancien et du nouveau matériel.
    /// </summary>
    private static void AjouterCodesBarres(ContexteTemplate contexte, Intervention i)
    {
        var ticket = NumerosDeTicket.PremierTicket(i.Ticket);

        var utilisateur = i.Utilisateur.Matricule ?? i.Utilisateur.Identite;

        var codeTicket = CodeBarres.Svg(ticket, $"Numéro de demande {ticket}");
        var codeUtilisateur = CodeBarres.Svg(utilisateur, $"Utilisateur {utilisateur}");
        var codeARetirer = CodeBarres.Svg(i.MaterielARetirer, $"Matériel à retirer {i.MaterielARetirer?.Trim()}");
        var codeAInstaller = CodeBarres.Svg(i.MaterielAInstaller, $"Matériel à installer {i.MaterielAInstaller?.Trim()}");
        var beneficiaire = NomSansMatricule(i.Utilisateur);

        contexte
            .Ajouter("CodeBarresTicket", codeTicket)
            .Ajouter("CodeBarresUtilisateur", codeUtilisateur)
            .Ajouter("CodeBarresMaterielARetirer", codeARetirer)
            .Ajouter("CodeBarresMaterielAInstaller", codeAInstaller)
            .Ajouter("BeneficiaireNom", beneficiaire)

            .ActiverBloc("Coupon", codeTicket is not null || codeUtilisateur is not null || codeARetirer is not null || codeAInstaller is not null)
            .ActiverBloc("CaseTicket", codeTicket is not null)
            .ActiverBloc("CaseUtilisateur", codeUtilisateur is not null)
            .ActiverBloc("CaseARetirer", codeARetirer is not null)
            .ActiverBloc("CaseAInstaller", codeAInstaller is not null)
            .ActiverBloc("RappelBeneficiaire", !string.IsNullOrWhiteSpace(beneficiaire))
            .ActiverBloc("RappelTicket", !string.IsNullOrWhiteSpace(i.Ticket));
    }

    /// <summary>L'identité sans son matricule — « DUPONT Camille - AB1234 » donne « DUPONT Camille » : le coupon rappelle le nom, le code porte le matricule.</summary>
    private static string? NomSansMatricule(Personne personne)
    {
        var identite = personne.Identite?.Trim();

        if (string.IsNullOrEmpty(identite))
        {
            return null;
        }

        var matricule = personne.Matricule;

        if (matricule is not null && identite.EndsWith(matricule, StringComparison.Ordinal))
        {
            identite = identite[..^matricule.Length].TrimEnd(' ', '-', '|').Trim();
        }

        return identite.Length == 0 ? null : identite;
    }

    private static HtmlBrut? LienCourriel(string? courriel)
    {
        if (string.IsNullOrWhiteSpace(courriel))
        {
            return null;
        }

        var valeur = WebUtility.HtmlEncode(courriel.Trim());
        return new HtmlBrut($"<a href=\"mailto:{valeur}\">{valeur}</a>");
    }

    /// <summary>Le site web est affiché en toutes lettres, et rendu cliquable.</summary>
    private static HtmlBrut? LienSiteWeb(string? siteWeb)
    {
        if (string.IsNullOrWhiteSpace(siteWeb))
        {
            return null;
        }

        var affiche = siteWeb.Trim();
        var cible = affiche.Contains("://", StringComparison.Ordinal) ? affiche : $"https://{affiche}";

        return new HtmlBrut(
            $"<a href=\"{WebUtility.HtmlEncode(cible)}\">{WebUtility.HtmlEncode(affiche)}</a>");
    }

    private static HtmlBrut? BaliseImage(string? chemin, bool enPieceJointe)
    {
        if (string.IsNullOrWhiteSpace(chemin) || !File.Exists(chemin))
        {
            return null;
        }

        if (enPieceJointe)
        {
            return new HtmlBrut(
                $"<img src=\"cid:{IdentifiantImageSignature}\" alt=\"\" style=\"max-width:420px;\" />");
        }

        try
        {
            var donnees = Convert.ToBase64String(File.ReadAllBytes(chemin));
            var type = TypeMime(chemin);

            return new HtmlBrut(
                $"<img src=\"data:{type};base64,{donnees}\" alt=\"\" style=\"max-width:420px;\" />");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ChargeurRessource.Avertir($"L'image de signature n'a pas pu être lue ({ex.Message}).");
            return null;
        }
    }

    private static string TypeMime(string chemin) => Path.GetExtension(chemin).ToLowerInvariant() switch
    {
        ".png" => "image/png",
        ".gif" => "image/gif",
        ".bmp" => "image/bmp",
        _ => "image/jpeg",
    };

    private static bool AuMoinsUn(params string?[] valeurs) =>
        valeurs.Any(v => !string.IsNullOrWhiteSpace(v));

    /// <summary>
    /// Supprime les segments vides d'une ligne à séparateurs, pour éviter les objets
    /// du genre « | INT03 | » quand le site n'est pas renseigné.
    /// </summary>
    internal static string NettoyerSeparateurs(string ligne, char separateur)
    {
        var segments = ligne
            .Split(separateur)
            .Select(s => s.Trim())
            .Where(s => s.Length > 0);

        return string.Join($" {separateur} ", segments);
    }
}
