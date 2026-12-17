using System.Text.Json;
using System.Text.Json.Serialization;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.Core.Export;

/// <summary>
/// Fiche d'intervention transportable : le coordinateur la joint au mail de rendez-vous, le
/// technicien l'ouvre sur son poste, complète les étiquettes de matériel qu'il est seul à
/// connaître, puis imprime.
/// </summary>
public sealed class FicheIntervention
{
    /// <summary>Extension des fiches, associée à l'application sur le poste du technicien.</summary>
    public const string Extension = ".rdvi";

    /// <summary>Marqueur permettant de distinguer une fiche de n'importe quel autre JSON.</summary>
    public const string MarqueurFormat = "RDVMaker.Fiche";

    /// <summary>Version du format lisible par cette version de l'application.</summary>
    public const int VersionCourante = 2;

    private static readonly JsonSerializerOptions OptionsJson = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>
    /// Vide par défaut, et non pré-rempli avec le marqueur : sinon un JSON dépourvu de ce champ
    /// hériterait de la valeur attendue et passerait pour une fiche valide.
    /// </summary>
    public string Format { get; set; } = string.Empty;

    public int Version { get; set; } = VersionCourante;

    public DateTime Genere { get; set; } = DateTime.Now;

    public Intervention Intervention { get; set; } = new();

    /// <summary>Écrit la fiche. Retourne <c>false</c> si le fichier n'a pas pu être créé.</summary>
    public static bool Enregistrer(Intervention intervention, string chemin)
    {
        ArgumentNullException.ThrowIfNull(intervention);

        var fiche = new FicheIntervention
        {
            Format = MarqueurFormat,
            Intervention = intervention,
        };

        try
        {
            EcritureAtomique.Ecrire(chemin, JsonSerializer.Serialize(fiche, OptionsJson));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>Lit une fiche.</summary>
    public static Intervention? Lire(string chemin, out string? erreur) =>
        Lire(chemin, out erreur, out _);

    /// <summary>Même lecture, en rendant aussi la date d'écriture portée par la fiche.</summary>
    public static Intervention? Lire(string chemin, out string? erreur, out DateTime genere)
    {
        erreur = null;
        genere = default;

        if (!File.Exists(chemin))
        {
            erreur = $"Le fichier « {chemin} » est introuvable.";
            return null;
        }

        FicheIntervention? fiche;

        try
        {
            fiche = JsonSerializer.Deserialize<FicheIntervention>(File.ReadAllText(chemin), OptionsJson);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            erreur = $"Ce fichier n'a pas pu être lu ({ex.Message}).";
            return null;
        }

        if (fiche is null || !string.Equals(fiche.Format, MarqueurFormat, StringComparison.Ordinal))
        {
            erreur = "Ce fichier n'est pas une fiche d'intervention RDVMaker.";
            return null;
        }

        if (fiche.Version > VersionCourante)
        {
            erreur =
                $"Cette fiche a été produite par une version plus récente de RDVMaker "
                + $"(format {fiche.Version}, cette version lit le format {VersionCourante}). "
                + "Demandez au coordinateur qui vous l'a envoyée de vous transmettre "
                + "son RDVMaker.exe : il fonctionne par simple copie, sans installation.";
            return null;
        }

        genere = fiche.Genere;

        return (fiche.Intervention ?? new Intervention()).Assainir();
    }

    /// <summary>Nom de fichier proposé, construit sur le ticket.</summary>
    public static string NomFichierPropose(Intervention intervention) =>
        NomFichier.Composer(Extension, intervention?.Ticket);
}
