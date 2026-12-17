using System.Text.Json.Serialization;

namespace RDVMaker.Core.Domaine;

/// <summary>
/// Coordinateur signataire de l'invitation.
/// </summary>
public sealed class Coordinateur
{
    /// <summary>Nom complet tel qu'il se signe, « NOM Prénom ».</summary>
    public string? Nom { get; set; }

    /// <summary>Le prénom seul, quand il a été saisi à part.</summary>
    public string? Prenom { get; set; }

    public string? Telephone { get; set; }

    /// <summary>Numéro de serveur vocal interactif du plateau.</summary>
    public string? Svi { get; set; }

    /// <summary>
    /// Courriel professionnel du coordinateur : il figure dans la signature et sert d'organisateur
    /// dans le fichier .ics.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>Site web affiché en toutes lettres et rendu cliquable dans l'invitation.</summary>
    public string? SiteWeb { get; set; }

    /// <summary>Assemble le nom complet signé, « NOM Prénom » ; <c>null</c> quand les deux sont vides.</summary>
    public static string? Composer(string? nom, string? prenom)
    {
        var complet = $"{nom?.Trim()} {prenom?.Trim()}".Trim();

        return complet.Length == 0 ? null : complet;
    }

    /// <summary>
    /// Défait <see cref="Composer"/> pour réafficher les deux champs. Quand le prénom est connu et termine le nom complet, le nom est
    /// ce qui le précède : un nom composé en minuscules (« De la Fontaine Éloïse ») ne se devine pas. Sinon — signature enregistrée avant
    /// que le prénom ait son champ —, la règle de <see cref="DecouperLeNom"/> s'applique.
    /// </summary>
    public static (string Nom, string Prenom) Separer(string? nomComplet, string? prenom)
    {
        var complet = nomComplet?.Trim() ?? string.Empty;
        var seul = prenom?.Trim() ?? string.Empty;

        if (seul.Length > 0)
        {
            return complet.EndsWith(' ' + seul, StringComparison.OrdinalIgnoreCase)
                ? (complet[..^seul.Length].Trim(), seul)
                : (complet.Equals(seul, StringComparison.OrdinalIgnoreCase) ? string.Empty : complet, seul);
        }

        var (prenomDevine, nomDevine) = DecouperLeNom(complet);

        return prenomDevine.Length == 0 ? (complet, string.Empty) : (nomDevine, prenomDevine);
    }

    /// <summary>
    /// Sépare « NOM Prénom » : les mots entièrement en capitales forment le nom, les autres le prénom ; sans cette marque (« Marie Dupont »,
    /// ou tout en capitales), le premier mot est le nom, comme dans le champ « Affecté à ».
    /// </summary>
    public static (string Prenom, string Nom) DecouperLeNom(string? nomComplet)
    {
        var mots = (nomComplet ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (mots.Length < 2)
        {
            return (string.Empty, string.Empty);
        }

        bool EnCapitales(string mot) => mot.Any(char.IsLetter) && mot == mot.ToUpperInvariant();

        var capitales = mots.Where(EnCapitales).ToArray();
        var autres = mots.Where(m => !EnCapitales(m)).ToArray();

        return capitales.Length > 0 && autres.Length > 0
            ? (string.Join(' ', autres), string.Join(' ', capitales))
            : (string.Join(' ', mots.Skip(1)), mots[0]);
    }

    /// <summary>
    /// Chemin complet de l'image jointe à la signature, résolu depuis le dossier de l'application
    /// où elle a été recopiée — un déplacement de l'original ne la fait donc pas disparaître.
    /// </summary>
    [JsonIgnore]
    public string? CheminImage { get; set; }

    /// <summary>Calculée : elle se déduit des autres champs, l'écrire sur disque n'apprend rien.</summary>
    [JsonIgnore]
    public bool EstVide =>
        string.IsNullOrWhiteSpace(Nom)
        && string.IsNullOrWhiteSpace(Prenom)
        && string.IsNullOrWhiteSpace(Telephone)
        && string.IsNullOrWhiteSpace(Svi)
        && string.IsNullOrWhiteSpace(Email)
        && string.IsNullOrWhiteSpace(SiteWeb);

    /// <summary>
    /// Coordonnées téléphoniques condensées sur une ligne, sous la forme « 06 00 00 00 00 /
    /// SVI : 01 00 00 00 00 ».
    /// </summary>
    public string LigneContact()
    {
        var tel = Telephone?.Trim();
        var svi = Svi?.Trim();

        if (string.IsNullOrEmpty(svi))
        {
            return tel ?? string.Empty;
        }

        return string.IsNullOrEmpty(tel)
            ? $"SVI : {svi}"
            : $"{tel} / SVI : {svi}";
    }
}
