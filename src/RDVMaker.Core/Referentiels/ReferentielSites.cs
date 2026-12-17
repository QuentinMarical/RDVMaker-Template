using System.Text.Json;
using System.Text.Json.Serialization;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.Core.Referentiels;

/// <summary>
/// Ce qu'un enregistrement remplacerait dans un site déjà connu.
/// </summary>
/// <param name="Champ">Libellé du champ, tel qu'il s'affiche dans le formulaire.</param>
/// <param name="Ancien">Valeur actuellement mémorisée.</param>
/// <param name="Nouveau">Valeur qui la remplacerait.</param>
public readonly record struct DivergenceSite(string Champ, string Ancien, string Nouveau)
{
    public override string ToString() => $"{Champ} « {Ancien} » → « {Nouveau} »";
}

/// <summary>Site enregistré, mémorisé avec son adresse pour éviter de la ressaisir.</summary>
public sealed class SiteConnu
{
    public string Nom { get; set; } = string.Empty;

    public string? Adresse { get; set; }

    public string? Batiment { get; set; }

    public string? Etage { get; set; }

    public string? Bureau { get; set; }

    /// <summary>
    /// Les autres noms sous lesquels les fiches désignent ce site : le chemin de localisation de
    /// l'instance, le nom court d'une autre instance...
    /// </summary>
    public List<string>? Alias { get; set; }

    public DateTime DerniereUtilisation { get; set; } = DateTime.Now;
}

/// <summary>
/// Liste personnelle de sites, alimentée <b>sur action explicite</b> de l'utilisateur (bouton «
/// Enregistrer le site »).
/// </summary>
public sealed class ReferentielSites
{
    private static readonly JsonSerializerOptions OptionsJson = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public List<SiteConnu> Sites { get; set; } = new();

    [JsonIgnore]
    public string? CheminFichier { get; private set; }

    public static ReferentielSites Charger() => Charger(CheminsApplication.FichierSites);

    public static ReferentielSites Charger(string chemin)
    {
        var referentiel = LireFichier(chemin) ?? new ReferentielSites();
        referentiel.CheminFichier = chemin;
        return referentiel;
    }

    /// <summary>Écrit le référentiel sur disque. Un échec ne doit jamais interrompre l'utilisateur.</summary>
    public bool Enregistrer()
    {
        CheminFichier ??= CheminsApplication.FichierSites;
        return Exporter(CheminFichier);
    }

    public bool Exporter(string chemin)
    {
        try
        {
            EcritureAtomique.Ecrire(chemin, JsonSerializer.Serialize(this, OptionsJson));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ChargeurRessource.Avertir($"La liste des sites n'a pas pu être écrite dans « {chemin} » ({ex.Message}).");
            return false;
        }
    }

    /// <summary>Fusionne une liste exportée, par exemple préparée par une équipe pour ses techniciens.</summary>
    public bool Importer(string chemin)
    {
        var importe = LireFichier(chemin);
        if (importe is null)
        {
            return false;
        }

        foreach (var site in importe.Sites)
        {
            Memoriser(site);
        }

        return true;
    }

    public void Purger() => Sites.Clear();

    /// <summary>
    /// Enregistre le site de l'intervention en cours avec l'adresse saisie.
    /// Retourne <c>false</c> si aucun site n'est renseigné.
    /// </summary>
    public bool MemoriserDepuis(Intervention intervention)
    {
        ArgumentNullException.ThrowIfNull(intervention);

        if (string.IsNullOrWhiteSpace(intervention.Site))
        {
            return false;
        }

        Memoriser(new SiteConnu
        {
            Nom = intervention.Site.Trim(),
            Adresse = Normaliser(intervention.Adresse),
            Batiment = Normaliser(intervention.Batiment),
            Etage = Normaliser(intervention.Etage),
            Bureau = Normaliser(intervention.Bureau),
            DerniereUtilisation = DateTime.Now,
        });

        return true;
    }

    /// <summary>
    /// Enregistre l'adresse d'un site sans toucher à son bâtiment, son étage ni son bureau.
    /// </summary>
    public bool MemoriserAdresse(string? nom, string? adresse)
    {
        if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(adresse))
        {
            return false;
        }

        Memoriser(new SiteConnu
        {
            Nom = nom.Trim(),
            Adresse = adresse.Trim(),
            DerniereUtilisation = DateTime.Now,
        });

        return true;
    }

    /// <summary>Ce que l'enregistrement de cette intervention remplacerait dans un site déjà connu.</summary>
    public IReadOnlyList<DivergenceSite> Divergences(Intervention intervention)
    {
        ArgumentNullException.ThrowIfNull(intervention);

        var existant = Trouver(intervention.Site);
        if (existant is null)
        {
            return Array.Empty<DivergenceSite>();
        }

        var divergences = new List<DivergenceSite>();

        Comparer("Adresse", existant.Adresse, intervention.Adresse);
        Comparer("Bâtiment", existant.Batiment, intervention.Batiment);
        Comparer("Étage", existant.Etage, intervention.Etage);
        Comparer("Bureau", existant.Bureau, intervention.Bureau);

        return divergences;

        void Comparer(string champ, string? ancien, string? nouveau)
        {
            var apres = Normaliser(nouveau);

            if (apres is null || string.IsNullOrWhiteSpace(ancien))
            {
                return;
            }

            if (!string.Equals(ancien.Trim(), apres, StringComparison.OrdinalIgnoreCase))
            {
                divergences.Add(new DivergenceSite(champ, ancien.Trim(), apres));
            }
        }
    }

    /// <summary>Un champ de lieu peut-il recevoir la valeur du site que l'on vient de retenir ?</summary>
    /// <param name="actuelle">Ce que le champ contient à l'instant.</param>
    /// <param name="deposee">
    /// Ce que la sélection de site précédente avait mis dans ce champ, ou <c>null</c> quand le
    /// contenu ne vient pas d'un site — formulaire réinitialisé, fiche rechargée.
    /// </param>
    public static bool ChampLibre(string? actuelle, string? deposee)
    {
        var presente = actuelle?.Trim() ?? string.Empty;

        if (presente.Length == 0)
        {
            return true;
        }

        return deposee is not null
               && string.Equals(presente, deposee.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Ajoute un site saisi à la main.</summary>
    public bool Ajouter(SiteConnu site)
    {
        ArgumentNullException.ThrowIfNull(site);

        Nettoyer(site);

        if (site.Nom.Length == 0 || Trouver(site.Nom) is not null || site.Alias?.Any(a => Trouver(a) is not null) == true)
        {
            return false;
        }

        site.DerniereUtilisation = DateTime.Now;
        Sites.Add(site);
        return true;
    }

    /// <summary>Remplace le contenu d'un site par sa version modifiée.</summary>
    public bool Modifier(string? nomActuel, SiteConnu modifie)
    {
        ArgumentNullException.ThrowIfNull(modifie);

        var site = Trouver(nomActuel);

        Nettoyer(modifie);

        if (site is null || modifie.Nom.Length == 0)
        {
            return false;
        }

        bool PrisParUnAutre(string nom) => Trouver(nom) is { } autre && !ReferenceEquals(autre, site);

        if (PrisParUnAutre(modifie.Nom) || modifie.Alias?.Any(PrisParUnAutre) == true)
        {
            return false;
        }

        site.Nom = modifie.Nom;
        site.Adresse = modifie.Adresse;
        site.Batiment = modifie.Batiment;
        site.Etage = modifie.Etage;
        site.Bureau = modifie.Bureau;
        site.Alias = modifie.Alias;
        return true;
    }

    private static void Nettoyer(SiteConnu site)
    {
        site.Nom = site.Nom?.Trim() ?? string.Empty;
        site.Adresse = Normaliser(site.Adresse);
        site.Batiment = Normaliser(site.Batiment);
        site.Etage = Normaliser(site.Etage);
        site.Bureau = Normaliser(site.Bureau);

        var alias = (site.Alias ?? [])
            .Select(a => a?.Trim() ?? string.Empty)
            .Where(a => a.Length > 0 && !string.Equals(a, site.Nom, StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        site.Alias = alias.Count > 0 ? alias : null;
    }

    /// <summary>Retire un site de la liste. Retourne <c>false</c> s'il n'y figurait pas.</summary>
    public bool Oublier(string? nom)
    {
        var site = Trouver(nom);
        return site is not null && Sites.Remove(site);
    }

    public SiteConnu? Trouver(string? nom)
    {
        if (string.IsNullOrWhiteSpace(nom))
        {
            return null;
        }

        var cherche = nom.Trim();

        return Sites.FirstOrDefault(s => string.Equals(s.Nom, cherche, StringComparison.OrdinalIgnoreCase))
               ?? Sites.FirstOrDefault(s => s.Alias?.Any(a => string.Equals(a, cherche, StringComparison.OrdinalIgnoreCase)) == true);
    }

    /// <summary>Rattache un nom de fiche à un site enregistré.</summary>
    public bool AjouterAlias(string? nomDuSite, string? alias)
    {
        var site = Trouver(nomDuSite);
        var terme = alias?.Trim();

        if (site is null || string.IsNullOrEmpty(terme))
        {
            return false;
        }

        if (Trouver(terme) is { } autre)
        {
            return ReferenceEquals(autre, site);
        }

        (site.Alias ??= new List<string>()).Add(terme);
        return true;
    }

    /// <summary>Crée un site vide désigné par un nom de fiche, ou rattache ce nom s'il existe déjà.</summary>
    public SiteConnu? CreerSite(string? nom, string? alias)
    {
        if (string.IsNullOrWhiteSpace(nom))
        {
            return null;
        }

        var site = Trouver(nom);

        if (site is null)
        {
            site = new SiteConnu { Nom = nom.Trim(), DerniereUtilisation = DateTime.Now };
            Sites.Add(site);
        }

        if (!string.IsNullOrWhiteSpace(alias) && !string.Equals(site.Nom, alias.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            AjouterAlias(site.Nom, alias);
        }

        return site;
    }

    /// <summary>Noms de sites, les plus récemment enregistrés en tête.</summary>
    public IReadOnlyList<string> Noms() =>
        Sites.OrderByDescending(s => s.DerniereUtilisation).Select(s => s.Nom).ToList();

    private void Memoriser(SiteConnu site)
    {
        if (string.IsNullOrWhiteSpace(site.Nom))
        {
            return;
        }

        var existant = Trouver(site.Nom);
        if (existant is null)
        {
            Sites.Add(site);
            return;
        }

        existant.Adresse = site.Adresse ?? existant.Adresse;
        existant.Batiment = site.Batiment ?? existant.Batiment;
        existant.Etage = site.Etage ?? existant.Etage;
        existant.Bureau = site.Bureau ?? existant.Bureau;

        foreach (var alias in site.Alias ?? [])
        {
            AjouterAlias(existant.Nom, alias);
        }

        existant.DerniereUtilisation = site.DerniereUtilisation;
    }

    private static string? Normaliser(string? valeur) =>
        string.IsNullOrWhiteSpace(valeur) ? null : valeur.Trim();

    private static ReferentielSites? LireFichier(string chemin)
    {
        if (!File.Exists(chemin))
        {
            return null;
        }

        try
        {
            var referentiel = JsonSerializer.Deserialize<ReferentielSites>(File.ReadAllText(chemin), OptionsJson);

            if (referentiel is not null)
            {
                referentiel.Sites ??= new List<SiteConnu>();
                referentiel.Sites.RemoveAll(s => s is null || string.IsNullOrWhiteSpace(s.Nom));

                foreach (var site in referentiel.Sites)
                {
                    site.Alias?.RemoveAll(string.IsNullOrWhiteSpace);
                }
            }

            return referentiel;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            ChargeurRessource.Avertir($"La liste des sites « {chemin} » n'a pas pu être lue ({ex.Message}).");
            return null;
        }
    }
}
