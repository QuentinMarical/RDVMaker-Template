using System.Text.RegularExpressions;

namespace RDVMaker.Core.Import;

/// <summary>
/// Traduit un nom de champ ServiceNow — <c>incident.caller_id</c> — en identifiants d'éléments à
/// chercher dans la capture.
/// </summary>
public static class SelecteursServiceNow
{
    /// <summary>Un <c>sys_id</c> : trente-deux caractères hexadécimaux.</summary>
    private static readonly Regex Sysid = new("^[0-9a-f]{32}$", RegexOptions.Compiled);

    /// <summary>Identifiants à essayer pour ce champ, du plus fiable au moins fiable.</summary>
    public static IReadOnlyList<string> Candidats(string champ)
    {
        if (string.IsNullOrWhiteSpace(champ))
        {
            return Array.Empty<string>();
        }

        var nom = champ.Trim();

        return
        [
            $"{nom}_label",
            $"sys_display.{nom}",
            $"sys_readonly.{nom}",
            nom,
        ];
    }

    /// <summary>Identifiant du libellé affiché en regard du champ.</summary>
    public static string Libelle(string champ) => $"label.{champ.Trim()}";

    /// <summary>
    /// Noms de tables que ServiceNow range dans un champ voisin de chaque référence, pour dire où
    /// pointe le lien.
    /// </summary>
    private static readonly HashSet<string> NomsDeTables = new(StringComparer.OrdinalIgnoreCase)
    {
        "sys_user", "sys_user_group", "sys_user_grmember", "cmn_location", "cmn_department",
        "cmdb_ci", "cmdb_ci_computer", "core_company", "sc_cat_item", "sc_req_item",
        "sc_task", "sc_request", "incident", "task", "alm_asset", "alm_hardware",
    };

    /// <summary>
    /// Vrai quand la valeur relevée n'est pas exploitable : vide, identifiant technique, ou nom
    /// de table.
    /// </summary>
    public static bool EstInexploitable(string? valeur)
    {
        if (string.IsNullOrWhiteSpace(valeur))
        {
            return true;
        }

        var propre = valeur.Trim();

        return Sysid.IsMatch(propre) || NomsDeTables.Contains(propre);
    }

    /// <summary>
    /// Première valeur exploitable parmi les candidats, avec l'identifiant qui l'a fournie.
    /// </summary>
    public static (string? Valeur, string? Identifiant) Resoudre(DocumentHtml document, string champ)
    {
        foreach (var identifiant in Candidats(champ))
        {
            var valeur = document.ValeurParId(identifiant);

            if (!EstInexploitable(valeur))
            {
                return (valeur, identifiant);
            }

            var option = document.OptionSelectionnee(identifiant);

            if (!EstInexploitable(option))
            {
                return (option, identifiant);
            }

            var multiligne = TexteMultiligne(document, identifiant);

            if (!EstInexploitable(multiligne))
            {
                return (multiligne, identifiant);
            }
        }

        return (null, null);
    }

    private static string? TexteMultiligne(DocumentHtml document, string identifiant)
    {
        var element = document.ParId(identifiant);

        return element is not null
               && element.Balise.Equals("textarea", StringComparison.OrdinalIgnoreCase)
            ? element.TexteBrut
            : null;
    }
}
