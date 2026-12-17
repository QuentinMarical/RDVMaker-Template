using System.Text.RegularExpressions;

namespace RDVMaker.Core.Import;

/// <summary>Adresse d'intervention telle que la description de la fiche l'écrit.</summary>
/// <param name="Rue">« 12 Rue de l'Exemple ».</param>
/// <param name="CodePostal">« 75001 », ou <c>null</c>.</param>
/// <param name="Ville">« VILLE-EXEMPLE », ou <c>null</c>.</param>
public sealed record AdresseDecrite(string Rue, string? CodePostal, string? Ville)
{
    /// <summary>« 12 Rue de l'Exemple, 75001 VILLE-EXEMPLE ».</summary>
    public string Formater()
    {
        var fin = string.Join(' ', new[] { CodePostal, Ville }.Where(s => !string.IsNullOrWhiteSpace(s)));

        return fin.Length == 0 ? Rue : $"{Rue}, {fin}";
    }
}

/// <summary>
/// Ce que la description d'une fiche dit du lieu : l'adresse d'intervention, l'étage et le
/// bureau.
/// </summary>
public static class LieuDescription
{
    private static readonly Regex LigneRue = new(
        @"^[ \t]*Num[ée]ro et rue[ \t]*:[ \t]*(?<v>[^\r\n]*)",
        RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex LigneAdresseLibre = new(
        @"^[ 	]*Adresse d'intervention[ 	]*:[ 	]*(?<v>[^
]*)",
        RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex AdresseSite = new(
        @"Adresse[ \t]+du[ \t]+site[ \t]*:[ \t]*(?:\r?\n)?[ \t]*(?<rue>[^\r\n]+)(?:\r?\n[ \t]*(?<cp>\d{5})[ ,]*(?<ville>[^\r\n]+))?",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex Correspondant = new(
        @"Correspondant[ \t]+sur[ \t]+site[ \t]*:[ \t]*(?:\r?\n)?[ \t]*(?<nom>[^\r\n]+)(?:\r?\n[ \t]*(?<tel>\+?\d[\d .\-]{8,})[ \t]*)?(?:\r?\n[ \t]*(?<mail>[^\s@]+@[^\s@]+))?",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex ContactSurSite = new(
        @"^[ \t]*Contact sur site[ \t]*:[ \t]*(?<nom>[^\r\n]+)(?:\r?\n[ \t]*T[ée]l[ée]phone[ \t]*:[ \t]*(?<tel>\+?\d[\d .\-]{8,}\d))?",
        RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex LigneCodePostal = new(
        @"^[ \t]*Code postal[ \t]*:[ \t]*(?<v>[^\r\n]*)",
        RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex LigneVille = new(
        @"^[ \t]*Ville[ \t]*:[ \t]*(?<v>[^\r\n]*)",
        RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex LigneEtage = new(
        @"^[ \t]*(?:[ÉEé]tage[ \t]*(?:&|&amp;|et)[ \t]*bureau)[ \t]*:[ \t]*(?<v>[^\r\n]*)",
        RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex EtageDansUnePhrase = new(
        @"\bau[ \t]+(?:(?<n>\d{1,2}|premier)[ \t]*(?:er|ère|ème|e|è)?[ \t]+[ée]tage\b|(?<rdc>rez[- ]de[- ]chauss[ée]e?))",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex RezDeChaussee = new(
        @"rez[- ]de[- ]chauss[ée]e?|\bRDC\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex RezDeJardin = new(
        @"rez[- ]de[- ]jardin|\bRDJ\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex NumeroEtage = new(
        @"\b(?<n>\d{1,2})[ \t]*(?:er|[èe]re|[èe]me|[èe]|e)?[ \t]*[ée]tage\b|[ée]tage[ \t]*(?:n[°o][ \t]*)?(?<n2>\d{1,2})\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex BatimentLettre = new(
        @"(?<![p{L}d])b[âa]t(?:iment)?.?[ 	]*(?<l>[A-Za-z])(?![p{L}d])",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex OrdinalEnTete = new(
        @"^(?<n>\d{1,2})[ \t]*(?:er|[èe]re|[èe]me|[èe])(?![\p{L}\d])",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    /// <summary>
    /// L'adresse d'intervention, ou <c>null</c> quand la ligne « Numéro et rue » est absente
    /// ou vide : le code postal et la ville seuls ne dessinent pas une adresse.
    /// </summary>
    public static AdresseDecrite? LireAdresse(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return null;
        }

        var rue = Valeur(LigneRue, description);

        if (rue is null)
        {
            var libre = Valeur(LigneAdresseLibre, description);

            if (libre is not null)
            {
                return new AdresseDecrite(libre, null, null);
            }

            var site = AdresseSite.Match(description);

            if (!site.Success)
            {
                return null;
            }

            var cp = site.Groups["cp"].Success ? site.Groups["cp"].Value : null;
            var ville = site.Groups["ville"].Success ? site.Groups["ville"].Value.Trim() : null;

            return new AdresseDecrite(site.Groups["rue"].Value.Trim(), cp, ville);
        }

        return new AdresseDecrite(rue, Valeur(LigneCodePostal, description), Valeur(LigneVille, description));
    }

    /// <summary>L'étage et le bureau décrits, sans le bâtiment : voir <see cref="LireLieu"/>.</summary>
    public static (string? Etage, string? Bureau) LireEtageEtBureau(string? description)
    {
        var (etage, _, bureau) = LireLieu(description);

        return (etage, bureau);
    }

    /// <summary>
    /// L'étage dans le vocabulaire de la liste du formulaire (RDJ, RDC, 1er, 2ème…), le bâtiment — une lettre, comme la liste du
    /// formulaire — et le reste du texte comme bureau.
    /// </summary>
    public static (string? Etage, string? Batiment, string? Bureau) LireLieu(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return (null, null, null);
        }

        var texte = Valeur(LigneEtage, description);

        if (texte is null)
        {
            var libre = EtageDansUnePhrase.Match(description);

            if (!libre.Success)
            {
                return (null, null, null);
            }

            if (libre.Groups["rdc"].Success)
            {
                return ("RDC", null, null);
            }

            var rang = libre.Groups["n"].Value.StartsWith("premier", StringComparison.OrdinalIgnoreCase)
                ? 1
                : int.Parse(libre.Groups["n"].Value);

            return rang is >= 1 and <= 15 ? (rang == 1 ? "1er" : $"{rang}ème", null, null) : (null, null, null);
        }

        string? etage = null;
        var reste = texte;

        if (RezDeChaussee.Match(reste) is { Success: true } rdc)
        {
            etage = "RDC";
            reste = reste.Remove(rdc.Index, rdc.Length);
        }
        else if (RezDeJardin.Match(reste) is { Success: true } rdj)
        {
            etage = "RDJ";
            reste = reste.Remove(rdj.Index, rdj.Length);
        }
        else if (NumeroEtage.Match(reste) is { Success: true } num)
        {
            var n = int.Parse(
                num.Groups["n"].Success ? num.Groups["n"].Value : num.Groups["n2"].Value);

            if (n is >= 1 and <= 15)
            {
                etage = n == 1 ? "1er" : $"{n}ème";
                reste = reste.Remove(num.Index, num.Length);
            }
        }
        else if (OrdinalEnTete.Match(reste) is { Success: true } ordinal
                 && int.Parse(ordinal.Groups["n"].Value) is >= 1 and <= 15 and var rang)
        {
            etage = rang == 1 ? "1er" : $"{rang}ème";
            reste = reste.Remove(ordinal.Index, ordinal.Length);
        }

        string? batiment = null;

        if (BatimentLettre.Match(reste) is { Success: true } bat)
        {
            batiment = bat.Groups["l"].Value.ToUpperInvariant();
            reste = reste.Remove(bat.Index, bat.Length);
        }

        var bureau = Regex.Replace(reste, @"^[\s,;/\-–:]+|[\s,;/\-–:]+$", string.Empty);
        bureau = Regex.Replace(bureau, @"^(?:bureau|n[°o])\s*", string.Empty, RegexOptions.IgnoreCase).Trim();

        return (etage, batiment, bureau.Length == 0 ? null : bureau);
    }

    /// <summary>
    /// La personne à joindre sur place, quand la description la désigne : « Correspondant sur site : »
    /// puis son nom, son téléphone et son courriel, chacun sur sa ligne.
    /// </summary>
    public static (string Nom, string? Telephone, string? Courriel)? LireCorrespondant(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return null;
        }

        var m = Correspondant.Match(description);

        if (!m.Success)
        {
            return null;
        }

        var nom = m.Groups["nom"].Value.Trim();

        return nom.Length == 0
            ? null
            : (nom,
                m.Groups["tel"].Success ? m.Groups["tel"].Value.Trim() : null,
                m.Groups["mail"].Success ? m.Groups["mail"].Value.Trim() : null);
    }

    /// <summary>
    /// Le contact sur site du formulaire d'ouverture : « Contact sur site : » puis, à la ligne, « Téléphone : ». Distinct de
    /// <see cref="LireCorrespondant"/>, car ce contact est le plus souvent le bénéficiaire lui-même.
    /// </summary>
    public static (string Nom, string? Telephone, string? Courriel)? LireContactSurSite(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return null;
        }

        var m = ContactSurSite.Match(description);
        var nom = m.Success ? m.Groups["nom"].Value.Trim() : string.Empty;

        return nom.Length == 0
            ? null
            : (nom, m.Groups["tel"].Success ? m.Groups["tel"].Value.Trim() : null, null);
    }

    private static string? Valeur(Regex ligne, string texte)
    {
        var m = ligne.Match(texte);

        if (!m.Success)
        {
            return null;
        }

        var valeur = Regex.Replace(m.Groups["v"].Value, @"\s+", " ").Trim();

        return valeur.Length == 0 ? null : valeur;
    }
}
