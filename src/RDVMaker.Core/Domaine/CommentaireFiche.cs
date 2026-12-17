using System.Globalization;
using System.Text.Json.Serialization;

namespace RDVMaker.Core.Domaine;

/// <summary>
/// Une note de l'historique d'une fiche ServiceNow — note de travail ou commentaire additionnel —
/// que le coordinateur a choisi de porter dans l'invitation.
/// </summary>
public sealed class CommentaireFiche
{
    private static readonly CultureInfo CultureFr = CultureInfo.GetCultureInfo("fr-FR");

    public DateTime? Date { get; set; }

    public string? Auteur { get; set; }

    /// <summary>Nature du champ journal : « Notes de travail » ou « Commentaires additionnels ».</summary>
    public string? Type { get; set; }

    public string? Texte { get; set; }

    /// <summary>Ce qui identifie l'entrée d'un import à l'autre.</summary>
    [JsonIgnore]
    public string Cle =>
        $"{Date:yyyyMMddHHmmss}|{Auteur?.Trim()}|{Texte?.Trim()}";

    /// <summary>Ligne d'en-tête : « 03/09/2026 10:00 — NOM Prénom (note de travail) ».</summary>
    public string Entete()
    {
        var date = Date?.ToString("dd/MM/yyyy HH:mm", CultureFr);
        var nature = Type?.Trim().ToLower(CultureFr) switch
        {
            "notes de travail" => "note de travail",
            "commentaires additionnels" => "commentaire",
            { Length: > 0 } autre => autre,
            _ => null,
        };

        var qui = string.IsNullOrWhiteSpace(Auteur) ? null : Auteur.Trim();
        var tete = string.Join(" — ", new[] { date, qui }.Where(s => !string.IsNullOrEmpty(s)));

        return nature is null ? tete : (tete.Length == 0 ? nature : $"{tete} ({nature})");
    }
}
