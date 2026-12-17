namespace RDVMaker.Core.Referentiels;

/// <summary>Les listes du poste, chargées une fois et partagées par toutes les fenêtres d'un même processus.</summary>
/// <param name="Sites">Les sites connus.</param>
/// <param name="Alias">Les alias de service.</param>
/// <param name="Techniciens">Les techniciens.</param>
public sealed record ReferentielsPartages(ReferentielSites Sites, AliasServices Alias, ReferentielTechniciens Techniciens)
{
    /// <summary>Charge les trois listes depuis leurs fichiers.</summary>
    public static ReferentielsPartages Charger() =>
        new(ReferentielSites.Charger(), AliasServices.Charger(), ReferentielTechniciens.Charger());
}
