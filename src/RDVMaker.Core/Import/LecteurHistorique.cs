using System.Text.RegularExpressions;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Infrastructure;

namespace RDVMaker.Core.Import;

/// <summary>
/// Relève les notes de l'historique d'une fiche — notes de travail et commentaires additionnels —
/// telles que l'interface les affiche dans son flux d'activités.
/// </summary>
public static class LecteurHistorique
{
    private static readonly Regex RegexLignes = new(@"[ \t]*\n[ \t\n]*", RegexOptions.Compiled);

    /// <summary>Les entrées, de la plus ancienne à la plus récente. Vide quand le flux est absent.</summary>
    public static IReadOnlyList<CommentaireFiche> Lire(DocumentHtml document)
    {
        var entrees = new List<CommentaireFiche>();
        var vues = new HashSet<string>(StringComparer.Ordinal);

        foreach (var carte in document.Racine.Descendants()
                     .Where(n => n.Balise == "li" && ADeClasse(n, "h-card")
                                 && !string.IsNullOrEmpty(n.Attribut("data-journal-id"))))
        {
            var corps = carte.PremierDescendant(n => ADeClasse(n, "sn-widget-textblock-body"));

            if (corps is null)
            {
                continue;
            }

            var texte = Nettoyer(corps.TexteBrut);

            if (texte.Length == 0)
            {
                continue;
            }

            var commentaire = new CommentaireFiche
            {
                Auteur = carte.PremierDescendant(n => ADeClasse(n, "sn-card-component-createdby"))?.Texte,
                Type = carte.PremierDescendant(n => ADeClasse(n, "sn-card-component-time"))
                    ?.Enfants.FirstOrDefault(e => e.Balise == "span")?.Texte,
                Texte = texte,
            };

            var date = carte.PremierDescendant(n => ADeClasse(n, "date-calendar"))?.Texte;

            if (AnalyseurDateHeure.TryAnalyser(date, out var horodatage))
            {
                commentaire.Date = horodatage;
            }

            if (vues.Add(commentaire.Cle))
            {
                entrees.Add(commentaire);
            }
        }

        return entrees.OrderBy(c => c.Date ?? DateTime.MaxValue).ToList();
    }

    private static bool ADeClasse(NoeudHtml noeud, string classe) =>
        noeud.Attribut("class") is { } valeur
        && valeur.Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains(classe);

    /// <summary>Une ligne par saut : le balisage en produit deux, celui du source et celui du &lt;br&gt;.</summary>
    private static string Nettoyer(string texte) =>
        RegexLignes.Replace(texte.ReplaceLineEndings("\n"), "\n").Trim();
}
