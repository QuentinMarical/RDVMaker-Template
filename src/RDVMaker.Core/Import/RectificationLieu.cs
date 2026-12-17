using System.Text.RegularExpressions;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Referentiels;

namespace RDVMaker.Core.Import;

/// <summary>Une question posée au technicien pendant la rectification du lieu.</summary>
/// <param name="Titre">Le titre de la fenêtre.</param>
/// <param name="Question">La question.</param>
/// <param name="Options">Les réponses possibles, une seule à choisir.</param>
/// <param name="Valider">Le libellé du bouton qui valide.</param>
/// <param name="CaseACocher">Le libellé d'une case à cocher, ou <c>null</c>.</param>
public sealed record QuestionLieu(string Titre, string Question, IReadOnlyList<string> Options, string Valider, string? CaseACocher = null);

/// <summary>La réponse du technicien.</summary>
/// <param name="Choix">Le rang de l'option retenue.</param>
/// <param name="CaseCochee">La case est-elle cochée ?</param>
public sealed record ReponseLieu(int Choix, bool CaseCochee);

/// <summary>
/// Rectifie le lieu d'une fiche importée : nomme le site, arbitre entre les adresses proposées et reprend bâtiment, étage et bureau de
/// la description.
/// </summary>
public sealed partial class RectificationLieu
{
    private readonly ReferentielSites _sites;
    private readonly Func<QuestionLieu, ReponseLieu?> _demander;

    /// <param name="sites">Les sites connus du poste.</param>
    /// <param name="demander">Pose une question au technicien ; <c>null</c> quand il l'abandonne.</param>
    public RectificationLieu(ReferentielSites sites, Func<QuestionLieu, ReponseLieu?> demander)
    {
        ArgumentNullException.ThrowIfNull(sites);
        ArgumentNullException.ThrowIfNull(demander);
        _sites = sites;
        _demander = demander;
    }

    /// <summary>Levé quand la liste des sites a changé.</summary>
    public event EventHandler? SitesModifies;

    /// <summary>Avant la fusion : remplace le chemin de localisation par un site connu, ou en crée un, et rectifie l'adresse.</summary>
    /// <param name="importee">L'intervention lue sur la fiche.</param>
    /// <param name="rapport">Le rapport d'import.</param>
    public void NommerLeSite(Intervention importee, RapportImport rapport)
    {
        var brut = importee.Site?.Trim();

        if (string.IsNullOrEmpty(brut))
        {
            if (NomDeSite.SiteCiteDansLeTexte(importee.DescriptionMission, _sites.Sites) is { } cite)
            {
                importee.Site = cite.Nom;
                rapport.Completer("Site", cite.Nom, "site enregistré cité dans la description");
            }

            return;
        }

        var existant = _sites.Trouver(brut);
        if (existant is not null)
        {
            if (!string.Equals(existant.Nom, brut, StringComparison.OrdinalIgnoreCase))
            {
                importee.Site = existant.Nom;
                rapport.Completer("Site", existant.Nom, $"site enregistré sous le nom « {brut} »");
            }

            return;
        }

        var propositions = PropositionsAdresse.Lister(importee.Adresse, importee.DescriptionMission);
        var connu = _sites.Sites.FirstOrDefault(s => propositions.Any(p => PropositionsAdresse.Equivalentes(p.Adresse, s.Adresse)));
        var decrite = propositions.FirstOrDefault(p => p.Detail is not null)?.Detail ?? null;
        var ville = decrite?.Ville ?? NomDeSite.VilleDuChemin(brut);
        connu ??= NomDeSite.SiteDeLaVille(ville, string.Join(" ", propositions.Select(p => p.Adresse)), _sites.Sites);

        var nomPropose = ville is null
            ? brut
            : NomDeSite.Proposer(
                  new AdresseDecrite(decrite?.Rue ?? RueDe(propositions.FirstOrDefault()?.Adresse), decrite?.CodePostal, ville),
                  _sites.Noms())
              ?? brut;

        var options = new List<string>();

        if (connu is not null)
        {
            options.Add($"Rattacher « {brut} » au site enregistré « {connu.Nom} »");
        }

        options.Add($"Créer le site « {nomPropose} »");

        if (_demander(new QuestionLieu("Site inconnu", $"La fiche désigne le site « {brut} », absent de vos sites.", options, "Appliquer")) is not { } reponse)
        {
            return;
        }

        var rattacher = connu is not null && reponse.Choix == 0;
        var nom = rattacher ? connu!.Nom : nomPropose;

        if (rattacher ? !_sites.AjouterAlias(nom, brut) : _sites.CreerSite(nom, brut) is null)
        {
            return;
        }

        var ecrit = _sites.Enregistrer();
        SitesModifies?.Invoke(this, EventArgs.Empty);
        importee.Site = nom;
        rapport.Completer(
            "Site",
            nom,
            (rattacher ? $"« {brut} » rattaché au site enregistré" : $"site créé pour « {brut} »") + (ecrit ? string.Empty : " (liste non écrite sur disque)"));
    }

    /// <summary>Après la fusion : fixe l'adresse d'intervention, puis le bâtiment, l'étage et le bureau décrits.</summary>
    /// <param name="fusionnee">L'intervention qui sera écrite dans le bon.</param>
    /// <param name="importee">L'intervention lue sur la fiche.</param>
    /// <param name="adresseSaisie">L'adresse que le bon portait avant l'import.</param>
    /// <param name="rapport">Le rapport d'import.</param>
    public void ArbitrerLAdresse(Intervention fusionnee, Intervention importee, string? adresseSaisie, RapportImport rapport)
    {
        var courante = adresseSaisie?.Trim() ?? string.Empty;
        var fiche = importee.Adresse?.Trim() ?? string.Empty;

        if (courante.Length == 0 || string.Equals(courante, fiche, StringComparison.OrdinalIgnoreCase))
        {
            Choisir(fusionnee, fiche, importee.DescriptionMission, rapport);
        }

        var (etage, batiment, bureau) = LieuDescription.LireLieu(importee.DescriptionMission);
        Reprendre("Bâtiment", batiment, fusionnee.Batiment, v => fusionnee.Batiment = v, rapport);
        Reprendre("Étage", etage, fusionnee.Etage, v => fusionnee.Etage = v, rapport);
        Reprendre("Bureau", bureau, fusionnee.Bureau, v => fusionnee.Bureau = v, rapport);
    }

    private void Choisir(Intervention fusionnee, string fiche, string? description, RapportImport rapport)
    {
        if (_sites.Trouver(fusionnee.Site) is { Adresse: { Length: > 0 } adresseDuSite } site)
        {
            fusionnee.Adresse = adresseDuSite.Trim();
            rapport.Completer("Adresse", fusionnee.Adresse, $"adresse enregistrée du site « {site.Nom} », prioritaire sur la fiche");
            return;
        }

        var propositions = PropositionsAdresse.Lister(fiche, description);

        if (propositions.Count == 0)
        {
            return;
        }

        var retenue = propositions[0];

        if (propositions.Count > 1)
        {
            var reponse = _demander(new QuestionLieu(
                "Adresse d'intervention",
                "La fiche porte plusieurs adresses. Laquelle est celle de l'intervention ?",
                [.. propositions.Select(p => $"{p.Adresse}  ({p.Source})")],
                "Retenir cette adresse",
                string.IsNullOrWhiteSpace(fusionnee.Site) ? null : $"L'enregistrer pour le site « {fusionnee.Site} »"));

            if (reponse is null || reponse.Choix < 0 || reponse.Choix >= propositions.Count)
            {
                return;
            }

            retenue = propositions[reponse.Choix];

            if (reponse.CaseCochee && _sites.MemoriserAdresse(fusionnee.Site, retenue.Adresse))
            {
                var ecrit = _sites.Enregistrer();
                SitesModifies?.Invoke(this, EventArgs.Empty);
                rapport.Completer("Site", fusionnee.Site!, ecrit ? "adresse enregistrée dans la liste des sites" : "adresse retenue pour cette session seulement");
            }
        }

        fusionnee.Adresse = retenue.Adresse;
        rapport.Completer("Adresse", retenue.Adresse, retenue.Source);
    }

    private static void Reprendre(string champ, string? decrit, string? actuel, Action<string> ecrire, RapportImport rapport)
    {
        if (decrit is not null && string.IsNullOrWhiteSpace(actuel))
        {
            ecrire(decrit);
            rapport.Completer(champ, decrit, "description de la fiche");
        }
    }

    private static string RueDe(string? adresse) => RueAvantCodePostal().Match(adresse ?? string.Empty).Groups[1].Value;

    [GeneratedRegex(@"^(.*?)\s*\b\d{5}\b")]
    private static partial Regex RueAvantCodePostal();
}
