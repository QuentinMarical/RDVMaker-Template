using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.Core.Referentiels;

/// <summary>Voie par laquelle l'invitation a été produite.</summary>
public enum CanalGeneration
{
    OutlookClassique,
    NouvelOutlook,
    FichierIcs,
    PressePapiers,
}

/// <summary>Une invitation générée, conservée pour être retrouvée ou rejouée.</summary>
public sealed class EntreeJournal
{
    public DateTime Horodatage { get; set; } = DateTime.Now;

    public CanalGeneration Canal { get; set; }

    public Intervention Intervention { get; set; } = new();

    /// <summary>Libellé lisible du canal, pour l'affichage.</summary>
    [JsonIgnore]
    public string CanalLibelle => Canal switch
    {
        CanalGeneration.OutlookClassique => "Outlook classique",
        CanalGeneration.NouvelOutlook => "Nouvel Outlook",
        CanalGeneration.FichierIcs => "Fichier .ics",
        CanalGeneration.PressePapiers => "Presse-papiers",
        _ => Canal.ToString(),
    };
}

/// <summary>Journal des invitations générées.</summary>
public sealed class JournalInvitations
{
    /// <summary>
    /// Le fichier accompagne l'exécutable, parfois sur une clé USB : au-delà de ce seuil,
    /// les entrées les plus anciennes sont évincées.
    /// </summary>
    public const int NombreMaximal = 500;

    private static readonly JsonSerializerOptions OptionsJson = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() },
    };

    public List<EntreeJournal> Entrees { get; set; } = new();

    [JsonIgnore]
    public string? CheminFichier { get; private set; }

    public static JournalInvitations Charger() => Charger(CheminsApplication.FichierJournal);

    public static JournalInvitations Charger(string chemin)
    {
        var journal = LireFichier(chemin) ?? new JournalInvitations();
        journal.CheminFichier = chemin;
        return journal;
    }

    /// <summary>Ajoute une invitation en tête et applique le plafond.</summary>
    public void Consigner(Intervention intervention, CanalGeneration canal)
    {
        ArgumentNullException.ThrowIfNull(intervention);

        Entrees.Insert(0, new EntreeJournal
        {
            Horodatage = DateTime.Now,
            Canal = canal,
            Intervention = intervention,
        });

        if (Entrees.Count > NombreMaximal)
        {
            Entrees.RemoveRange(NombreMaximal, Entrees.Count - NombreMaximal);
        }
    }

    /// <summary>Écrit le journal sur disque. Un échec ne doit jamais interrompre l'utilisateur.</summary>
    public bool Enregistrer()
    {
        CheminFichier ??= CheminsApplication.FichierJournal;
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
            ChargeurRessource.Avertir($"Le journal n'a pas pu être écrit dans « {chemin} » ({ex.Message}).");
            return false;
        }
    }

    /// <summary>Dernière invitation générée pour ce ticket, ou <c>null</c> s'il est inédit.</summary>
    public EntreeJournal? DernierEnvoi(string? ticket)
    {
        var recherche = NumerosDeTicket.PremierTicket(ticket);
        if (recherche.Length == 0)
        {
            return null;
        }

        return Entrees.FirstOrDefault(e => string.Equals(
            NumerosDeTicket.PremierTicket(e.Intervention.Ticket),
            recherche,
            StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Nombre d'invitations déjà générées pour ce ticket, tous canaux confondus.</summary>
    public int NombreEnvois(string? ticket)
    {
        var recherche = NumerosDeTicket.PremierTicket(ticket);
        if (recherche.Length == 0)
        {
            return 0;
        }

        return Entrees.Count(e => string.Equals(
            NumerosDeTicket.PremierTicket(e.Intervention.Ticket),
            recherche,
            StringComparison.OrdinalIgnoreCase));
    }

    public bool Supprimer(EntreeJournal entree) => Entrees.Remove(entree);

    public void Purger() => Entrees.Clear();

    /// <summary>
    /// Entrées dont le ticket, le site, le niveau, le compte ou l'une des personnes contient le
    /// texte cherché.
    /// </summary>
    public IReadOnlyList<EntreeJournal> Filtrer(string? recherche)
    {
        if (string.IsNullOrWhiteSpace(recherche))
        {
            return Entrees;
        }

        var terme = recherche.Trim();

        return Entrees
            .Where(e => Contient(e.Intervention.Ticket, terme)
                        || Contient(e.Intervention.Site, terme)
                        || Contient(e.Intervention.TypeCode, terme)
                        || Contient(e.Intervention.Compte, terme)
                        || Contient(e.Intervention.Utilisateur.Identite, terme)
                        || Contient(e.Intervention.Contact.Identite, terme))
            .ToList();
    }

    /// <summary>Récapitulatif lisible : total, répartition par compte, par site et par mois.</summary>
    public string Recapitulatif()
    {
        if (Entrees.Count == 0)
        {
            return "Aucune invitation générée pour l'instant.";
        }

        var texte = new StringBuilder()
            .AppendLine($"{Entrees.Count} invitation(s) générée(s).")
            .AppendLine();

        AjouterRepartition(texte, "Par compte", e => e.Intervention.Compte);
        AjouterRepartition(texte, "Par site", e => e.Intervention.Site);

        AjouterRepartition(texte, "Par mois d'intervention", e => e.Intervention.DateDebut.ToString("MM/yyyy"));

        return texte.ToString().TrimEnd();
    }

    /// <summary>Exporte le journal en CSV, séparateur point-virgule pour Excel en français.</summary>
    public bool ExporterCsv(string chemin)
    {
        try
        {
            var lignes = new StringBuilder()
                .AppendLine("Genere le;Intervention le;Compte;Ticket;Niveau;Site;Utilisateur;Contact;Canal");

            foreach (var entree in Entrees)
            {
                lignes.AppendLine(string.Join(';', new[]
                {
                    entree.Horodatage.ToString("dd/MM/yyyy HH:mm"),
                    entree.Intervention.DateDebut.ToString("dd/MM/yyyy HH:mm"),
                    Champ(entree.Intervention.Compte),
                    Champ(entree.Intervention.Ticket),
                    Champ(entree.Intervention.TypeCode),
                    Champ(entree.Intervention.Site),
                    Champ(entree.Intervention.Utilisateur.Identite),
                    Champ(entree.Intervention.Contact.Identite),
                    Champ(entree.CanalLibelle),
                }));
            }

            EcritureAtomique.Ecrire(chemin, lignes.ToString(), new UTF8Encoding(true));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ChargeurRessource.Avertir($"Le journal n'a pas pu être exporté ({ex.Message}).");
            return false;
        }
    }

    private void AjouterRepartition(
        StringBuilder texte,
        string titre,
        Func<EntreeJournal, string?> cle)
    {
        var groupes = Entrees
            .Select(cle)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .GroupBy(v => v!.Trim())
            .Select(g => new { g.Key, Nombre = g.Count() })
            .OrderByDescending(g => g.Nombre)
            .ThenBy(g => g.Key)
            .Take(10)
            .ToList();

        if (groupes.Count == 0)
        {
            return;
        }

        texte.AppendLine($"{titre} :");
        foreach (var groupe in groupes)
        {
            texte.AppendLine($"   {groupe.Nombre,4}  {groupe.Key}");
        }

        texte.AppendLine();
    }

    private static bool Contient(string? valeur, string terme) =>
        valeur is not null && valeur.Contains(terme, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Neutralise ce qui casserait la structure du CSV : le séparateur, et surtout les fins de
    /// ligne.
    /// </summary>
    internal static string Champ(string? valeur)
    {
        var propre = (valeur ?? string.Empty)
            .ReplaceLineEndings(" ")
            .Replace(';', ',');

        return propre.Length > 0 && propre[0] is '=' or '+' or '-' or '@' or '\t'
            ? "'" + propre
            : propre;
    }

    private static JournalInvitations? LireFichier(string chemin)
    {
        if (!File.Exists(chemin))
        {
            return null;
        }

        try
        {
            var journal = JsonSerializer.Deserialize<JournalInvitations>(File.ReadAllText(chemin), OptionsJson);

            if (journal is not null)
            {
                journal.Entrees ??= new List<EntreeJournal>();
                journal.Entrees.RemoveAll(e => e is null);

                foreach (var entree in journal.Entrees)
                {
                    entree.Intervention = (entree.Intervention ?? new Intervention()).Assainir();
                }
            }

            return journal;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            ChargeurRessource.Avertir($"Le journal « {chemin} » n'a pas pu être lu ({ex.Message}).");
            return null;
        }
    }
}
