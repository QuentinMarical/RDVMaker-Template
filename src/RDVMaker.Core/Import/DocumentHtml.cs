using System.Net;

namespace RDVMaker.Core.Import;

/// <summary>Fragment HTML capturé, analysé et indexé par identifiant.</summary>
public sealed class DocumentHtml
{
    /// <summary>Balises sans contenu, qui ne se ferment pas.</summary>
    private static readonly HashSet<string> BalisesVides = new(StringComparer.OrdinalIgnoreCase)
    {
        "area", "base", "br", "col", "embed", "hr", "img", "input",
        "link", "meta", "param", "source", "track", "wbr",
    };

    /// <summary>Balises dont le contenu n'est pas du balisage.</summary>
    private static readonly HashSet<string> BalisesOpaques = new(StringComparer.OrdinalIgnoreCase)
    {
        "script", "style",
    };

    private readonly Dictionary<string, NoeudHtml> _parId;

    private DocumentHtml(NoeudHtml racine, Dictionary<string, NoeudHtml> parId)
    {
        Racine = racine;
        _parId = parId;
    }

    /// <summary>Nœud englobant, artificiel : un fragment n'a pas d'élément racine garanti.</summary>
    public NoeudHtml Racine { get; }

    /// <summary>Vrai quand l'analyse n'a trouvé aucun élément identifié.</summary>
    public bool EstVide => _parId.Count == 0;

    /// <summary>Nombre d'éléments portant un identifiant, pour le diagnostic.</summary>
    public int NombreIdentifiants => _parId.Count;

    public static DocumentHtml Analyser(string? html)
    {
        var racine = new NoeudHtml(string.Empty, new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));
        var parId = new Dictionary<string, NoeudHtml>(StringComparer.Ordinal);

        if (!string.IsNullOrEmpty(html))
        {
            new Analyseur(html, racine, parId).Executer();
        }

        return new DocumentHtml(racine, parId);
    }

    /// <summary>Élément portant cet identifiant, ou <c>null</c>.</summary>
    public NoeudHtml? ParId(string? id) =>
        string.IsNullOrEmpty(id) ? null : _parId.GetValueOrDefault(id);

    /// <summary>Valeur de l'attribut <c>value</c> de l'élément désigné, ou <c>null</c>.</summary>
    public string? ValeurParId(string? id)
    {
        var valeur = ParId(id)?.Attribut("value");

        return string.IsNullOrWhiteSpace(valeur) ? null : valeur.Trim();
    }

    /// <summary>Texte de l'élément désigné, ou <c>null</c>.</summary>
    public string? TexteParId(string? id)
    {
        var texte = ParId(id)?.Texte;

        return string.IsNullOrWhiteSpace(texte) ? null : texte;
    }

    /// <summary>Libellé de l'option retenue d'une liste déroulante, ou <c>null</c>.</summary>
    public string? OptionSelectionnee(string? id)
    {
        var liste = ParId(id);

        return liste is null ? null : OptionRetenue(liste);
    }

    /// <summary>
    /// Libellé de l'option retenue d'une liste, ou <c>null</c> quand elle est restée sur son invite
    /// de choix.
    /// </summary>
    private static string? OptionRetenue(NoeudHtml liste)
    {
        var retenue = liste.PremierDescendant(n =>
            n.Balise.Equals("option", StringComparison.OrdinalIgnoreCase)
            && n.Attribut("selected") is not null);

        if (retenue is null || string.IsNullOrWhiteSpace(retenue.Texte))
        {
            return null;
        }

        return retenue.Attribut("value") is { Length: 0 } ? null : retenue.Texte;
    }

    /// <summary>Éléments dont l'identifiant commence par ce préfixe, dans l'ordre du document.</summary>
    public IReadOnlyList<NoeudHtml> BlocsParPrefixe(string prefixe)
    {
        if (string.IsNullOrEmpty(prefixe))
        {
            return Array.Empty<NoeudHtml>();
        }

        return _parId
            .Where(paire => paire.Key.StartsWith(prefixe, StringComparison.Ordinal))
            .Select(paire => paire.Value)
            .ToList();
    }

    /// <summary>Libellé et valeur d'un bloc de variable, appariés par proximité.</summary>
    public static (string? Libelle, string? Valeur) LibelleEtValeur(NoeudHtml bloc)
    {
        var etiquette = bloc.PremierDescendant(EstEtiquette);
        var libelle = etiquette?.Texte;

        var champs = bloc.Descendants().Where(EstChampDeSaisie).ToList();

        var valeur = champs
            .Where(n => n.Id?.Contains("sys_display", StringComparison.OrdinalIgnoreCase) == true)
            .Concat(champs)
            .Select(ValeurDuChamp)
            .FirstOrDefault(v => !SelecteursServiceNow.EstInexploitable(v));

        return (
            string.IsNullOrWhiteSpace(libelle) ? null : libelle,
            string.IsNullOrWhiteSpace(valeur) ? null : valeur!.Trim());
    }

    private static bool EstChampDeSaisie(NoeudHtml noeud)
    {
        return noeud.Balise.Equals("input", StringComparison.OrdinalIgnoreCase)
            || noeud.Balise.Equals("textarea", StringComparison.OrdinalIgnoreCase)
            || noeud.Balise.Equals("select", StringComparison.OrdinalIgnoreCase);
    }

    private static bool EstEtiquette(NoeudHtml noeud)
    {
        if (noeud.Balise.Equals("label", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return noeud.Id?.StartsWith("label.", StringComparison.OrdinalIgnoreCase) == true;
    }

    private static string? ValeurDuChamp(NoeudHtml champ)
    {
        if (champ.Balise.Equals("select", StringComparison.OrdinalIgnoreCase))
        {
            return OptionRetenue(champ);
        }

        return champ.Balise.Equals("textarea", StringComparison.OrdinalIgnoreCase)
            ? champ.TexteBrut
            : champ.Attribut("value");
    }

    /// <summary>Balayage en une passe du fragment.</summary>
    private sealed class Analyseur
    {
        private readonly string _html;
        private readonly Dictionary<string, NoeudHtml> _parId;
        private readonly Stack<NoeudHtml> _pile = new();

        private int _position;

        internal Analyseur(string html, NoeudHtml racine, Dictionary<string, NoeudHtml> parId)
        {
            _html = html;
            _parId = parId;
            _pile.Push(racine);
        }

        private NoeudHtml Courant => _pile.Peek();

        internal void Executer()
        {
            while (_position < _html.Length)
            {
                var ouverture = _html.IndexOf('<', _position);

                if (ouverture < 0)
                {
                    AjouterTexte(_position, _html.Length);
                    return;
                }

                AjouterTexte(_position, ouverture);
                _position = ouverture;

                if (!TraiterBalise())
                {
                    Courant.AjouterTexte("<");
                    _position = ouverture + 1;
                }
            }
        }

        private void AjouterTexte(int debut, int fin)
        {
            if (fin <= debut)
            {
                return;
            }

            var brut = _html[debut..fin];

            if (brut.AsSpan().Trim().IsEmpty)
            {
                return;
            }

            Courant.AjouterTexte(WebUtility.HtmlDecode(brut));
        }

        /// <summary>Rend faux quand le « &lt; » rencontré n'ouvre pas une balise exploitable.</summary>
        private bool TraiterBalise()
        {
            if (Suit("<!--"))
            {
                return SauterJusqua("-->", "<!--".Length);
            }

            if (Suit("<!") || Suit("<?"))
            {
                return SauterJusqua(">", 2);
            }

            if (Suit("</"))
            {
                return FermerElement();
            }

            return OuvrirElement();
        }

        private bool Suit(string motif) =>
            string.CompareOrdinal(_html, _position, motif, 0, motif.Length) == 0;

        private bool SauterJusqua(string fin, int depuis)
        {
            var index = _html.IndexOf(fin, _position + depuis, StringComparison.Ordinal);

            _position = index < 0 ? _html.Length : index + fin.Length;
            return true;
        }

        private bool FermerElement()
        {
            var debutNom = _position + 2;
            var nom = LireNom(debutNom, out var apres);

            if (nom.Length == 0)
            {
                return false;
            }

            var fermeture = _html.IndexOf('>', apres);
            _position = fermeture < 0 ? _html.Length : fermeture + 1;

            var profondeur = 0;
            var trouve = false;

            foreach (var noeud in _pile)
            {
                if (noeud.Balise.Equals(nom, StringComparison.OrdinalIgnoreCase))
                {
                    trouve = true;
                    break;
                }

                profondeur++;
            }

            if (trouve)
            {
                for (var i = 0; i <= profondeur && _pile.Count > 1; i++)
                {
                    _pile.Pop();
                }
            }

            return true;
        }

        private bool OuvrirElement()
        {
            var nom = LireNom(_position + 1, out var apres);

            if (nom.Length == 0)
            {
                return false;
            }

            var attributs = LireAttributs(apres, out var autoFermante, out var apresBalise);
            _position = apresBalise;

            var noeud = new NoeudHtml(nom, attributs);
            Courant.Ajouter(noeud);

            if (attributs.TryGetValue("id", out var id) && id.Length > 0)
            {
                _parId.TryAdd(id, noeud);
            }

            if (nom.Equals("br", StringComparison.OrdinalIgnoreCase))
            {
                Courant.AjouterTexte("\n");
            }

            if (BalisesOpaques.Contains(nom))
            {
                SauterContenuOpaque(nom);
                return true;
            }

            if (!autoFermante && !BalisesVides.Contains(nom))
            {
                _pile.Push(noeud);
            }

            return true;
        }

        private void SauterContenuOpaque(string nom)
        {
            var fermeture = _html.IndexOf($"</{nom}", _position, StringComparison.OrdinalIgnoreCase);

            if (fermeture < 0)
            {
                _position = _html.Length;
                return;
            }

            var fin = _html.IndexOf('>', fermeture);
            _position = fin < 0 ? _html.Length : fin + 1;
        }

        private string LireNom(int debut, out int apres)
        {
            var index = debut;

            while (index < _html.Length && (char.IsLetterOrDigit(_html[index]) || _html[index] is '-' or ':' or '_'))
            {
                index++;
            }

            apres = index;
            return index > debut ? _html[debut..index].ToLowerInvariant() : string.Empty;
        }

        private Dictionary<string, string> LireAttributs(int debut, out bool autoFermante, out int apres)
        {
            var attributs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var index = debut;
            autoFermante = false;

            while (index < _html.Length)
            {
                while (index < _html.Length && char.IsWhiteSpace(_html[index]))
                {
                    index++;
                }

                if (index >= _html.Length)
                {
                    break;
                }

                if (_html[index] == '>')
                {
                    index++;
                    break;
                }

                if (_html[index] == '/')
                {
                    autoFermante = true;
                    index++;
                    continue;
                }

                var nom = LireNom(index, out var apresNom);

                if (nom.Length == 0)
                {
                    index++;
                    continue;
                }

                index = apresNom;

                while (index < _html.Length && char.IsWhiteSpace(_html[index]))
                {
                    index++;
                }

                if (index >= _html.Length || _html[index] != '=')
                {
                    attributs[nom] = string.Empty;
                    continue;
                }

                index++;

                while (index < _html.Length && char.IsWhiteSpace(_html[index]))
                {
                    index++;
                }

                attributs[nom] = LireValeur(ref index);
            }

            apres = index;
            return attributs;
        }

        private string LireValeur(ref int index)
        {
            if (index >= _html.Length)
            {
                return string.Empty;
            }

            var delimiteur = _html[index];

            if (delimiteur is '"' or '\'')
            {
                index++;
                var fin = _html.IndexOf(delimiteur, index);

                if (fin < 0)
                {
                    var reste = _html[index..];
                    index = _html.Length;
                    return WebUtility.HtmlDecode(reste);
                }

                var valeur = _html[index..fin];
                index = fin + 1;
                return WebUtility.HtmlDecode(valeur);
            }

            var debut = index;

            while (index < _html.Length && !char.IsWhiteSpace(_html[index]) && _html[index] != '>')
            {
                index++;
            }

            return WebUtility.HtmlDecode(_html[debut..index]);
        }
    }
}
