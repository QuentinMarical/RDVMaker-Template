namespace RDVMaker.Core.Import;

/// <summary>Reconnaît le type de fiche capturé.</summary>
public sealed class DetecteurWorkflow
{
    private readonly CatalogueExtraction _catalogue;

    public DetecteurWorkflow(CatalogueExtraction catalogue)
    {
        _catalogue = catalogue;
    }

    /// <summary>
    /// Modèle applicable, ou <c>null</c>. Le rapport reçoit dans tous les cas de quoi expliquer
    /// la décision — un échec muet serait le pire des comportements.
    /// </summary>
    public ModeleExtraction? Detecter(
        ContenuCfHtml contenu,
        DocumentHtml document,
        RapportImport rapport)
    {
        var hote = EnTeteCfHtml.Hote(contenu.AdresseSource);
        rapport.Instance = hote;

        var instance = _catalogue.Instance(hote);

        if (instance is null)
        {
            rapport.Anomalie(hote is null
                ? "La capture ne dit pas de quelle page elle vient : le presse-papiers ne "
                  + "contenait pas de format HTML."
                : $"L'instance « {hote} » n'est pas dans le catalogue d'extraction.");

            return null;
        }

        foreach (var modele in instance.Modeles)
        {
            var ticket = LireTicket(modele, document);

            if (ticket is null)
            {
                continue;
            }

            if (!PrefixeAccepte(modele, ticket))
            {
                rapport.Ignorer(
                    $"Le modèle « {modele.Libelle} » lit le ticket « {ticket} », "
                    + "dont le préfixe ne lui correspond pas.");
                continue;
            }

            rapport.Modele = string.IsNullOrWhiteSpace(modele.Libelle) ? modele.Nom : modele.Libelle;
            return modele;
        }

        rapport.Anomalie(Diagnostic(hote, document));

        return null;
    }

    /// <summary>Explique l'échec au lieu de le constater.</summary>
    private static string Diagnostic(string? hote, DocumentHtml document)
    {
        if (document.EstVide)
        {
            return "La capture ne contient aucun champ identifié : elle porte sans doute la page "
                   + "de navigation et non la fiche elle-même.";
        }

        var champsDeFiche = document.Racine.Descendants()
            .Count(noeud => noeud.Id is { } id
                            && (id.Contains(".number", StringComparison.Ordinal)
                                || id.StartsWith("label.", StringComparison.Ordinal)));

        if (champsDeFiche == 0)
        {
            return $"La capture porte {document.NombreIdentifiants} éléments, mais aucun champ de "
                   + "formulaire : c'est une liste, un tableau de bord ou la page de navigation, "
                   + "et non une fiche.";
        }

        return $"Aucun modèle de l'instance « {hote} » ne reconnaît cette fiche, qui porte "
               + $"pourtant {champsDeFiche} champs de formulaire. Son type n'est peut-être pas "
               + "encore décrit dans le catalogue d'extraction.";
    }

    /// <summary>Numéro de ticket tel que le modèle sait le lire.</summary>
    private static string? LireTicket(ModeleExtraction modele, DocumentHtml document)
    {
        var regle = modele.Champs.FirstOrDefault(regle =>
            string.Equals(regle.Cible, ChampsImport.Ticket, StringComparison.Ordinal));

        return regle is null ? null : SelecteursServiceNow.Resoudre(document, regle.Champ).Valeur;
    }

    private static bool PrefixeAccepte(ModeleExtraction modele, string ticket) =>
        modele.PrefixesTicket.Count == 0
        || modele.PrefixesTicket.Any(prefixe =>
            ticket.StartsWith(prefixe, StringComparison.OrdinalIgnoreCase));
}
