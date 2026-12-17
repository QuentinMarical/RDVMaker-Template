using System.Text.Json;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Export;
using RDVMaker.Core.Referentiels;
using Xunit;

namespace RDVMaker.Tests;

/// <summary>Aucun fichier posé à côté de l'exécutable ne doit pouvoir tuer l'application.</summary>
public class RobustesseFichiersTests
{
    private static string CheminTemporaire(string extension = ".json") =>
        Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}{extension}");

    [Fact]
    public void Un_compte_sans_liste_de_niveaux_donne_une_liste_vide()
    {
        var catalogue = CatalogueTypes.Deserialiser("""{"CLIENTA": null}""");

        Assert.NotNull(catalogue);
        Assert.Empty(catalogue!["CLIENTA"]);
    }

    [Fact]
    public void Un_niveau_nul_est_ignore_sans_emporter_les_autres()
    {
        var catalogue = CatalogueTypes.Deserialiser(
            """{"CLIENTB": [null, {"Code": "PROX01", "Libelle": "Assistance", "DureeMinutes": 60}]}""");

        Assert.NotNull(catalogue);
        var niveau = Assert.Single(catalogue!["CLIENTB"]);
        Assert.Equal("PROX01", niveau.Code);
    }

    [Fact]
    public void Un_catalogue_syntaxiquement_faux_est_refuse_sans_exception()
    {
        Assert.Null(CatalogueTypes.Deserialiser("{ceci n'est pas du JSON"));
        Assert.Null(CatalogueTypes.Deserialiser("[]"));
    }

    [Fact]
    public void Un_compte_nul_est_ignore_sans_emporter_les_autres()
    {
        var comptes = CatalogueComptes.Deserialiser(
            """[null, {"Nom": "CLIENTB", "Couleur": "#70B856"}]""");

        Assert.NotNull(comptes);
        var compte = Assert.Single(comptes!);
        Assert.Equal("CLIENTB", compte.Nom);
    }

    [Fact]
    public void Une_liste_de_comptes_syntaxiquement_fausse_est_refusee_sans_exception()
    {
        Assert.Null(CatalogueComptes.Deserialiser("{ceci n'est pas du JSON"));
        Assert.Null(CatalogueComptes.Deserialiser("[null, null]"));
    }

    [Fact]
    public void Une_fiche_aux_sous_objets_nuls_se_lit_sans_exception()
    {
        var chemin = CheminTemporaire(FicheIntervention.Extension);

        try
        {
            File.WriteAllText(chemin, """
                {
                  "Format": "RDVMaker.Fiche",
                  "Version": 2,
                  "Intervention": {
                    "Ticket": "eINC0000101",
                    "Utilisateur": null,
                    "Contact": null,
                    "Coordinateur": null,
                    "ParticipantsObligatoires": null,
                    "ParticipantsFacultatifs": null
                  }
                }
                """);

            var relue = FicheIntervention.Lire(chemin, out var erreur);

            Assert.Null(erreur);
            Assert.NotNull(relue);
            Assert.Equal("eINC0000101", relue!.Ticket);

            Assert.True(relue.Utilisateur.EstVide);
            Assert.True(relue.Contact.EstVide);
            Assert.True(relue.Coordinateur.EstVide);
            Assert.Empty(relue.ParticipantsObligatoires);
            Assert.Empty(relue.ParticipantsFacultatifs);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Une_fiche_sans_intervention_du_tout_se_lit_sans_exception()
    {
        var chemin = CheminTemporaire(FicheIntervention.Extension);

        try
        {
            File.WriteAllText(
                chemin,
                """{"Format": "RDVMaker.Fiche", "Version": 2, "Intervention": null}""");

            var relue = FicheIntervention.Lire(chemin, out var erreur);

            Assert.Null(erreur);
            Assert.NotNull(relue);
            Assert.True(relue!.Utilisateur.EstVide);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Un_journal_aux_entrees_nulles_se_charge_sans_exception()
    {
        var chemin = CheminTemporaire();

        try
        {
            File.WriteAllText(chemin, """
                {
                  "Entrees": [
                    null,
                    {"Horodatage": "2026-08-03T14:30:00", "Canal": "OutlookClassique", "Intervention": null}
                  ]
                }
                """);

            var journal = JournalInvitations.Charger(chemin);

            var entree = Assert.Single(journal.Entrees);
            Assert.NotNull(entree.Intervention);
            Assert.True(entree.Intervention.Contact.EstVide);

            Assert.NotNull(journal.Recapitulatif());
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Un_journal_sans_liste_d_entrees_se_charge_sans_exception()
    {
        var chemin = CheminTemporaire();

        try
        {
            File.WriteAllText(chemin, """{"Entrees": null}""");

            var journal = JournalInvitations.Charger(chemin);

            Assert.Empty(journal.Entrees);
            Assert.Null(journal.DernierEnvoi("eINC0000101"));
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Une_liste_de_sites_aux_entrees_nulles_se_charge_sans_exception()
    {
        var chemin = CheminTemporaire();

        try
        {
            File.WriteAllText(chemin, """
                {"Sites": [null, {"Nom": "SITE A", "Adresse": "1 RUE DE L'EXEMPLE"}]}
                """);

            var sites = ReferentielSites.Charger(chemin);

            var nom = Assert.Single(sites.Noms());
            Assert.Equal("SITE A", nom);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Une_liste_de_sites_sans_tableau_se_charge_sans_exception()
    {
        var chemin = CheminTemporaire();

        try
        {
            File.WriteAllText(chemin, """{"Sites": null}""");

            var sites = ReferentielSites.Charger(chemin);

            Assert.Empty(sites.Noms());
            Assert.Null(sites.Trouver("SITE A"));
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Assainir_remplace_les_sous_objets_nuls_sans_toucher_au_reste()
    {
        var intervention = JsonSerializer.Deserialize<Intervention>("""
            {"Ticket": "SCTASK0975469", "Utilisateur": null, "ParticipantsObligatoires": null}
            """);

        Assert.NotNull(intervention);
        var assainie = intervention!.Assainir();

        Assert.Equal("SCTASK0975469", assainie.Ticket);
        Assert.True(assainie.Utilisateur.EstVide);
        Assert.Empty(assainie.ParticipantsObligatoires);
    }

    [Fact]
    public void Assainir_ne_remplace_pas_un_sous_objet_deja_renseigne()
    {
        var intervention = new Intervention
        {
            Utilisateur = new Personne { Identite = "MARTIN CAMILLE - X12345" },
        };

        intervention.ParticipantsObligatoires.Add("technicien@exemple.fr");

        intervention.Assainir();

        Assert.Equal("MARTIN CAMILLE - X12345", intervention.Utilisateur.Identite);
        Assert.Single(intervention.ParticipantsObligatoires);
    }
}
