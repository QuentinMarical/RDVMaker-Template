using System.Text.Json;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Export;
using Xunit;

namespace RDVMaker.Tests;

public class FicheInterventionTests
{
    private static Intervention Intervention() => new()
    {
        Ticket = "eINC0000101",
        Compte = "CLIENTA",
        TypeCode = "PDT03",
        TypeLibelle = "Remplacement poste de travail",
        DateDebut = new DateTime(2026, 9, 15, 14, 30, 0),
        Duree = TimeSpan.FromMinutes(90),
        Site = "/00 - REGION A/VILLE A/SITE A/",
        Adresse = "1 RUE DE L'EXEMPLE",
        Batiment = "A",
        Etage = "4ème",
        Bureau = "412",
        Contact = new Personne { Identite = "LEROY Alex", Telephones = "06 11 22 33 44" },
        MaterielARetirer = "SCR0082013",
    };

    [Theory]
    [InlineData("eINC0000101", "eINC0000101.rdvi")]
    [InlineData("  eINC0000101  ", "eINC0000101.rdvi")]
    [InlineData("", "intervention.rdvi")]
    [InlineData(null, "intervention.rdvi")]
    public void Le_nom_propose_d_une_fiche_repose_sur_le_ticket(string? ticket, string attendu)
    {
        Assert.Equal(attendu, FicheIntervention.NomFichierPropose(new Intervention { Ticket = ticket }));
    }

    [Fact]
    public void Un_ticket_portant_des_caracteres_interdits_reste_enregistrable()
    {
        var nom = FicheIntervention.NomFichierPropose(new Intervention { Ticket = "eINC/127:06*104" });

        Assert.Equal("eINC-127-06-104.rdvi", nom);
        Assert.Equal(-1, nom.IndexOfAny(Path.GetInvalidFileNameChars()));
    }

    [Fact]
    public void Le_nom_propose_pour_l_ics_ajoute_le_niveau_au_ticket()
    {
        Assert.Equal(
            "eINC0000101_PDT03.ics",
            NomFichier.Composer(".ics", "eINC0000101", "PDT03"));

        Assert.Equal("eINC0000101.ics", NomFichier.Composer(".ics", "eINC0000101", null));
        Assert.Equal("intervention.ics", NomFichier.Composer(".ics", null, "  "));
    }

    private static string CheminTemporaire() =>
        Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}{FicheIntervention.Extension}");

    [Fact]
    public void Un_aller_retour_restitue_l_intervention()
    {
        var chemin = CheminTemporaire();

        try
        {
            Assert.True(FicheIntervention.Enregistrer(Intervention(), chemin));

            var relue = FicheIntervention.Lire(chemin, out var erreur);

            Assert.Null(erreur);
            Assert.NotNull(relue);
            Assert.Equal("eINC0000101", relue!.Ticket);
            Assert.Equal("PDT03", relue.TypeCode);
            Assert.Equal(new DateTime(2026, 9, 15, 14, 30, 0), relue.DateDebut);
            Assert.Equal("Bâtiment A - 4ème étage - bureau 412", relue.LocalisationPrecise());
            Assert.Equal("SCR0082013", relue.MaterielARetirer);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Le_prenom_du_coordinateur_traverse_la_fiche_sans_changer_le_nom_signe()
    {
        var chemin = CheminTemporaire();

        try
        {
            var intervention = Intervention();
            intervention.Coordinateur.Nom = "MARTIN Claire";
            intervention.Coordinateur.Prenom = "Claire";

            Assert.True(FicheIntervention.Enregistrer(intervention, chemin));

            var relue = FicheIntervention.Lire(chemin, out _);

            Assert.Equal("MARTIN Claire", relue!.Coordinateur.Nom);
            Assert.Equal("Claire", relue.Coordinateur.Prenom);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Une_fiche_sans_prenom_n_ecrit_pas_la_cle()
    {
        var chemin = CheminTemporaire();

        try
        {
            var intervention = Intervention();
            intervention.Coordinateur.Nom = "MARTIN Claire";

            Assert.True(FicheIntervention.Enregistrer(intervention, chemin));
            Assert.DoesNotContain("Prenom", File.ReadAllText(chemin));
            Assert.Null(FicheIntervention.Lire(chemin, out _)!.Coordinateur.Prenom);
        }
        finally
        {
            File.Delete(chemin);
        }
    }


    [Fact]
    public void Un_aller_retour_preserve_les_participants()
    {
        var chemin = CheminTemporaire();

        try
        {
            var intervention = Intervention();
            intervention.ParticipantsObligatoires.Add("claire.coordinateur@exemple.fr");
            intervention.ParticipantsFacultatifs.Add("prenom.nom@exemple.fr");

            FicheIntervention.Enregistrer(intervention, chemin);
            var relue = FicheIntervention.Lire(chemin, out _)!;

            Assert.Equal(new[] { "claire.coordinateur@exemple.fr" }, relue.ParticipantsObligatoires);
            Assert.Equal(new[] { "prenom.nom@exemple.fr" }, relue.ParticipantsFacultatifs);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Un_fichier_absent_est_signale_sans_exception()
    {
        Assert.Null(FicheIntervention.Lire(CheminTemporaire(), out var erreur));
        Assert.Contains("introuvable", erreur);
    }

    [Theory]
    [InlineData("ceci n'est pas du JSON")]
    [InlineData("{ \"Format\": \"AutreOutil\", \"Version\": 1 }")]
    [InlineData("{ \"Version\": 1 }")]
    public void Un_fichier_etranger_ou_tronque_est_refuse(string contenu)
    {
        var chemin = CheminTemporaire();
        File.WriteAllText(chemin, contenu);

        try
        {
            Assert.Null(FicheIntervention.Lire(chemin, out var erreur));
            Assert.False(string.IsNullOrWhiteSpace(erreur));
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Une_fiche_d_une_version_future_est_refusee_avec_un_message_explicite()
    {
        var chemin = CheminTemporaire();

        File.WriteAllText(chemin, JsonSerializer.Serialize(new
        {
            Format = FicheIntervention.MarqueurFormat,
            Version = FicheIntervention.VersionCourante + 1,
            Genere = DateTime.Now,
            Intervention = new { Ticket = "eINC1" },
        }));

        try
        {
            Assert.Null(FicheIntervention.Lire(chemin, out var erreur));
            Assert.Contains("plus récente", erreur);

            Assert.Contains("coordinateur", erreur);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Le_nom_propose_reprend_le_ticket()
    {
        Assert.Equal("eINC0000101.rdvi", FicheIntervention.NomFichierPropose(Intervention()));
    }

    [Fact]
    public void Un_ticket_absent_ou_impropre_donne_un_nom_de_fichier_valide()
    {
        Assert.Equal("intervention.rdvi", FicheIntervention.NomFichierPropose(new Intervention()));

        var douteux = new Intervention { Ticket = "eINC/0000101" };
        Assert.DoesNotContain('/', FicheIntervention.NomFichierPropose(douteux));
    }
}
