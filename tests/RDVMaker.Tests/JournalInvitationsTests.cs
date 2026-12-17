using RDVMaker.Core.Domaine;
using RDVMaker.Core.Referentiels;
using Xunit;

namespace RDVMaker.Tests;

public class JournalInvitationsTests
{
    private static Intervention Intervention(string ticket = "eINC0000101") => new()
    {
        Ticket = ticket,
        Compte = "CLIENTA",
        TypeCode = "PDT03",
        TypeLibelle = "Remplacement poste de travail",
        Site = "/00 - REGION A/VILLE A/SITE A/",
        DateDebut = new DateTime(2026, 9, 15, 14, 30, 0),
        Duree = TimeSpan.FromMinutes(90),
        Contact = new Personne { Identite = "LEROY Alex", Telephones = "06 11 22 33 44" },
    };

    [Fact]
    public void Un_journal_neuf_est_vide()
    {
        Assert.Empty(new JournalInvitations().Entrees);
    }

    [Fact]
    public void La_derniere_invitation_arrive_en_tete()
    {
        var journal = new JournalInvitations();

        journal.Consigner(Intervention("eINC1"), CanalGeneration.FichierIcs);
        journal.Consigner(Intervention("eINC2"), CanalGeneration.OutlookClassique);

        Assert.Equal("eINC2", journal.Entrees[0].Intervention.Ticket);
        Assert.Equal(CanalGeneration.OutlookClassique, journal.Entrees[0].Canal);
    }

    [Fact]
    public void Le_plafond_evince_les_entrees_les_plus_anciennes()
    {
        var journal = new JournalInvitations();

        for (var i = 0; i <= JournalInvitations.NombreMaximal + 20; i++)
        {
            journal.Consigner(Intervention($"eINC{i}"), CanalGeneration.PressePapiers);
        }

        Assert.Equal(JournalInvitations.NombreMaximal, journal.Entrees.Count);

        Assert.Equal($"eINC{JournalInvitations.NombreMaximal + 20}", journal.Entrees[0].Intervention.Ticket);
        Assert.DoesNotContain(journal.Entrees, e => e.Intervention.Ticket == "eINC0");
    }

    [Fact]
    public void Un_aller_retour_sur_disque_preserve_les_participants()
    {
        var chemin = Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}.json");

        try
        {
            var intervention = Intervention();
            intervention.ParticipantsObligatoires.Add("claire.coordinateur@exemple.fr");
            intervention.ParticipantsFacultatifs.Add("prenom.nom@exemple.fr");

            var source = new JournalInvitations();
            source.Consigner(intervention, CanalGeneration.NouvelOutlook);
            Assert.True(source.Exporter(chemin));

            var relu = JournalInvitations.Charger(chemin);
            var reprise = relu.Entrees[0].Intervention;

            Assert.Equal(new[] { "claire.coordinateur@exemple.fr" }, reprise.ParticipantsObligatoires);
            Assert.Equal(new[] { "prenom.nom@exemple.fr" }, reprise.ParticipantsFacultatifs);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Un_aller_retour_preserve_le_canal_et_l_intervention()
    {
        var chemin = Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}.json");

        try
        {
            var source = new JournalInvitations();
            source.Consigner(Intervention(), CanalGeneration.NouvelOutlook);
            source.Exporter(chemin);

            var entree = JournalInvitations.Charger(chemin).Entrees[0];

            Assert.Equal(CanalGeneration.NouvelOutlook, entree.Canal);
            Assert.Equal("Nouvel Outlook", entree.CanalLibelle);
            Assert.Equal("eINC0000101", entree.Intervention.Ticket);
            Assert.Equal("PDT03", entree.Intervention.TypeCode);
            Assert.Equal(new DateTime(2026, 9, 15, 14, 30, 0), entree.Intervention.DateDebut);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Fact]
    public void Un_journal_absent_ou_illisible_ne_fait_pas_echouer_le_demarrage()
    {
        var absent = Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}.json");
        Assert.Empty(JournalInvitations.Charger(absent).Entrees);

        var corrompu = Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}.json");
        File.WriteAllText(corrompu, "ceci n'est pas du JSON");

        try
        {
            Assert.Empty(JournalInvitations.Charger(corrompu).Entrees);
        }
        finally
        {
            File.Delete(corrompu);
        }
    }

    [Fact]
    public void Le_filtre_porte_sur_le_ticket_le_site_le_niveau_et_le_compte()
    {
        var journal = new JournalInvitations();
        journal.Consigner(Intervention("eINC0000101"), CanalGeneration.FichierIcs);

        var autre = Intervention("SCTASK0000303");
        autre.Compte = "CLIENTB";
        autre.TypeCode = "PROX02";
        autre.Site = "/00 - REGION A/VILLE B/";
        journal.Consigner(autre, CanalGeneration.NouvelOutlook);

        Assert.Single(journal.Filtrer("PROX"));
        Assert.Single(journal.Filtrer("ville b"));
        Assert.Single(journal.Filtrer("CLIENTB"));
        Assert.Single(journal.Filtrer("eINC"));
        Assert.Equal(2, journal.Filtrer(null).Count);
    }

    [Fact]
    public void Le_dernier_envoi_retrouve_un_ticket_deja_traite()
    {
        var journal = new JournalInvitations();
        journal.Consigner(Intervention("eINC0000101"), CanalGeneration.OutlookClassique);

        var precedent = journal.DernierEnvoi("eINC0000101");

        Assert.NotNull(precedent);
        Assert.Equal(CanalGeneration.OutlookClassique, precedent!.Canal);
    }

    [Fact]
    public void Le_dernier_envoi_ignore_la_casse_et_les_tickets_suivants()
    {
        var journal = new JournalInvitations();
        journal.Consigner(Intervention("eSCTASK0000301 + eSCTASK0000302"), CanalGeneration.FichierIcs);

        Assert.NotNull(journal.DernierEnvoi("escTask0000301"));
        Assert.Null(journal.DernierEnvoi("eSCTASK0000302"));
    }

    [Theory]
    [InlineData("eINC99999999")]
    [InlineData("")]
    [InlineData(null)]
    public void Un_ticket_inedit_n_a_pas_de_precedent(string? ticket)
    {
        var journal = new JournalInvitations();
        journal.Consigner(Intervention(), CanalGeneration.FichierIcs);

        Assert.Null(journal.DernierEnvoi(ticket));
    }

    [Fact]
    public void Une_entree_peut_etre_retiree()
    {
        var journal = new JournalInvitations();
        journal.Consigner(Intervention(), CanalGeneration.FichierIcs);

        Assert.True(journal.Supprimer(journal.Entrees[0]));
        Assert.Empty(journal.Entrees);
    }

    [Fact]
    public void Le_recapitulatif_compte_les_invitations()
    {
        var journal = new JournalInvitations();
        Assert.Contains("Aucune invitation", journal.Recapitulatif());

        journal.Consigner(Intervention(), CanalGeneration.FichierIcs);
        journal.Consigner(Intervention(), CanalGeneration.FichierIcs);

        var recapitulatif = journal.Recapitulatif();

        Assert.Contains("2 invitation(s)", recapitulatif);
        Assert.Contains("CLIENTA", recapitulatif);
    }

    [Fact]
    public void L_export_csv_produit_un_en_tete_et_une_ligne_par_entree()
    {
        var chemin = Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}.csv");

        try
        {
            var journal = new JournalInvitations();
            journal.Consigner(Intervention(), CanalGeneration.OutlookClassique);

            Assert.True(journal.ExporterCsv(chemin));

            var lignes = File.ReadAllLines(chemin);

            Assert.Equal(
                "Genere le;Intervention le;Compte;Ticket;Niveau;Site;Utilisateur;Contact;Canal",
                lignes[0]);
            Assert.Contains("eINC0000101", lignes[1]);
            Assert.Contains("Outlook classique", lignes[1]);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    /// <summary>Le CSV ne portait que l'horodatage de génération, sous l'intitulé « Date ».</summary>
    [Fact]
    public void L_export_csv_porte_la_date_d_intervention_et_pas_seulement_celle_de_generation()
    {
        var chemin = Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}.csv");

        try
        {
            var journal = new JournalInvitations();
            var intervention = Intervention();
            intervention.DateDebut = new DateTime(2026, 9, 15, 14, 30, 0);
            journal.Consigner(intervention, CanalGeneration.OutlookClassique);

            Assert.True(journal.ExporterCsv(chemin));

            var ligne = File.ReadAllLines(chemin)[1];
            var colonnes = ligne.Split(';');

            Assert.Equal("15/09/2026 14:30", colonnes[1]);

            Assert.NotEqual(colonnes[0], colonnes[1]);
        }
        finally
        {
            File.Delete(chemin);
        }
    }

    [Theory]
    [InlineData("=HYPERLINK(\"http://exemple.test\")", "'=HYPERLINK(\"http://exemple.test\")")]
    [InlineData("+33 6 00 00 00 00", "'+33 6 00 00 00 00")]
    [InlineData("-2+3", "'-2+3")]
    [InlineData("@SUM(A1)", "'@SUM(A1)")]
    [InlineData("SCTASK=1", "SCTASK=1")]
    public void Le_csv_neutralise_les_formules_que_tableur_executerait(string entree, string attendu)
    {
        Assert.Equal(attendu, JournalInvitations.Champ(entree));
    }

    [Theory]
    [InlineData("DUPONT; Jean", "DUPONT, Jean")]
    [InlineData("DUPONT\r\nJean", "DUPONT Jean")]
    [InlineData("DUPONT\nJean", "DUPONT Jean")]
    public void Le_csv_neutralise_ce_qui_decalerait_les_colonnes(string entree, string attendu)
    {
        Assert.Equal(attendu, JournalInvitations.Champ(entree));
    }

    [Fact]
    public void Le_filtre_retrouve_une_intervention_par_le_nom_de_la_personne()
    {
        var journal = new JournalInvitations();

        var intervention = Intervention();
        intervention.Utilisateur.Identite = "MARTIN CAMILLE - X12345";
        intervention.Contact.Identite = "LEROY Alex";
        journal.Consigner(intervention, CanalGeneration.OutlookClassique);

        var autre = Intervention("eINC99999999");
        autre.Contact.Identite = "GARNIER Sophie";
        journal.Consigner(autre, CanalGeneration.FichierIcs);

        Assert.Single(journal.Filtrer("Martin"));
        Assert.Single(journal.Filtrer("LEROY"));
        Assert.Single(journal.Filtrer("GARNIER"));

        Assert.Equal(2, journal.Filtrer("eINC").Count);
    }

    [Fact]
    public void Le_recapitulatif_compte_les_mois_d_intervention_et_non_de_generation()
    {
        var journal = new JournalInvitations();

        var intervention = Intervention();
        intervention.DateDebut = new DateTime(2026, 9, 15, 14, 30, 0);
        journal.Consigner(intervention, CanalGeneration.OutlookClassique);

        var recapitulatif = journal.Recapitulatif();

        Assert.Contains("Par mois d'intervention", recapitulatif);
        Assert.Contains("09/2026", recapitulatif);
    }

    [Fact]
    public void Purger_vide_le_journal_et_efface_toute_trace_du_ticket()
    {
        var journal = new JournalInvitations();
        journal.Consigner(Intervention(), CanalGeneration.OutlookClassique);
        journal.Consigner(Intervention("eINC99999999"), CanalGeneration.FichierIcs);

        journal.Purger();

        Assert.Empty(journal.Entrees);
        Assert.Null(journal.DernierEnvoi("eINC0000101"));
        Assert.Equal(0, journal.NombreEnvois("eINC0000101"));
        Assert.Empty(journal.Filtrer("eINC"));
        Assert.Contains("Aucune invitation", journal.Recapitulatif());
    }

    [Fact]
    public void Le_nombre_d_envois_sert_de_numero_de_revision()
    {
        var journal = new JournalInvitations();

        Assert.Equal(0, journal.NombreEnvois("eINC0000101"));

        journal.Consigner(Intervention(), CanalGeneration.OutlookClassique);
        Assert.Equal(1, journal.NombreEnvois("eINC0000101"));

        journal.Consigner(Intervention(), CanalGeneration.FichierIcs);
        Assert.Equal(2, journal.NombreEnvois("eINC0000101"));

        Assert.Equal(0, journal.NombreEnvois("eINC00000000"));
        Assert.Equal(0, journal.NombreEnvois(null));
    }
}
