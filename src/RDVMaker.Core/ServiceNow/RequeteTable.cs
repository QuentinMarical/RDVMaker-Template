using System.Text.RegularExpressions;

namespace RDVMaker.Core.ServiceNow;

/// <summary>La forme des valeurs que l'API de table rend.</summary>
public enum FormeValeurs
{
    /// <summary>La valeur technique seule (<c>sysparm_display_value=false</c>) : un <c>sys_id</c> pour une référence.</summary>
    Brute,

    /// <summary>Le libellé lisible seul (<c>sysparm_display_value=true</c>).</summary>
    Lisible,

    /// <summary>Les deux, dans un objet <c>{ value, display_value }</c> par champ (<c>sysparm_display_value=all</c>).</summary>
    Toutes,
}

/// <summary>
/// Une lecture de l'API de table de ServiceNow (<c>/api/now/table/…</c>), construite pour un utilisateur sans droits d'administration :
/// colonnes toujours nommées, volume toujours borné, valeurs de la requête neutralisées. Immuable : chaque méthode rend une copie.
/// </summary>
public sealed partial record RequeteTable
{
    /// <summary>La limite d'une liste quand rien d'autre n'est dit.</summary>
    public const int LimiteParDefaut = 100;

    /// <summary>La plus grande page acceptée : au-delà, il faut paginer.</summary>
    public const int LimiteMaximale = 1000;

    private RequeteTable(string table, string? sysId, IReadOnlyList<string> champs)
    {
        Table = table;
        SysId = sysId;
        Champs = champs;
    }

    /// <summary>La table lue.</summary>
    public string Table { get; }

    /// <summary>Le <c>sys_id</c> d'un enregistrement lu directement, ou <c>null</c> pour une liste.</summary>
    public string? SysId { get; }

    /// <summary>Les colonnes demandées.</summary>
    public IReadOnlyList<string> Champs { get; }

    /// <summary>Les conditions, déjà neutralisées, jointes par <c>^</c>.</summary>
    public IReadOnlyList<string> Conditions { get; private init; } = [];

    /// <summary>Le tri, ou <c>null</c>.</summary>
    public string? Tri { get; private init; }

    /// <summary>Le nombre d'enregistrements demandés.</summary>
    public int Limite { get; private init; } = LimiteParDefaut;

    /// <summary>Le rang du premier enregistrement rendu.</summary>
    public int Decalage { get; private init; }

    /// <summary>La forme des valeurs.</summary>
    public FormeValeurs Forme { get; private init; } = FormeValeurs.Toutes;

    /// <summary>Faut-il garder le lien de chaque référence ?</summary>
    public bool AvecLiens { get; private init; }

    /// <summary>Une liste d'enregistrements d'une table.</summary>
    /// <param name="table">Le nom technique de la table.</param>
    /// <param name="champs">Les colonnes à lire ; au moins une.</param>
    /// <exception cref="ArgumentException">Nom de table invalide ou aucune colonne.</exception>
    public static RequeteTable Liste(string table, params string[] champs) => new(ValiderTable(table), null, ValiderChamps(champs));

    /// <summary>Un enregistrement lu par son <c>sys_id</c>.</summary>
    /// <param name="table">Le nom technique de la table.</param>
    /// <param name="sysId">Le <c>sys_id</c>, trente-deux caractères hexadécimaux.</param>
    /// <param name="champs">Les colonnes à lire ; au moins une.</param>
    /// <exception cref="ArgumentException">Nom de table, <c>sys_id</c> ou colonnes invalides.</exception>
    public static RequeteTable Enregistrement(string table, string sysId, params string[] champs)
    {
        var id = sysId?.Trim().ToLowerInvariant() ?? string.Empty;

        if (!SysIdValide().IsMatch(id))
        {
            throw new ArgumentException($"« {sysId} » n'est pas un sys_id.", nameof(sysId));
        }

        return new RequeteTable(ValiderTable(table), id, ValiderChamps(champs)) { Limite = 1 };
    }

    /// <summary>Ajoute la condition « champ = valeur », la valeur neutralisée.</summary>
    /// <param name="champ">Le nom technique du champ.</param>
    /// <param name="valeur">La valeur cherchée.</param>
    public RequeteTable Ou(string champ, string? valeur) => Condition(champ, "=", valeur);

    /// <summary>Ajoute une condition avec un opérateur de requête encodée (<c>=</c>, <c>!=</c>, <c>LIKE</c>, <c>STARTSWITH</c>, <c>IN</c>…).</summary>
    /// <param name="champ">Le nom technique du champ, éventuellement pointé (<c>task.number</c>).</param>
    /// <param name="operateur">L'opérateur.</param>
    /// <param name="valeur">La valeur, neutralisée.</param>
    /// <exception cref="ArgumentException">Champ ou opérateur invalide.</exception>
    public RequeteTable Condition(string champ, string operateur, string? valeur)
    {
        if (!ChampValide().IsMatch(champ ?? string.Empty))
        {
            throw new ArgumentException($"« {champ} » n'est pas un nom de champ.", nameof(champ));
        }

        if (!Operateurs.Contains(operateur))
        {
            throw new ArgumentException($"« {operateur} » n'est pas un opérateur de requête accepté.", nameof(operateur));
        }

        return this with { Conditions = [.. Conditions, $"{champ}{operateur}{EchapperValeur(valeur)}"] };
    }

    /// <summary>Trie la liste sur un champ.</summary>
    /// <param name="champ">Le nom technique du champ.</param>
    /// <param name="descendant"><c>true</c> pour le plus grand d'abord.</param>
    public RequeteTable Trier(string champ, bool descendant = false) =>
        ChampValide().IsMatch(champ ?? string.Empty)
            ? this with { Tri = (descendant ? "ORDERBYDESC" : "ORDERBY") + champ }
            : throw new ArgumentException($"« {champ} » n'est pas un nom de champ.", nameof(champ));

    /// <summary>Borne le nombre d'enregistrements rendus, entre 1 et <see cref="LimiteMaximale"/>.</summary>
    /// <param name="limite">Le nombre voulu.</param>
    public RequeteTable Limiter(int limite) => this with { Limite = Math.Clamp(limite, 1, LimiteMaximale) };

    /// <summary>Demande la page qui commence à ce rang.</summary>
    /// <param name="decalage">Le rang du premier enregistrement, à partir de zéro.</param>
    public RequeteTable APartirDe(int decalage) => this with { Decalage = Math.Max(0, decalage) };

    /// <summary>Choisit la forme des valeurs.</summary>
    /// <param name="forme">La forme voulue.</param>
    public RequeteTable Valeurs(FormeValeurs forme) => this with { Forme = forme };

    /// <summary>Garde le lien de chaque référence, quand c'est lui qui désigne la table pointée.</summary>
    public RequeteTable GarderLesLiens() => this with { AvecLiens = true };

    /// <summary>La requête encodée, conditions puis tri, ou la chaîne vide.</summary>
    public string RequeteEncodee()
    {
        IEnumerable<string> parties = Tri is null ? Conditions : Conditions.Append(Tri);

        return string.Join('^', parties);
    }

    /// <summary>Le chemin absolu de l'appel, paramètres encodés.</summary>
    public string Chemin()
    {
        var parametres = new List<string>
        {
            "sysparm_fields=" + Uri.EscapeDataString(string.Join(',', Champs)),
            "sysparm_display_value=" + Forme switch { FormeValeurs.Brute => "false", FormeValeurs.Lisible => "true", _ => "all" },
        };

        if (!AvecLiens)
        {
            parametres.Add("sysparm_exclude_reference_link=true");
        }

        if (SysId is null)
        {
            parametres.Add($"sysparm_limit={Limite}");

            if (Decalage > 0)
            {
                parametres.Add($"sysparm_offset={Decalage}");
            }

            if (RequeteEncodee() is { Length: > 0 } requete)
            {
                parametres.Add("sysparm_query=" + Uri.EscapeDataString(requete));
            }
        }

        return $"/api/now/table/{Table}{(SysId is null ? string.Empty : "/" + SysId)}?{string.Join('&', parametres)}";
    }

    private static readonly HashSet<string> Operateurs = new(StringComparer.Ordinal)
    {
        "=", "!=", ">", ">=", "<", "<=", "LIKE", "NOT LIKE", "STARTSWITH", "ENDSWITH", "IN", "NOT IN", "ISEMPTY", "ISNOTEMPTY",
    };

    private static string ValiderTable(string table)
    {
        var nom = table?.Trim() ?? string.Empty;

        return TableValide().IsMatch(nom) ? nom : throw new ArgumentException($"« {table} » n'est pas un nom de table.", nameof(table));
    }

    private static IReadOnlyList<string> ValiderChamps(string[] champs)
    {
        var liste = (champs ?? []).Select(c => c?.Trim() ?? string.Empty).Where(c => c.Length > 0).Distinct(StringComparer.Ordinal).ToList();

        if (liste.Count == 0)
        {
            throw new ArgumentException("Une lecture doit nommer ses colonnes : sans sysparm_fields, ServiceNow rend tout ce que l'ACL laisse voir.", nameof(champs));
        }

        return liste.FirstOrDefault(c => !ChampValide().IsMatch(c)) is { } invalide
            ? throw new ArgumentException($"« {invalide} » n'est pas un nom de champ.", nameof(champs))
            : liste;
    }

    [GeneratedRegex(@"^[a-z][a-z0-9_]*$")]
    private static partial Regex TableValide();

    [GeneratedRegex(@"^[a-z_][a-z0-9_]*(\.[a-z_][a-z0-9_]*)*$")]
    private static partial Regex ChampValide();

    [GeneratedRegex(@"^[0-9a-f]{32}$")]
    private static partial Regex SysIdValide();

    /// <summary>
    /// Double le <c>^</c>, séparateur des conditions d'une requête encodée : sans cela, un libellé « X^ORsys_idLIKE1 » élargissait la
    /// recherche à d'autres enregistrements.
    /// </summary>
    /// <param name="valeur">La valeur à placer dans une condition.</param>
    private static string EchapperValeur(string? valeur) => (valeur ?? string.Empty).Replace("^", "^^", StringComparison.Ordinal);
}
