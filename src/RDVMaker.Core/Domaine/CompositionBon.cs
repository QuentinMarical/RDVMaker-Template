using RDVMaker.Core.Parametres;

namespace RDVMaker.Core.Domaine;

/// <summary>Complète une intervention lue dans un bon avec ce que le bon n'affiche pas : la fiche importée, le contact et le coordinateur.</summary>
public static class CompositionBon
{
    /// <summary>Reprend de l'intervention de départ les champs que le bon ne montre pas.</summary>
    /// <param name="lue">L'intervention lue dans les champs du bon.</param>
    /// <param name="depart">L'intervention écrite dans le bon, importée ou rouverte.</param>
    public static void ReprendreLeNonAffiche(Intervention lue, Intervention depart)
    {
        lue.Statut = depart.Statut;
        lue.Commentaires = [.. depart.Commentaires];
    }

    /// <summary>Porte le contact : l'utilisateur lui-même, ou la personne saisie.</summary>
    /// <param name="intervention">L'intervention dont l'utilisateur et le service sont déjà lus.</param>
    /// <param name="identique"><c>true</c> quand le contact est l'utilisateur.</param>
    /// <param name="identite">Le contact saisi.</param>
    /// <param name="telephones">Les téléphones du contact saisi.</param>
    /// <param name="serviceDepart">Le service du contact de l'intervention de départ.</param>
    public static void PorterLeContact(Intervention intervention, bool identique, string? identite, string? telephones, string? serviceDepart)
    {
        intervention.Contact.Identite = identique ? intervention.Utilisateur.Identite : identite;
        intervention.Contact.Telephones = identique ? intervention.Utilisateur.Telephones : telephones;
        intervention.ServiceContact = identique ? intervention.Service : serviceDepart ?? intervention.Service;
    }

    /// <summary>Porte le coordinateur des réglages.</summary>
    /// <param name="intervention">L'intervention à compléter.</param>
    /// <param name="parametres">Les réglages du technicien.</param>
    /// <param name="cheminImage">Le chemin complet de la signature, résolu par l'application.</param>
    public static void PorterLeCoordinateur(Intervention intervention, ParametresUtilisateur parametres, string? cheminImage)
    {
        var (nom, prenom) = parametres.IdentiteCoordinateur;
        intervention.Coordinateur.Prenom = prenom.Length == 0 ? null : prenom;
        intervention.Coordinateur.Nom = Coordinateur.Composer(nom, prenom);
        intervention.Coordinateur.Telephone = parametres.CoordinateurTelephone;
        intervention.Coordinateur.Svi = parametres.CoordinateurSvi;
        intervention.Coordinateur.Email = parametres.CoordinateurEmail;
        intervention.Coordinateur.SiteWeb = parametres.CoordinateurSiteWeb;
        intervention.Coordinateur.CheminImage = cheminImage;
    }
}
