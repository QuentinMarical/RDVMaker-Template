using RDVMaker.Core.Import;
using Xunit;

namespace RDVMaker.Tests;

public class EnTeteCfHtmlTests
{
    /// <summary>
    /// En-tête tel que Windows le dépose, avec des décalages volontairement faux : le lecteur ne
    /// doit pas s'en servir.
    /// </summary>
    private const string EnTeteRealiste =
        "Version:0.9\r\n"
        + "StartHTML:00000097\r\n"
        + "EndHTML:00099999\r\n"
        + "StartFragment:00000131\r\n"
        + "EndFragment:00099950\r\n"
        + "SourceURL:https://exemple.service-now.com/incident.do?sys_id=00000001\r\n";

    [Fact]
    public void Le_fragment_est_delimite_par_ses_marqueurs()
    {
        var brut = EnTeteRealiste
            + "<html><body><!--StartFragment--><div id=\"utile\">Numéro</div><!--EndFragment--></body></html>";

        var contenu = EnTeteCfHtml.Depouiller(brut);

        Assert.Equal("<div id=\"utile\">Numéro</div>", contenu.Html);
        Assert.False(contenu.EstVide);
    }

    [Fact]
    public void L_adresse_source_est_relevee()
    {
        var contenu = EnTeteCfHtml.Depouiller(EnTeteRealiste + "<!--StartFragment--><p>x</p><!--EndFragment-->");

        Assert.Equal(
            "https://exemple.service-now.com/incident.do?sys_id=00000001",
            contenu.AdresseSource);
        Assert.Equal("exemple.service-now.com", EnTeteCfHtml.Hote(contenu.AdresseSource));
    }

    [Fact]
    public void Un_fragment_accentue_n_est_pas_tronque()
    {
        var brut = EnTeteRealiste
            + "<html><body>Bénéficiaire à créer, unité d'œuvre, étage"
            + "<!--StartFragment--><input id=\"incident.number\" value=\"INC0000001\">"
            + "<!--EndFragment--></body></html>";

        var contenu = EnTeteCfHtml.Depouiller(brut);

        Assert.Equal("INC0000001", DocumentHtml.Analyser(contenu.Html).ValeurParId("incident.number"));
    }

    [Fact]
    public void Sans_marqueur_la_coupure_se_fait_a_la_premiere_balise()
    {
        var contenu = EnTeteCfHtml.Depouiller(EnTeteRealiste + "<div id=\"a\">x</div>");

        Assert.Equal("<div id=\"a\">x</div>", contenu.Html);
    }

    [Fact]
    public void Un_fragment_jamais_referme_va_jusqu_au_bout()
    {
        var contenu = EnTeteCfHtml.Depouiller(EnTeteRealiste + "<!--StartFragment--><p>debut");

        Assert.Equal("<p>debut", contenu.Html);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("du texte sans la moindre balise")]
    public void Une_capture_sans_balisage_rend_un_contenu_vide(string? brut)
    {
        var contenu = EnTeteCfHtml.Depouiller(brut);

        Assert.True(contenu.EstVide);
        Assert.Null(contenu.AdresseSource);
    }

    [Fact]
    public void Une_source_inconnue_du_navigateur_ne_designe_aucune_instance()
    {
        var contenu = EnTeteCfHtml.Depouiller("SourceURL:about:blank\r\n<p>x</p>");

        Assert.Null(contenu.AdresseSource);
        Assert.Null(EnTeteCfHtml.Hote(contenu.AdresseSource));
    }

    [Fact]
    public void Une_adresse_qui_n_en_est_pas_une_ne_donne_pas_d_hote()
    {
        Assert.Null(EnTeteCfHtml.Hote("pas une adresse"));
    }
}
