using System.Text.Json;
using System.Text.Json.Serialization;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.Core.Parametres;

/// <summary>Préférences mémorisées d'une session à l'autre.</summary>
public sealed class ParametresUtilisateur
{
    private static readonly JsonSerializerOptions OptionsJson = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>« Clair » ou « Sombre ». Absent ou inconnu : clair, l'apparence d'origine.</summary>
    public string? Apparence { get; set; }

    /// <summary>Active Mica, les coins arrondis et les couches de Windows 11 quand le système les propose.</summary>
    public bool MateriauxWindows { get; set; }

    /// <summary>Nom complet de la signature, « NOM Prénom ».</summary>
    public string? CoordinateurNom { get; set; }

    /// <summary>Le prénom seul ; <c>null</c> quand la signature n'en porte pas.</summary>
    public string? CoordinateurPrenom { get; set; }

    /// <summary>
    /// Le nom et le prénom du coordinateur, séparés. Une seule porte d'entrée sur les deux champs enregistrés : le fichier garde « NOM Prénom » et
    /// le prénom seul, et aucun écran ne recolle ou ne sépare à sa façon.
    /// </summary>
    [JsonIgnore]
    public (string Nom, string Prenom) IdentiteCoordinateur
    {
        get => Domaine.Coordinateur.Separer(CoordinateurNom, CoordinateurPrenom);
        set
        {
            var prenom = value.Prenom?.Trim() ?? string.Empty;
            CoordinateurNom = Domaine.Coordinateur.Composer(value.Nom, prenom);
            CoordinateurPrenom = prenom.Length == 0 ? null : prenom;
        }
    }

    public string? CoordinateurTelephone { get; set; }

    public string? CoordinateurSvi { get; set; }

    public string? CoordinateurEmail { get; set; }

    /// <summary>Dernier choix de la confirmation d'invitation : s'inviter avec son adresse professionnelle.</summary>
    public bool InviterCoordinateur { get; set; } = true;

    /// <summary>Les invitations sont rangées dans le calendrier « RDVMaker », masquable. Coché par défaut ; le dernier choix est retenu.</summary>
    public bool InvitationsDansCalendrierDedie { get; set; } = true;

    public string? CoordinateurSiteWeb { get; set; }

    /// <summary>
    /// Nom du fichier image de signature, dans le sous-dossier géré par <c>GestionnaireImage</c>.
    /// Seul le nom est stocké : le fichier vit avec l'application.
    /// </summary>
    public string? CoordinateurImage { get; set; }

    /// <summary>Dernier dossier utilisé pour enregistrer un .ics.</summary>
    public string? DossierExportIcs { get; set; }

    /// <summary>
    /// Processus dont la fenêtre est mise au premier plan avant le Ctrl+A / Ctrl+C de l'import.
    /// </summary>
    public List<string> NavigateursCapture { get; set; } = new() { "msedge" };

    /// <summary>
    /// Domaines auxquels le navigateur intégré peut s'authentifier par le compte Windows, sans rien
    /// demander.
    /// </summary>
    public List<string> DomainesAuthentificationWindows { get; set; } = new()
    {
        "*.service-now.com"
    };

    /// <summary>
    /// Impose au navigateur intégré la négociation avec le compte Windows pour les domaines de
    /// <see cref="DomainesAuthentificationWindows"/>.
    /// </summary>
    public bool AuthentificationWindowsExplicite { get; set; }

    [JsonIgnore]
    public string? CheminFichier { get; private set; }

    public static ParametresUtilisateur Charger() => Charger(CheminsApplication.FichierParametres);

    public static ParametresUtilisateur Charger(string chemin)
    {
        var parametres = LireFichier(chemin) ?? new ParametresUtilisateur();
        parametres.CheminFichier = chemin;

        if (parametres.NavigateursCapture is null || parametres.NavigateursCapture.Count == 0)
        {
            parametres.NavigateursCapture = new List<string> { "msedge" };
        }

        parametres.DomainesAuthentificationWindows ??= new List<string>
        {
            "*.service-now.com"
        };

        return parametres;
    }

    /// <summary>Enregistre les préférences.</summary>
    public bool Enregistrer()
    {
        CheminFichier ??= CheminsApplication.FichierParametres;
        return Exporter(CheminFichier);
    }

    public bool Exporter(string chemin)
    {
        try
        {
            EcritureAtomique.Ecrire(chemin, JsonSerializer.Serialize(this, OptionsJson));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ChargeurRessource.Avertir($"Les paramètres n'ont pas pu être écrits dans « {chemin} » ({ex.Message}).");
            return false;
        }
    }

    private static ParametresUtilisateur? LireFichier(string chemin)
    {
        if (!File.Exists(chemin))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<ParametresUtilisateur>(File.ReadAllText(chemin), OptionsJson);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            ChargeurRessource.Avertir($"Les paramètres n'ont pas pu être lus ({ex.Message}).");
            return null;
        }
    }
}
