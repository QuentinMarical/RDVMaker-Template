using RDVMaker.Core.Domaine;
using RDVMaker.Core.Export;
using Xunit;

namespace RDVMaker.Tests;

/// <summary>
/// Le brouillon est le seul filet contre ce qu'aucun gestionnaire d'exception ne rattrape : coupure
/// de courant, clé USB retirée, processus tué.
/// </summary>
public class BrouillonSaisieTests
{
    private static string CheminTemporaire() =>
        Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}.rdvi");

    private static Intervention Saisie() => new()
    {
        Ticket = "eINC0000101",
        Site = "SITE A",
        Contact = new Personne { Identite = "LEROY Alex" },
    };

    [Fact]
    public void Une_saisie_est_ecrite_puis_relue_a_l_identique()
    {
        var chemin = CheminTemporaire();
        var brouillon = new BrouillonSaisie(chemin);

        try
        {
            Assert.True(brouillon.Enregistrer(Saisie()));
            Assert.True(brouillon.Existe);

            var reprise = brouillon.Lire(out var interrompuLe);

            Assert.NotNull(reprise);
            Assert.Equal("eINC0000101", reprise!.Ticket);
            Assert.Equal("LEROY Alex", reprise.Contact.Identite);

            Assert.True(interrompuLe > DateTime.Now.AddMinutes(-5));
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Un_formulaire_vierge_ne_laisse_aucune_trace()
    {
        var chemin = CheminTemporaire();
        var brouillon = new BrouillonSaisie(chemin);

        Assert.False(brouillon.Enregistrer(new Intervention()));
        Assert.False(brouillon.Existe);
    }

    [Fact]
    public void La_date_et_la_duree_par_defaut_ne_comptent_pas_comme_une_saisie()
    {
        Assert.True(new Intervention().EstVierge);
    }

    [Fact]
    public void Une_saisie_inchangee_n_est_pas_reecrite()
    {
        var chemin = CheminTemporaire();
        var brouillon = new BrouillonSaisie(chemin);

        try
        {
            Assert.True(brouillon.Enregistrer(Saisie()));

            Assert.False(brouillon.Enregistrer(Saisie()));
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Une_modification_est_bien_reecrite()
    {
        var chemin = CheminTemporaire();
        var brouillon = new BrouillonSaisie(chemin);

        try
        {
            Assert.True(brouillon.Enregistrer(Saisie()));

            var modifiee = Saisie();
            modifiee.Adresse = "1 RUE DE L'EXEMPLE";

            Assert.True(brouillon.Enregistrer(modifiee));
            Assert.Equal("1 RUE DE L'EXEMPLE", brouillon.Lire(out _)!.Adresse);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Effacer_permet_de_reecrire_la_meme_saisie()
    {
        var chemin = CheminTemporaire();
        var brouillon = new BrouillonSaisie(chemin);

        try
        {
            Assert.True(brouillon.Enregistrer(Saisie()));
            brouillon.Effacer();

            Assert.False(brouillon.Existe);

            Assert.True(brouillon.Enregistrer(Saisie()));
            Assert.True(brouillon.Existe);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Un_brouillon_absent_ne_propose_rien()
    {
        var brouillon = new BrouillonSaisie(CheminTemporaire());

        Assert.False(brouillon.Existe);
        Assert.Null(brouillon.Lire(out _));
    }

    [Fact]
    public void Un_brouillon_illisible_est_efface_au_lieu_d_etre_propose()
    {
        var chemin = CheminTemporaire();

        try
        {
            File.WriteAllText(chemin, "ceci n'est pas une fiche");

            var brouillon = new BrouillonSaisie(chemin);

            Assert.Null(brouillon.Lire(out _));

            Assert.False(brouillon.Existe);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Effacer_un_brouillon_absent_ne_leve_rien()
    {
        var brouillon = new BrouillonSaisie(CheminTemporaire());

        brouillon.Effacer();
        brouillon.Effacer();
    }
}
