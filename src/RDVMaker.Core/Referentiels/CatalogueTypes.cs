using System.Text.Json;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.Core.Referentiels;

/// <summary>
/// Catalogue des niveaux de traitement, <b>organisé par compte</b> : deux comptes
/// n'ont pas forcément les mêmes codes ni les mêmes libellés.
/// </summary>
public sealed class CatalogueTypes
{
    public const string RessourceTypes = "RDVMaker.Ressources.types-intervention.json";
    public const string NomFichier = "types-intervention.json";

    private static readonly JsonSerializerOptions OptionsJson = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private static readonly IReadOnlyList<TypeIntervention> Aucun = Array.Empty<TypeIntervention>();

    private readonly Dictionary<string, List<TypeIntervention>> _parCompte;

    private CatalogueTypes(Dictionary<string, List<TypeIntervention>> parCompte)
    {
        _parCompte = parCompte;
    }

    /// <summary>Comptes disponibles, dans l'ordre du fichier.</summary>
    public IReadOnlyList<string> Comptes => _parCompte.Keys.ToList();

    public static CatalogueTypes Charger()
    {
        var chemin = Path.Combine(CheminsApplication.DossierReferentiels, NomFichier);
        var catalogue = Deserialiser(ChargeurRessource.Lire(chemin, RessourceTypes));

        if (catalogue is null)
        {
            ChargeurRessource.Avertir(
                $"Le fichier « {chemin} » n'est pas un catalogue valide : la liste intégrée est utilisée.");
            catalogue = CatalogueEmbarque();
        }

        return new CatalogueTypes(catalogue);
    }

    /// <summary>Charge uniquement le catalogue embarqué, sans regarder le disque (utilisé par les tests).</summary>
    public static CatalogueTypes ChargerEmbarque() => new(CatalogueEmbarque());

    /// <summary>
    /// Niveaux de traitement du compte demandé. Un compte inconnu retourne une liste vide :
    /// la saisie libre reste possible.
    /// </summary>
    public IReadOnlyList<TypeIntervention> TypesPour(string? compte)
    {
        if (string.IsNullOrWhiteSpace(compte))
        {
            return Aucun;
        }

        return _parCompte.TryGetValue(compte.Trim(), out var types) ? types : Aucun;
    }

    /// <summary>
    /// Retourne le niveau de traitement correspondant au code dans le compte donné,
    /// ou <c>null</c> si le code n'y figure pas : un code hors catalogue reste saisissable.
    /// </summary>
    public TypeIntervention? Trouver(string? compte, string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return null;
        }

        var recherche = code.Trim();

        return TypesPour(compte)
            .FirstOrDefault(t => string.Equals(t.Code, recherche, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Niveau de traitement retenu, qu'il vienne de la liste déroulante ou d'une saisie libre.
    /// </summary>
    /// <param name="selection">Entrée choisie dans la liste, ou <c>null</c> en saisie libre.</param>
    /// <param name="saisie">Texte du champ, tel que tapé.</param>
    /// <returns>
    /// Le niveau retenu, ou <c>null</c> si rien n'est saisi. Un code absent du catalogue est rendu
    /// tel quel : le catalogue n'est pas limitatif.
    /// </returns>
    public TypeIntervention? Resoudre(string? compte, TypeIntervention? selection, string? saisie)
    {
        if (selection is not null)
        {
            return selection;
        }

        var texte = saisie?.Trim() ?? string.Empty;
        if (texte.Length == 0)
        {
            return null;
        }

        if (Trouver(compte, texte) is { } exact)
        {
            return exact;
        }

        var (code, libelle) = TypeIntervention.Analyser(texte);
        var connu = Trouver(compte, code);

        return new TypeIntervention
        {
            Code = code,
            Libelle = libelle ?? connu?.Libelle ?? string.Empty,

            DureeMinutes = connu?.DureeMinutes ?? new TypeIntervention().DureeMinutes,
        };
    }

    /// <summary>Code seul, isolé du libellé qui le suit.</summary>
    public string CodeSeul(string? compte, string? saisie)
    {
        var texte = saisie?.Trim() ?? string.Empty;

        return Trouver(compte, texte) is not null ? texte : TypeIntervention.Analyser(texte).Code;
    }

    private static Dictionary<string, List<TypeIntervention>> CatalogueEmbarque() =>
        Deserialiser(ChargeurRessource.LireEmbarquee(RessourceTypes))
        ?? throw new InvalidOperationException("Catalogue embarqué illisible.");

    /// <summary>
    /// Interne plutôt que privée : le fichier étant documenté comme éditable à la main, c'est
    /// la robustesse de cette méthode face à un JSON malformé qui protège le démarrage.
    /// </summary>
    internal static Dictionary<string, List<TypeIntervention>>? Deserialiser(string json)
    {
        try
        {
            var brut = JsonSerializer.Deserialize<Dictionary<string, List<TypeIntervention>>>(json, OptionsJson);
            if (brut is null || brut.Count == 0)
            {
                return null;
            }

            var resultat = new Dictionary<string, List<TypeIntervention>>(StringComparer.OrdinalIgnoreCase);

            foreach (var (compte, types) in brut)
            {
                resultat[compte.Trim()] = types is null
                    ? new List<TypeIntervention>()
                    : types
                        .Where(t => t is not null && !string.IsNullOrWhiteSpace(t.Code))
                        .ToList();
            }

            return resultat;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or ArgumentException)
        {
            return null;
        }
    }
}
