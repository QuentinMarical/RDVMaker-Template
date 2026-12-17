using System.Text;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Export;
using RDVMaker.Core.Infrastructure;
using RDVMaker.Core.Parametres;
using RDVMaker.Core.Referentiels;
using Xunit;

namespace RDVMaker.Tests;

/// <summary>Les fichiers d'état de l'application ne doivent jamais rester à moitié remplacés.</summary>
public class EcritureAtomiqueTests
{
    private static string CheminTemporaire(string extension = ".json") =>
        Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}{extension}");

    [Fact]
    public void Le_contenu_ecrit_est_relu_a_l_identique()
    {
        var chemin = CheminTemporaire();

        try
        {
            EcritureAtomique.Ecrire(chemin, "Bâtiment C, 2ème étage");

            Assert.Equal("Bâtiment C, 2ème étage", File.ReadAllText(chemin, Encoding.UTF8));
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Une_reecriture_remplace_entierement_la_version_precedente()
    {
        var chemin = CheminTemporaire();

        try
        {
            EcritureAtomique.Ecrire(chemin, "une première version, plus longue que la suivante");
            EcritureAtomique.Ecrire(chemin, "courte");

            Assert.Equal("courte", File.ReadAllText(chemin, Encoding.UTF8));
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Le_dossier_manquant_est_cree()
    {
        var dossier = Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}");
        var chemin = Path.Combine(dossier, "settings.json");

        try
        {
            EcritureAtomique.Ecrire(chemin, "{}");

            Assert.True(File.Exists(chemin));
        }
        finally
        {
            Directory.Delete(dossier, recursive: true);
        }
    }

    [Fact]
    public void Aucun_fichier_temporaire_ne_subsiste_apres_l_ecriture()
    {
        var dossier = Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}");
        var chemin = Path.Combine(dossier, "journal.json");

        try
        {
            EcritureAtomique.Ecrire(chemin, "[]");
            EcritureAtomique.Ecrire(chemin, "[1]");

            Assert.Equal(new[] { chemin }, Directory.GetFiles(dossier));
        }
        finally
        {
            Directory.Delete(dossier, recursive: true);
        }
    }

    [Fact]
    public void Un_echec_de_substitution_ne_laisse_pas_de_temporaire()
    {
        var dossier = Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}");
        Directory.CreateDirectory(dossier);

        var chemin = Path.Combine(dossier, "sites.json");

        try
        {
            using (var occupant = File.Create(chemin))
            {
                Assert.ThrowsAny<UnauthorizedAccessException>(
                    () => EcritureAtomique.Ecrire(chemin, "{}"));
            }

            Assert.Equal(new[] { chemin }, Directory.GetFiles(dossier));
        }
        finally
        {
            Directory.Delete(dossier, recursive: true);
        }
    }

    [Fact]
    public void Une_fiche_reecrite_plus_courte_ne_garde_rien_de_la_precedente()
    {
        var chemin = CheminTemporaire(FicheIntervention.Extension);

        try
        {
            var longue = new Intervention
            {
                Ticket = "e12345678",
                DescriptionMission = new string('X', 4000),
            };

            FicheIntervention.Enregistrer(longue, chemin);
            FicheIntervention.Enregistrer(new Intervention { Ticket = "e12345678" }, chemin);

            var relue = FicheIntervention.Lire(chemin, out var erreur);

            Assert.Null(erreur);
            Assert.NotNull(relue);
            Assert.Null(relue!.DescriptionMission);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Les_parametres_se_relisent_apres_reecriture()
    {
        var chemin = CheminTemporaire();

        try
        {
            var parametres = ParametresUtilisateur.Charger(chemin);
            parametres.CoordinateurNom = "MARTIN Claire";
            Assert.True(parametres.Enregistrer());

            parametres.CoordinateurNom = "MARTIN Camille";
            Assert.True(parametres.Enregistrer());

            Assert.Equal("MARTIN Camille", ParametresUtilisateur.Charger(chemin).CoordinateurNom);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Le_journal_se_relit_apres_reecriture()
    {
        var chemin = CheminTemporaire();

        try
        {
            var journal = JournalInvitations.Charger(chemin);
            journal.Consigner(new Intervention { Ticket = "e11111111" }, CanalGeneration.FichierIcs);
            Assert.True(journal.Enregistrer());

            journal.Consigner(new Intervention { Ticket = "e22222222" }, CanalGeneration.FichierIcs);
            Assert.True(journal.Enregistrer());

            Assert.Equal(2, JournalInvitations.Charger(chemin).Entrees.Count);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void La_liste_des_sites_se_relit_apres_reecriture()
    {
        var chemin = CheminTemporaire();

        try
        {
            var sites = ReferentielSites.Charger(chemin);
            sites.MemoriserDepuis(new Intervention
            {
                Site = "SITE A",
                Adresse = "1 RUE DE L'EXEMPLE",
            });
            Assert.True(sites.Enregistrer());

            Assert.Single(ReferentielSites.Charger(chemin).Sites);
        }
        finally
        {
            File.Delete(chemin);
        }
    }
}
