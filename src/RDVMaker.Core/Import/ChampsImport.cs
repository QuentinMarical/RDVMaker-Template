namespace RDVMaker.Core.Import;

/// <summary>Cibles qu'une règle d'extraction peut alimenter.</summary>
public static class ChampsImport
{
    public const string Ticket = "Ticket";
    public const string Uo = "Uo";
    public const string DateDebut = "DateDebut";
    public const string Site = "Site";
    public const string Adresse = "Adresse";
    public const string Utilisateur = "Utilisateur";
    public const string Contact = "Contact";
    public const string Telephones = "Telephones";

    /// <summary>
    /// Les numéros que la fiche attribue elle-même au bénéficiaire (« Téléphone mobile »), par opposition à
    /// <see cref="Telephones"/> dont le propriétaire se déduit des identités.
    /// </summary>
    public const string TelephonesUtilisateur = "TelephonesUtilisateur";
    public const string Courriel = "Courriel";
    public const string Statut = "Statut";
    public const string Service = "Service";
    public const string ServiceContact = "ServiceContact";
    public const string InfoSupplementaire = "InfoSupplementaire";
    public const string DescriptionMission = "DescriptionMission";
    public const string MaterielARetirer = "MaterielARetirer";
    public const string MaterielAInstaller = "MaterielAInstaller";

    /// <summary>Relevés mais sans champ correspondant dans l'intervention.</summary>
    public const string Technicien = "Technicien";

    public const string ElementDemande = "ElementDemande";

    public static readonly IReadOnlySet<string> Toutes = new HashSet<string>(StringComparer.Ordinal)
    {
        Ticket, Uo, DateDebut, Site, Adresse,
        Utilisateur, Contact, Telephones, TelephonesUtilisateur, Courriel,
        Statut, Service, ServiceContact, InfoSupplementaire, DescriptionMission,
        MaterielARetirer, MaterielAInstaller,
        Technicien, ElementDemande,
    };

    /// <summary>
    /// Une cible préfixée par un blanc soulignement est une variable de travail : qui
    /// n'existe que le temps d'être recombinée.
    /// </summary>
    public static bool EstVariableDeTravail(string? cible) =>
        cible is not null && cible.StartsWith('_');
}
