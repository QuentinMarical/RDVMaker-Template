using System.Text.RegularExpressions;

namespace RDVMaker.Core.Import;

/// <summary>Reconnaît, à sa seule adresse, une page qui porte une fiche exploitable.</summary>
public static class DetecteurFiche
{
    /// <summary>
    /// Tables dont une fiche vaut la peine d'être importée. La liste vaut pour les deux
    /// instances, qui partagent le modèle de données de ServiceNow.
    /// </summary>
    private static readonly string[] TablesConnues = ["incident", "sc_task", "sc_req_item"];

    /// <summary>
    /// Adresse d'un enregistrement, sous ses deux formes : directe — <c>/incident.do?sys_id=…</c>
    /// — et via l'interface classique, où la cible est encodée dans le chemin.
    /// </summary>
    private static readonly Regex FormeDirecte = new(
        @"/(?<table>[a-z_]+)\.do\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex FormeClassique = new(
        @"/params/target/(?<table>[a-z_]+)\.do",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>
    /// Table de l'enregistrement affiché, ou <c>null</c> si la page n'en montre pas un.
    /// </summary>
    public static string? TableAffichee(string? adresse)
    {
        if (string.IsNullOrWhiteSpace(adresse)
            || !Uri.TryCreate(adresse, UriKind.Absolute, out var uri))
        {
            return null;
        }

        var chemin = Uri.UnescapeDataString(uri.PathAndQuery);

        var table = FormeClassique.Match(chemin) is { Success: true } classique
            ? classique.Groups["table"].Value
            : FormeDirecte.Match(chemin) is { Success: true } directe
                ? directe.Groups["table"].Value
                : null;

        if (table is null)
        {
            return null;
        }

        return TablesConnues.Contains(table, StringComparer.OrdinalIgnoreCase)
            ? table.ToLowerInvariant()
            : null;
    }

    /// <summary>
    /// Identité de l'enregistrement affiché : son <c>sys_id</c> quand l'adresse en porte un, sinon
    /// son numéro — la requête <c>sysparm_query=number=…</c> dont on part avant que ServiceNow ne
    /// redirige vers la fiche.
    /// </summary>
    public static (string? SysId, string? Numero)? Identite(string? adresse)
    {
        if (TableAffichee(adresse) is null || !Uri.TryCreate(adresse, UriKind.Absolute, out var uri))
        {
            return null;
        }

        var texte = Uri.UnescapeDataString(Uri.UnescapeDataString(uri.PathAndQuery));

        var sysId = IdentifiantSysId.Match(texte) is { Success: true } s ? s.Groups[1].Value.ToLowerInvariant() : null;
        var numero = NumeroDemande.Match(texte) is { Success: true } n ? n.Groups[1].Value.ToUpperInvariant() : null;

        return sysId is null && numero is null ? null : (sysId, numero);
    }

    /// <summary>Deux adresses désignent-elles la même fiche ?</summary>
    public static bool MemeFiche((string? SysId, string? Numero) a, (string? SysId, string? Numero) b)
    {
        if (a.SysId is not null && b.SysId is not null)
        {
            return a.SysId == b.SysId;
        }

        return a.Numero is null || b.Numero is null || a.Numero == b.Numero;
    }

    private static readonly Regex IdentifiantSysId = new(
        @"sys_id=([0-9a-f]{32})",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex NumeroDemande = new(
        @"number=(e?[A-Z]+[0-9]+)",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>
    /// L'instance est-elle connue du catalogue, et la page montre-t-elle une fiche ?
    /// </summary>
    public static bool FicheImportable(CatalogueExtraction catalogue, string? adresse)
    {
        ArgumentNullException.ThrowIfNull(catalogue);

        return TableAffichee(adresse) is not null
               && catalogue.Instance(EnTeteCfHtml.Hote(adresse)) is not null;
    }

    /// <summary>
    /// Habille un DOM d'un en-tête de capture, pour qu'il emprunte le chemin d'import existant.
    /// </summary>
    public static string EnvelopperCommeCapture(string dom, string? adresse) =>
        $"Version:0.9\r\nSourceURL:{adresse}\r\n<!--StartFragment-->{dom}<!--EndFragment-->";
}
