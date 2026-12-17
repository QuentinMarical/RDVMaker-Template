using RDVMaker.Core.Domaine;
using RDVMaker.Core.Referentiels;

namespace RDVMaker.Core.Validation;

/// <summary>Gravité d'un constat de validation.</summary>
public enum NiveauValidation
{
    /// <summary>Empêche la génération : l'invitation serait inexploitable ou n'arriverait pas.</summary>
    Erreur,

    /// <summary>Signalé sans bloquer : la situation est inhabituelle mais peut être voulue.</summary>
    Avertissement,
}

/// <summary>Champ en défaut et raison, pour un signalement précis dans le formulaire.</summary>
/// <param name="Champ">Nom logique du champ, utilisé par l'interface pour cibler le contrôle.</param>
/// <param name="Message">Message affiché à l'utilisateur.</param>
/// <param name="Niveau">Gravité du constat.</param>
public readonly record struct ErreurValidation(
    string Champ,
    string Message,
    NiveauValidation Niveau = NiveauValidation.Erreur);

/// <summary>
/// Signale ce qui manque ou détonne, sans jamais se substituer au jugement du coordinateur.
/// </summary>
public static class InterventionValidator
{
    public const string ChampTicket = nameof(Intervention.Ticket);
    public const string ChampType = nameof(Intervention.TypeCode);
    public const string ChampSite = nameof(Intervention.Site);
    public const string ChampContact = nameof(Intervention.Contact);
    public const string ChampDate = nameof(Intervention.DateDebut);
    public const string ChampParticipants = nameof(Intervention.ParticipantsObligatoires);

    public static IReadOnlyList<ErreurValidation> Valider(Intervention intervention)
    {
        ArgumentNullException.ThrowIfNull(intervention);

        var constats = new List<ErreurValidation>();

        ValiderTicket(intervention, constats);

        if (string.IsNullOrWhiteSpace(intervention.TypeCode))
        {
            constats.Add(new ErreurValidation(
                ChampType,
                "Aucun niveau de traitement n'est renseigné.",
                NiveauValidation.Avertissement));
        }

        if (string.IsNullOrWhiteSpace(intervention.Site))
        {
            constats.Add(new ErreurValidation(
                ChampSite,
                "Aucun code site n'est renseigné.",
                NiveauValidation.Avertissement));
        }

        if (intervention.Contact.EstVide && intervention.Utilisateur.EstVide)
        {
            constats.Add(new ErreurValidation(
                ChampContact,
                "Ni contact sur site ni utilisateur : le technicien n'aura personne à joindre.",
                NiveauValidation.Avertissement));
        }

        ValiderParticipants(intervention, constats);
        ValiderDate(intervention, constats);

        return constats;
    }

    /// <summary>Vrai si rien ne bloque la génération. Les avertissements n'entrent pas en compte.</summary>
    public static bool EstValide(Intervention intervention) =>
        Valider(intervention).All(c => c.Niveau != NiveauValidation.Erreur);

    private static void ValiderTicket(Intervention intervention, List<ErreurValidation> constats)
    {
        if (string.IsNullOrWhiteSpace(intervention.Ticket))
        {
            constats.Add(new ErreurValidation(
                ChampTicket,
                "Aucun numéro de ticket n'est renseigné.",
                NiveauValidation.Avertissement));
            return;
        }

        if (!NumerosDeTicket.FormatReconnu(intervention.Ticket))
        {
            constats.Add(new ErreurValidation(
                ChampTicket,
                "Format de ticket inhabituel : attendu eINC…, eSCTASK…, INC… ou SCTASK….",
                NiveauValidation.Avertissement));
        }
    }

    private static void ValiderParticipants(Intervention intervention, List<ErreurValidation> constats)
    {
        var fautives = AdresseCourriel.Invalides(
            intervention.ParticipantsObligatoires.Concat(intervention.ParticipantsFacultatifs));

        if (fautives.Count == 0)
        {
            return;
        }

        constats.Add(new ErreurValidation(
            ChampParticipants,
            fautives.Count == 1
                ? $"Adresse invalide : {fautives[0]}"
                : $"Adresses invalides : {string.Join(", ", fautives)}"));
    }

    private static void ValiderDate(Intervention intervention, List<ErreurValidation> constats)
    {
        if (intervention.DateDebut.Date < DateTime.Today)
        {
            constats.Add(new ErreurValidation(
                ChampDate,
                "La date est déjà passée.",
                NiveauValidation.Avertissement));
        }

        if (intervention.DateDebut.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            constats.Add(new ErreurValidation(
                ChampDate,
                "L'intervention tombe un week-end.",
                NiveauValidation.Avertissement));
        }
    }
}
