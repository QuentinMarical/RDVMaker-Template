using System.Text;

namespace RDVMaker.Core.Import;

/// <summary>Par quel moyen une valeur a été obtenue. Le rapport le dit toujours.</summary>
public enum OrigineValeur
{
    /// <summary>Identifiant technique de l'élément. Le chemin nominal, celui qui ne ment pas.</summary>
    ChampTechnique,

    /// <summary>Libellé apparié dans son bloc, pour les variables de catalogue.</summary>
    VariableParLibelle,

    /// <summary>Libellé cherché dans le texte, puis décalage de lignes.</summary>
    RepliTexte,

    /// <summary>Produite par une recombinaison, et non relevée telle quelle.</summary>
    Composition,
}

/// <summary>Un champ rempli par l'import.</summary>
public readonly record struct ChampImporte(string Cible, string Valeur, OrigineValeur Origine, string? Detail);

/// <summary>Ce que l'import a fait, et ce qu'il n'a pas su faire.</summary>
public sealed class RapportImport
{
    private readonly List<ChampImporte> _remplis = new();
    private readonly List<string> _introuvables = new();
    private readonly List<string> _ignores = new();
    private readonly List<string> _anomalies = new();
    private readonly List<string> _nonExploites = new();

    /// <summary>Modèle reconnu, ou <c>null</c> quand la fiche n'a pas été identifiée.</summary>
    public string? Modele { get; internal set; }

    /// <summary>Instance d'où vient la capture.</summary>
    public string? Instance { get; internal set; }

    public IReadOnlyList<ChampImporte> Remplis => _remplis;

    /// <summary>Cibles dont aucun sélecteur n'a répondu.</summary>
    public IReadOnlyList<string> Introuvables => _introuvables;

    /// <summary>Valeurs relevées mais sans emploi, ou écartées. Elles ne disparaissent pas.</summary>
    public IReadOnlyList<string> Ignores => _ignores;

    /// <summary>Ce qui mérite l'attention du coordinateur avant l'envoi.</summary>
    public IReadOnlyList<string> Anomalies => _anomalies;

    /// <summary>Variables que la fiche porte et qu'aucune règle ne lit.</summary>
    public IReadOnlyList<string> NonExploites => _nonExploites;

    /// <summary>Champs obtenus autrement que par leur identifiant technique.</summary>
    public int NombreDeReplis =>
        _remplis.Count(champ => champ.Origine == OrigineValeur.RepliTexte);

    /// <summary>Consigne un champ que l'appelant a complété lui-même, après l'extraction.</summary>
    public void Completer(string champ, string valeur, string detail)
    {
        _introuvables.Remove(champ);
        Remplir(champ, valeur, OrigineValeur.Composition, detail);
    }

    /// <summary>Ajoute un constat que l'appelant est seul à connaître.</summary>
    public void Signaler(string message) => Anomalie(message);

    internal void Remplir(string cible, string valeur, OrigineValeur origine, string? detail = null) =>
        _remplis.Add(new ChampImporte(cible, valeur, origine, detail));

    internal void Introuvable(string cible) => _introuvables.Add(cible);

    internal void Ignorer(string message) => _ignores.Add(message);

    internal void Anomalie(string message) => _anomalies.Add(message);

    internal void NonExploite(string libelle, string valeur) =>
        _nonExploites.Add($"« {libelle} » = {Abreger(valeur)}");

    /// <summary>Valeur écourtée : le rapport sert à reconnaître un champ, pas à le recopier.</summary>
    private static string Abreger(string valeur) =>
        valeur.Length <= 60 ? valeur : valeur[..60] + "…";

    /// <summary>Une ligne pour la barre d'état.</summary>
    public string Resume()
    {
        if (Modele is null)
        {
            return "Fiche non reconnue : le formulaire n'a pas été modifié.";
        }

        var phrase = new StringBuilder($"{Modele} : {_remplis.Count} champ");

        if (_remplis.Count > 1)
        {
            phrase.Append('s');
        }

        phrase.Append(" rempli").Append(_remplis.Count > 1 ? "s" : string.Empty);

        if (_introuvables.Count > 0)
        {
            phrase.Append($", {_introuvables.Count} non trouvé{(_introuvables.Count > 1 ? "s" : string.Empty)}");
        }

        if (NombreDeReplis > 0)
        {
            phrase.Append($", {NombreDeReplis} par repli texte");
        }

        return phrase.Append('.').ToString();
    }

    /// <summary>Le texte complet de la boîte « Détails de l'import ».</summary>
    public string Detail()
    {
        var texte = new StringBuilder();

        texte.AppendLine($"Instance : {Instance ?? "inconnue"}");
        texte.AppendLine($"Modèle   : {Modele ?? "non reconnu"}");
        texte.AppendLine();

        if (_remplis.Count > 0)
        {
            texte.AppendLine("Champs remplis");

            foreach (var champ in _remplis)
            {
                texte.AppendLine($"  {champ.Cible} = {champ.Valeur}");
                texte.AppendLine($"      {Expliquer(champ)}");
            }

            texte.AppendLine();
        }

        AjouterSection(texte, "Non trouvés", _introuvables);
        AjouterSection(texte, "Relevés mais non utilisés", _ignores);
        AjouterSection(texte, "À vérifier", _anomalies);

        AjouterSection(
            texte,
            "Variables de la fiche qu'aucune règle ne lit — de quoi compléter le catalogue",
            _nonExploites);

        if (NombreDeReplis > 0)
        {
            texte.AppendLine(
                "Des champs n'ont été obtenus que par le repli texte : le sélecteur correspondant "
                + "ne répond plus, et le catalogue d'extraction est à corriger.");
        }

        return texte.ToString();
    }

    private static string Expliquer(ChampImporte champ) => champ.Origine switch
    {
        OrigineValeur.ChampTechnique => $"champ {champ.Detail}",
        OrigineValeur.VariableParLibelle => $"variable « {champ.Detail} »",
        OrigineValeur.RepliTexte => $"repli texte sur « {champ.Detail} »",
        OrigineValeur.Composition => $"composé ({champ.Detail})",
        _ => string.Empty,
    };

    private static void AjouterSection(StringBuilder texte, string titre, IReadOnlyList<string> lignes)
    {
        if (lignes.Count == 0)
        {
            return;
        }

        texte.AppendLine(titre);

        foreach (var ligne in lignes)
        {
            texte.AppendLine($"  {ligne}");
        }

        texte.AppendLine();
    }
}
