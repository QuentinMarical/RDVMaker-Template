using System.Globalization;
using System.Text;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Modeles;

namespace RDVMaker.Core.Export;

/// <summary>La fiche d'intervention à imprimer : une page HTML que le navigateur imprime ou enregistre en PDF.</summary>
public static class FicheImprimable
{
    private static readonly CultureInfo CultureFr = CultureInfo.GetCultureInfo("fr-FR");

    /// <summary>Le dossier temporaire où les fiches à imprimer sont écrites.</summary>
    public static string DossierParDefaut => Path.Combine(Path.GetTempPath(), "rdvmaker-fiches");

    /// <summary>Ce que le technicien relit avant d'imprimer : l'objet, la date et le lieu, une ligne chacun.</summary>
    /// <param name="modele">Le modèle de l'invitation.</param>
    /// <param name="intervention">L'intervention.</param>
    /// <returns>Les lignes non vides, séparées par des fins de ligne.</returns>
    public static string Resume(ModeleInvitation modele, Intervention intervention)
    {
        ArgumentNullException.ThrowIfNull(modele);
        ArgumentNullException.ThrowIfNull(intervention);

        string[] lignes =
        [
            modele.GenererObjet(intervention),
            string.Format(CultureFr, "{0:dddd d MMMM yyyy}, de {0:HH'h'mm} à {1:HH'h'mm}", intervention.DateDebut, intervention.DateFin),
            modele.GenererLieu(intervention),
        ];

        return string.Join(Environment.NewLine, lignes.Where(l => !string.IsNullOrWhiteSpace(l)));
    }

    /// <summary>Écrit la fiche dans un dossier et rend son chemin.</summary>
    /// <param name="modele">Le modèle de l'invitation.</param>
    /// <param name="intervention">L'intervention.</param>
    /// <param name="dossier">Le dossier ; <see cref="DossierParDefaut"/> quand il est omis.</param>
    /// <returns>Le chemin du fichier HTML écrit.</returns>
    /// <exception cref="IOException">Le dossier ou le fichier n'a pas pu être écrit.</exception>
    /// <exception cref="UnauthorizedAccessException">Le dossier est en lecture seule.</exception>
    public static string Ecrire(ModeleInvitation modele, Intervention intervention, string? dossier = null)
    {
        ArgumentNullException.ThrowIfNull(modele);
        ArgumentNullException.ThrowIfNull(intervention);

        dossier ??= DossierParDefaut;
        Directory.CreateDirectory(dossier);

        var chemin = Path.Combine(dossier, Path.ChangeExtension(FicheIntervention.NomFichierPropose(intervention), ".html"));
        File.WriteAllText(chemin, modele.GenererFiche(intervention), new UTF8Encoding(true));

        return chemin;
    }
}
