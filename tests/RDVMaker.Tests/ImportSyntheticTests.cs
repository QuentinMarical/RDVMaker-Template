using RDVMaker.Core.Import;
using Xunit;

namespace RDVMaker.Tests;

public class ImportSyntheticTests
{
    private static string Capture(string hote, string fragment) =>
        "Version:0.9\r\nStartHTML:00000097\r\nEndHTML:00099999\r\nStartFragment:00000131\r\nEndFragment:00099950\r\n"
        + $"SourceURL:https://{hote}/nav_to.do?uri=ticket.do\r\n"
        + $"<html><body><!--StartFragment-->{fragment}<!--EndFragment--></body></html>";

    private const string FragmentIncident =
        "<input id=\"sys_readonly.incident.number\" value=\"INC0000001\">"
        + "<input id=\"sys_display.incident.caller_id\" value=\"MARTIN Claire - A12345\">"
        + "<input id=\"sys_display.incident.location\" value=\"/00 - REGION A/VILLE A/SITE A/\">"
        + "<input id=\"incident.short_description\" value=\"INT02 - Remplacement du poste\">"
        + "<textarea id=\"incident.description\">Étiquette du matériel : MAT123456\nPoste en panne.</textarea>"
        + "<input id=\"sys_display.incident.assigned_to\" value=\"LEROY Alex\">";

    private const string FragmentTache =
        "<input id=\"sys_readonly.sc_task.number\" value=\"SCTASK0000201\">"
        + "<input id=\"sys_display.sc_task.request_item.request.requested_for\" value=\"DURAND Camille - B54321\">"
        + "<input id=\"sc_task.short_description\" value=\"Installation d'un poste\">"
        + "<div id=\"variable_ni.VE0000000000000001\"><label>Téléphone</label><input id=\"ni.VE0000000000000001\" value=\"01 23 45 67 89\"></div>"
        + "<div id=\"variable_ni.VE0000000000000002\"><label>Site</label>"
        + "<input id=\"ni.VE0000000000000002\" value=\"00000000000000000000000000000002\">"
        + "<input id=\"sys_display.ni.VE0000000000000002\" value=\"/00 - REGION A/VILLE B/SITE B/\"></div>";

    [Fact]
    public void Un_incident_est_reconnu_par_son_hote_et_son_prefixe()
    {
        var resultat = ImportServiceNow.ChargerEmbarque().Analyser(Capture("exemple.service-now.com", FragmentIncident), null);

        Assert.True(resultat.Reconnu);
        Assert.Equal("Incident", resultat.Rapport.Modele);
        Assert.Equal("exemple.service-now.com", resultat.Rapport.Instance);
        Assert.Equal("INC0000001", resultat.Intervention!.Ticket);
        Assert.Equal("Société Exemple", resultat.Intervention.Compte);
        Assert.Equal("/00 - REGION A/VILLE A/SITE A/", resultat.Intervention.Site);
    }

    [Fact]
    public void Le_niveau_de_traitement_et_le_materiel_se_deduisent_du_texte_des_champs()
    {
        var resultat = ImportServiceNow.ChargerEmbarque().Analyser(Capture("exemple.service-now.com", FragmentIncident), null);

        Assert.Equal("INT02", resultat.Champs["Uo"]);
        Assert.Equal("MAT123456", resultat.Champs["MaterielARetirer"]);
    }

    [Fact]
    public void Les_champs_techniques_ne_declenchent_aucun_repli()
    {
        var resultat = ImportServiceNow.ChargerEmbarque().Analyser(Capture("exemple.service-now.com", FragmentIncident), null);

        Assert.Equal(0, resultat.Rapport.NombreDeReplis);
        Assert.Contains(resultat.Rapport.Remplis, c => c.Cible == "Ticket" && c.Origine == OrigineValeur.ChampTechnique);
    }

    [Fact]
    public void Une_tache_de_catalogue_lit_ses_variables_par_libelle()
    {
        var resultat = ImportServiceNow.ChargerEmbarque().Analyser(Capture("exemple.service-now.com", FragmentTache), null);

        Assert.True(resultat.Reconnu);
        Assert.Equal("Tâche de catalogue", resultat.Rapport.Modele);
        Assert.Equal("SCTASK0000201", resultat.Champs["Ticket"]);
        Assert.Equal("01 23 45 67 89", resultat.Champs["TelephonesUtilisateur"]);
        Assert.Equal("/00 - REGION A/VILLE B/SITE B/", resultat.Champs["Site"]);
    }

    [Fact]
    public void Une_variable_de_type_reference_donne_le_libelle_et_non_l_identifiant()
    {
        var resultat = ImportServiceNow.ChargerEmbarque().Analyser(Capture("exemple.service-now.com", FragmentTache), null);

        Assert.DoesNotContain("00000000000000000000000000000002", resultat.Champs["Site"]);
    }

    [Fact]
    public void Chaque_instance_a_ses_propres_noms_de_champs()
    {
        const string fragment =
            "<input id=\"sys_readonly.incident.number\" value=\"EXINC0000001\">"
            + "<input id=\"sys_display.incident.u_beneficiary\" value=\"MARTIN Claire - A12345\">"
            + "<input id=\"sys_display.incident.u_site\" value=\"/00 - REGION A/VILLE C/SITE C/\">";

        var resultat = ImportServiceNow.ChargerEmbarque().Analyser(Capture("entite.exemple.service-now.com", fragment), null);

        Assert.True(resultat.Reconnu);
        Assert.Equal("Entité Exemple", resultat.Intervention!.Compte);
        Assert.Equal("MARTIN Claire - A12345", resultat.Champs["Utilisateur"]);
    }

    [Fact]
    public void Un_hote_inconnu_n_est_pas_reconnu_et_le_rapport_le_dit()
    {
        var resultat = ImportServiceNow.ChargerEmbarque().Analyser(Capture("autre.service-now.com", FragmentIncident), null);

        Assert.False(resultat.Reconnu);
        Assert.Contains(resultat.Rapport.Anomalies, message => message.Contains("autre.service-now.com"));
    }

    [Fact]
    public void Un_presse_papiers_vide_demande_de_recopier_la_page()
    {
        var resultat = ImportServiceNow.ChargerEmbarque().Analyser(null, null);

        Assert.False(resultat.Reconnu);
        Assert.Contains(resultat.Rapport.Anomalies, message => message.Contains("Ctrl+A"));
    }

    [Fact]
    public void Un_champ_absent_est_signale_comme_introuvable()
    {
        const string fragment = "<input id=\"sys_readonly.incident.number\" value=\"INC0000002\">";

        var resultat = ImportServiceNow.ChargerEmbarque().Analyser(Capture("exemple.service-now.com", fragment), null);

        Assert.True(resultat.Reconnu);
        Assert.NotEmpty(resultat.Rapport.Introuvables);
    }
}
