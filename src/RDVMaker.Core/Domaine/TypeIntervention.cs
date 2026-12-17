namespace RDVMaker.Core.Domaine;

/// <summary>
/// Entrée du catalogue national des types d'intervention (PDT03, DS02...).
/// </summary>
public sealed class TypeIntervention
{
    /// <summary>Code court repris dans l'objet de l'invitation, ex. « PDT03 ».</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Libellé complet, ex. « Remplacement poste de travail ».</summary>
    public string Libelle { get; set; } = string.Empty;

    /// <summary>Durée proposée par défaut, en minutes.</summary>
    public int DureeMinutes { get; set; } = 60;

    public override string ToString() =>
        string.IsNullOrWhiteSpace(Libelle) ? Code : $"{Code} - {Libelle}";

    /// <summary>Séparateur inséré par <see cref="ToString"/> entre le code et le libellé.</summary>
    public const string Separateur = " - ";

    /// <summary>
    /// Sépare le code du libellé dans une saisie du type « PDT03 - Remplacement poste de travail ».
    /// </summary>
    /// <returns>
    /// Le code et, s'il a pu être isolé, le libellé. Une saisie sans séparateur est rendue
    /// intégralement comme code : le catalogue national n'est pas limitatif.
    /// </returns>
    public static (string Code, string? Libelle) Analyser(string? saisie)
    {
        var texte = saisie?.Trim() ?? string.Empty;

        var separateur = texte.IndexOf(Separateur, StringComparison.Ordinal);
        if (separateur <= 0)
        {
            return (texte, null);
        }

        var libelle = texte[(separateur + Separateur.Length)..].Trim();

        return (texte[..separateur].Trim(), libelle.Length > 0 ? libelle : null);
    }
}
