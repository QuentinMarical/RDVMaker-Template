using RDVMaker.Core.Domaine;
using RDVMaker.Core.Infrastructure;
using RDVMaker.Core.Referentiels;
using RDVMaker.Core.Validation;

namespace RDVMaker.Core.Import;

/// <summary>Verse les valeurs relevées dans une intervention.</summary>
public sealed class ProjecteurIntervention
{
    /// <summary>Séparateur d'identité de ServiceNow.</summary>
    private const string SeparateurServiceNow = "|";

    private readonly CatalogueTypes _types;
    private readonly CatalogueComptes _comptes;

    public ProjecteurIntervention(CatalogueTypes types, CatalogueComptes comptes)
    {
        _types = types;
        _comptes = comptes;
    }

    public Intervention Projeter(ChampsExtraits champs, string? compteInstance, RapportImport rapport)
    {
        ArgumentNullException.ThrowIfNull(champs);
        ArgumentNullException.ThrowIfNull(rapport);

        var intervention = new Intervention
        {
            Ticket = champs[ChampsImport.Ticket],
            Site = champs[ChampsImport.Site],
            Adresse = champs[ChampsImport.Adresse],
            Statut = champs[ChampsImport.Statut],
            Service = champs[ChampsImport.Service],
            ServiceContact = champs[ChampsImport.ServiceContact],
            InfoSupplementaire = champs[ChampsImport.InfoSupplementaire],
            DescriptionMission = champs[ChampsImport.DescriptionMission],
            MaterielARetirer = champs[ChampsImport.MaterielARetirer],
            MaterielAInstaller = champs[ChampsImport.MaterielAInstaller],
        };

        AppliquerCompte(intervention, compteInstance, rapport);
        AppliquerType(intervention, champs[ChampsImport.Uo], rapport);
        AppliquerDate(intervention, champs[ChampsImport.DateDebut], rapport);
        AppliquerPersonnes(intervention, champs, rapport);
        AppliquerCorrespondant(intervention, rapport);
        AppliquerCourriel(intervention, champs[ChampsImport.Courriel], rapport);

        SignalerLesInutilises(champs, rapport);

        return intervention;
    }

    /// <summary>Le préfixe du ticket a le dernier mot sur le compte annoncé par l'instance.</summary>
    private void AppliquerCompte(Intervention intervention, string? compteInstance, RapportImport rapport)
    {
        intervention.Compte = compteInstance;

        var deduit = _comptes.CompteDeduit(intervention.Ticket, compteInstance);

        if (deduit is null)
        {
            return;
        }

        intervention.Compte = deduit;

        if (!string.IsNullOrWhiteSpace(compteInstance))
        {
            rapport.Anomalie(
                $"Le ticket « {intervention.Ticket} » désigne {deduit}, alors que la capture vient "
                + $"d'une instance {compteInstance}. Le ticket a été suivi.");
        }
    }

    /// <summary>
    /// Le niveau de traitement passe par le catalogue, qui a le dernier mot sur le libellé et la
    /// durée.
    /// </summary>
    private void AppliquerType(Intervention intervention, string? uo, RapportImport rapport)
    {
        if (string.IsNullOrWhiteSpace(uo))
        {
            return;
        }

        var type = _types.Resoudre(intervention.Compte, null, uo);

        if (type is null)
        {
            return;
        }

        intervention.TypeCode = type.Code;
        intervention.TypeLibelle = string.IsNullOrWhiteSpace(type.Libelle) ? null : type.Libelle;
        intervention.Duree = TimeSpan.FromMinutes(type.DureeMinutes);

        if (_types.Trouver(intervention.Compte, type.Code) is null)
        {
            rapport.Anomalie(
                $"Le niveau de traitement « {type.Code} » ne figure pas au catalogue "
                + $"{intervention.Compte} : sa durée est celle par défaut.");
        }
    }

    /// <summary>Une date illisible laisse celle du formulaire — demain 9 h — et se signale.</summary>
    private static void AppliquerDate(Intervention intervention, string? date, RapportImport rapport)
    {
        if (string.IsNullOrWhiteSpace(date))
        {
            return;
        }

        if (AnalyseurDateHeure.TryAnalyser(date, out var debut))
        {
            intervention.DateDebut = debut;
            return;
        }

        rapport.Anomalie(
            $"La date « {date} » n'a pas été comprise : celle du formulaire est conservée.");
    }

    /// <summary>Répartit identités et téléphones entre l'utilisateur du poste et le contact.</summary>
    private static void AppliquerPersonnes(
        Intervention intervention,
        ChampsExtraits champs,
        RapportImport rapport)
    {
        var utilisateur = Identite(champs[ChampsImport.Utilisateur]);
        var contact = Identite(champs[ChampsImport.Contact]);

        intervention.Utilisateur.Identite = utilisateur;

        var memePersonne = MemePersonne(utilisateur, contact);
        intervention.Contact.Identite = memePersonne ? null : contact;

        var telUtilisateur = ListeTelephones.Normaliser(champs[ChampsImport.TelephonesUtilisateur]);
        var telephones = ListeTelephones.Normaliser(champs[ChampsImport.Telephones]);

        if (telUtilisateur.Length > 0)
        {
            intervention.Utilisateur.Telephones = memePersonne || contact is null
                ? ListeTelephones.Normaliser($"{telUtilisateur} / {telephones}")
                : telUtilisateur;
        }

        if (telephones.Length == 0)
        {
            return;
        }

        if (memePersonne || contact is null)
        {
            if (telUtilisateur.Length == 0)
            {
                intervention.Utilisateur.Telephones = telephones;
            }

            return;
        }

        intervention.Contact.Telephones = telephones;

        if (telUtilisateur.Length > 0)
        {
            return;
        }

        rapport.Anomalie(
            $"Le téléphone « {telephones} » est celui du contact {contact}, "
            + $"et non de l'utilisateur {utilisateur} : la fiche n'en donne pas d'autre.");
    }

    /// <summary>Deux identités désignent-elles la même personne ?</summary>
    private static bool MemePersonne(string? premiere, string? seconde)
    {
        if (premiere is null || seconde is null)
        {
            return false;
        }

        return NormalisationTexte.FormeDeComparaison(premiere)
            == NormalisationTexte.FormeDeComparaison(seconde);
    }

    /// <summary>
    /// Ramène le séparateur de ServiceNow à celui des fiches, et écarte les comptes de service.
    /// </summary>
    private static string? Identite(string? valeur)
    {
        if (string.IsNullOrWhiteSpace(valeur))
        {
            return null;
        }

        if (EstCompteDeService(valeur))
        {
            return null;
        }

        return valeur.Contains(SeparateurServiceNow, StringComparison.Ordinal)
            ? valeur.Replace(SeparateurServiceNow, "-", StringComparison.Ordinal).Trim()
            : valeur.Trim();
    }

    /// <summary>
    /// Un compte de service se reconnaît à son identifiant : un agent porte un matricule court et
    /// sans blanc soulignement — « AB1234 », « C56789 » —, une automatisation un nom de service — «
    /// sys_request_dotation », « genesys.user ».
    /// </summary>
    private static bool EstCompteDeService(string identite)
    {
        var separateur = identite.LastIndexOfAny(['|', '-']);

        if (separateur < 0 || separateur == identite.Length - 1)
        {
            return false;
        }

        var identifiant = identite[(separateur + 1)..].Trim();

        return identifiant.Contains('_', StringComparison.Ordinal)
               || identifiant.Contains('.', StringComparison.Ordinal);
    }

    /// <summary>
    /// Le correspondant que la description désigne remplace un contact vide : la fiche est ouverte
    /// par un agent du support, et la personne à joindre sur le site visé n'est ni lui ni le
    /// bénéficiaire.
    /// </summary>
    private static void AppliquerCorrespondant(Intervention intervention, RapportImport rapport)
    {
        if (!string.IsNullOrWhiteSpace(intervention.Contact.Identite)
            || (LieuDescription.LireCorrespondant(intervention.DescriptionMission)
                ?? LieuDescription.LireContactSurSite(intervention.DescriptionMission)) is not { } correspondant)
        {
            return;
        }

        if (MemePersonne(Identite(correspondant.Nom), intervention.Utilisateur.Identite))
        {
            if (!string.IsNullOrWhiteSpace(correspondant.Telephone))
            {
                intervention.Utilisateur.Telephones =
                    ListeTelephones.Recomposer(intervention.Utilisateur.Telephones, correspondant.Telephone);
            }

            return;
        }

        intervention.Contact.Identite = correspondant.Nom;

        if (!string.IsNullOrWhiteSpace(correspondant.Telephone))
        {
            intervention.Contact.Telephones = ListeTelephones.Normaliser(correspondant.Telephone);
        }

        if (!string.IsNullOrWhiteSpace(correspondant.Courriel)
            && AdresseCourriel.EstValide(correspondant.Courriel))
        {
            intervention.ParticipantsObligatoires.Add(correspondant.Courriel);
        }

        rapport.Completer("Contact", correspondant.Nom, "« Correspondant sur site » de la description");
    }

    private static void AppliquerCourriel(Intervention intervention, string? courriel, RapportImport rapport)
    {
        if (string.IsNullOrWhiteSpace(courriel))
        {
            return;
        }

        foreach (var adresse in AdresseCourriel.Decouper(courriel))
        {
            if (AdresseCourriel.EstValide(adresse))
            {
                intervention.ParticipantsObligatoires.Add(adresse);
            }
            else
            {
                rapport.Anomalie(
                    $"L'adresse « {adresse} » n'est pas valide : elle n'a pas été ajoutée "
                    + "aux participants.");
            }
        }
    }

    /// <summary>Ce qui a été relevé sans avoir où aller.</summary>
    private static void SignalerLesInutilises(ChampsExtraits champs, RapportImport rapport)
    {
        foreach (var cible in new[] { ChampsImport.Technicien, ChampsImport.ElementDemande })
        {
            if (champs[cible] is { } valeur)
            {
                rapport.Ignorer($"{cible} : « {valeur} » — relevé, sans champ correspondant.");
            }
        }
    }
}
