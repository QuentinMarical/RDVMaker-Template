namespace RDVMaker.Core.Import;

/// <summary>
/// Valeurs relevées sur une fiche, indexées par cible.
/// </summary>
public sealed class ChampsExtraits
{
    private readonly Dictionary<string, string> _valeurs = new(StringComparer.Ordinal);

    public string? this[string cible] => _valeurs.GetValueOrDefault(cible);

    public bool Renseigne(string cible) => _valeurs.ContainsKey(cible);

    /// <summary>
    /// Cibles réellement destinées à l'intervention : les variables de travail en sont exclues.
    /// </summary>
    public IReadOnlyDictionary<string, string> Valeurs => _valeurs;

    /// <summary>Pose une valeur, ou l'efface si elle est vide.</summary>
    internal void Poser(string cible, string? valeur)
    {
        var propre = NormalisationTexte.ValeurLisible(valeur);

        if (propre.Length == 0)
        {
            _valeurs.Remove(cible);
            return;
        }

        _valeurs[cible] = propre;
    }
}
