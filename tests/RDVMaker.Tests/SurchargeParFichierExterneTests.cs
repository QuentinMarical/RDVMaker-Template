using RDVMaker.Core.Infrastructure;
using RDVMaker.Core.Modeles;
using Xunit;

namespace RDVMaker.Tests;

/// <summary>
/// La surcharge par fichier externe est <b>la</b> façon d'adapter le message sans recompiler : un
/// gabarit ou un référentiel déposé à côté de l'exécutable remplace la version intégrée.
/// </summary>
public class SurchargeParFichierExterneTests
{
    private static string CheminTemporaire() =>
        Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}.txt");

    [Fact]
    public void Un_fichier_externe_lisible_remplace_la_version_integree()
    {
        var chemin = CheminTemporaire();

        try
        {
            File.WriteAllText(chemin, "Objet personnalise : {{Ticket}}");

            var contenu = ChargeurRessource.Lire(chemin, ModeleInvitation.RessourceObjet);

            Assert.Equal("Objet personnalise : {{Ticket}}", contenu);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Un_fichier_externe_absent_laisse_la_version_integree()
    {
        var contenu = ChargeurRessource.Lire(CheminTemporaire(), ModeleInvitation.RessourceObjet);

        Assert.Equal(ChargeurRessource.LireEmbarquee(ModeleInvitation.RessourceObjet), contenu);
    }

    [Fact]
    public void Un_fichier_externe_vide_laisse_la_version_integree_et_le_dit()
    {
        var chemin = CheminTemporaire();

        try
        {
            File.WriteAllText(chemin, "   \r\n  ");

            var contenu = ChargeurRessource.Lire(chemin, ModeleInvitation.RessourceObjet);

            Assert.Equal(ChargeurRessource.LireEmbarquee(ModeleInvitation.RessourceObjet), contenu);
            Assert.Contains(ChargeurRessource.Avertissements, a => a.Contains(chemin, StringComparison.Ordinal));
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Un_fichier_externe_verrouille_laisse_la_version_integree_et_le_dit()
    {
        var chemin = CheminTemporaire();

        try
        {
            File.WriteAllText(chemin, "Objet personnalise");

            using (File.Open(chemin, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                var contenu = ChargeurRessource.Lire(chemin, ModeleInvitation.RessourceObjet);

                Assert.Equal(ChargeurRessource.LireEmbarquee(ModeleInvitation.RessourceObjet), contenu);
                Assert.Contains(ChargeurRessource.Avertissements, a => a.Contains(chemin, StringComparison.Ordinal));
            }
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Les_accents_d_un_fichier_externe_sont_preserves()
    {
        var chemin = CheminTemporaire();

        try
        {
            File.WriteAllText(chemin, "Bâtiment, étage et bureau — à préciser");

            Assert.Equal(
                "Bâtiment, étage et bureau — à préciser",
                ChargeurRessource.Lire(chemin, ModeleInvitation.RessourceObjet));
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Theory]
    [InlineData(ModeleInvitation.RessourceObjet)]
    [InlineData(ModeleInvitation.RessourceCorpsTexte)]
    [InlineData(ModeleInvitation.RessourceCorpsHtml)]
    [InlineData(ModeleInvitation.RessourceFiche)]
    public void Chaque_gabarit_embarque_est_present_et_non_vide(string ressource)
    {
        Assert.False(string.IsNullOrWhiteSpace(ChargeurRessource.LireEmbarquee(ressource)));
    }

    [Fact]
    public void Une_ressource_embarquee_absente_est_une_erreur_franche()
    {
        var exception = Assert.Throws<InvalidOperationException>(
            () => ChargeurRessource.LireEmbarquee("RDVMaker.Ressources.inexistante.txt"));

        Assert.Contains("inexistante.txt", exception.Message);
    }

    [Fact]
    public void Un_meme_avertissement_n_est_pas_repete()
    {
        var message = $"Avertissement de test {Guid.NewGuid():N}";

        ChargeurRessource.Avertir(message);
        ChargeurRessource.Avertir(message);

        Assert.Single(ChargeurRessource.Avertissements, a => a == message);
    }

    [Fact]
    public void Un_avertissement_preleve_ne_l_est_pas_deux_fois()
    {
        var message = $"Avertissement de test {Guid.NewGuid():N}";

        ChargeurRessource.Avertir(message);

        Assert.Contains(message, ChargeurRessource.Prelever());
        Assert.DoesNotContain(message, ChargeurRessource.Prelever());
    }

    [Fact]
    public void Un_avertissement_preleve_reste_consultable_dans_le_diagnostic()
    {
        var message = $"Avertissement de test {Guid.NewGuid():N}";

        ChargeurRessource.Avertir(message);
        ChargeurRessource.Prelever();

        Assert.Contains(message, ChargeurRessource.Avertissements);
    }

    [Fact]
    public void Un_incident_qui_se_reproduit_apres_affichage_est_signale_de_nouveau()
    {
        var message = $"Avertissement de test {Guid.NewGuid():N}";

        ChargeurRessource.Avertir(message);
        ChargeurRessource.Prelever();
        ChargeurRessource.Avertir(message);

        Assert.Contains(message, ChargeurRessource.Prelever());
    }

    [Fact]
    public void Les_fichiers_de_donnees_vivent_tous_dans_le_dossier_de_donnees()
    {
        foreach (var fichier in new[]
                 {
                     CheminsApplication.FichierParametres,
                     CheminsApplication.FichierSites,
                     CheminsApplication.FichierJournal,
                     CheminsApplication.FichierBrouillon,
                 })
        {
            Assert.Equal(
                Path.TrimEndingDirectorySeparator(CheminsApplication.DossierDonnees),
                Path.TrimEndingDirectorySeparator(Path.GetDirectoryName(fichier)!));
        }
    }

    [Fact]
    public void Le_dossier_de_donnees_est_toujours_un_chemin_absolu()
    {
        Assert.True(Path.IsPathFullyQualified(CheminsApplication.DossierDonnees));
        Assert.True(Path.IsPathFullyQualified(CheminsApplication.DossierApplication));
    }

    [Fact]
    public void Les_dossiers_de_surcharge_sont_relatifs_a_l_executable()
    {
        Assert.StartsWith(CheminsApplication.DossierApplication, CheminsApplication.DossierModeles);
        Assert.StartsWith(CheminsApplication.DossierApplication, CheminsApplication.DossierReferentiels);
    }

    [Fact]
    public void Le_brouillon_porte_l_extension_des_fiches()
    {
        Assert.EndsWith(".rdvi", CheminsApplication.FichierBrouillon);
    }
}
