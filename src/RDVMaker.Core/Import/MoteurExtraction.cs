namespace RDVMaker.Core.Import;

/// <summary>Applique un modèle à une fiche capturée.</summary>
public sealed class MoteurExtraction
{
    /// <summary>Préfixes des conteneurs de variables d'un article de catalogue.</summary>
    private static readonly string[] PrefixesBlocVariable = ["variable_ni.VE", "element.ni.VE"];

    /// <summary>
    /// Cible de travail qui porte le texte des notes de l'historique, la plus récente d'abord.
    /// </summary>
    public const string CibleHistorique = "_historique";

    public ChampsExtraits Appliquer(
        ModeleExtraction modele,
        DocumentHtml document,
        TexteColle texte,
        RapportImport rapport,
        string? historique = null)
    {
        var champs = new ChampsExtraits();

        champs.Poser(CibleHistorique, historique);

        AppliquerChamps(modele, document, champs, rapport);
        AppliquerVariables(modele, document, champs, rapport);

        AppliquerCompositions(modele, champs, rapport);
        AppliquerReplis(modele, texte, champs, rapport);
        AppliquerCompositions(modele, champs, rapport);

        SignalerCompositions(modele, champs, rapport);
        SignalerManques(modele, champs, rapport);

        return champs;
    }

    private static void AppliquerCompositions(
        ModeleExtraction modele,
        ChampsExtraits champs,
        RapportImport rapport)
    {
        foreach (var consigne in modele.Composition)
        {
            PostTraitements.Appliquer(champs, consigne, rapport);
        }
    }

    private static void AppliquerChamps(
        ModeleExtraction modele,
        DocumentHtml document,
        ChampsExtraits champs,
        RapportImport rapport)
    {
        var lus = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var regle in modele.Champs)
        {
            lus.Add(regle.Champ?.Trim() ?? string.Empty);

            if (string.IsNullOrWhiteSpace(regle.Cible) || string.IsNullOrWhiteSpace(regle.Champ))
            {
                continue;
            }

            var (valeur, identifiant) = SelecteursServiceNow.Resoudre(document, regle.Champ);
            champs.Poser(regle.Cible, valeur);

            foreach (var consigne in regle.PostTraitements)
            {
                PostTraitements.Appliquer(champs, Cibler(consigne, regle.Cible), rapport);
            }

            if (champs[regle.Cible] is { } retenue)
            {
                Consigner(rapport, regle.Cible, retenue, OrigineValeur.ChampTechnique, identifiant ?? regle.Champ);
            }
        }

        SignalerLesChampsDelaisses(document, lus, rapport);
    }

    /// <summary>Énumère les champs de formulaire renseignés qu'aucune règle ne lit.</summary>
    private static void SignalerLesChampsDelaisses(
        DocumentHtml document,
        HashSet<string> lus,
        RapportImport rapport)
    {
        const string prefixe = "label.";

        foreach (var etiquette in document.BlocsParPrefixe(prefixe).OrderBy(n => n.Id, StringComparer.Ordinal))
        {
            var champ = etiquette.Id![prefixe.Length..];

            if (lus.Contains(champ) || champ.Length == 0)
            {
                continue;
            }

            var (valeur, _) = SelecteursServiceNow.Resoudre(document, champ);

            if (valeur is not null && MeriteMention(etiquette.Texte, valeur))
            {
                rapport.NonExploite($"{champ} — {etiquette.Texte}", valeur);
            }
        }
    }

    /// <summary>Relève les variables de l'article de catalogue.</summary>
    private static void AppliquerVariables(
        ModeleExtraction modele,
        DocumentHtml document,
        ChampsExtraits champs,
        RapportImport rapport)
    {
        var parLibelle = new Dictionary<string, (string Libelle, string Valeur)>(StringComparer.Ordinal);

        foreach (var bloc in PrefixesBlocVariable.SelectMany(document.BlocsParPrefixe))
        {
            var (libelle, valeur) = DocumentHtml.LibelleEtValeur(bloc);

            if (libelle is null || valeur is null)
            {
                continue;
            }

            parLibelle.TryAdd(NormalisationTexte.FormeDeComparaison(libelle), (libelle, valeur));
        }

        var lues = new HashSet<string>(StringComparer.Ordinal);

        foreach (var regle in modele.Variables)
        {
            if (string.IsNullOrWhiteSpace(regle.Cible) || string.IsNullOrWhiteSpace(regle.Libelle))
            {
                continue;
            }

            var cle = NormalisationTexte.FormeDeComparaison(regle.Libelle);
            lues.Add(cle);
            champs.Poser(regle.Cible, parLibelle.TryGetValue(cle, out var trouvee) ? trouvee.Valeur : null);

            foreach (var consigne in regle.PostTraitements)
            {
                PostTraitements.Appliquer(champs, Cibler(consigne, regle.Cible), rapport);
            }

            if (champs[regle.Cible] is { } retenue)
            {
                Consigner(rapport, regle.Cible, retenue, OrigineValeur.VariableParLibelle, regle.Libelle);
            }
        }

        SignalerLesVariablesDelaissees(parLibelle, lues, rapport);
    }

    /// <summary>Ce champ mérite-t-il de figurer au relevé de mise au point ?</summary>
    private static bool MeriteMention(string libelle, string valeur)
    {
        if (string.IsNullOrWhiteSpace(libelle))
        {
            return false;
        }

        return !valeur.Equals("true", StringComparison.OrdinalIgnoreCase)
               && !valeur.Equals("false", StringComparison.OrdinalIgnoreCase);
    }

    private static void SignalerLesVariablesDelaissees(
        Dictionary<string, (string Libelle, string Valeur)> parLibelle,
        HashSet<string> lues,
        RapportImport rapport)
    {
        foreach (var (cle, trouvee) in parLibelle.OrderBy(paire => paire.Key, StringComparer.Ordinal))
        {
            if (!lues.Contains(cle) && MeriteMention(trouvee.Libelle, trouvee.Valeur))
            {
                rapport.NonExploite(trouvee.Libelle, trouvee.Valeur);
            }
        }
    }

    /// <summary>Dernier recours, pour les seules cibles restées vides.</summary>
    private static void AppliquerReplis(
        ModeleExtraction modele,
        TexteColle texte,
        ChampsExtraits champs,
        RapportImport rapport)
    {
        foreach (var regle in modele.ReplisTexte)
        {
            if (string.IsNullOrWhiteSpace(regle.Cible) || champs.Renseigne(regle.Cible))
            {
                continue;
            }

            var valeur = texte.Valeur(
                regle.Libelle,
                regle.Decalage,
                regle.Occurrence < 1 ? 1 : regle.Occurrence,
                regle.SauterLignesVides,
                out var approche);

            champs.Poser(regle.Cible, valeur);

            foreach (var consigne in regle.PostTraitements)
            {
                PostTraitements.Appliquer(champs, Cibler(consigne, regle.Cible), rapport);
            }

            if (champs[regle.Cible] is not { } retenue)
            {
                continue;
            }

            Consigner(rapport, regle.Cible, retenue, OrigineValeur.RepliTexte, regle.Libelle);

            if (approche)
            {
                rapport.Anomalie(
                    $"« {regle.Libelle} » n'a été retrouvé qu'à la casse et aux accents près : "
                    + "le libellé a changé dans ServiceNow.");
            }
        }
    }

    /// <summary>Consigne ce que les recombinaisons ont produit et que personne n'a encore annoncé.</summary>
    private static void SignalerCompositions(
        ModeleExtraction modele,
        ChampsExtraits champs,
        RapportImport rapport)
    {
        var dejaDites = rapport.Remplis.Select(champ => champ.Cible).ToHashSet(StringComparer.Ordinal);

        foreach (var consigne in modele.Composition)
        {
            var cible = consigne.Cible;

            if (string.IsNullOrWhiteSpace(cible)
                || ChampsImport.EstVariableDeTravail(cible)
                || !dejaDites.Add(cible))
            {
                continue;
            }

            if (champs[cible] is { } valeur)
            {
                rapport.Remplir(cible, valeur, OrigineValeur.Composition, consigne.Operation);
            }
        }
    }

    /// <summary>
    /// Énumère ce qu'aucun niveau n'a su remplir. Le silence sur un champ manquant est la seule
    /// façon dont un import à sélecteurs peut nuire.
    /// </summary>
    private static void SignalerManques(
        ModeleExtraction modele,
        ChampsExtraits champs,
        RapportImport rapport)
    {
        var attendues = modele.Champs.Select(regle => regle.Cible)
            .Concat(modele.Variables.Select(regle => regle.Cible))
            .Concat(modele.ReplisTexte.Select(regle => regle.Cible))
            .Concat(modele.Composition.Select(consigne => consigne.Cible ?? string.Empty))
            .Where(cible => !string.IsNullOrWhiteSpace(cible) && !ChampsImport.EstVariableDeTravail(cible))
            .Distinct(StringComparer.Ordinal);

        foreach (var cible in attendues.Where(cible => !champs.Renseigne(cible)))
        {
            rapport.Introuvable(cible);
        }
    }

    private static void Consigner(
        RapportImport rapport,
        string cible,
        string valeur,
        OrigineValeur origine,
        string detail)
    {
        if (ChampsImport.EstVariableDeTravail(cible))
        {
            return;
        }

        rapport.Remplir(cible, valeur, origine, detail);
    }

    /// <summary>Rattache une consigne à la cible de sa règle quand elle n'en nomme pas.</summary>
    private static PostTraitement Cibler(PostTraitement consigne, string cibleParDefaut)
    {
        if (!string.IsNullOrWhiteSpace(consigne.Cible))
        {
            return consigne;
        }

        return new PostTraitement
        {
            Operation = consigne.Operation,
            Sources = consigne.Sources,
            Arguments = consigne.Arguments,
            Cible = cibleParDefaut,
            Defaut = consigne.Defaut,
        };
    }
}
