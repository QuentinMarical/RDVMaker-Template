using System.Diagnostics;
using System.Text;
using RDVMaker.Core.Import;
using Xunit;

namespace RDVMaker.Tests;

/// <summary>
/// Le balisage employé ici reprend la structure relevée sur des fiches réelles — identifiants,
/// imbrication, balises non fermées — avec des valeurs anonymisées.
/// </summary>
public class DocumentHtmlTests
{
    [Fact]
    public void Un_champ_se_lit_par_son_identifiant_technique()
    {
        var document = DocumentHtml.Analyser(
            "<input id=\"incident.number\" class=\"form-control\" value=\"INC0000001\" readonly>");

        Assert.Equal("INC0000001", document.ValeurParId("incident.number"));
    }

    [Fact]
    public void La_valeur_affichee_d_une_reference_est_deja_resolue()
    {
        var document = DocumentHtml.Analyser(
            "<input id=\"incident.caller_id\" value=\"a1b2c3d4e5f6\">"
            + "<input id=\"sys_display.incident.caller_id\" value=\"LAMBERT Pascal | ZZ9999\">");

        Assert.Equal("LAMBERT Pascal | ZZ9999", document.ValeurParId("sys_display.incident.caller_id"));
    }

    [Fact]
    public void Un_libelle_se_lit_meme_rendu_en_div()
    {
        var document = DocumentHtml.Analyser(
            "<div id=\"label.incident.caller_id\" class=\"label-text\"><span>Appelant</span></div>");

        Assert.Equal("Appelant", document.TexteParId("label.incident.caller_id"));
    }

    [Fact]
    public void Un_champ_vide_ou_absent_ne_rend_rien()
    {
        var document = DocumentHtml.Analyser("<input id=\"incident.location\" value=\"   \">");

        Assert.Null(document.ValeurParId("incident.location"));
        Assert.Null(document.ValeurParId("incident.inexistant"));
        Assert.Null(document.ValeurParId(null));
    }

    [Fact]
    public void Les_entites_sont_decodees()
    {
        var document = DocumentHtml.Analyser(
            "<input id=\"incident.short_description\" value=\"Unit&eacute; d&#39;&oelig;uvre &amp; brassage\">");

        Assert.Equal("Unité d'œuvre & brassage", document.ValeurParId("incident.short_description"));
    }

    [Fact]
    public void Une_variable_de_catalogue_apparie_son_libelle_et_sa_valeur()
    {
        var document = DocumentHtml.Analyser(
            "<div id=\"variable_ni.VE0000000000000001\" class=\"form-group sc-row sc-row-12\">"
            + "  <label class=\"control-label\">Téléphone professionnel</label>"
            + "  <div class=\"sc_variable_editor\">"
            + "    <input id=\"ni.VE0000000000000001\" value=\"01 23 45 67 89\">"
            + "  </div>"
            + "</div>");

        var blocs = document.BlocsParPrefixe("variable_ni.VE");
        var (libelle, valeur) = DocumentHtml.LibelleEtValeur(Assert.Single(blocs));

        Assert.Equal("Téléphone professionnel", libelle);
        Assert.Equal("01 23 45 67 89", valeur);
    }

    [Fact]
    public void Une_variable_de_type_reference_rend_le_libelle_et_non_le_sys_id()
    {
        var document = DocumentHtml.Analyser(
            "<div id=\"variable_ni.VE0000000000000002\">"
            + "<label>Site d'arrivée</label>"
            + "<input id=\"ni.VE0000000000000002\" value=\"00000000000000000000000000000002\">"
            + "<input id=\"sys_display.ni.VE0000000000000002\" value=\"/00 - REGION A/VILLE C/SITE C/\">"
            + "</div>");

        var (libelle, valeur) = DocumentHtml.LibelleEtValeur(Assert.Single(document.BlocsParPrefixe("variable_ni.VE")));

        Assert.Equal("Site d'arrivée", libelle);
        Assert.Equal("/00 - REGION A/VILLE C/SITE C/", valeur);
    }

    [Fact]
    public void Les_variables_se_lisent_dans_les_deux_conventions_de_conteneur()
    {
        var document = DocumentHtml.Analyser(
            "<div id=\"variable_ni.VE1\"><label>Email</label>"
            + "<input id=\"ni.VE1\" value=\"pascal.lambert@example.fr\"></div>"
            + "<tr id=\"element.ni.VE2\"><td><label>Site d'arrivée</label></td>"
            + "<td><input id=\"ni.VE2\" value=\"/00 - REGION A/VILLE A/SITE A/\"></td></tr>");

        Assert.Single(document.BlocsParPrefixe("variable_ni.VE"));

        var enTableau = Assert.Single(document.BlocsParPrefixe("element.ni.VE"));
        var (libelle, valeur) = DocumentHtml.LibelleEtValeur(enTableau);

        Assert.Equal("Site d'arrivée", libelle);
        Assert.Equal("/00 - REGION A/VILLE A/SITE A/", valeur);
    }

    [Fact]
    public void Une_liste_deroulante_rend_l_option_retenue()
    {
        var document = DocumentHtml.Analyser(
            "<select id=\"ni.VE75f1bf762b5b72d0\">"
            + "<option value=\"\">-- Aucun --</option>"
            + "<option value=\"12\" selected>PDT03 - Remplacement poste de travail</option>"
            + "<option value=\"13\">PDT01 - Installation poste de travail</option>"
            + "</select>");

        Assert.Equal(
            "PDT03 - Remplacement poste de travail",
            document.OptionSelectionnee("ni.VE75f1bf762b5b72d0"));
    }

    [Fact]
    public void Une_liste_sans_option_retenue_ne_rend_rien()
    {
        var document = DocumentHtml.Analyser(
            "<select id=\"uo\"><option value=\"\">-- Aucun --</option><option value=\"12\">PDT03</option></select>");

        Assert.Null(document.OptionSelectionnee("uo"));
    }

    [Fact]
    public void Un_bloc_de_variable_lit_aussi_une_liste_deroulante()
    {
        var document = DocumentHtml.Analyser(
            "<div id=\"variable_ni.VE75f1\">"
            + "<label>Unité d'oeuvre</label>"
            + "<select id=\"ni.VE75f1\"><option>-- Aucun --</option><option selected>PDT03</option></select>"
            + "</div>");

        var (libelle, valeur) = DocumentHtml.LibelleEtValeur(Assert.Single(document.BlocsParPrefixe("variable_ni.VE")));

        Assert.Equal("Unité d'oeuvre", libelle);
        Assert.Equal("PDT03", valeur);
    }

    [Fact]
    public void Un_champ_multiligne_porte_son_contenu_entre_ses_balises()
    {
        var document = DocumentHtml.Analyser(
            "<div id=\"variable_ni.VEdesc\">"
            + "<label>Description</label>"
            + "<textarea id=\"ni.VEdesc\">Le poste ne démarre plus depuis lundi</textarea>"
            + "</div>");

        var (_, valeur) = DocumentHtml.LibelleEtValeur(Assert.Single(document.BlocsParPrefixe("variable_ni.VE")));

        Assert.Equal("Le poste ne démarre plus depuis lundi", valeur);
    }

    [Fact]
    public void Un_fragment_mal_forme_reste_exploitable()
    {
        var document = DocumentHtml.Analyser(
            "</td></tr><table><tr><td><input id=\"incident.number\" value=\"INC0000001\">"
            + "<td><div id=\"label.incident.location\">Site<span>");

        Assert.Equal("INC0000001", document.ValeurParId("incident.number"));
        Assert.Equal("Site", document.TexteParId("label.incident.location"));
    }

    [Fact]
    public void Un_chevron_qui_n_ouvre_pas_de_balise_est_du_texte()
    {
        var document = DocumentHtml.Analyser(
            "<div id=\"desc\">délai < 5 min</div><input id=\"incident.number\" value=\"INC0000001\">");

        Assert.Equal("INC0000001", document.ValeurParId("incident.number"));
        Assert.Contains("< 5 min", document.TexteParId("desc"));
    }

    [Fact]
    public void Le_script_et_le_style_ne_sont_pas_analyses()
    {
        var document = DocumentHtml.Analyser(
            "<script>if (a<b) { document.write('<input id=\"faux\" value=\"x\">'); }</script>"
            + "<style>.a > .b { color: red }</style>"
            + "<input id=\"incident.number\" value=\"INC0000001\">");

        Assert.Null(document.ValeurParId("faux"));
        Assert.Equal("INC0000001", document.ValeurParId("incident.number"));
    }

    [Fact]
    public void Les_commentaires_sont_ignores()
    {
        var document = DocumentHtml.Analyser(
            "<!-- <input id=\"commente\" value=\"x\"> --><input id=\"vrai\" value=\"y\">");

        Assert.Null(document.ValeurParId("commente"));
        Assert.Equal("y", document.ValeurParId("vrai"));
    }

    [Fact]
    public void Le_premier_identifiant_l_emporte()
    {
        var document = DocumentHtml.Analyser(
            "<input id=\"incident.number\" value=\"INC0000001\">"
            + "<input id=\"incident.number\" value=\"\">");

        Assert.Equal("INC0000001", document.ValeurParId("incident.number"));
    }

    [Fact]
    public void Un_input_n_avale_pas_le_reste_du_formulaire()
    {
        var document = DocumentHtml.Analyser(
            "<div id=\"bloc\"><input id=\"a\" value=\"1\"></div><div id=\"apres\">visible</div>");

        Assert.Equal("visible", document.TexteParId("apres"));
        Assert.DoesNotContain("visible", document.TexteParId("bloc") ?? string.Empty);
    }

    [Fact]
    public void Deux_cellules_voisines_ne_se_collent_pas()
    {
        var document = DocumentHtml.Analyser("<div id=\"ligne\"><td>Numéro</td><td>INC0000001</td></div>");

        Assert.Equal("Numéro INC0000001", document.TexteParId("ligne"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("aucune balise ici")]
    public void Un_fragment_sans_element_est_vide(string? html)
    {
        var document = DocumentHtml.Analyser(html);

        Assert.True(document.EstVide);
        Assert.Equal(0, document.NombreIdentifiants);
    }

    [Fact]
    public void Une_fiche_entiere_s_analyse_sans_faire_attendre()
    {
        var fragment = new StringBuilder();

        for (var i = 0; i < 4000; i++)
        {
            fragment.Append("<div id=\"variable_ni.VE").Append(i).Append("\" class=\"form-group\">")
                .Append("<label class=\"control-label\">Libellé numéro ").Append(i).Append("</label>")
                .Append("<div class=\"sc_variable_editor\"><input id=\"ni.VE").Append(i)
                .Append("\" value=\"valeur ").Append(i).Append("\"></div></div>");
        }

        var chronometre = Stopwatch.StartNew();
        var document = DocumentHtml.Analyser(fragment.ToString());
        var blocs = document.BlocsParPrefixe("variable_ni.VE");
        chronometre.Stop();

        Assert.Equal(4000, blocs.Count);
        Assert.True(
            chronometre.ElapsedMilliseconds < 2000,
            $"L'analyse a demandé {chronometre.ElapsedMilliseconds} ms.");
    }
}
