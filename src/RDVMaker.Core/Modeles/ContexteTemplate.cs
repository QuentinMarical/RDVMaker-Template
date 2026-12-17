using System.Globalization;

namespace RDVMaker.Core.Modeles;

/// <summary>
/// Fragment déjà écrit en HTML (lien, image). Le moteur l'insère tel quel au lieu de
/// l'encoder, contrairement aux valeurs saisies par l'utilisateur.
/// </summary>
public sealed record HtmlBrut(string Html);

/// <summary>
/// Valeurs et blocs actifs fournis au moteur de gabarit.
/// </summary>
public sealed class ContexteTemplate
{
    private static readonly CultureInfo CultureFr = CultureInfo.GetCultureInfo("fr-FR");

    private readonly Dictionary<string, object?> _valeurs = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _blocsActifs = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Déclare une valeur substituable par <c>{{cle}}</c>.</summary>
    public ContexteTemplate Ajouter(string cle, object? valeur)
    {
        _valeurs[cle] = valeur;
        return this;
    }

    /// <summary>Active un bloc <c>{{#nom}}…{{/nom}}</c>. Un bloc non activé est supprimé.</summary>
    public ContexteTemplate ActiverBloc(string nom, bool actif = true)
    {
        if (actif)
        {
            _blocsActifs.Add(nom);
        }
        else
        {
            _blocsActifs.Remove(nom);
        }

        return this;
    }

    public bool BlocEstActif(string nom) => _blocsActifs.Contains(nom);

    /// <summary>
    /// Rend une valeur. Retourne la chaîne vide si la clé est inconnue ou la valeur nulle,
    /// ce qui déclenche la suppression de la ligne porteuse.
    /// </summary>
    /// <param name="estHtmlBrut">Vrai si la valeur ne doit pas être encodée en mode HTML.</param>
    public string Resoudre(string cle, string? format, out bool estHtmlBrut)
    {
        estHtmlBrut = false;

        if (!_valeurs.TryGetValue(cle, out var valeur) || valeur is null)
        {
            return string.Empty;
        }

        if (valeur is HtmlBrut html)
        {
            estHtmlBrut = true;
            return html.Html;
        }

        return valeur switch
        {
            string s => Normaliser(s),
            DateTime d => d.ToString(format ?? "dd/MM/yyyy HH:mm", CultureFr),
            IFormattable f => f.ToString(format, CultureFr),
            _ => Normaliser(valeur.ToString()),
        };
    }

    private static string Normaliser(string? valeur) =>
        valeur?.Trim().ReplaceLineEndings("\n") ?? string.Empty;
}
