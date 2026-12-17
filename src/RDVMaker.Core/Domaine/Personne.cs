using System.Text.Json.Serialization;

namespace RDVMaker.Core.Domaine;

/// <summary>
/// Personne impliquée dans l'intervention : utilisateur du poste ou contact sur site.
/// </summary>
public sealed class Personne
{
    /// <summary>
    /// Nom, prénom et identifiant sur une seule ligne, tels que ServiceNow les affiche : « NOM
    /// PRENOM - MATRICULE ».
    /// </summary>
    public string? Identite { get; set; }

    /// <summary>Un ou plusieurs numéros, séparés par « / ».</summary>
    public string? Telephones { get; set; }

    /// <summary>Vrai si aucun champ n'est renseigné : la section correspondante sera omise.</summary>
    [JsonIgnore]
    public bool EstVide =>
        string.IsNullOrWhiteSpace(Identite) && string.IsNullOrWhiteSpace(Telephones);

    /// <summary>
    /// Identifiant seul, extrait de l'identité saisie sous la forme « NOM Prénom - MATRICULE ».
    /// </summary>
    [JsonIgnore]
    public string? Matricule
    {
        get
        {
            var identite = Identite?.Trim();

            if (string.IsNullOrEmpty(identite))
            {
                return null;
            }

            var separateur = identite.LastIndexOf('-');

            if (separateur < 0)
            {
                return null;
            }

            var candidat = identite[(separateur + 1)..].Trim();

            return candidat.Length > 0
                   && !candidat.Contains(' ', StringComparison.Ordinal)
                   && candidat.Any(char.IsDigit)
                ? candidat
                : null;
        }
    }
}
