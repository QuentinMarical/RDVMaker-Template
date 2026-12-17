using System.Reflection;
using System.Text;

namespace RDVMaker.Core.Infrastructure;

/// <summary>
/// Lit une ressource selon la cascade « fichier externe prioritaire, sinon copie embarquée ».
/// </summary>
public static class ChargeurRessource
{
    private static readonly Assembly AssemblyCourant = typeof(ChargeurRessource).Assembly;

    /// <summary>Nombre d'avertissements conservés pour le diagnostic.</summary>
    private const int HistoriqueMaximal = 50;

    /// <summary>
    /// Tous les avertissements de la session, du plus ancien au plus récent, pour le diagnostic.
    /// </summary>
    public static IReadOnlyList<string> Avertissements
    {
        get
        {
            lock (Verrou)
            {
                return Historique.ToArray();
            }
        }
    }

    private static readonly Lock Verrou = new();

    private static readonly List<string> Historique = new();

    /// <summary>Ceux que l'interface n'a pas encore montrés.</summary>
    private static readonly List<string> EnAttente = new();

    /// <summary>
    /// Retourne le contenu du fichier <paramref name="cheminExterne"/> s'il existe et est lisible,
    /// sinon celui de la ressource embarquée <paramref name="nomRessource"/>.
    /// </summary>
    public static string Lire(string cheminExterne, string nomRessource)
    {
        if (File.Exists(cheminExterne))
        {
            try
            {
                var contenu = File.ReadAllText(cheminExterne, Encoding.UTF8);
                if (!string.IsNullOrWhiteSpace(contenu))
                {
                    return contenu;
                }

                Avertir($"Le fichier « {cheminExterne} » est vide : la version intégrée est utilisée.");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Avertir($"Le fichier « {cheminExterne} » n'a pas pu être lu ({ex.Message}) : la version intégrée est utilisée.");
            }
        }

        return LireEmbarquee(nomRessource);
    }

    /// <summary>Lit une ressource embarquée. Absente, c'est une erreur de compilation à corriger.</summary>
    public static string LireEmbarquee(string nomRessource)
    {
        using var flux = AssemblyCourant.GetManifestResourceStream(nomRessource)
            ?? throw new InvalidOperationException(
                $"Ressource embarquée introuvable : « {nomRessource} ».");

        using var lecteur = new StreamReader(flux, Encoding.UTF8);
        return lecteur.ReadToEnd();
    }

    /// <summary>Consigne un incident non bloquant à présenter à l'utilisateur.</summary>
    public static void Avertir(string message)
    {
        Journal.Avertir(message);

        lock (Verrou)
        {
            if (EnAttente.Contains(message))
            {
                return;
            }

            EnAttente.Add(message);

            if (Historique.Count == 0 || Historique[^1] != message)
            {
                Historique.Add(message);

                if (Historique.Count > HistoriqueMaximal)
                {
                    Historique.RemoveAt(0);
                }
            }
        }
    }

    /// <summary>
    /// Rend les avertissements que l'interface n'a pas encore montrés, et les marque comme tels.
    /// </summary>
    public static IReadOnlyList<string> Prelever()
    {
        lock (Verrou)
        {
            var preleves = EnAttente.ToArray();
            EnAttente.Clear();
            return preleves;
        }
    }
}
