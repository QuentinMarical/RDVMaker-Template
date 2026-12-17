using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using RDVMaker.Core.Import;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.Core.Referentiels;

/// <summary>Un technicien que le coordinateur peut inviter à une intervention.</summary>
public sealed class Technicien
{
    public string Nom { get; set; } = string.Empty;

    public string Prenom { get; set; } = string.Empty;

    /// <summary>Matricule ou identifiant interne, tel que la fiche ServiceNow l'écrit dans « Affecté à ».</summary>
    public string? Matricule { get; set; }

    /// <summary>Adresse professionnelle : elle reçoit les invitations.</summary>
    public string? Courriel { get; set; }

    /// <summary>Les adresses à inviter pour ce technicien : une seule, ou aucune quand elle n'est pas saisie.</summary>
    public IReadOnlyList<string> Courriels() =>
        string.IsNullOrWhiteSpace(Courriel) ? [] : [Courriel.Trim()];

    /// <summary>Ce qu'il manque pour inviter ce technicien.</summary>
    public IReadOnlyList<string> CourrielsManquants() =>
        string.IsNullOrWhiteSpace(Courriel) ? ["adresse professionnelle"] : [];

    /// <summary>Une copie indépendante, à éditer sans toucher à celui de la liste tant qu'on n'a pas validé.</summary>
    public Technicien Copie() => (Technicien)MemberwiseClone();

    /// <summary>Complète ce technicien avec l'agent lu dans « Affecté à ».</summary>
    public Technicien Completer(AffectationLue lue)
    {
        ArgumentNullException.ThrowIfNull(lue);

        if (string.IsNullOrWhiteSpace(Nom))
        {
            Nom = lue.NomNormalise;
        }

        if (string.IsNullOrWhiteSpace(Prenom))
        {
            Prenom = lue.PrenomNormalise;
        }

        if (string.IsNullOrWhiteSpace(Matricule) && !string.IsNullOrWhiteSpace(lue.Matricule))
        {
            Matricule = lue.Matricule.Trim();
        }

        if (string.IsNullOrWhiteSpace(Courriel) && !string.IsNullOrWhiteSpace(lue.Courriel))
        {
            Courriel = lue.Courriel.Trim();
        }

        return this;
    }

    [JsonIgnore]
    public string Affichage => $"{Nom} {Prenom}".Trim();

    /// <summary>Identité sans casse ni accent : deux saisies du même agent ne font pas deux techniciens.</summary>
    [JsonIgnore]
    public string Cle => NormalisationTexte.FormeDeComparaison($"{Nom} {Prenom}");
}

/// <summary>La liste des techniciens, écrite en JSON à côté de l'exécutable.</summary>
public sealed class ReferentielTechniciens
{
    private static readonly JsonSerializerOptions OptionsJson = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public List<Technicien> Techniciens { get; set; } = new();

    [JsonIgnore]
    public string? CheminFichier { get; private set; }

    public static ReferentielTechniciens Charger() => Charger(CheminsApplication.FichierTechniciens);

    public static ReferentielTechniciens Charger(string chemin)
    {
        var referentiel = Lire(chemin) ?? new ReferentielTechniciens();
        referentiel.CheminFichier = chemin;
        return referentiel;
    }

    /// <summary>Écrit la liste. Un échec ne doit jamais interrompre le coordinateur : il est signalé.</summary>
    public bool Enregistrer()
    {
        CheminFichier ??= CheminsApplication.FichierTechniciens;

        return Exporter(CheminFichier);
    }

    /// <summary>Écrit la liste dans un fichier à partager, par exemple pour les techniciens d'une même équipe.</summary>
    public bool Exporter(string chemin)
    {
        try
        {
            EcritureAtomique.Ecrire(chemin, JsonSerializer.Serialize(this, OptionsJson));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ChargeurRessource.Avertir($"La liste des techniciens n'a pas pu être écrite dans « {chemin} » ({ex.Message}).");
            return false;
        }
    }

    /// <summary>Fusionne une liste exportée.</summary>
    public int Importer(string chemin)
    {
        var importe = Lire(chemin);

        if (importe is null)
        {
            return -1;
        }

        return importe.Techniciens.Count(Ajouter);
    }

    public Technicien? Trouver(string? affichage)
    {
        var cle = NormalisationTexte.FormeDeComparaison(affichage);
        return cle.Length == 0 ? null : Techniciens.FirstOrDefault(t => t.Cle == cle);
    }

    /// <summary>Le technicien dont le matricule figure dans le champ « Affecté à » de la tâche.</summary>
    public Technicien? TrouverParAffectation(string? affecte)
    {
        if (string.IsNullOrWhiteSpace(affecte))
        {
            return null;
        }

        string[] mots = affecte.Split([' ', '-', '|', '\t'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var candidats = Techniciens
            .Where(t => !string.IsNullOrWhiteSpace(t.Matricule)
                        && mots.Any(m => string.Equals(m, t.Matricule.Trim(), StringComparison.OrdinalIgnoreCase)))
            .Take(2)
            .ToList();

        return candidats.Count == 1 ? candidats[0] : null;
    }

    /// <summary>Ajoute un technicien. Retourne <c>false</c> sans nom, ou quand il figure déjà dans la liste.</summary>
    public bool Ajouter(Technicien technicien)
    {
        ArgumentNullException.ThrowIfNull(technicien);

        Nettoyer(technicien);

        if (technicien.Nom.Length == 0 || Trouver(technicien.Affichage) is not null)
        {
            return false;
        }

        Techniciens.Add(technicien);
        Trier();
        return true;
    }

    /// <summary>
    /// Remplace un technicien par sa version modifiée. Le nom peut changer — une faute à corriger —
    /// pourvu qu'il ne tombe pas sur un autre technicien de la liste.
    /// </summary>
    public bool Modifier(string? affichageActuel, Technicien modifie)
    {
        ArgumentNullException.ThrowIfNull(modifie);

        var actuel = Trouver(affichageActuel);

        Nettoyer(modifie);

        if (actuel is null || modifie.Nom.Length == 0)
        {
            return false;
        }

        var homonyme = Trouver(modifie.Affichage);

        if (homonyme is not null && !ReferenceEquals(homonyme, actuel))
        {
            return false;
        }

        Techniciens[Techniciens.IndexOf(actuel)] = modifie;
        Trier();
        return true;
    }

    public bool Supprimer(string? affichage) =>
        Trouver(affichage) is { } technicien && Techniciens.Remove(technicien);

    /// <summary>Une adresse électronique plausible : un arobase entouré de texte, sans espace.</summary>
    public static bool CourrielValide(string? adresse) =>
        !string.IsNullOrWhiteSpace(adresse)
        && Regex.IsMatch(adresse.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    private void Trier() =>
        Techniciens.Sort((a, b) => string.Compare(a.Cle, b.Cle, StringComparison.Ordinal));

    private static void Nettoyer(Technicien t)
    {
        t.Nom = t.Nom.Trim();
        t.Prenom = t.Prenom.Trim();
        t.Matricule = string.IsNullOrWhiteSpace(t.Matricule) ? null : t.Matricule.Trim().ToUpperInvariant();
        t.Courriel = string.IsNullOrWhiteSpace(t.Courriel) ? null : t.Courriel.Trim().ToLowerInvariant();
    }

    private static ReferentielTechniciens? Lire(string chemin)
    {
        if (!File.Exists(chemin))
        {
            return null;
        }

        try
        {
            var referentiel = JsonSerializer.Deserialize<ReferentielTechniciens>(File.ReadAllText(chemin), OptionsJson);

            if (referentiel is not null)
            {
                referentiel.Techniciens ??= new List<Technicien>();
                referentiel.Techniciens.RemoveAll(t => t is null || string.IsNullOrWhiteSpace(t.Nom));
                referentiel.Techniciens.ForEach(t => t.Prenom ??= string.Empty);
            }

            return referentiel;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            ChargeurRessource.Avertir($"La liste des techniciens « {chemin} » n'a pas pu être lue ({ex.Message}).");
            return null;
        }
    }
}
