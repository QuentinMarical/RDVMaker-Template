using RDVMaker.Core.Domaine;
using RDVMaker.Core.Referentiels;
using Xunit;

namespace RDVMaker.Tests;

public class ListeTelephonesTests
{
    [Theory]
    [InlineData("0612345678, 0698765432")]
    [InlineData("0612345678; 0698765432")]
    [InlineData("0612345678 / 0698765432")]
    [InlineData("0612345678  ;   0698765432")]
    [InlineData("0612345678\n0698765432")]

    [InlineData("0612345678\r\n0698765432")]
    [InlineData("0612345678\r0698765432")]
    public void Les_separateurs_usuels_sont_tous_acceptes(string saisie)
    {
        Assert.Equal("06 12 34 56 78 / 06 98 76 54 32", ListeTelephones.Normaliser(saisie));
    }

    [Fact]
    public void Chaque_numero_est_ramene_au_format_courant()
    {
        Assert.Equal(
            "06 12 34 56 78 / 02 34 56 78 90",
            ListeTelephones.Normaliser("+33 6 12 34 56 78 / 02.34.56.78.90"));
    }

    [Fact]
    public void Le_meme_numero_ecrit_de_deux_facons_n_apparait_qu_une_fois()
    {
        Assert.Equal(
            "06 12 34 56 78",
            ListeTelephones.Normaliser("+33612345678 / 06 12 34 56 78"));
    }

    [Fact]
    public void Un_numero_unique_ne_gagne_pas_de_separateur()
    {
        Assert.Equal("06 12 34 56 78", ListeTelephones.Normaliser("0612345678"));
    }

    [Fact]
    public void Une_saisie_non_reconnue_est_rendue_intacte()
    {
        Assert.Equal(
            "06 12 34 56 78 poste 42",
            ListeTelephones.Normaliser("06 12 34 56 78 poste 42"));
    }

    [Fact]
    public void Une_saisie_mixte_conserve_ce_qui_n_est_pas_reconnu()
    {
        Assert.Equal(
            "06 12 34 56 78 / 02 34 56 78 90 poste 15",
            ListeTelephones.Normaliser("0612345678, 02 34 56 78 90 poste 15"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("  ,  ;  ")]
    public void Une_saisie_vide_ou_sans_numero_ne_donne_rien(string? saisie)
    {
        Assert.Equal(string.Empty, ListeTelephones.Normaliser(saisie));
    }

    [Fact]
    public void Le_decoupage_rend_les_numeros_dans_l_ordre_de_saisie()
    {
        Assert.Equal(
            new[] { "0612345678", "0698765432", "0234567890" },
            ListeTelephones.Decouper("0612345678 / 0698765432, 0234567890"));
    }

    [Fact]
    public void La_recomposition_ignore_les_champs_vides()
    {
        Assert.Equal("06 12 34 56 78", ListeTelephones.Recomposer("0612345678", null));
        Assert.Equal("06 12 34 56 78", ListeTelephones.Recomposer(null, "0612345678"));
        Assert.Equal(string.Empty, ListeTelephones.Recomposer(null, null));
    }
}
