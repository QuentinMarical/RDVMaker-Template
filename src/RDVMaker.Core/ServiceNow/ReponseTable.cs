using System.Globalization;
using System.Text.Json;

namespace RDVMaker.Core.ServiceNow;

/// <summary>Pourquoi un appel à l'API de table n'a pas abouti.</summary>
public enum MotifEchec
{
    /// <summary>L'appel a abouti.</summary>
    Aucun,

    /// <summary>Pas de session ou session expirée : pas de jeton dans la page, ou HTTP 401.</summary>
    SessionAbsente,

    /// <summary>HTTP 403 : les droits de l'utilisateur (ACL) ne permettent pas cette lecture.</summary>
    AccesRefuse,

    /// <summary>HTTP 404 : la table ou l'enregistrement n'existe pas, ou n'est pas visible.</summary>
    Introuvable,

    /// <summary>HTTP 429 : l'instance limite le nombre d'appels.</summary>
    Limite,

    /// <summary>HTTP 5xx : l'instance a échoué.</summary>
    Serveur,

    /// <summary>La réponse n'est pas arrivée dans le délai.</summary>
    DelaiDepasse,

    /// <summary>L'appel n'a pas pu partir ou n'a pas eu de réponse (réseau, page fermée).</summary>
    Reseau,

    /// <summary>Une réponse est arrivée, mais elle est illisible ou d'un statut inattendu.</summary>
    Illisible,
}

/// <summary>
/// Ce qu'un appel à l'API de table a rendu : le statut, le corps, le total annoncé par <c>X-Total-Count</c> et, pour une limitation,
/// l'attente demandée par <c>Retry-After</c>. Lu depuis l'enveloppe JSON que le script de la page dépose ; ne lève jamais.
/// </summary>
/// <param name="Statut">Le statut HTTP, ou 0 quand l'appel n'a pas eu de réponse.</param>
/// <param name="Corps">Le corps de la réponse.</param>
/// <param name="Total">Le nombre total d'enregistrements de la requête, ou <c>null</c>.</param>
/// <param name="Attente">L'attente demandée avant un nouvel essai, ou <c>null</c>.</param>
/// <param name="Motif">Pourquoi l'appel n'a pas abouti.</param>
public sealed record ReponseTable(int Statut, string? Corps, int? Total, TimeSpan? Attente, MotifEchec Motif)
{
    /// <summary>L'appel a-t-il abouti ?</summary>
    public bool Reussie => Motif == MotifEchec.Aucun;

    /// <summary>
    /// Lit l'enveloppe déposée par le script : <c>{ statut, corps, total?, reessayer?, erreur? }</c>, où <c>erreur</c> vaut
    /// <c>sans-jeton</c>, <c>delai</c> ou un message réseau. L'ancienne forme, où <c>corps</c> portait <c>sans-jeton</c> ou
    /// « erreur : … », est comprise aussi.
    /// </summary>
    /// <param name="enveloppe">Le JSON de l'enveloppe, ou <c>null</c> quand rien n'est arrivé.</param>
    public static ReponseTable Lire(string? enveloppe)
    {
        if (string.IsNullOrWhiteSpace(enveloppe))
        {
            return new ReponseTable(0, null, null, null, MotifEchec.DelaiDepasse);
        }

        try
        {
            using var document = JsonDocument.Parse(enveloppe);
            var racine = document.RootElement;

            if (racine.ValueKind != JsonValueKind.Object)
            {
                return Illisible();
            }

            var statut = racine.TryGetProperty("statut", out var s) && s.TryGetInt32(out var n) ? n : 0;
            var corps = racine.TryGetProperty("corps", out var c) && c.ValueKind == JsonValueKind.String ? c.GetString() : null;
            var erreur = racine.TryGetProperty("erreur", out var e) && e.ValueKind == JsonValueKind.String ? e.GetString() : null;
            var total = Entier(racine, "total");
            var attente = Entier(racine, "reessayer") is { } secondes ? TimeSpan.FromSeconds(secondes) : (TimeSpan?)null;

            if (statut == 0)
            {
                var cause = erreur ?? corps ?? string.Empty;
                var motif = cause == "sans-jeton" ? MotifEchec.SessionAbsente
                    : cause == "delai" ? MotifEchec.DelaiDepasse
                    : MotifEchec.Reseau;

                return new ReponseTable(0, cause, null, null, motif);
            }

            return new ReponseTable(statut, corps, total, attente, Classer(statut));
        }
        catch (JsonException)
        {
            return Illisible();
        }
    }

    /// <summary>Les enregistrements du corps ; une liste vide quand l'appel a échoué ou que le corps est illisible.</summary>
    public IReadOnlyList<Enregistrement> Enregistrements() => Reussie ? Enregistrement.Lire(Corps) : [];

    /// <summary>La phrase à montrer au technicien : ce qui s'est passé et quoi faire.</summary>
    /// <param name="instance">Le nom de l'instance, « exemple ».</param>
    public string Message(string instance) => Motif switch
    {
        MotifEchec.Aucun => $"{instance} a répondu.",
        MotifEchec.SessionAbsente => $"Session {instance} absente ou expirée : connectez-vous dans le navigateur, puis recommencez.",
        MotifEchec.AccesRefuse => $"{instance} refuse cette lecture avec vos droits{Detail()}.",
        MotifEchec.Introuvable => $"{instance} ne trouve pas cet enregistrement, ou vos droits ne le laissent pas voir.",
        MotifEchec.Limite => $"{instance} limite les appels : réessayez dans {(Attente ?? TimeSpan.FromSeconds(30)).TotalSeconds:0} s.",
        MotifEchec.Serveur => $"{instance} a rencontré une erreur (HTTP {Statut}) : réessayez plus tard.",
        MotifEchec.DelaiDepasse => $"{instance} n'a pas répondu à temps : vérifiez la connexion, puis recommencez.",
        MotifEchec.Reseau => $"L'appel à {instance} n'a pas pu se faire ({Corps}).",
        _ => $"Réponse inattendue de {instance} (HTTP {Statut}).",
    };

    private string Detail()
    {
        try
        {
            using var document = JsonDocument.Parse(Corps ?? string.Empty);

            return document.RootElement.TryGetProperty("error", out var erreur)
                   && erreur.ValueKind == JsonValueKind.Object
                   && erreur.TryGetProperty("message", out var message)
                   && message.ValueKind == JsonValueKind.String
                   && message.GetString() is { Length: > 0 } texte
                ? $" ({texte})"
                : string.Empty;
        }
        catch (JsonException)
        {
            return string.Empty;
        }
    }

    private static MotifEchec Classer(int statut) => statut switch
    {
        >= 200 and < 300 => MotifEchec.Aucun,
        401 => MotifEchec.SessionAbsente,
        403 => MotifEchec.AccesRefuse,
        404 => MotifEchec.Introuvable,
        429 => MotifEchec.Limite,
        >= 500 => MotifEchec.Serveur,
        _ => MotifEchec.Illisible,
    };

    private static int? Entier(JsonElement racine, string nom) =>
        racine.TryGetProperty(nom, out var valeur) switch
        {
            false => null,
            true when valeur.ValueKind == JsonValueKind.Number && valeur.TryGetInt32(out var n) => n,
            true when valeur.ValueKind == JsonValueKind.String
                      && int.TryParse(valeur.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) => n,
            _ => null,
        };

    private static ReponseTable Illisible() => new(0, null, null, null, MotifEchec.Illisible);
}
