namespace RDVMaker.Core.Referentiels;

/// <summary>Valeurs proposées pour les listes déroulantes qui ne dépendent pas du compte.</summary>
public static class ListesSaisie
{
    /// <summary>Statuts sous lesquels un utilisateur de poste peut être rattaché.</summary>
    public static IReadOnlyList<string> Statuts { get; } =
    [
        "Salarié",
        "Intérimaire",
        "Prestataire",
        "Stagiaire / Alternant",
    ];
}
