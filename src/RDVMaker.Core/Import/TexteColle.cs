namespace RDVMaker.Core.Import;

/// <summary>Le texte brut de la capture, découpé en lignes et interrogeable par libellé.</summary>
public sealed class TexteColle
{
    private static readonly string[] Separateurs = ["\r\n", "\r", "\n"];

    private readonly string[] _lignes;

    /// <summary>Formes de comparaison des lignes, calculées une fois pour la deuxième passe.</summary>
    private readonly Lazy<string[]> _comparables;

    private TexteColle(string[] lignes)
    {
        _lignes = lignes;
        _comparables = new Lazy<string[]>(() =>
            lignes.Select(NormalisationTexte.FormeDeComparaison).ToArray());
    }

    public static TexteColle Analyser(string? texte) =>
        new(string.IsNullOrEmpty(texte) ? [] : texte.Split(Separateurs, StringSplitOptions.None));

    /// <summary>Lignes brutes, séparateurs retirés et rien d'autre. Les vides sont conservées.</summary>
    public IReadOnlyList<string> Lignes => _lignes;

    /// <summary>
    /// Vrai quand le texte n'a aucune chance de porter une fiche. Une capture d'une seule ligne
    /// est un mauvais clic, pas un formulaire.
    /// </summary>
    public bool EstExploitable => _lignes.Length > 1;

    /// <summary>Index de la ligne portant ce libellé, ou -1.</summary>
    public int Trouver(string? libelle, int occurrence, out bool approche)
    {
        approche = false;

        if (string.IsNullOrEmpty(libelle) || occurrence < 1)
        {
            return -1;
        }

        var exact = Chercher(_lignes, libelle, occurrence, StringComparison.Ordinal);

        if (exact >= 0)
        {
            return exact;
        }

        var index = Chercher(
            _comparables.Value,
            NormalisationTexte.FormeDeComparaison(libelle),
            occurrence,
            StringComparison.Ordinal);

        approche = index >= 0;
        return index;
    }

    private static int Chercher(string[] lignes, string recherche, int occurrence, StringComparison comparaison)
    {
        var restantes = occurrence;

        for (var index = 0; index < lignes.Length; index++)
        {
            if (!string.Equals(lignes[index], recherche, comparaison))
            {
                continue;
            }

            if (--restantes == 0)
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>
    /// Ligne située <paramref name="decalage"/> crans après <paramref name="index"/>, ou
    /// <c>null</c>.
    /// </summary>
    public string? LigneApres(int index, int decalage, bool sauterLignesVides = false)
    {
        if (index < 0 || decalage < 0)
        {
            return null;
        }

        if (!sauterLignesVides)
        {
            var cible = index + decalage;
            return cible < _lignes.Length ? Valeur(_lignes[cible]) : null;
        }

        var restants = decalage;

        for (var position = index + 1; position < _lignes.Length; position++)
        {
            if (_lignes[position].AsSpan().Trim().IsEmpty)
            {
                continue;
            }

            if (--restants <= 0)
            {
                return Valeur(_lignes[position]);
            }
        }

        return null;
    }

    /// <summary>Valeur d'un libellé, en une opération : recherche puis décalage.</summary>
    public string? Valeur(string? libelle, int decalage, int occurrence, bool sauterLignesVides, out bool approche)
    {
        var index = Trouver(libelle, occurrence, out approche);

        return index < 0 ? null : LigneApres(index, decalage, sauterLignesVides);
    }

    private static string? Valeur(string ligne) =>
        string.IsNullOrWhiteSpace(ligne) ? null : ligne.Trim();
}
