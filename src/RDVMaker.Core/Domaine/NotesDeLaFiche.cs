namespace RDVMaker.Core.Domaine;

/// <summary>Les notes de l'historique d'une fiche que le coordinateur peut reporter dans l'invitation.</summary>
public static class NotesDeLaFiche
{
    /// <summary>Les notes à proposer : celles de l'import et celles déjà retenues, sans doublon, de la plus ancienne à la plus récente.</summary>
    /// <param name="proposees">Les notes lues par le dernier import.</param>
    /// <param name="retenues">Les notes déjà retenues pour l'invitation.</param>
    /// <returns>La liste à cocher ; une note sans date vient en dernier.</returns>
    public static IReadOnlyList<CommentaireFiche> Disponibles(IEnumerable<CommentaireFiche>? proposees, IEnumerable<CommentaireFiche>? retenues) =>
        (proposees ?? []).Concat(retenues ?? [])
            .GroupBy(c => c.Cle, StringComparer.Ordinal)
            .Select(g => g.First())
            .OrderBy(c => c.Date ?? DateTime.MaxValue)
            .ToList();

    /// <summary>Les notes retenues après un import : gardées quand c'est le même ticket, abandonnées sinon.</summary>
    /// <param name="memeTicket"><c>true</c> quand l'import relit le ticket du bon.</param>
    /// <param name="retenues">Les notes retenues avant l'import.</param>
    /// <returns>Une nouvelle liste, jamais celle reçue.</returns>
    public static List<CommentaireFiche> ApresImport(bool memeTicket, IEnumerable<CommentaireFiche>? retenues) =>
        memeTicket ? [.. retenues ?? []] : [];

    /// <summary>Une ligne de liste : l'en-tête de la note et le début de sa première ligne.</summary>
    /// <param name="note">La note.</param>
    /// <returns>« 03/09/2026 10:00 — NOM Prénom (note de travail)  —  début du texte ».</returns>
    public static string Libelle(CommentaireFiche note)
    {
        ArgumentNullException.ThrowIfNull(note);

        var debut = (note.Texte ?? string.Empty).Split('\n', 2)[0].Trim();
        debut = debut.Length > 70 ? debut[..70] + "…" : debut;

        return $"{note.Entete()}  —  {debut}";
    }

    /// <summary>Le libellé du bouton qui ouvre le choix des notes.</summary>
    /// <param name="retenues">Le nombre de notes retenues.</param>
    /// <param name="disponibles">Le nombre de notes proposées.</param>
    public static string LibelleBouton(int retenues, int disponibles) =>
        disponibles > 0 ? $"Notes de la fiche ({retenues}/{disponibles})…" : "Notes de la fiche";
}
