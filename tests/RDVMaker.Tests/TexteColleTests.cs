using RDVMaker.Core.Import;
using Xunit;

namespace RDVMaker.Tests;

public class TexteColleTests
{
    [Theory]
    [InlineData("a\r\nb\r\nc")]
    [InlineData("a\nb\nc")]
    [InlineData("a\rb\rc")]
    public void Les_trois_fins_de_ligne_donnent_le_meme_decoupage(string texte)
    {
        Assert.Equal(new[] { "a", "b", "c" }, TexteColle.Analyser(texte).Lignes);
    }

    [Fact]
    public void Les_lignes_vides_sont_conservees()
    {
        Assert.Equal(5, TexteColle.Analyser("a\r\n\r\n\r\nb\r\nc").Lignes.Count);
    }

    [Fact]
    public void La_valeur_est_la_ligne_situee_apres_le_libelle()
    {
        var texte = TexteColle.Analyser("Numéro\r\neINC12624111\r\nDemandeur\r\nLAMBERT Pascal - ZZ9999");

        Assert.Equal("eINC12624111", texte.Valeur("Numéro", 1, 1, false, out _));
        Assert.Equal("LAMBERT Pascal - ZZ9999", texte.Valeur("Demandeur", 1, 1, false, out _));
    }

    [Fact]
    public void Un_grand_decalage_compte_les_lignes_vides()
    {
        var texte = TexteColle.Analyser("Repère\r\n\r\n\r\nvaleur");

        Assert.Equal("valeur", texte.Valeur("Repère", 3, 1, false, out _));
        Assert.Null(texte.Valeur("Repère", 1, 1, false, out _));
    }

    [Fact]
    public void Sauter_les_lignes_vides_change_le_comptage()
    {
        var texte = TexteColle.Analyser("Repère\r\n\r\n\r\nvaleur");

        Assert.Equal("valeur", texte.Valeur("Repère", 1, 1, true, out _));
    }

    [Fact]
    public void La_correspondance_exacte_prime_sur_l_approchee()
    {
        var texte = TexteColle.Analyser(" Site d'arrivée\r\nMONTIVILLIERS\r\nSite\r\nROUEN");

        Assert.Equal("ROUEN", texte.Valeur("Site", 1, 1, false, out var approche));
        Assert.False(approche);

        Assert.Equal("MONTIVILLIERS", texte.Valeur(" Site d'arrivée", 1, 1, false, out _));
    }

    [Fact]
    public void Un_libelle_qui_a_bouge_est_retrouve_mais_signale()
    {
        var texte = TexteColle.Analyser("NIVEAU DE TRAITEMENT\r\nPDT03");

        Assert.Equal("PDT03", texte.Valeur("Niveau de traitement", 1, 1, false, out var approche));
        Assert.True(approche);
    }

    [Fact]
    public void L_occurrence_permet_de_viser_la_seconde_apparition()
    {
        var texte = TexteColle.Analyser("Téléphone\r\n01 23 45 67 89\r\nTéléphone\r\n07 62 26 84 68");

        Assert.Equal("01 23 45 67 89", texte.Valeur("Téléphone", 1, 1, false, out _));
        Assert.Equal("07 62 26 84 68", texte.Valeur("Téléphone", 1, 2, false, out _));
        Assert.Null(texte.Valeur("Téléphone", 1, 3, false, out _));
    }

    [Fact]
    public void Un_decalage_au_dela_de_la_fin_ne_rend_rien()
    {
        var texte = TexteColle.Analyser("Numéro\r\neINC1");

        Assert.Null(texte.Valeur("Numéro", 40, 1, false, out _));
    }

    [Fact]
    public void Une_valeur_vide_vaut_absence()
    {
        var texte = TexteColle.Analyser("Numéro\r\n   \r\nsuite");

        Assert.Null(texte.Valeur("Numéro", 1, 1, false, out _));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("une seule ligne")]
    public void Une_capture_trop_courte_n_est_pas_exploitable(string? texte)
    {
        Assert.False(TexteColle.Analyser(texte).EstExploitable);
    }

    [Fact]
    public void Un_libelle_absent_ne_rend_rien()
    {
        var texte = TexteColle.Analyser("Numéro\r\neINC1");

        Assert.Equal(-1, texte.Trouver("Inexistant", 1, out _));
        Assert.Null(texte.Valeur("Inexistant", 1, 1, false, out _));
        Assert.Null(texte.Valeur(null, 1, 1, false, out _));
    }
}
