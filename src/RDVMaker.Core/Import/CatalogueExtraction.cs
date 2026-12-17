using System.Text.Json;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.Core.Import;

/// <summary>Sélecteurs d'import, par instance ServiceNow.</summary>
public sealed class CatalogueExtraction
{
    public const string RessourceCatalogue = "RDVMaker.Ressources.extraction-servicenow.json";
    public const string NomFichier = "extraction-servicenow.json";

    private static readonly JsonSerializerOptions OptionsJson = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly Dictionary<string, InstanceExtraction> _parHote;

    private CatalogueExtraction(Dictionary<string, InstanceExtraction> parHote)
    {
        _parHote = parHote;
    }

    /// <summary>Instances connues, dans l'ordre du fichier.</summary>
    public IReadOnlyCollection<InstanceExtraction> Instances => _parHote.Values;

    public static CatalogueExtraction Charger()
    {
        var chemin = Path.Combine(CheminsApplication.DossierReferentiels, NomFichier);
        var catalogue = Deserialiser(ChargeurRessource.Lire(chemin, RessourceCatalogue));

        if (catalogue is null)
        {
            ChargeurRessource.Avertir(
                $"Le fichier « {chemin} » n'est pas un catalogue d'extraction valide : "
                + "les sélecteurs intégrés sont utilisés.");
            catalogue = CatalogueEmbarque();
        }

        return new CatalogueExtraction(catalogue);
    }

    /// <summary>Charge les seuls sélecteurs embarqués, sans regarder le disque.</summary>
    public static CatalogueExtraction ChargerEmbarque() => new(CatalogueEmbarque());

    /// <summary>Instance correspondant à cet hôte, ou <c>null</c>.</summary>
    public InstanceExtraction? Instance(string? hote) =>
        string.IsNullOrWhiteSpace(hote) ? null : _parHote.GetValueOrDefault(hote.Trim().ToLowerInvariant());

    /// <summary>Tous les modèles, toutes instances confondues. Sert aux vérifications.</summary>
    public IEnumerable<ModeleExtraction> TousLesModeles() =>
        _parHote.Values.SelectMany(instance => instance.Modeles).Distinct();

    private static Dictionary<string, InstanceExtraction> CatalogueEmbarque() =>
        Deserialiser(ChargeurRessource.LireEmbarquee(RessourceCatalogue))
        ?? throw new InvalidOperationException("Catalogue d'extraction embarqué illisible.");

    /// <summary>
    /// Interne plutôt que privée : le fichier étant documenté comme éditable à la main, c'est la
    /// tolérance de cette méthode qui protège le démarrage.
    /// </summary>
    internal static Dictionary<string, InstanceExtraction>? Deserialiser(string json)
    {
        try
        {
            var dto = JsonSerializer.Deserialize<CatalogueExtractionDto>(json, OptionsJson);

            if (dto?.Instances is null)
            {
                return null;
            }

            var parHote = new Dictionary<string, InstanceExtraction>(StringComparer.Ordinal);

            foreach (var instance in dto.Instances)
            {
                if (instance is null || string.IsNullOrWhiteSpace(instance.Hote))
                {
                    continue;
                }

                instance.Modeles = instance.Modeles?
                    .Where(modele => modele is not null && !string.IsNullOrWhiteSpace(modele.Nom))
                    .ToList() ?? new List<ModeleExtraction>();

                foreach (var modele in instance.Modeles)
                {
                    Assainir(modele);
                }

                parHote[instance.Hote.Trim().ToLowerInvariant()] = instance;
            }

            foreach (var instance in parHote.Values.Where(i => i.Modeles.Count == 0 && !string.IsNullOrWhiteSpace(i.ModelesDe)))
            {
                if (parHote.TryGetValue(instance.ModelesDe!.Trim().ToLowerInvariant(), out var source) && !ReferenceEquals(source, instance))
                {
                    instance.Modeles = source.Modeles;
                }
            }

            return parHote.Count > 0 ? parHote : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Rétablit les listes qu'une désérialisation a pu laisser nulles.</summary>
    private static void Assainir(ModeleExtraction modele)
    {
        modele.PrefixesTicket ??= new List<string>();
        modele.Champs = modele.Champs?.Where(regle => regle is not null).ToList() ?? new List<RegleChamp>();
        modele.Variables = modele.Variables?.Where(regle => regle is not null).ToList() ?? new List<RegleVariable>();
        modele.ReplisTexte = modele.ReplisTexte?.Where(regle => regle is not null).ToList() ?? new List<RegleTexte>();
        modele.Composition = modele.Composition?.Where(regle => regle is not null).ToList() ?? new List<PostTraitement>();

        foreach (var regle in modele.Champs)
        {
            regle.PostTraitements ??= new List<PostTraitement>();
        }

        foreach (var regle in modele.Variables)
        {
            regle.PostTraitements ??= new List<PostTraitement>();
        }

        foreach (var regle in modele.ReplisTexte)
        {
            regle.PostTraitements ??= new List<PostTraitement>();
        }

        foreach (var consigne in modele.Composition)
        {
            consigne.Sources ??= new List<string>();
            consigne.Arguments ??= new List<string>();
        }
    }
}
