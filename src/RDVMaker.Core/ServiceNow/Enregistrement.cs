using System.Text.Json;

namespace RDVMaker.Core.ServiceNow;

/// <summary>
/// Un enregistrement rendu par l'API de table, lu sans rien présumer : un champ peut manquer (non demandé, ou caché par une ACL), être
/// vide, ou porter une valeur simple ou un objet <c>{ value, display_value, link }</c>. Aucune lecture ne lève.
/// </summary>
public sealed class Enregistrement
{
    private readonly JsonElement _racine;

    private Enregistrement(JsonElement racine) => _racine = racine;

    /// <summary>
    /// Les enregistrements d'un corps de réponse : <c>result</c> est une liste pour une requête, un objet pour une lecture par
    /// <c>sys_id</c>. Un corps illisible ou sans <c>result</c> donne une liste vide.
    /// </summary>
    /// <param name="corps">Le corps JSON.</param>
    public static IReadOnlyList<Enregistrement> Lire(string? corps)
    {
        if (string.IsNullOrWhiteSpace(corps))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(corps);

            if (document.RootElement.ValueKind != JsonValueKind.Object || !document.RootElement.TryGetProperty("result", out var resultat))
            {
                return [];
            }

            return resultat.ValueKind switch
            {
                JsonValueKind.Array => [.. resultat.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.Object).Select(e => new Enregistrement(e.Clone()))],
                JsonValueKind.Object => [new Enregistrement(resultat.Clone())],
                _ => [],
            };
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Le champ figure-t-il dans la réponse ? Un champ demandé mais absent est le plus souvent caché par une ACL.</summary>
    /// <param name="champ">Le nom du champ, tel que demandé (<c>location.city</c> compris).</param>
    public bool Visible(string champ) => _racine.TryGetProperty(champ, out _);

    /// <summary>La valeur technique (<c>value</c>), ou <c>null</c> quand le champ manque ou est vide.</summary>
    /// <param name="champ">Le nom du champ.</param>
    public string? Valeur(string champ) => Partie(champ, "value");

    /// <summary>Le libellé lisible (<c>display_value</c>), à défaut la valeur ; <c>null</c> quand le champ manque ou est vide.</summary>
    /// <param name="champ">Le nom du champ.</param>
    public string? Affiche(string champ) => Partie(champ, "display_value") ?? Partie(champ, "value");

    /// <summary>Le lien d'une référence, quand la requête l'a gardé.</summary>
    /// <param name="champ">Le nom du champ.</param>
    public string? Lien(string champ) =>
        _racine.TryGetProperty(champ, out var valeur) && valeur.ValueKind == JsonValueKind.Object ? Texte(valeur, "link") : null;

    /// <summary>Les champs demandés que la réponse ne porte pas : à signaler, une ACL a pu les retirer.</summary>
    /// <param name="champs">Les champs demandés.</param>
    public IReadOnlyList<string> Manquants(IEnumerable<string> champs) => [.. champs.Where(c => !Visible(c))];

    private string? Partie(string champ, string partie)
    {
        if (!_racine.TryGetProperty(champ, out var valeur))
        {
            return null;
        }

        return valeur.ValueKind switch
        {
            JsonValueKind.Object => Texte(valeur, partie),
            JsonValueKind.String => Nettoyer(valeur.GetString()),
            JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => valeur.GetRawText(),
            _ => null,
        };
    }

    private static string? Texte(JsonElement objet, string nom) =>
        objet.TryGetProperty(nom, out var valeur) && valeur.ValueKind == JsonValueKind.String ? Nettoyer(valeur.GetString()) : null;

    private static string? Nettoyer(string? texte) => string.IsNullOrWhiteSpace(texte) ? null : texte.Trim();
}
