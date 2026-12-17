using System.Text.Json.Serialization;

namespace RDVMaker.Core.Domaine;

/// <summary>Intervention à communiquer au technicien.</summary>
public sealed class Intervention
{
    /// <summary>Numéro de ticket : INC..., SCTASK..., RITM...</summary>
    public string? Ticket { get; set; }

    /// <summary>Compte (client, entité ou instance) tel que la liste des comptes le nomme.</summary>
    public string? Compte { get; set; }

    public string? TypeCode { get; set; }

    public string? TypeLibelle { get; set; }

    public string? InfoSupplementaire { get; set; }

    public DateTime DateDebut { get; set; } = DateTime.Today.AddDays(1).AddHours(9);

    public TimeSpan Duree { get; set; } = TimeSpan.FromMinutes(60);

    /// <summary>
    /// Dérivée du début et de la durée, jamais écrite sur disque : elle n'a pas d'accesseur en
    /// écriture, si bien qu'une valeur corrigée à la main dans une fiche serait ignorée sans le
    /// moindre message.
    /// </summary>
    [JsonIgnore]
    public DateTime DateFin => DateDebut + Duree;

    /// <summary>Code site complet tel que la liste des sites le nomme, ex. « FR/Ville/Site A ».</summary>
    public string? Site { get; set; }

    public string? Adresse { get; set; }

    /// <summary>Lettre du bâtiment.</summary>
    public string? Batiment { get; set; }

    /// <summary>Étage : RDJ, RDC, 1er, 2ème…</summary>
    public string? Etage { get; set; }

    public string? Bureau { get; set; }

    public Personne Utilisateur { get; set; } = new();

    /// <summary>Statut de l'utilisateur : salarié, intérimaire, prestataire, alternant…</summary>
    public string? Statut { get; set; }

    /// <summary>Service d'affectation de l'utilisateur.</summary>
    public string? Service { get; set; }

    public Personne Contact { get; set; } = new();

    /// <summary>Service du contact sur site, tel que sa fiche d'utilisateur le porte quand aucun alias ne le nomme.</summary>
    public string? ServiceContact { get; set; }

    public Coordinateur Coordinateur { get; set; } = new();

    /// <summary>Étiquette du matériel à reprendre.</summary>
    public string? MaterielARetirer { get; set; }

    /// <summary>Étiquette du matériel à poser.</summary>
    public string? MaterielAInstaller { get; set; }

    private List<CommentaireFiche> _commentaires = new();

    /// <summary>
    /// Entrées de l'historique de la fiche que le coordinateur a retenues pour l'invitation.
    /// </summary>
    public List<CommentaireFiche> Commentaires
    {
        get => _commentaires;
        set => _commentaires = value?.Where(c => c is not null).ToList() ?? new();
    }

    public string? DescriptionMission { get; set; }

    [JsonInclude]
    public IList<string> ParticipantsObligatoires { get; private set; } = new List<string>();

    [JsonInclude]
    public IList<string> ParticipantsFacultatifs { get; private set; } = new List<string>();

    /// <summary>Vrai quand rien de ce que le coordinateur saisit n'est renseigné.</summary>
    [JsonIgnore]
    public bool EstVierge =>
        string.IsNullOrWhiteSpace(Ticket)
        && string.IsNullOrWhiteSpace(TypeCode)
        && string.IsNullOrWhiteSpace(TypeLibelle)
        && string.IsNullOrWhiteSpace(InfoSupplementaire)
        && string.IsNullOrWhiteSpace(Site)
        && string.IsNullOrWhiteSpace(Adresse)
        && string.IsNullOrWhiteSpace(Batiment)
        && string.IsNullOrWhiteSpace(Etage)
        && string.IsNullOrWhiteSpace(Bureau)
        && Utilisateur.EstVide
        && Contact.EstVide
        && string.IsNullOrWhiteSpace(Statut)
        && string.IsNullOrWhiteSpace(Service)
        && string.IsNullOrWhiteSpace(ServiceContact)
        && string.IsNullOrWhiteSpace(MaterielARetirer)
        && string.IsNullOrWhiteSpace(MaterielAInstaller)
        && Commentaires.Count == 0
        && string.IsNullOrWhiteSpace(DescriptionMission)
        && ParticipantsObligatoires.Count == 0
        && ParticipantsFacultatifs.Count == 0;

    /// <summary>Rétablit les sous-objets qu'une désérialisation a pu laisser nuls.</summary>
    public Intervention Assainir()
    {
        Utilisateur ??= new Personne();
        Contact ??= new Personne();
        Coordinateur ??= new Coordinateur();
        ParticipantsObligatoires ??= new List<string>();
        ParticipantsFacultatifs ??= new List<string>();

        return this;
    }

    /// <summary>
    /// Localisation dans le bâtiment sur une ligne : « Bâtiment A - 2ème étage - bureau 132 »,
    /// en omettant les parties non renseignées.
    /// </summary>
    public string LocalisationPrecise()
    {
        var parties = new List<string>();

        if (!string.IsNullOrWhiteSpace(Batiment))
        {
            parties.Add($"Bâtiment {Batiment.Trim()}");
        }

        if (EtageLisible(Etage) is { } etage)
        {
            parties.Add(etage);
        }

        if (!string.IsNullOrWhiteSpace(Bureau))
        {
            parties.Add($"bureau {Bureau.Trim()}");
        }

        return string.Join(" - ", parties);
    }

    /// <summary>
    /// L'étage tel qu'il se lit : « RDC » et « RDJ » se suffisent à eux-mêmes, contrairement à «
    /// 1er » ou « 2ème », auxquels on ajoute « étage ».
    /// </summary>
    public static string? EtageLisible(string? etage)
    {
        if (string.IsNullOrWhiteSpace(etage))
        {
            return null;
        }

        var valeur = etage.Trim();

        return valeur.Length <= 3 && valeur.All(char.IsLetter) ? valeur : $"{valeur} étage";
    }

    /// <summary>Type au format « MAT03 - Remplacement de matériel ».</summary>
    public string TypeComplet()
    {
        var code = TypeCode?.Trim();
        var libelle = TypeLibelle?.Trim();

        if (string.IsNullOrEmpty(code))
        {
            return libelle ?? string.Empty;
        }

        return string.IsNullOrEmpty(libelle) ? code : $"{code} - {libelle}";
    }
}
