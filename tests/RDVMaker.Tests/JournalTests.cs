using RDVMaker.Core.Infrastructure;
using Xunit;

namespace RDVMaker.Tests;

[Collection("Journal")]
public sealed class JournalTests : IDisposable
{
    private readonly string _dossier = Path.Combine(Path.GetTempPath(), $"rdv-journal-{Guid.NewGuid():N}");

    public void Dispose()
    {
        Journal.Arreter();
        Journal.Maintenant = () => DateTime.Now;

        if (Directory.Exists(_dossier))
        {
            Directory.Delete(_dossier, true);
        }
    }

    private string Lire() => File.ReadAllText(Directory.GetFiles(_dossier, "*.log").Single());

    [Fact]
    public void Un_journal_non_demarre_est_muet_et_ne_leve_pas()
    {
        Journal.Arreter();

        Journal.Info("rien");
        Journal.Erreur("rien", new InvalidOperationException("x"));

        Assert.False(Directory.Exists(_dossier));
    }

    [Fact]
    public void Chaque_niveau_s_ecrit_avec_son_etiquette_et_son_heure()
    {
        Journal.Maintenant = () => new DateTime(2026, 11, 13, 14, 5, 9, 42);
        Journal.Demarrer(_dossier);

        Journal.Info("un");
        Journal.Avertir("deux");
        Journal.Erreur("trois");

        var texte = Lire();

        Assert.Contains("2026-11-13 14:05:09.042 [INFO  ]", texte);
        Assert.Contains("[AVERT.]", texte);
        Assert.Contains("[ERREUR]", texte);
        Assert.Equal("rdvmaker-2026-11-13.log", Path.GetFileName(Directory.GetFiles(_dossier).Single()));
    }

    [Fact]
    public void Une_erreur_porte_sa_pile_et_ses_causes()
    {
        Journal.Demarrer(_dossier);

        try
        {
            try
            {
                throw new IOException("cause profonde");
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException("surface", ex);
            }
        }
        catch (InvalidOperationException ex)
        {
            Journal.Erreur("Import", ex);
        }

        var texte = Lire();

        Assert.Contains("System.InvalidOperationException: surface", texte);
        Assert.Contains("System.IO.IOException: cause profonde", texte);
        Assert.Contains("at RDVMaker.Tests.JournalTests", texte);
    }

    [Fact]
    public void Un_message_multiligne_reste_sur_une_ligne()
    {
        Journal.Demarrer(_dossier);

        Journal.Info("repere-multiligne a\nb\r\nc");

        Assert.Single(Lire().Split('\n', StringSplitOptions.RemoveEmptyEntries), l => l.Contains("repere-multiligne"));
        Assert.Contains("a ⏎ b ⏎ c", Lire());
    }

    [Fact]
    public void Les_fichiers_de_plus_de_quatorze_jours_sont_purges()
    {
        Directory.CreateDirectory(_dossier);
        var vieux = Path.Combine(_dossier, "rdvmaker-2026-01-01.log");
        var recent = Path.Combine(_dossier, "rdvmaker-2026-11-12.log");
        var autre = Path.Combine(_dossier, "notes.txt");
        File.WriteAllText(vieux, "x");
        File.WriteAllText(recent, "x");
        File.WriteAllText(autre, "x");
        File.SetLastWriteTime(vieux, new DateTime(2026, 1, 1));
        File.SetLastWriteTime(recent, new DateTime(2026, 11, 12));
        File.SetLastWriteTime(autre, new DateTime(2026, 1, 1));
        Journal.Maintenant = () => new DateTime(2026, 11, 13);

        Journal.Demarrer(_dossier);

        Assert.False(File.Exists(vieux));
        Assert.True(File.Exists(recent));
        Assert.True(File.Exists(autre));
    }

    [Fact]
    public void Un_dossier_impossible_a_creer_ne_leve_pas()
    {
        Directory.CreateDirectory(_dossier);
        var fichier = Path.Combine(_dossier, "bloque");
        File.WriteAllText(fichier, "x");

        Journal.Demarrer(Path.Combine(fichier, "sous-dossier"));

        Journal.Info("ne plante pas");
    }

    [Fact]
    public void Un_avertissement_du_chargeur_va_au_journal()
    {
        Journal.Demarrer(_dossier);

        ChargeurRessource.Avertir($"Fichier illisible {Guid.NewGuid():N}");

        Assert.Contains("[AVERT.]", Lire());
    }
}
