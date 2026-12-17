using System.Text;

namespace RDVMaker.Core.Import;

/// <summary>
/// Un élément du fragment capturé : sa balise, ses attributs, ses enfants.
/// </summary>
public sealed class NoeudHtml
{
    private readonly Dictionary<string, string> _attributs;
    private readonly List<NoeudHtml> _enfants = new();
    private readonly StringBuilder _texteDirect = new();

    private string? _texteCalcule;

    internal NoeudHtml(string balise, Dictionary<string, string> attributs)
    {
        Balise = balise;
        _attributs = attributs;
    }

    /// <summary>Nom de la balise, en minuscules. La racine artificielle porte la chaîne vide.</summary>
    public string Balise { get; }

    public IReadOnlyList<NoeudHtml> Enfants => _enfants;

    /// <summary>Identifiant de l'élément, ou <c>null</c>. C'est la clé de tout l'import.</summary>
    public string? Id => Attribut("id");

    /// <summary>
    /// Valeur d'un attribut, ou <c>null</c>. La recherche ignore la casse du nom, que les
    /// navigateurs ne garantissent pas.
    /// </summary>
    public string? Attribut(string nom) =>
        _attributs.TryGetValue(nom, out var valeur) ? valeur : null;

    /// <summary>Texte de l'élément et de toute sa descendance, espaces unifiés.</summary>
    public string Texte
    {
        get
        {
            if (_texteCalcule is null)
            {
                var accumulateur = new StringBuilder();
                Accumuler(accumulateur);
                _texteCalcule = NormalisationTexte.EspacesUnifies(accumulateur.ToString());
            }

            return _texteCalcule;
        }
    }

    /// <summary>Texte de l'élément, retours à la ligne conservés.</summary>
    public string TexteBrut
    {
        get
        {
            var accumulateur = new StringBuilder();
            Accumuler(accumulateur);

            return accumulateur.ToString().Trim();
        }
    }

    /// <summary>Descendance complète, dans l'ordre du document, l'élément lui-même exclu.</summary>
    public IEnumerable<NoeudHtml> Descendants()
    {
        foreach (var enfant in _enfants)
        {
            yield return enfant;

            foreach (var petitEnfant in enfant.Descendants())
            {
                yield return petitEnfant;
            }
        }
    }

    /// <summary>Premier descendant satisfaisant le critère, ou <c>null</c>.</summary>
    public NoeudHtml? PremierDescendant(Func<NoeudHtml, bool> critere) =>
        Descendants().FirstOrDefault(critere);

    internal void Ajouter(NoeudHtml enfant) => _enfants.Add(enfant);

    internal void AjouterTexte(string texte) => _texteDirect.Append(texte);

    private void Accumuler(StringBuilder accumulateur)
    {
        if (_texteDirect.Length > 0)
        {
            accumulateur.Append(_texteDirect).Append(' ');
        }

        foreach (var enfant in _enfants)
        {
            enfant.Accumuler(accumulateur);
        }
    }
}
