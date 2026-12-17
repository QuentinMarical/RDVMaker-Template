using System.Globalization;
using System.Text;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Modeles;

namespace RDVMaker.Core.Export;

/// <summary>
/// Résultat de la préparation d'un lien de composition.
/// </summary>
/// <param name="Url">Adresse à ouvrir.</param>
/// <param name="CorpsTronque">
/// Vrai si le corps a dû être raccourci pour tenir dans l'adresse. L'appelant est alors invité
/// à mettre le corps complet dans le presse-papiers.
/// </param>
public readonly record struct LienComposition(string Url, bool CorpsTronque);

/// <summary>
/// Ouvre le compositeur d'événement du « nouvel Outlook » (et d'Outlook sur le web) avec les champs
/// pré-remplis.
/// </summary>
public sealed class NouvelOutlookService
{
    private const string BaseUrl = "https://outlook.office.com/calendar/deeplink/compose";

    /// <summary>Longueur maximale retenue pour l'adresse.</summary>
    private const int LongueurMaxUrl = 4000;

    private readonly ModeleInvitation _modele;

    public NouvelOutlookService(ModeleInvitation modele)
    {
        _modele = modele ?? throw new ArgumentNullException(nameof(modele));
    }

    /// <summary>Construit le lien de composition de l'événement.</summary>
    public LienComposition ConstruireLien(Intervention intervention)
    {
        ArgumentNullException.ThrowIfNull(intervention);

        var corps = _modele.GenererCorpsTexte(intervention);
        var lien = Assembler(intervention, corps);

        if (lien.Length <= LongueurMaxUrl)
        {
            return new LienComposition(lien, CorpsTronque: false);
        }

        var longueur = corps.Length;
        while (longueur > 0)
        {
            longueur = Math.Max(0, longueur - 200);
            var abrege = corps[..longueur] + "\n\n[Corps complet dans le presse-papiers]";
            lien = Assembler(intervention, abrege);

            if (lien.Length <= LongueurMaxUrl)
            {
                break;
            }
        }

        return new LienComposition(lien, CorpsTronque: true);
    }

    private string Assembler(Intervention intervention, string corps)
    {
        var parametres = new StringBuilder(BaseUrl)
            .Append("?path=%2Fcalendar%2Faction%2Fcompose")
            .Append("&rru=addevent")
            .Append("&subject=").Append(Encoder(_modele.GenererObjet(intervention)))
            .Append("&startdt=").Append(Encoder(Horodatage(intervention.DateDebut)))
            .Append("&enddt=").Append(Encoder(Horodatage(intervention.DateFin)));

        var lieu = _modele.GenererLieu(intervention);
        if (!string.IsNullOrWhiteSpace(lieu))
        {
            parametres.Append("&location=").Append(Encoder(lieu));
        }

        var participants = intervention.ParticipantsObligatoires
            .Concat(intervention.ParticipantsFacultatifs)
            .Select(p => p.Trim())
            .Where(p => p.Length > 0)
            .ToList();

        if (participants.Count > 0)
        {
            parametres.Append("&to=").Append(Encoder(string.Join(',', participants)));
        }

        if (!string.IsNullOrWhiteSpace(corps))
        {
            parametres.Append("&body=").Append(Encoder(corps));
        }

        return parametres.ToString();
    }

    private static string Horodatage(DateTime date) =>
        date.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture);

    private static string Encoder(string valeur) => Uri.EscapeDataString(valeur);
}
