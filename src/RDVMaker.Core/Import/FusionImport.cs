using RDVMaker.Core.Domaine;
using RDVMaker.Core.Referentiels;

namespace RDVMaker.Core.Import;

/// <summary>Ce qu'un champ est devenu à la fusion.</summary>
/// <param name="Champ">Nom lisible, tel qu'il s'affiche dans le formulaire.</param>
public readonly record struct ArbitrageChamp(string Champ, string? Actuelle, string? Importee)
{
    public override string ToString() =>
        $"{Champ} : « {Actuelle} » plutôt que « {Importee} »";
}

/// <summary>Résultat d'une fusion.</summary>
/// <param name="Fusionnee">L'intervention à écrire dans le formulaire.</param>
/// <param name="Conserves">Saisies du coordinateur que l'import contredisait.</param>
public sealed record ResultatFusion(Intervention Fusionnee, IReadOnlyList<ArbitrageChamp> Conserves);

/// <summary>Combine la saisie en cours et ce que l'import a relevé.</summary>
public static class FusionImport
{
    /// <summary>
    /// Fusionne, ou écrase franchement quand le formulaire n'a rien à perdre.
    /// </summary>
    /// <param name="formulaire">Ce que le coordinateur a sous les yeux.</param>
    /// <param name="importee">Ce que l'import a produit.</param>
    /// <param name="importPrecedent">
    /// Ce qu'un import antérieur avait déposé, ou <c>null</c> si le contenu ne vient pas d'un
    /// import — formulaire réinitialisé, fiche rechargée.
    /// </param>
    public static ResultatFusion Appliquer(
        Intervention formulaire,
        Intervention importee,
        Intervention? importPrecedent)
    {
        ArgumentNullException.ThrowIfNull(formulaire);
        ArgumentNullException.ThrowIfNull(importee);

        if (formulaire.EstVierge)
        {
            return new ResultatFusion(importee, Array.Empty<ArbitrageChamp>());
        }

        var conserves = new List<ArbitrageChamp>();

        Arbitrer("Ticket", () => formulaire.Ticket, () => importee.Ticket, v => formulaire.Ticket = v,
            importPrecedent?.Ticket);
        Arbitrer("Site", () => formulaire.Site, () => importee.Site, v => formulaire.Site = v,
            importPrecedent?.Site);
        Arbitrer("Adresse", () => formulaire.Adresse, () => importee.Adresse, v => formulaire.Adresse = v,
            importPrecedent?.Adresse);
        Arbitrer("Utilisateur", () => formulaire.Utilisateur.Identite, () => importee.Utilisateur.Identite,
            v => formulaire.Utilisateur.Identite = v, importPrecedent?.Utilisateur.Identite);
        Arbitrer("Téléphones", () => formulaire.Utilisateur.Telephones, () => importee.Utilisateur.Telephones,
            v => formulaire.Utilisateur.Telephones = v, importPrecedent?.Utilisateur.Telephones);
        Arbitrer("Contact", () => formulaire.Contact.Identite, () => importee.Contact.Identite,
            v => formulaire.Contact.Identite = v, importPrecedent?.Contact.Identite);
        Arbitrer("Téléphones du contact", () => formulaire.Contact.Telephones, () => importee.Contact.Telephones,
            v => formulaire.Contact.Telephones = v, importPrecedent?.Contact.Telephones);
        Arbitrer("Statut", () => formulaire.Statut, () => importee.Statut, v => formulaire.Statut = v,
            importPrecedent?.Statut);
        Arbitrer("Service du contact", () => formulaire.ServiceContact, () => importee.ServiceContact,
            v => formulaire.ServiceContact = v, importPrecedent?.ServiceContact);
        Arbitrer("Service", () => formulaire.Service, () => importee.Service, v => formulaire.Service = v,
            importPrecedent?.Service);
        Arbitrer("Information supplémentaire", () => formulaire.InfoSupplementaire,
            () => importee.InfoSupplementaire, v => formulaire.InfoSupplementaire = v,
            importPrecedent?.InfoSupplementaire);
        Arbitrer("Mission", () => formulaire.DescriptionMission, () => importee.DescriptionMission,
            v => formulaire.DescriptionMission = v, importPrecedent?.DescriptionMission);
        Arbitrer("Matériel à retirer", () => formulaire.MaterielARetirer, () => importee.MaterielARetirer,
            v => formulaire.MaterielARetirer = v, importPrecedent?.MaterielARetirer);
        Arbitrer("Matériel à installer", () => formulaire.MaterielAInstaller, () => importee.MaterielAInstaller,
            v => formulaire.MaterielAInstaller = v, importPrecedent?.MaterielAInstaller);
        Arbitrer("Niveau de traitement", () => formulaire.TypeCode, () => importee.TypeCode,
            v => formulaire.TypeCode = v, importPrecedent?.TypeCode);

        if (formulaire.TypeCode == importee.TypeCode)
        {
            formulaire.TypeLibelle = importee.TypeLibelle;
            formulaire.Duree = importee.Duree;
        }

        AppliquerCompteEtDate(formulaire, importee, importPrecedent, conserves);
        AjouterParticipants(formulaire, importee);

        return new ResultatFusion(formulaire, conserves);

        void Arbitrer(
            string nom,
            Func<string?> lire,
            Func<string?> importer,
            Action<string?> ecrire,
            string? deposee)
        {
            var nouvelle = importer();

            if (string.IsNullOrWhiteSpace(nouvelle))
            {
                return;
            }

            var actuelle = lire();

            if (ReferentielSites.ChampLibre(actuelle, deposee))
            {
                ecrire(nouvelle);
                return;
            }

            if (!string.Equals(actuelle?.Trim(), nouvelle.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                conserves.Add(new ArbitrageChamp(nom, actuelle, nouvelle));
            }
        }
    }

    /// <summary>
    /// Le compte et la date ne sont pas des champs de texte, et n'ont pas de valeur « vide » : la
    /// date d'un formulaire neuf vaut demain 9 h, ce qui n'est pas une saisie.
    /// </summary>
    private static void AppliquerCompteEtDate(
        Intervention formulaire,
        Intervention importee,
        Intervention? importPrecedent,
        List<ArbitrageChamp> conserves)
    {
        if (!string.IsNullOrWhiteSpace(importee.Compte))
        {
            formulaire.Compte = importee.Compte;
        }

        var neuve = new Intervention();
        var intacte = formulaire.DateDebut == neuve.DateDebut
                      || (importPrecedent is not null && formulaire.DateDebut == importPrecedent.DateDebut);

        if (formulaire.DateDebut == importee.DateDebut)
        {
            return;
        }

        if (intacte)
        {
            formulaire.DateDebut = importee.DateDebut;
            return;
        }

        conserves.Add(new ArbitrageChamp(
            "Date",
            Infrastructure.AnalyseurDateHeure.Formater(formulaire.DateDebut),
            Infrastructure.AnalyseurDateHeure.Formater(importee.DateDebut)));
    }

    /// <summary>
    /// Les participants s'ajoutent au lieu de remplacer : le coordinateur en met souvent un de son
    /// cru, et l'import n'a aucune raison de le chasser.
    /// </summary>
    private static void AjouterParticipants(Intervention formulaire, Intervention importee)
    {
        foreach (var adresse in importee.ParticipantsObligatoires)
        {
            if (!formulaire.ParticipantsObligatoires.Contains(adresse, StringComparer.OrdinalIgnoreCase))
            {
                formulaire.ParticipantsObligatoires.Add(adresse);
            }
        }
    }
}
