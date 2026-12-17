using System.Globalization;
using System.Text;

namespace RDVMaker.Core.Infrastructure;

/// <summary>Gravité d'une ligne du journal.</summary>
public enum NiveauJournal
{
    Info,
    Avertissement,
    Erreur,
}

/// <summary>
/// Le journal de l'application : un fichier texte par jour dans <c>journaux</c>, à côté des données.
/// Il ne lève jamais : un journal qui échoue ne doit pas faire échouer l'action qu'il observe.
/// </summary>
public static class Journal
{
    private const long TailleMaximale = 5 * 1024 * 1024;
    private const int JoursConserves = 14;

    private static readonly Lock Verrou = new();

    private static string? _dossier;
    private static bool _nettoye;

    /// <summary>Le dossier des fichiers de journal ; <c>null</c> tant qu'on ne l'a pas fixé, le journal est alors muet.</summary>
    public static string? Dossier
    {
        get
        {
            lock (Verrou)
            {
                return _dossier;
            }
        }
    }

    /// <summary>Le dossier par défaut : <c>journaux</c> dans le dossier des données.</summary>
    public static string DossierParDefaut => CheminsApplication.DossierJournaux;

    /// <summary>Le fichier du jour.</summary>
    public static string? FichierDuJour => _dossier is null ? null : Path.Combine(_dossier, NomDuFichier(DateTime.Now));

    /// <summary>Remplace l'horloge, pour les tests.</summary>
    internal static Func<DateTime> Maintenant { get; set; } = () => DateTime.Now;

    /// <summary>Choisit le dossier du journal et purge les fichiers trop anciens.</summary>
    /// <param name="dossier">Le dossier ; <c>null</c> pour le dossier par défaut.</param>
    public static void Demarrer(string? dossier = null)
    {
        lock (Verrou)
        {
            _dossier = dossier ?? DossierParDefaut;
            _nettoye = false;
        }

        Purger();
    }

    /// <summary>Coupe le journal : plus rien n'est écrit.</summary>
    public static void Arreter()
    {
        lock (Verrou)
        {
            _dossier = null;
        }
    }

    /// <summary>Consigne une information.</summary>
    /// <param name="message">Le message.</param>
    public static void Info(string message) => Ecrire(NiveauJournal.Info, message, null);

    /// <summary>Consigne un incident non bloquant.</summary>
    /// <param name="message">Le message.</param>
    public static void Avertir(string message) => Ecrire(NiveauJournal.Avertissement, message, null);

    /// <summary>Consigne une erreur, avec sa pile et ses causes.</summary>
    /// <param name="message">Ce qui était en cours.</param>
    /// <param name="exception">L'exception rattrapée.</param>
    public static void Erreur(string message, Exception? exception = null) => Ecrire(NiveauJournal.Erreur, message, exception);

    /// <summary>La mise en forme d'une ligne : heure, niveau, fil, message, puis l'exception indentée.</summary>
    /// <param name="moment">L'heure.</param>
    /// <param name="niveau">La gravité.</param>
    /// <param name="message">Le message.</param>
    /// <param name="exception">L'exception éventuelle.</param>
    internal static string Formater(DateTime moment, NiveauJournal niveau, string message, Exception? exception)
    {
        var texte = new StringBuilder()
            .Append(moment.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture))
            .Append(" [")
            .Append(niveau switch { NiveauJournal.Erreur => "ERREUR", NiveauJournal.Avertissement => "AVERT.", _ => "INFO  " })
            .Append("] [")
            .Append(Environment.CurrentManagedThreadId.ToString(CultureInfo.InvariantCulture))
            .Append("] ")
            .Append(message.ReplaceLineEndings(" ⏎ "));

        for (var courante = exception; courante is not null; courante = courante.InnerException)
        {
            texte.AppendLine().Append("    ").Append(courante.GetType().FullName).Append(": ").Append(courante.Message.ReplaceLineEndings(" ⏎ "));

            if (courante.StackTrace is { } pile)
            {
                foreach (var ligne in pile.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries))
                {
                    texte.AppendLine().Append("      ").Append(ligne.Trim());
                }
            }
        }

        return texte.ToString();
    }

    private static string NomDuFichier(DateTime jour) => $"rdvmaker-{jour:yyyy-MM-dd}.log";

    private static void Ecrire(NiveauJournal niveau, string message, Exception? exception)
    {
        try
        {
            lock (Verrou)
            {
                if (_dossier is null)
                {
                    return;
                }

                Directory.CreateDirectory(_dossier);

                var maintenant = Maintenant();
                var chemin = Path.Combine(_dossier, NomDuFichier(maintenant));

                if (File.Exists(chemin) && new FileInfo(chemin).Length > TailleMaximale)
                {
                    return;
                }

                File.AppendAllText(chemin, Formater(maintenant, niveau, message, exception) + Environment.NewLine, Encoding.UTF8);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
        }
    }

    private static void Purger()
    {
        try
        {
            string? dossier;

            lock (Verrou)
            {
                if (_nettoye || _dossier is null || !Directory.Exists(_dossier))
                {
                    return;
                }

                _nettoye = true;
                dossier = _dossier;
            }

            var limite = Maintenant().AddDays(-JoursConserves);

            foreach (var fichier in Directory.EnumerateFiles(dossier, "rdvmaker-*.log"))
            {
                if (File.GetLastWriteTime(fichier) < limite)
                {
                    File.Delete(fichier);
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
        }
    }
}
