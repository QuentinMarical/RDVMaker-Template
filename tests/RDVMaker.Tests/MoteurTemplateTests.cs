using RDVMaker.Core.Modeles;
using Xunit;

namespace RDVMaker.Tests;

public class MoteurTemplateTests
{
    [Fact]
    public void Substitue_les_placeholders_connus()
    {
        var contexte = new ContexteTemplate().Ajouter("Ticket", "eINC0000101");

        var resultat = MoteurTemplate.Rendre("Ticket : {{Ticket}}", contexte);

        Assert.Equal("Ticket : eINC0000101", resultat);
    }

    [Fact]
    public void Applique_le_format_demande_a_une_date()
    {
        var contexte = new ContexteTemplate().Ajouter("Date", new DateTime(2026, 8, 3, 14, 30, 0));

        var resultat = MoteurTemplate.Rendre("{{Date:dd/MM/yyyy}}", contexte);

        Assert.Equal("03/08/2026", resultat);
    }

    [Fact]
    public void Supprime_la_ligne_dont_tous_les_placeholders_sont_vides()
    {
        var contexte = new ContexteTemplate()
            .Ajouter("Site", "SITE A")
            .Ajouter("InfoSupplementaire", null);

        var gabarit = "Site : {{Site}}\nInfo : {{InfoSupplementaire}}\nFin";

        var resultat = MoteurTemplate.Rendre(gabarit, contexte);

        Assert.Equal("Site : SITE A\nFin", resultat);
    }

    [Fact]
    public void Conserve_la_ligne_si_au_moins_un_placeholder_est_renseigne()
    {
        var contexte = new ContexteTemplate()
            .Ajouter("Debut", "09h00")
            .Ajouter("Fin", null);

        var resultat = MoteurTemplate.Rendre("De {{Debut}} à {{Fin}}", contexte);

        Assert.Equal("De 09h00 à", resultat);
    }

    /// <summary>
    /// Les zones de saisie WinForms rendent des « \r\n » : laissés tels quels, les appelants
    /// qui repassent la sortie en fins de ligne Windows les doubleraient en « \r\r\n », d'où un
    /// texte double-interligné dans l'aperçu et le presse-papiers.
    /// </summary>
    [Fact]
    public void Ramene_les_fins_de_ligne_dune_valeur_sur_celles_du_gabarit()
    {
        var contexte = new ContexteTemplate()
            .Ajouter("Mission", "Première ligne\r\nDeuxième ligne\rTroisième ligne");

        var resultat = MoteurTemplate.Rendre("{{Mission}}", contexte);

        Assert.Equal("Première ligne\nDeuxième ligne\nTroisième ligne", resultat);
        Assert.DoesNotContain("\r", resultat);
    }

    [Fact]
    public void Conserve_les_lignes_sans_placeholder()
    {
        var contexte = new ContexteTemplate();

        var resultat = MoteurTemplate.Rendre("Bonjour,", contexte);

        Assert.Equal("Bonjour,", resultat);
    }

    [Fact]
    public void Rend_le_contenu_d_un_bloc_actif()
    {
        var contexte = new ContexteTemplate()
            .Ajouter("Box", "ROUEN")
            .ActiverBloc("Livraison");

        var gabarit = "Avant\n{{#Livraison}}\nBox : {{Box}}\n{{/Livraison}}\nAprès";

        var resultat = MoteurTemplate.Rendre(gabarit, contexte);

        Assert.Contains("Box : ROUEN", resultat);
    }

    [Fact]
    public void Supprime_entierement_un_bloc_inactif()
    {
        var contexte = new ContexteTemplate().Ajouter("Box", "ROUEN");

        var gabarit = "Avant\n{{#Livraison}}\nLIVRAISON\nBox : {{Box}}\n{{/Livraison}}\nAprès";

        var resultat = MoteurTemplate.Rendre(gabarit, contexte);

        Assert.DoesNotContain("LIVRAISON", resultat);
        Assert.DoesNotContain("ROUEN", resultat);
        Assert.Equal("Avant\nAprès", resultat);
    }

    [Fact]
    public void Reduit_les_lignes_vides_consecutives()
    {
        var contexte = new ContexteTemplate().Ajouter("A", "un").Ajouter("Vide", null);

        var gabarit = "{{A}}\n\n{{Vide}}\n\n{{Vide}}\n\nfin";

        var resultat = MoteurTemplate.Rendre(gabarit, contexte);

        Assert.Equal("un\n\nfin", resultat);
    }

    [Fact]
    public void Echappe_les_valeurs_en_mode_html()
    {
        var contexte = new ContexteTemplate().Ajouter("Info", "PC <b>HS</b> & bruyant");

        var resultat = MoteurTemplate.Rendre("<div>{{Info}}</div>", contexte, echapperHtml: true);

        Assert.Equal("<div>PC &lt;b&gt;HS&lt;/b&gt; &amp; bruyant</div>", resultat);
    }

    [Fact]
    public void Convertit_les_sauts_de_ligne_en_br_en_mode_html()
    {
        var contexte = new ContexteTemplate().Ajouter("Mission", "Ligne 1\nLigne 2");

        var resultat = MoteurTemplate.Rendre("<div>{{Mission}}</div>", contexte, echapperHtml: true);

        Assert.Equal("<div>Ligne 1<br />Ligne 2</div>", resultat);
    }
}
