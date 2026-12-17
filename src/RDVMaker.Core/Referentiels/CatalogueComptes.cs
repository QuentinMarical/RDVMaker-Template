using System.Text.Json;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.Core.Referentiels;

/// <summary>Un compte (client, entité ou instance) et ce qui le distingue : couleur, préfixes de tickets, nom de l'identifiant des agents.</summary>
public sealed class CompteClient
{
    public string Nom { get; set; } = string.Empty;

    /// <summary>Couleur de la charte, au format <c>#RRGGBB</c>.</summary>
    public string Couleur { get; set; } = "#4A5568";

    /// <summary>Préfixes des numéros de ticket du compte, sans tenir compte de la casse. Vide : le compte ne se déduit pas du ticket.</summary>
    public List<string> PrefixesTicket { get; set; } = new();

    /// <summary>Comment le compte nomme l'identifiant d'un agent : « Matricule », « Login »...</summary>
    public string LibelleIdentifiant { get; set; } = "Matricule";
}

/// <summary>Les comptes et leur couleur, servant à teinter l'interface.</summary>
public sealed class CatalogueComptes
{
    public const string RessourceComptes = "RDVMaker.Ressources.comptes.json";
    public const string NomFichier = "comptes.json";

    private static readonly JsonSerializerOptions OptionsJson = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly List<CompteClient> _comptes;

    private CatalogueComptes(List<CompteClient> comptes)
    {
        _comptes = comptes;
    }

    /// <summary>Comptes disponibles, dans l'ordre du fichier.</summary>
    public IReadOnlyList<CompteClient> Comptes => _comptes;

    public static CatalogueComptes Charger()
    {
        var chemin = Path.Combine(CheminsApplication.DossierReferentiels, NomFichier);
        var comptes = Deserialiser(ChargeurRessource.Lire(chemin, RessourceComptes));

        if (comptes is null)
        {
            ChargeurRessource.Avertir(
                $"Le fichier « {chemin} » n'est pas une liste de comptes valide : "
                + "la liste intégrée est utilisée.");
            comptes = ComptesEmbarques();
        }

        return new CatalogueComptes(comptes);
    }

    /// <summary>Charge uniquement la liste embarquée, sans regarder le disque (utilisé par les tests).</summary>
    public static CatalogueComptes ChargerEmbarque() => new(ComptesEmbarques());

    /// <summary>Couleur du compte, ou <c>null</c> si le compte est inconnu.</summary>
    public string? CouleurDe(string? compte)
    {
        if (string.IsNullOrWhiteSpace(compte))
        {
            return null;
        }

        return _comptes
            .FirstOrDefault(c => string.Equals(c.Nom, compte.Trim(), StringComparison.OrdinalIgnoreCase))
            ?.Couleur;
    }

    public IReadOnlyList<string> Noms() => _comptes.Select(c => c.Nom).ToList();

    /// <summary>
    /// Retrouve un compte du référentiel d'après un nom lu ailleurs (journal, import), sans tenir compte de la casse.
    /// </summary>
    /// <returns>
    /// Le nom <b>tel qu'il figure dans le référentiel</b>, et non tel qu'il a été mémorisé :
    /// <c>ComboBox.Items.IndexOf</c> compare par égalité stricte, si bien qu'un « société exemple » mémorisé
    /// ne retrouverait jamais l'entrée « Société Exemple ».
    /// </returns>
    public string? CompteAuDemarrage(string? memorise)
    {
        if (string.IsNullOrWhiteSpace(memorise))
        {
            return null;
        }

        return _comptes
            .FirstOrDefault(c => string.Equals(c.Nom, memorise.Trim(), StringComparison.OrdinalIgnoreCase))
            ?.Nom;
    }

    /// <summary>Libellé de l'identifiant d'un agent pour ce compte ; « Matricule » quand le compte est inconnu.</summary>
    /// <param name="compte">Le compte.</param>
    public string LibelleIdentifiantDe(string? compte)
    {
        var trouve = string.IsNullOrWhiteSpace(compte)
            ? null
            : _comptes.FirstOrDefault(c => string.Equals(c.Nom, compte.Trim(), StringComparison.OrdinalIgnoreCase));

        return string.IsNullOrWhiteSpace(trouve?.LibelleIdentifiant) ? "Matricule" : trouve.LibelleIdentifiant.Trim();
    }

    /// <summary>Libellé du champ d'identité : « Nom, prénom et Matricule ».</summary>
    /// <param name="compte">Le compte.</param>
    public string LibelleIdentite(string? compte) => $"Nom, prénom et {LibelleIdentifiantDe(compte)}";

    /// <summary>Les comptes que ce numéro de ticket peut désigner, d'après leurs préfixes.</summary>
    /// <param name="ticket">Le numéro, éventuellement multiple : le premier compte.</param>
    public IReadOnlyList<string> ComptesPossibles(string? ticket)
    {
        var premier = NumerosDeTicket.PremierTicket(ticket);

        if (premier.Length == 0)
        {
            return [];
        }

        var candidats = _comptes
            .Select(c => (Compte: c, Prefixe: c.PrefixesTicket?
                .Where(p => !string.IsNullOrWhiteSpace(p) && premier.StartsWith(p.Trim(), StringComparison.OrdinalIgnoreCase))
                .Select(p => p.Trim().Length)
                .DefaultIfEmpty(0)
                .Max() ?? 0))
            .Where(c => c.Prefixe > 0)
            .ToList();

        if (candidats.Count == 0)
        {
            return [];
        }

        var plusLong = candidats.Max(c => c.Prefixe);

        return candidats.Where(c => c.Prefixe == plusLong).Select(c => c.Compte.Nom).ToList();
    }

    /// <summary>
    /// Le compte à appliquer d'après le ticket, ou <c>null</c> quand rien ne doit changer : ticket vide, préfixe inconnu, ambigu,
    /// ou compte déjà sélectionné.
    /// </summary>
    /// <param name="ticket">Saisie du champ ticket, éventuellement multiple.</param>
    /// <param name="compteActuel">Le compte sélectionné dans le formulaire.</param>
    public string? CompteDeduit(string? ticket, string? compteActuel)
    {
        var possibles = ComptesPossibles(ticket);

        if (possibles.Count != 1 || string.Equals(possibles[0], compteActuel?.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return possibles[0];
    }

    private static List<CompteClient> ComptesEmbarques() =>
        Deserialiser(ChargeurRessource.LireEmbarquee(RessourceComptes))
        ?? throw new InvalidOperationException("Liste de comptes embarquée illisible.");

    /// <summary>
    /// Interne plutôt que privée : le fichier étant documenté comme éditable à la main, c'est
    /// la robustesse de cette méthode face à un JSON malformé qui protège le démarrage.
    /// </summary>
    internal static List<CompteClient>? Deserialiser(string json)
    {
        try
        {
            var comptes = JsonSerializer.Deserialize<List<CompteClient>>(json, OptionsJson);

            var valides = comptes?
                .Where(c => c is not null && !string.IsNullOrWhiteSpace(c.Nom))
                .ToList();

            return valides is { Count: > 0 } ? valides : null;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or ArgumentException)
        {
            return null;
        }
    }
}
