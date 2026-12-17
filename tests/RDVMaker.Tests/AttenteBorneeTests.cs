using RDVMaker.Core.Infrastructure;
using Xunit;

namespace RDVMaker.Tests;

public sealed class AttenteBorneeTests
{
    [Fact]
    public async Task Une_tache_deja_terminee_est_rendue_tout_de_suite()
    {
        Assert.True(await AttenteBornee.TermineeAvantAsync(Task.CompletedTask, TimeSpan.FromSeconds(30)));
    }

    [Fact]
    public async Task Une_tache_qui_ne_finit_pas_expire_au_bout_du_delai()
    {
        var jamais = new TaskCompletionSource();

        Assert.False(await AttenteBornee.TermineeAvantAsync(jamais.Task, TimeSpan.FromMilliseconds(50)));
    }

    [Fact]
    public async Task Une_tache_qui_finit_dans_le_delai_est_rendue()
    {
        var plusTard = new TaskCompletionSource();
        _ = Task.Run(async () =>
        {
            await Task.Delay(30);
            plusTard.SetResult();
        });

        Assert.True(await AttenteBornee.TermineeAvantAsync(plusTard.Task, TimeSpan.FromSeconds(10)));
    }
}
