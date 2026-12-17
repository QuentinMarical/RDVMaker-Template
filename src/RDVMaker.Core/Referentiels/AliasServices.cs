using System.Text.Json;
using RDVMaker.Core.Import;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.Core.Referentiels;

/// <summary>Un département tel que l'annuaire l'écrit, et le nom de service qu'il faut saisir à sa place.</summary>
public sealed class AliasService
{
    public string Departement { get; set; } = string.Empty;

    public string Alias { get; set; } = string.Empty;
}

/// <summary>
/// Les noms de service que le coordinateur saisit, indexés par le département de l'annuaire.
/// </summary>
public sealed class AliasServices
{
    public const string RessourceAlias = "RDVMaker.Ressources.alias-services.json";

    private static readonly JsonSerializerOptions OptionsJson = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        WriteIndented = true,
    };

    private readonly List<AliasService> _alias;

    private AliasServices(List<AliasService> alias, string? chemin)
    {
        _alias = alias;
        CheminFichier = chemin;
    }

    public string? CheminFichier { get; }

    /// <summary>Les alias, triés par département.</summary>
    public IReadOnlyList<AliasService> Liste =>
        _alias.OrderBy(a => NormalisationTexte.FormeDeComparaison(a.Departement), StringComparer.Ordinal).ToList();

    public static AliasServices Charger() => Charger(CheminsApplication.FichierAliasServices);

    public static AliasServices Charger(string chemin)
    {
        var alias = Deserialiser(ChargeurRessource.Lire(chemin, RessourceAlias));

        if (alias is null)
        {
            ChargeurRessource.Avertir(
                $"Le fichier « {chemin} » n'est pas une liste d'alias de service valide : la liste intégrée est utilisée.");
            alias = Embarques();
        }

        return new AliasServices(alias, chemin);
    }

    /// <summary>Charge uniquement la liste embarquée, sans regarder le disque (utilisé par les tests).</summary>
    public static AliasServices ChargerEmbarque() => new(Embarques(), null);

    /// <summary>Le nom de service à saisir pour ce département, ou <c>null</c> quand il n'en a pas.</summary>
    public string? AliasDe(string? departement)
    {
        var cle = NormalisationTexte.FormeDeComparaison(departement);

        return cle.Length == 0
            ? null
            : _alias.FirstOrDefault(a => NormalisationTexte.FormeDeComparaison(a.Departement) == cle)?.Alias;
    }

    /// <summary>Crée l'alias du département, ou remplace celui qu'il avait.</summary>
    public bool Definir(string? departement, string? alias)
    {
        var dep = departement?.Trim() ?? string.Empty;
        var nom = alias?.Trim() ?? string.Empty;

        if (dep.Length == 0 || nom.Length == 0)
        {
            return false;
        }

        Retirer(dep);
        _alias.Add(new AliasService { Departement = dep, Alias = nom });
        return true;
    }

    /// <summary>Retire l'alias du département. Rend <c>false</c> quand il n'en avait pas.</summary>
    public bool Retirer(string? departement)
    {
        var cle = NormalisationTexte.FormeDeComparaison(departement);

        return cle.Length > 0
               && _alias.RemoveAll(a => NormalisationTexte.FormeDeComparaison(a.Departement) == cle) > 0;
    }

    /// <summary>Écrit la liste. Un échec ne doit jamais interrompre le coordinateur : il est signalé.</summary>
    public bool Enregistrer()
    {
        var chemin = CheminFichier ?? CheminsApplication.FichierAliasServices;

        try
        {
            EcritureAtomique.Ecrire(chemin, JsonSerializer.Serialize(Liste, OptionsJson));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ChargeurRessource.Avertir($"La liste des alias de service n'a pas pu être écrite dans « {chemin} » ({ex.Message}).");
            return false;
        }
    }

    /// <summary>Écrit la liste dans un fichier à partager.</summary>
    public bool Exporter(string chemin)
    {
        try
        {
            EcritureAtomique.Ecrire(chemin, JsonSerializer.Serialize(Liste, OptionsJson));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ChargeurRessource.Avertir($"La liste des alias de service n'a pas pu être exportée dans « {chemin} » ({ex.Message})." );
            return false;
        }
    }

    /// <summary>Fusionne une liste exportée.</summary>
    public int Importer(string chemin)
    {
        List<AliasService>? importes;

        try
        {
            importes = Deserialiser(File.ReadAllText(chemin));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ChargeurRessource.Avertir($"La liste d'alias « {chemin} » n'a pas pu être lue ({ex.Message}).");
            return -1;
        }

        if (importes is null)
        {
            return -1;
        }

        return importes.Count(a => AliasDe(a.Departement) is null && Definir(a.Departement, a.Alias));
    }

    private static List<AliasService> Embarques() =>
        Deserialiser(ChargeurRessource.LireEmbarquee(RessourceAlias))
        ?? throw new InvalidOperationException("Liste d'alias de service embarquée illisible.");

    /// <summary>
    /// Interne plutôt que privée : le fichier est documenté comme éditable à la main, et c'est la robustesse de cette
    /// méthode face à un JSON malformé, une liste nulle ou une entrée nulle qui protège le démarrage.
    /// </summary>
    internal static List<AliasService>? Deserialiser(string json)
    {
        try
        {
            var alias = JsonSerializer.Deserialize<List<AliasService>>(json, OptionsJson);

            return alias?
                .Where(a => a is not null
                            && !string.IsNullOrWhiteSpace(a.Departement)
                            && !string.IsNullOrWhiteSpace(a.Alias))
                .ToList();
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or ArgumentException)
        {
            return null;
        }
    }
}
