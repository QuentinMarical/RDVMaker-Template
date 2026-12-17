using System.Text.Json;
using System.Text.Json.Serialization;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.Core.Export;

/// <summary>Filet de sécurité de la saisie en cours.</summary>
public sealed class BrouillonSaisie
{
    /// <summary>
    /// Empreinte servant uniquement à repérer un changement : indentation inutile, et surtout
    /// pas l'en-tête de la fiche, dont la date d'écriture change à chaque appel et ferait
    /// paraître différente une saisie identique.
    /// </summary>
    private static readonly JsonSerializerOptions OptionsEmpreinte = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly string _chemin;

    private string? _empreinteEcrite;

    public BrouillonSaisie()
        : this(CheminsApplication.FichierBrouillon)
    {
    }

    public BrouillonSaisie(string chemin)
    {
        _chemin = chemin;
    }

    public string Chemin => _chemin;

    public bool Existe => File.Exists(_chemin);

    /// <summary>Écrit le brouillon si la saisie a changé. Retourne vrai si une écriture a eu lieu.</summary>
    public bool Enregistrer(Intervention intervention)
    {
        ArgumentNullException.ThrowIfNull(intervention);

        if (intervention.EstVierge)
        {
            return false;
        }

        var empreinte = JsonSerializer.Serialize(intervention, OptionsEmpreinte);
        if (string.Equals(empreinte, _empreinteEcrite, StringComparison.Ordinal))
        {
            return false;
        }

        if (!FicheIntervention.Enregistrer(intervention, _chemin))
        {
            return false;
        }

        _empreinteEcrite = empreinte;
        return true;
    }

    /// <summary>
    /// Relit le brouillon, ou <c>null</c> s'il n'y en a pas — ou s'il est illisible, auquel cas
    /// il est effacé : un brouillon qu'on ne sait pas relire ne servira jamais, et resterait
    /// sinon à réclamer une reprise à chaque démarrage.
    /// </summary>
    /// <param name="interrompuLe">Date d'écriture, à présenter au coordinateur.</param>
    public Intervention? Lire(out DateTime interrompuLe)
    {
        interrompuLe = default;

        if (!File.Exists(_chemin))
        {
            return null;
        }

        var intervention = FicheIntervention.Lire(_chemin, out _, out var genere);

        if (intervention is null || intervention.EstVierge)
        {
            Effacer();
            return null;
        }

        interrompuLe = genere;
        return intervention;
    }

    /// <summary>
    /// Efface le brouillon. Appelée dès que la saisie a trouvé sa fin — invitation générée,
    /// formulaire réinitialisé, application fermée normalement.
    /// </summary>
    public void Effacer()
    {
        _empreinteEcrite = null;

        try
        {
            File.Delete(_chemin);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }
}
