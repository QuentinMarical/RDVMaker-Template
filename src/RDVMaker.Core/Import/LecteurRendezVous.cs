using System.Text.RegularExpressions;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.Core.Import;

/// <summary>Relève les dates du rendez-vous dans la liste « Rendez-vous » d'une fiche.</summary>
public static class LecteurRendezVous
{
    private static readonly Regex DateComplete = new(
        @"\d{2}/\d{2}/\d{4}[ \t]+\d{1,2}:\d{2}(?::\d{2})?",
        RegexOptions.Compiled);

    private static readonly string[] EntetesPlanifiee =
    [
        "date de rendez-vous planifiee",
        "demarre",
    ];

    private static readonly string[] EntetesProposee =
    [
        "date de rendez-vous proposee",
    ];

    /// <summary>
    /// La date du premier rendez-vous planifié, ou <c>null</c> quand la liste est absente, vide, ou
    /// sans colonne de date planifiée.
    /// </summary>
    public static DateTime? Lire(DocumentHtml document) => LireColonnes(document, EntetesPlanifiee);

    /// <summary>La date proposée, quand la liste la porte. Informative : elle ne fixe pas le rendez-vous.</summary>
    public static DateTime? LirePropose(DocumentHtml document) => LireColonnes(document, EntetesProposee);

    private static DateTime? LireColonnes(DocumentHtml document, string[] entetesRecherches)
    {
        foreach (var table in document.Racine.Descendants()
                     .Where(n => n.Balise == "table"
                                 && (n.Id?.EndsWith("itil_appointment.task_table", StringComparison.Ordinal) ?? false)))
        {
            var entetes = table.Descendants()
                .Where(n => n.Balise == "th")
                .Select(n => NormalisationTexte.FormeDeComparaison(n.Texte))
                .ToList();

            foreach (var entete in entetesRecherches)
            {
                var colonne = entetes.FindIndex(e => e.Contains(entete, StringComparison.Ordinal));

                if (colonne < 0)
                {
                    continue;
                }

                foreach (var ligne in table.Descendants().Where(n => n.Balise == "tr" && ADeClasse(n, "list_row")))
                {
                    var cellules = ligne.Enfants.Where(n => n.Balise == "td").ToList();

                    if (colonne < cellules.Count
                        && DateComplete.Match(cellules[colonne].Texte) is { Success: true } trouvee
                        && AnalyseurDateHeure.TryAnalyser(trouvee.Value, out var date))
                    {
                        return date;
                    }
                }
            }
        }

        return null;
    }

    private static bool ADeClasse(NoeudHtml noeud, string classe) =>
        noeud.Attribut("class") is { } valeur
        && valeur.Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains(classe);
}
