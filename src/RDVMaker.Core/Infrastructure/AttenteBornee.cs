namespace RDVMaker.Core.Infrastructure;

/// <summary>Attend une tâche pendant un temps borné, sans laisser le minuteur d'expiration courir après elle.</summary>
public static class AttenteBornee
{
    /// <summary>Attend la tâche au plus <paramref name="delai"/> ; rend <c>true</c> si elle s'est terminée dans ce délai.</summary>
    /// <param name="tache">La tâche attendue.</param>
    /// <param name="delai">Le temps accordé.</param>
    public static async Task<bool> TermineeAvantAsync(Task tache, TimeSpan delai)
    {
        ArgumentNullException.ThrowIfNull(tache);

        using var annulation = new CancellationTokenSource();
        var minuterie = Task.Delay(delai, annulation.Token);

        if (await Task.WhenAny(tache, minuterie) != tache)
        {
            return false;
        }

        await annulation.CancelAsync();

        return true;
    }
}
