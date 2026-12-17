using RDVMaker.Core.Import;
using RDVMaker.Core.Referentiels;
using Xunit;

namespace RDVMaker.Tests;

public class ComptesEtTechniciensTests
{
    private static readonly CatalogueComptes Comptes = CatalogueComptes.ChargerEmbarque();

    [Theory]
    [InlineData("INC0000001", "Société Exemple")]
    [InlineData("sctask0000001", "Société Exemple")]
    [InlineData("EXINC0000001", "Entité Exemple")]
    [InlineData("EXSCTASK0000001", "Entité Exemple")]
    public void Le_compte_se_deduit_du_plus_long_prefixe_du_ticket(string ticket, string attendu)
    {
        Assert.Equal([attendu], Comptes.ComptesPossibles(ticket));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ABC0000001")]
    public void Un_prefixe_inconnu_ne_designe_aucun_compte(string ticket)
    {
        Assert.Empty(Comptes.ComptesPossibles(ticket));
    }

    [Fact]
    public void Le_compte_deduit_est_nul_quand_il_est_deja_choisi()
    {
        Assert.Null(Comptes.CompteDeduit("INC0000001", "Société Exemple"));
        Assert.Equal("Entité Exemple", Comptes.CompteDeduit("EXINC0000001", "Société Exemple"));
    }

    [Fact]
    public void Chaque_compte_nomme_son_identifiant()
    {
        Assert.Equal("Nom, prénom et Matricule", Comptes.LibelleIdentite("Société Exemple"));
        Assert.Equal("Nom, prénom et Identifiant", Comptes.LibelleIdentite("Entité Exemple"));
        Assert.Equal("Nom, prénom et Matricule", Comptes.LibelleIdentite(null));
    }

    [Theory]
    [InlineData("INC0000001", "incident")]
    [InlineData("SCTASK0000001", "sc_task")]
    [InlineData("RITM0000001", "sc_req_item")]
    [InlineData("EXINC0000001", "incident")]
    [InlineData("XYZ0000001", null)]
    public void La_table_se_deduit_de_la_fin_des_lettres_de_tete(string ticket, string? attendu)
    {
        Assert.Equal(attendu, AdresseFiche.TablePour(ticket));
    }

    [Fact]
    public void L_instance_d_un_ticket_se_trouve_par_son_compte()
    {
        var catalogue = CatalogueExtraction.ChargerEmbarque();

        Assert.Equal("exemple.service-now.com", AdresseFiche.InstancePour(catalogue, Comptes, "INC0000001"));
        Assert.Equal("entite.exemple.service-now.com", AdresseFiche.InstancePour(catalogue, Comptes, "EXINC0000001"));
    }

    [Theory]
    [InlineData("MARTIN Claire - A12345", "MARTIN", "Claire", "A12345")]
    [InlineData("MARTIN Claire | A12345", "MARTIN", "Claire", "A12345")]
    [InlineData("MARTIN Claire", "MARTIN", "Claire", null)]
    public void L_affectation_se_lit_dans_le_texte_du_champ(string affiche, string nom, string prenom, string? matricule)
    {
        var lue = AffectationLue.DepuisAffichage(affiche);

        Assert.NotNull(lue);
        Assert.Equal(nom, lue!.Nom);
        Assert.Equal(prenom, lue.Prenom);
        Assert.Equal(matricule, lue.Matricule);
    }

    [Fact]
    public void Un_technicien_sans_courriel_valide_est_refuse()
    {
        Assert.NotNull(ControleListes.Technicien(new Technicien { Nom = "MARTIN", Prenom = "Claire", Courriel = "claire.martin" }));
        Assert.NotNull(ControleListes.Technicien(new Technicien { Nom = "", Courriel = "claire.martin@exemple.fr" }));
        Assert.Null(ControleListes.Technicien(new Technicien { Nom = "MARTIN", Prenom = "Claire", Courriel = "claire.martin@exemple.fr" }));
    }

    [Fact]
    public void Un_technicien_se_retrouve_par_son_matricule_dans_le_champ_affecte_a()
    {
        var liste = new ReferentielTechniciens();
        liste.Ajouter(new Technicien { Nom = "MARTIN", Prenom = "Claire", Matricule = "A12345", Courriel = "claire.martin@exemple.fr" });
        liste.Ajouter(new Technicien { Nom = "LEROY", Prenom = "Alex", Matricule = "B54321", Courriel = "alex.leroy@exemple.fr" });

        Assert.Equal("MARTIN Claire", liste.TrouverParAffectation("MARTIN Claire - A12345")?.Affichage);
        Assert.Null(liste.TrouverParAffectation("DURAND Camille - Z00000"));
    }

    [Fact]
    public void Un_doublon_de_technicien_est_refuse()
    {
        var liste = new ReferentielTechniciens();

        Assert.True(liste.Ajouter(new Technicien { Nom = "MARTIN", Prenom = "Claire", Courriel = "claire.martin@exemple.fr" }));
        Assert.False(liste.Ajouter(new Technicien { Nom = "martin", Prenom = "claire", Courriel = "autre@exemple.fr" }));
    }
}
