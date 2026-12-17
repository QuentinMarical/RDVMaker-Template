using System.Text;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Export;
using RDVMaker.Core.Modeles;
using Xunit;

namespace RDVMaker.Tests;

public class IcsExportServiceTests
{
    private readonly IcsExportService _service = new(ModeleInvitation.ChargerEmbarque());

    private static Intervention Intervention(DateTime debut) => new()
    {
        Ticket = "eSCTASK0000201",
        Compte = "CLIENTA",
        TypeCode = "DS02",
        TypeLibelle = "Retrait d'un matériel sur site",
        DateDebut = debut,
        Duree = TimeSpan.FromMinutes(30),
        Site = "/00 - REGION A/VILLE A/SITE A/",
        Adresse = "1 RUE DE L'EXEMPLE",
        Contact = new Personne { Identite = "Alex LEROY", Telephones = "06 11 22 33 44" },
    };

    /// <summary>Intervention complète d'une convocation : organisateur et participant.</summary>
    private static Intervention Convocation(DateTime debut)
    {
        var intervention = Intervention(debut);
        intervention.Coordinateur.Nom = "DURAND CAMILLE";
        intervention.Coordinateur.Email = "camille.durand@example.fr";
        intervention.ParticipantsObligatoires.Add("claire.coordinateur@exemple.fr");
        return intervention;
    }

    [Fact]
    public void Produit_une_enveloppe_icalendar_valide()
    {
        var ics = _service.Generer(Intervention(new DateTime(2026, 7, 23, 10, 30, 0)));

        Assert.StartsWith("BEGIN:VCALENDAR\r\n", ics);
        Assert.EndsWith("END:VCALENDAR\r\n", ics);
        Assert.Contains("VERSION:2.0\r\n", ics);
        Assert.Contains("BEGIN:VEVENT\r\n", ics);
        Assert.Contains("END:VEVENT\r\n", ics);
    }

    [Fact]
    public void Le_rendez_vous_s_affiche_comme_occupe()
    {
        var ics = _service.Generer(Intervention(new DateTime(2026, 7, 23, 10, 30, 0)));

        Assert.Contains("TRANSP:OPAQUE\r\n", ics);
        Assert.Contains("X-MICROSOFT-CDO-BUSYSTATUS:BUSY\r\n", ics);
        Assert.DoesNotContain("STATUS:TENTATIVE", ics);
    }

    [Fact]
    public void Sans_organisateur_le_fichier_publie_un_simple_evenement()
    {
        var ics = MoteurDepliage(_service.Generer(Intervention(new DateTime(2026, 7, 23, 10, 30, 0))));

        Assert.Contains("METHOD:PUBLISH\r\n", ics);
        Assert.DoesNotContain("ORGANIZER", ics);
        Assert.DoesNotContain("ATTENDEE", ics);
    }

    [Fact]
    public void Sans_participant_le_fichier_publie_aussi_un_simple_evenement()
    {
        var intervention = Intervention(new DateTime(2026, 7, 23, 10, 30, 0));
        intervention.Coordinateur.Email = "camille.durand@example.fr";

        var ics = MoteurDepliage(_service.Generer(intervention));

        Assert.Contains("METHOD:PUBLISH\r\n", ics);
        Assert.DoesNotContain("ATTENDEE", ics);
    }

    [Fact]
    public void Avec_organisateur_et_participant_le_fichier_est_une_convocation()
    {
        var ics = MoteurDepliage(_service.Generer(Convocation(new DateTime(2026, 7, 23, 10, 30, 0))));

        Assert.Contains("METHOD:REQUEST\r\n", ics);
        Assert.Contains("ORGANIZER;CN=DURAND CAMILLE:mailto:camille.durand@example.fr", ics);
        Assert.Contains("ATTENDEE", ics);
    }

    [Fact]
    public void Inclut_la_definition_du_fuseau_europe_paris()
    {
        var ics = _service.Generer(Intervention(new DateTime(2026, 7, 23, 10, 30, 0)));

        Assert.Contains("BEGIN:VTIMEZONE\r\n", ics);
        Assert.Contains("TZID:Europe/Paris\r\n", ics);
        Assert.Contains("TZOFFSETTO:+0200\r\n", ics);
        Assert.Contains("TZOFFSETTO:+0100\r\n", ics);
    }

    [Fact]
    public void Horodate_l_heure_locale_en_ete()
    {
        var ics = _service.Generer(Intervention(new DateTime(2026, 8, 3, 14, 30, 0)));

        Assert.Contains("DTSTART;TZID=Europe/Paris:20260803T143000\r\n", ics);
        Assert.Contains("DTEND;TZID=Europe/Paris:20260803T150000\r\n", ics);
    }

    [Fact]
    public void Horodate_l_heure_locale_en_hiver()
    {
        var ics = _service.Generer(Intervention(new DateTime(2026, 1, 12, 9, 0, 0)));

        Assert.Contains("DTSTART;TZID=Europe/Paris:20260112T090000\r\n", ics);
        Assert.Contains("DTEND;TZID=Europe/Paris:20260112T093000\r\n", ics);
    }

    [Fact]
    public void Le_compte_client_n_est_pas_reporte_dans_le_fichier()
    {
        var ics = MoteurDepliage(_service.Generer(Intervention(new DateTime(2026, 7, 23, 10, 30, 0))));

        Assert.DoesNotContain("CATEGORIES", ics);
        Assert.DoesNotContain("CLIENTA", ics);
    }

    [Fact]
    public void Une_convocation_reporte_les_participants()
    {
        var intervention = Convocation(new DateTime(2026, 7, 23, 10, 30, 0));
        intervention.ParticipantsFacultatifs.Add("prenom.nom@exemple.fr");

        var ics = MoteurDepliage(_service.Generer(intervention));

        Assert.Contains("ROLE=REQ-PARTICIPANT", ics);
        Assert.Contains("mailto:claire.coordinateur@exemple.fr", ics);
        Assert.Contains("ROLE=OPT-PARTICIPANT", ics);
        Assert.Contains("mailto:prenom.nom@exemple.fr", ics);
    }

    [Fact]
    public void Sans_courriel_de_coordinateur_aucun_organisateur_n_est_declare()
    {
        var ics = MoteurDepliage(_service.Generer(Intervention(new DateTime(2026, 7, 23, 10, 30, 0))));

        Assert.DoesNotContain("ORGANIZER", ics);
    }

    [Fact]
    public void Aucune_ligne_ne_depasse_75_octets()
    {
        var intervention = Intervention(new DateTime(2026, 7, 23, 10, 30, 0));
        intervention.DescriptionMission =
            "Intervention à réaliser après contrôle du câblage, en présence du référent, "
            + "avec vérification des périphériques et de l'alimentation électrique du bâtiment.";

        var ics = _service.Generer(intervention);

        foreach (var ligne in ics.Split("\r\n"))
        {
            Assert.True(
                Encoding.UTF8.GetByteCount(ligne) <= 75,
                $"Ligne de {Encoding.UTF8.GetByteCount(ligne)} octets : {ligne}");
        }
    }

    [Fact]
    public void Plier_conserve_le_contenu_apres_depliage()
    {
        var ligne = "DESCRIPTION:" + new string('é', 120);

        var pliee = MoteurDepliage(IcsExportService.Plier(ligne));

        Assert.Equal(ligne, pliee);
    }

    /// <summary>Inverse du pliage RFC 5545 : retire les CRLF suivis d'une espace.</summary>
    private static string MoteurDepliage(string valeur) => valeur.Replace("\r\n ", string.Empty);

    [Theory]
    [InlineData("a,b", "a\\,b")]
    [InlineData("a;b", "a\\;b")]
    [InlineData("a\\b", "a\\\\b")]
    [InlineData("a\r\nb", "a\\nb")]
    [InlineData("a\nb", "a\\nb")]
    public void Echapper_traite_les_caracteres_reserves(string entree, string attendu)
    {
        Assert.Equal(attendu, IcsExportService.Echapper(entree));
    }

    [Fact]
    public void Le_meme_ticket_reexporte_garde_le_meme_identifiant()
    {
        var premier = MoteurDepliage(_service.Generer(Intervention(new DateTime(2026, 7, 23, 10, 30, 0))));

        var reporte = MoteurDepliage(_service.Generer(Intervention(new DateTime(2026, 7, 30, 14, 0, 0)), 1));

        Assert.Contains("UID:eSCTASK0000201@rdvmaker.local\r\n", premier);
        Assert.Contains("UID:eSCTASK0000201@rdvmaker.local\r\n", reporte);
    }

    [Fact]
    public void Deux_tickets_differents_ne_partagent_pas_d_identifiant()
    {
        var premier = Intervention(new DateTime(2026, 7, 23, 10, 30, 0));

        var second = Intervention(new DateTime(2026, 7, 23, 10, 30, 0));
        second.Ticket = "eINC0000101";

        Assert.NotEqual(IcsExportService.Identifiant(premier), IcsExportService.Identifiant(second));
    }

    [Fact]
    public void Sans_ticket_l_identifiant_reste_unique()
    {
        var intervention = Intervention(new DateTime(2026, 7, 23, 10, 30, 0));
        intervention.Ticket = null;

        Assert.NotEqual(
            IcsExportService.Identifiant(intervention),
            IcsExportService.Identifiant(intervention));
    }

    [Theory]
    [InlineData("eINC 000/010", "eINC000010@rdvmaker.local")]
    [InlineData("  eINC0000101  ", "eINC0000101@rdvmaker.local")]
    public void L_identifiant_ecarte_ce_qu_un_agenda_pourrait_mal_lire(string ticket, string attendu)
    {
        var intervention = Intervention(new DateTime(2026, 7, 23, 10, 30, 0));
        intervention.Ticket = ticket;

        Assert.Equal(attendu, IcsExportService.Identifiant(intervention));
    }

    [Fact]
    public void Le_numero_de_revision_est_repris_tel_quel()
    {
        var ics = MoteurDepliage(_service.Generer(Intervention(new DateTime(2026, 7, 23, 10, 30, 0)), 3));

        Assert.Contains("SEQUENCE:3\r\n", ics);
    }

    [Fact]
    public void Un_premier_export_porte_la_revision_zero()
    {
        var ics = MoteurDepliage(_service.Generer(Intervention(new DateTime(2026, 7, 23, 10, 30, 0))));

        Assert.Contains("SEQUENCE:0\r\n", ics);
    }

    [Fact]
    public void Un_nom_de_coordinateur_a_virgule_est_mis_entre_guillemets()
    {
        var intervention = Convocation(new DateTime(2026, 7, 23, 10, 30, 0));
        intervention.Coordinateur.Nom = "MARTIN, Claire";

        var ics = MoteurDepliage(_service.Generer(intervention));

        Assert.Contains("ORGANIZER;CN=\"MARTIN, Claire\":mailto:camille.durand@example.fr", ics);
        Assert.DoesNotContain("CN=MARTIN\\,", ics);
    }

    [Theory]
    [InlineData("DURAND CAMILLE", "DURAND CAMILLE")]
    [InlineData("MARTIN, Claire", "\"MARTIN, Claire\"")]
    [InlineData("Service : RDV", "\"Service : RDV\"")]
    [InlineData("A;B", "\"A;B\"")]
    [InlineData("Jean \"Jeannot\" Dupont", "Jean 'Jeannot' Dupont")]
    [InlineData("Deux\r\nlignes", "Deux lignes")]
    public void Valeur_de_parametre_suit_la_regle_des_guillemets(string entree, string attendu)
    {
        Assert.Equal(attendu, IcsExportService.ValeurParametre(entree));
    }

    [Fact]
    public void Enregistre_le_fichier_en_utf8_sans_bom()
    {
        var chemin = Path.Combine(Path.GetTempPath(), $"rdvmaker-{Guid.NewGuid():N}.ics");

        try
        {
            _service.Enregistrer(Intervention(new DateTime(2026, 7, 23, 10, 30, 0)), chemin);

            var octets = File.ReadAllBytes(chemin);

            Assert.True(octets.Length > 0);
            Assert.False(octets[0] == 0xEF && octets[1] == 0xBB && octets[2] == 0xBF);
        }
        finally
        {
            File.Delete(chemin);
        }
    }
}
