using RDVMaker.Core.Domaine;
using RDVMaker.Core.Referentiels;

namespace RDVMaker.Core.Import;

/// <summary>Ce qu'un import a produit.</summary>
/// <param name="Reconnu">Vrai quand un modèle s'est appliqué.</param>
/// <param name="Champs">Valeurs relevées, vides si rien n'a été reconnu.</param>
/// <param name="Intervention">L'intervention projetée, nulle si rien n'a été reconnu.</param>
/// <param name="Rapport">Ce qui a été rempli, ce qui a manqué, ce qui mérite un coup d'œil.</param>
/// <param name="Historique">Notes de l'historique de la fiche, proposées au choix du coordinateur.</param>
public sealed record ResultatImport(
    bool Reconnu,
    ChampsExtraits Champs,
    Intervention? Intervention,
    RapportImport Rapport,
    IReadOnlyList<CommentaireFiche>? Historique = null)
{
    /// <summary>Les notes proposées, jamais nulles.</summary>
    public IReadOnlyList<CommentaireFiche> Notes => Historique ?? Array.Empty<CommentaireFiche>();
}

/// <summary>Point d'entrée de l'import : une capture entre, des champs et un rapport sortent.</summary>
public sealed class ImportServiceNow
{
    private readonly DetecteurWorkflow _detecteur;
    private readonly MoteurExtraction _moteur = new();
    private readonly ProjecteurIntervention _projecteur;

    internal ImportServiceNow(CatalogueExtraction catalogue, CatalogueTypes types, CatalogueComptes comptes)
    {
        Catalogue = catalogue;
        Comptes = comptes;
        _detecteur = new DetecteurWorkflow(catalogue);
        _projecteur = new ProjecteurIntervention(types, comptes);
    }

    /// <summary>Les comptes et leurs préfixes de ticket.</summary>
    public CatalogueComptes Comptes { get; }

    /// <summary>Sélecteurs en vigueur. Le diagnostic en rend compte.</summary>
    public CatalogueExtraction Catalogue { get; }

    public static ImportServiceNow Charger() =>
        new(CatalogueExtraction.Charger(), CatalogueTypes.Charger(), CatalogueComptes.Charger());

    /// <summary>Version embarquée, sans lecture disque.</summary>
    public static ImportServiceNow ChargerEmbarque() =>
        new(CatalogueExtraction.ChargerEmbarque(), CatalogueTypes.ChargerEmbarque(), CatalogueComptes.ChargerEmbarque());

    /// <summary>
    /// Analyse une capture du presse-papiers.
    /// </summary>
    /// <param name="html">Le format HTML, en-tête compris. Nul quand la copie n'en portait pas.</param>
    /// <param name="texte">Le format texte, qui sert de repli.</param>
    public ResultatImport Analyser(string? html, string? texte)
    {
        var rapport = new RapportImport();
        var contenu = EnTeteCfHtml.Depouiller(html);
        var document = DocumentHtml.Analyser(contenu.Html);
        var lignes = TexteColle.Analyser(texte);

        if (contenu.EstVide && !lignes.EstExploitable)
        {
            rapport.Anomalie(
                "Le presse-papiers ne contient pas de fiche. Ouvrez la page ServiceNow, "
                + "cliquez dans le formulaire, puis faites Ctrl+A et Ctrl+C.");

            return new ResultatImport(false, new ChampsExtraits(), null, rapport);
        }

        var modele = _detecteur.Detecter(contenu, document, rapport);

        if (modele is null)
        {
            return new ResultatImport(false, new ChampsExtraits(), null, rapport);
        }

        var historique = LecteurHistorique.Lire(document);

        var texteHistorique = string.Join(
            "\n\n",
            historique.OrderByDescending(c => c.Date ?? DateTime.MinValue).Select(c => c.Texte));

        var champs = _moteur.Appliquer(modele, document, lignes, rapport, texteHistorique);

        var compte = Catalogue.Instance(EnTeteCfHtml.Hote(contenu.AdresseSource))?.Compte;
        var intervention = _projecteur.Projeter(champs, compte, rapport);

        if (intervention is not null
            && string.IsNullOrWhiteSpace(champs[ChampsImport.DateDebut])
            && LecteurRendezVous.Lire(document) is { } rendezVous)
        {
            intervention.DateDebut = rendezVous;
            rapport.Completer("DateDebut", rendezVous.ToString("dd/MM/yyyy HH:mm:ss"), "liste Rendez-vous de la fiche");
        }
        else if (intervention is not null && string.IsNullOrWhiteSpace(champs[ChampsImport.DateDebut]))
        {
            var listePresente = document.Racine.Descendants().Any(n =>
                n.Balise == "table" && (n.Id?.EndsWith("itil_appointment.task_table", StringComparison.Ordinal) ?? false));

            if (listePresente)
            {
                rapport.Signaler(
                    "La date du rendez-vous n'a pas été trouvée : la liste « Rendez-vous » est présente mais "
                    + "sans colonne « Date de rendez-vous planifiée » (à ajouter par la roue crantée de la liste) "
                    + "ou sans ligne.");
            }
        }

        if (intervention is not null && LecteurRendezVous.LirePropose(document) is { } propose)
        {
            rapport.Completer(
                "DateProposee",
                propose.ToString("dd/MM/yyyy HH:mm:ss"),
                "liste Rendez-vous de la fiche (proposition, non retenue comme date de l'intervention)");
        }

        if (historique.Count > 0)
        {
            rapport.Signaler($"Historique : {historique.Count} note(s) proposée(s) au choix.");
        }

        return new ResultatImport(true, champs, intervention, rapport, historique);
    }
}
