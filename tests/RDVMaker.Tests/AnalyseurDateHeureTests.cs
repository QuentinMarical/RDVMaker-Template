using RDVMaker.Core.Infrastructure;
using Xunit;

namespace RDVMaker.Tests;

public class AnalyseurDateHeureTests
{
    [Fact]
    public void Lit_le_format_de_reference()
    {
        Assert.True(AnalyseurDateHeure.TryAnalyser("03/08/2026 14:30:00", out var date));
        Assert.Equal(new DateTime(2026, 8, 3, 14, 30, 0), date);
    }

    [Theory]
    [InlineData("03/08/2026 14:30")]
    [InlineData("03/08/2026 9:05")]
    [InlineData("03-08-2026 14:30")]
    [InlineData("2026-08-03 14:30")]
    public void Tolere_les_variantes_rencontrees_dans_un_copier_coller(string saisie)
    {
        Assert.True(AnalyseurDateHeure.TryAnalyser(saisie, out _));
    }

    [Fact]
    public void Tolere_les_espaces_surnumeraires_et_insecables()
    {
        Assert.True(AnalyseurDateHeure.TryAnalyser("  03/08/2026  14:30:00 ", out var date));
        Assert.Equal(new DateTime(2026, 8, 3, 14, 30, 0), date);
    }

    [Fact]
    public void Une_date_seule_est_acceptee_a_minuit()
    {
        Assert.True(AnalyseurDateHeure.TryAnalyser("03/08/2026", out var date));
        Assert.Equal(new DateTime(2026, 8, 3, 0, 0, 0), date);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("pas une date")]
    [InlineData("32/13/2026 14:30")]
    public void Refuse_ce_qui_n_est_pas_une_date(string? saisie)
    {
        Assert.False(AnalyseurDateHeure.TryAnalyser(saisie, out _));
    }

    [Fact]
    public void Le_jour_precede_le_mois_comme_en_France()
    {
        Assert.True(AnalyseurDateHeure.TryAnalyser("03/08/2026 10:00", out var date));
        Assert.Equal(8, date.Month);
        Assert.Equal(3, date.Day);
    }

    [Fact]
    public void Formater_produit_une_saisie_relisible_par_l_analyseur()
    {
        var origine = new DateTime(2026, 12, 24, 8, 5, 30);

        Assert.True(AnalyseurDateHeure.TryAnalyser(AnalyseurDateHeure.Formater(origine), out var relue));
        Assert.Equal(origine, relue);
    }
}
