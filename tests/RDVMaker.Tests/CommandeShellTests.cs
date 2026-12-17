using RDVMaker.Core.Infrastructure;
using Xunit;

namespace RDVMaker.Tests;

public class CommandeShellTests
{
    [Theory]
    [InlineData(
        "\"C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe\" --single-argument %1",
        "C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe")]
    [InlineData(
        "\"C:\\Program Files\\Mozilla Firefox\\firefox.exe\" -osint -url \"%1\"",
        "C:\\Program Files\\Mozilla Firefox\\firefox.exe")]
    [InlineData(
        "\"C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe\" --single-argument %1",
        "C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe")]
    public void L_executable_est_extrait_de_la_ligne_de_commande(string ligne, string attendu)
    {
        Assert.Equal(attendu, CommandeShell.ExtraireExecutable(ligne));
    }

    [Fact]
    public void Un_chemin_sans_guillemets_s_arrete_au_premier_argument()
    {
        Assert.Equal(
            "C:\\Windows\\System32\\rundll32.exe",
            CommandeShell.ExtraireExecutable("C:\\Windows\\System32\\rundll32.exe url.dll,FileProtocolHandler %l"));
    }

    [Fact]
    public void Un_chemin_seul_est_rendu_tel_quel()
    {
        Assert.Equal("iexplore.exe", CommandeShell.ExtraireExecutable("iexplore.exe"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\"")]
    [InlineData("\"\"")]
    public void Une_ligne_vide_ou_tronquee_ne_donne_pas_d_executable(string? ligne)
    {
        Assert.Null(CommandeShell.ExtraireExecutable(ligne));
    }
}
