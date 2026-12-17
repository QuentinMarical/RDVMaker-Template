using RDVMaker.Core.Domaine;
using RDVMaker.Core.Import;
using Xunit;

namespace RDVMaker.Tests;

public class IdentiteFicheTests
{
    private static Intervention Fiche(string ticket, string? compte = "CLIENTA") => new() { Ticket = ticket, Compte = compte };

    [Fact]
    public void Un_numero_retape_par_dessus_la_fiche_chargee_ne_fait_pas_passer_l_autre_fiche_pour_la_meme()
    {
        Assert.False(IdentiteFiche.EstLaMeme(Fiche("eSCTASK0000001"), Fiche("eSCTASK0000002"), "eSCTASK0000002"));
    }

    [Fact]
    public void La_relecture_de_la_meme_fiche_la_reconnait_meme_si_le_numero_a_ete_retouche()
    {
        Assert.True(IdentiteFiche.EstLaMeme(Fiche("eSCTASK0000001"), Fiche("ESCTASK0000001"), "autre chose"));
    }

    [Fact]
    public void Sans_fiche_importee_le_formulaire_fait_reference()
    {
        Assert.True(IdentiteFiche.EstLaMeme(null, Fiche("eSCTASK0000001"), " eSCTASK0000001 "));
        Assert.False(IdentiteFiche.EstLaMeme(null, Fiche("eSCTASK0000001"), "eSCTASK0000009"));
        Assert.False(IdentiteFiche.EstLaMeme(null, Fiche("eSCTASK0000001"), null));
    }

    [Fact]
    public void Un_meme_numero_dans_deux_instances_font_deux_fiches()
    {
        Assert.False(IdentiteFiche.EstLaMeme(Fiche("T0001", "CLIENTA"), Fiche("T0001", "CLIENTB"), "T0001"));
        Assert.True(IdentiteFiche.EstLaMeme(Fiche("T0001", null), Fiche("T0001", "CLIENTB"), "T0001"));
    }

    [Fact]
    public void Une_capture_sans_ticket_n_est_jamais_une_relecture()
    {
        Assert.False(IdentiteFiche.EstLaMeme(Fiche("T0001"), Fiche(""), ""));
        Assert.False(IdentiteFiche.EstLaMeme(null, Fiche(" "), " "));
    }
}
