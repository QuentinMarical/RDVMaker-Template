using System.Globalization;
using System.Text;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Modeles;

namespace RDVMaker.Core.Export;

/// <summary>Génère un fichier iCalendar (RFC 5545) sans dépendance externe.</summary>
public sealed class IcsExportService
{
    private const string FinDeLigne = "\r\n";
    private const int LongueurMaxOctets = 75;

    private readonly ModeleInvitation _modele;

    public IcsExportService(ModeleInvitation modele)
    {
        _modele = modele ?? throw new ArgumentNullException(nameof(modele));
    }

    /// <param name="sequence">Numéro de révision du rendez-vous (<c>SEQUENCE</c>).</param>
    public string Generer(Intervention intervention, int sequence = 0)
    {
        ArgumentNullException.ThrowIfNull(intervention);

        var convocation = EstConvocation(intervention);

        var lignes = new List<string>
        {
            "BEGIN:VCALENDAR",
            "VERSION:2.0",
            "PRODID:-//RDVMaker//FR",
            "CALSCALE:GREGORIAN",
            convocation ? "METHOD:REQUEST" : "METHOD:PUBLISH",
        };

        lignes.AddRange(BlocFuseauParis());
        lignes.AddRange(BlocEvenement(intervention, sequence));
        lignes.Add("END:VCALENDAR");

        var contenu = new StringBuilder();
        foreach (var ligne in lignes)
        {
            contenu.Append(Plier(ligne)).Append(FinDeLigne);
        }

        return contenu.ToString();
    }

    /// <summary>Écrit le fichier en UTF-8 sans BOM, conformément à l'usage des clients de messagerie.</summary>
    public void Enregistrer(Intervention intervention, string chemin, int sequence = 0)
    {
        var contenu = Generer(intervention, sequence);
        File.WriteAllText(chemin, contenu, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    private IEnumerable<string> BlocEvenement(Intervention intervention, int sequence)
    {
        var lignes = new List<string>
        {
            "BEGIN:VEVENT",
            $"UID:{Identifiant(intervention)}",
            $"DTSTAMP:{DateTime.UtcNow:yyyyMMdd'T'HHmmss'Z'}",
            $"DTSTART;TZID=Europe/Paris:{Horodatage(intervention.DateDebut)}",
            $"DTEND;TZID=Europe/Paris:{Horodatage(intervention.DateFin)}",
            $"SUMMARY:{Echapper(_modele.GenererObjet(intervention))}",
            $"DESCRIPTION:{Echapper(_modele.GenererCorpsTexte(intervention))}",
            $"X-ALT-DESC;FMTTYPE=text/html:{Echapper(_modele.GenererCorpsHtml(intervention))}",
            "STATUS:CONFIRMED",
            "TRANSP:OPAQUE",
            "X-MICROSOFT-CDO-BUSYSTATUS:BUSY",
            $"SEQUENCE:{Math.Max(0, sequence)}",
        };

        var lieu = _modele.GenererLieu(intervention);
        if (!string.IsNullOrWhiteSpace(lieu))
        {
            lignes.Add($"LOCATION:{Echapper(lieu)}");
        }

        if (EstConvocation(intervention))
        {
            var organisateur = intervention.Coordinateur.Email!.Trim();
            var nom = intervention.Coordinateur.Nom?.Trim();

            lignes.Add(string.IsNullOrEmpty(nom)
                ? $"ORGANIZER:mailto:{organisateur}"
                : $"ORGANIZER;CN={ValeurParametre(nom)}:mailto:{organisateur}");

            foreach (var participant in intervention.ParticipantsObligatoires)
            {
                lignes.Add(
                    $"ATTENDEE;ROLE=REQ-PARTICIPANT;PARTSTAT=NEEDS-ACTION;RSVP=TRUE:mailto:{participant.Trim()}");
            }

            foreach (var participant in intervention.ParticipantsFacultatifs)
            {
                lignes.Add(
                    $"ATTENDEE;ROLE=OPT-PARTICIPANT;PARTSTAT=NEEDS-ACTION;RSVP=TRUE:mailto:{participant.Trim()}");
            }
        }

        lignes.AddRange(new[]
        {
            "BEGIN:VALARM",
            "ACTION:DISPLAY",
            "DESCRIPTION:Rappel",
            "TRIGGER:-PT15M",
            "END:VALARM",
            "END:VEVENT",
        });

        return lignes;
    }

    /// <summary>
    /// Définition du fuseau Europe/Paris. L'inclure évite que le destinataire voie l'horaire
    /// décalé selon le fuseau de son poste.
    /// </summary>
    private static IEnumerable<string> BlocFuseauParis() => new[]
    {
        "BEGIN:VTIMEZONE",
        "TZID:Europe/Paris",
        "BEGIN:DAYLIGHT",
        "TZOFFSETFROM:+0100",
        "TZOFFSETTO:+0200",
        "TZNAME:CEST",
        "DTSTART:19700329T020000",
        "RRULE:FREQ=YEARLY;BYMONTH=3;BYDAY=-1SU",
        "END:DAYLIGHT",
        "BEGIN:STANDARD",
        "TZOFFSETFROM:+0200",
        "TZOFFSETTO:+0100",
        "TZNAME:CET",
        "DTSTART:19701025T030000",
        "RRULE:FREQ=YEARLY;BYMONTH=10;BYDAY=-1SU",
        "END:STANDARD",
        "END:VTIMEZONE",
    };

    /// <summary>
    /// Une convocation suppose un organisateur identifiable et au moins un participant.
    /// À défaut, le fichier décrit un simple événement à ajouter à son propre agenda.
    /// </summary>
    private static bool EstConvocation(Intervention intervention) =>
        !string.IsNullOrWhiteSpace(intervention.Coordinateur.Email)
        && (intervention.ParticipantsObligatoires.Count > 0
            || intervention.ParticipantsFacultatifs.Count > 0);

    /// <summary>Identifiant stable du rendez-vous, dérivé du ticket.</summary>
    internal static string Identifiant(Intervention intervention)
    {
        var ticket = intervention.Ticket?.Trim() ?? string.Empty;

        var propre = new string(ticket.Where(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.').ToArray());

        return propre.Length > 0
            ? $"{propre}@rdvmaker.local"
            : $"{Guid.NewGuid():N}@rdvmaker.local";
    }

    /// <summary>Valeur d'un paramètre de propriété, comme <c>CN=</c> (RFC 5545, § 3.1).</summary>
    internal static string ValeurParametre(string valeur)
    {
        var propre = valeur
            .Replace('"', '\'')
            .ReplaceLineEndings(" ")
            .Trim();

        return propre.IndexOfAny([',', ';', ':']) >= 0 ? $"\"{propre}\"" : propre;
    }

    private static string Horodatage(DateTime date) =>
        date.ToString("yyyyMMdd'T'HHmmss", CultureInfo.InvariantCulture);

    /// <summary>Échappement des caractères réservés (RFC 5545, § 3.3.11).</summary>
    internal static string Echapper(string valeur) =>
        valeur
            .Replace("\\", "\\\\")
            .Replace(";", "\\;")
            .Replace(",", "\\,")
            .Replace("\r\n", "\\n")
            .Replace("\n", "\\n")
            .Replace("\r", "\\n");

    /// <summary>
    /// Pliage des lignes longues (RFC 5545, § 3.1). La limite porte sur les <b>octets</b> :
    /// couper à 75 caractères casserait un accent encodé sur deux octets en UTF-8.
    /// </summary>
    internal static string Plier(string ligne)
    {
        if (Encoding.UTF8.GetByteCount(ligne) <= LongueurMaxOctets)
        {
            return ligne;
        }

        var resultat = new StringBuilder();
        var octetsLigne = 0;
        var premiere = true;

        for (var i = 0; i < ligne.Length; i++)
        {
            var longueurCaractere = char.IsHighSurrogate(ligne[i]) && i + 1 < ligne.Length ? 2 : 1;
            var caractere = ligne.Substring(i, longueurCaractere);
            var octets = Encoding.UTF8.GetByteCount(caractere);

            var limite = premiere ? LongueurMaxOctets : LongueurMaxOctets - 1;

            if (octetsLigne + octets > limite)
            {
                resultat.Append(FinDeLigne).Append(' ');
                octetsLigne = 0;
                premiere = false;
            }

            resultat.Append(caractere);
            octetsLigne += octets;
            i += longueurCaractere - 1;
        }

        return resultat.ToString();
    }
}
