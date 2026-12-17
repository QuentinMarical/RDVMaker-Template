namespace RDVMaker.Core.Infrastructure;

/// <summary>
/// Décodage des lignes de commande telles que le registre Windows les enregistre pour l'ouverture
/// d'un type de fichier ou d'un protocole.
/// </summary>
public static class CommandeShell
{
    /// <summary>
    /// Extrait le chemin de l'exécutable d'une ligne de commande du registre. Retourne <c>null</c>
    /// si la ligne ne permet pas de l'identifier.
    /// </summary>
    public static string? ExtraireExecutable(string? ligne)
    {
        if (string.IsNullOrWhiteSpace(ligne))
        {
            return null;
        }

        ligne = ligne.Trim();

        if (ligne[0] == '"')
        {
            var fin = ligne.IndexOf('"', 1);
            return fin > 1 ? ligne[1..fin] : null;
        }

        var espace = ligne.IndexOf(' ');
        var executable = espace < 0 ? ligne : ligne[..espace];

        return executable.Length > 0 ? executable : null;
    }
}
