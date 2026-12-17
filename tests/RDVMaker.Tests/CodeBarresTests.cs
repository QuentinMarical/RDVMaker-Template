using System.Globalization;
using RDVMaker.Core.Domaine;
using RDVMaker.Core.Modeles;
using Xunit;

namespace RDVMaker.Tests;

/// <summary>
/// Le technicien retape aujourd'hui à la main, dans ServiceNow, quatre valeurs lues sur la fiche
/// imprimée : le numéro de demande, le matricule de l'utilisateur et les deux étiquettes de
/// matériel.
/// </summary>
public class CodeBarresTests
{
    private static ModeleInvitation Modele() => ModeleInvitation.Charger();

    private static Intervention Intervention() => new()
    {
        Ticket = "eINC0000101",
        Compte = "CLIENTA",
        TypeCode = "PDT03",
        TypeLibelle = "Remplacement poste de travail",
        Utilisateur = new Personne { Identite = "MARTIN Claire - A12345" },
        MaterielARetirer = "PC-0099887",
        MaterielAInstaller = "PC-0123456",
    };

    [Theory]
    [InlineData("A")]
    [InlineData("eINC0000101")]
    [InlineData("eSCTASK0000202")]
    [InlineData("PC-0099887")]
    [InlineData("QM4CFABL")]
    [InlineData("DS6696")]
    [InlineData("123456")]
    [InlineData("Sac a dos 12")]
    public void Un_lecteur_relit_le_code_trace(string valeur)
    {
        Assert.Equal(valeur, Decoder(CodeBarres.Svg(valeur)!.Html));
    }

    [Fact]
    public void Le_code_reste_lisible_quand_le_module_n_est_que_de_deux_pixels()
    {
        Assert.Equal("eINC0000101", Decoder(CodeBarres.Svg("eINC0000101")!.Html, pixelsParModule: 2));
    }

    [Fact]
    public void Une_valeur_trop_longue_pour_un_code_128_ne_donne_pas_de_code()
    {
        Assert.Null(CodeBarres.Svg(new string('A', 200)));
    }

    [Fact]
    public void Une_valeur_vide_ne_produit_aucun_code()
    {
        Assert.Null(CodeBarres.Svg(null));
        Assert.Null(CodeBarres.Svg("   "));
    }

    [Fact]
    public void Un_caractere_hors_du_jeu_b_est_refuse_plutot_qu_encode_de_travers()
    {
        Assert.Null(CodeBarres.Svg("PC-é0099"));
        Assert.False(CodeBarres.EstEncodable("PC-é0099"));
    }

    [Fact]
    public void Les_dimensions_sont_en_millimetres_avec_un_point_decimal()
    {
        var svg = CodeBarres.Svg("A")!.Html;
        var avantLeTexte = svg.Split("aria-label=\"", StringSplitOptions.None)[0];

        Assert.Contains("mm\"", svg, StringComparison.Ordinal);

        Assert.DoesNotContain(",", avantLeTexte, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("MARTIN Claire - A12345", "A12345")]
    [InlineData("MARTIN Claire-A12345", "A12345")]
    [InlineData("MARTIN Jean - Pierre", null)]
    [InlineData("MARTIN Claire", null)]
    [InlineData("", null)]
    public void Le_matricule_est_extrait_de_l_identite(string identite, string? attendu)
    {
        Assert.Equal(attendu, new Personne { Identite = identite }.Matricule);
    }

    [Fact]
    public void Le_matricule_ne_s_ecrit_pas_dans_les_fichiers()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(
            new Personne { Identite = "MARTIN Claire - A12345" });

        Assert.DoesNotContain("Matricule", json, StringComparison.Ordinal);
    }

    [Fact]
    public void La_fiche_porte_les_quatre_codes_barres()
    {
        Assert.Equal(4, NombreDeCodes(Modele().GenererFiche(Intervention())));
    }

    [Theory]
    [InlineData("eINC0000101")]
    [InlineData("A12345")]
    [InlineData("PC-0099887")]
    [InlineData("PC-0123456")]
    public void Chaque_code_barres_annonce_la_valeur_qu_il_encode(string valeur)
    {
        Assert.Contains(valeur, LabelsAccessibles(Modele().GenererFiche(Intervention())));
    }

    [Fact]
    public void Chaque_code_barres_a_sa_case_et_son_libelle_dans_le_coupon()
    {
        var fiche = Modele().GenererFiche(Intervention());

        var lignes = fiche
            .Split('\n')
            .Where(ligne => ligne.Contains("<svg", StringComparison.Ordinal))
            .ToList();

        Assert.Equal(4, lignes.Count);

        foreach (var ligne in lignes)
        {
            Assert.Contains("class=\"case\"", ligne, StringComparison.Ordinal);
            Assert.Contains("class=\"lib\"", ligne, StringComparison.Ordinal);
        }

        Assert.True(fiche.IndexOf("class=\"coupon\"", StringComparison.Ordinal) > fiche.IndexOf("class=\"corps\"", StringComparison.Ordinal));
        Assert.Equal(-1, fiche[..fiche.IndexOf("class=\"coupon\"", StringComparison.Ordinal)].IndexOf("<svg", StringComparison.Ordinal));
    }

    [Fact]
    public void Le_coupon_rappelle_le_beneficiaire_sans_son_matricule_et_le_ticket()
    {
        var intervention = Intervention();
        intervention.Utilisateur.Identite = "MARTIN Claire - A12345";

        var coupon = Modele().GenererFiche(intervention).Split("class=\"coupon\"", StringSplitOptions.None)[1];
        var rappel = coupon.Split("class=\"cases\"", StringSplitOptions.None)[0];

        Assert.Contains("MARTIN Claire", rappel, StringComparison.Ordinal);
        Assert.DoesNotContain("A12345", rappel, StringComparison.Ordinal);
        Assert.Contains(intervention.Ticket!, rappel, StringComparison.Ordinal);
    }

    [Fact]
    public void Sans_aucun_code_barres_la_fiche_n_a_pas_de_coupon()
    {
        var intervention = new Intervention { Ticket = null, MaterielARetirer = null, MaterielAInstaller = null };
        intervention.Utilisateur.Identite = null;

        var fiche = Modele().GenererFiche(intervention);

        Assert.Equal(0, NombreDeCodes(fiche));
        Assert.DoesNotContain("class=\"coupon\"", fiche, StringComparison.Ordinal);
    }

    [Fact]
    public void Le_ticket_multiple_n_encode_que_le_premier()
    {
        var intervention = Intervention();
        intervention.Ticket = "eINC0000101 + eINC0000102";

        var labels = LabelsAccessibles(Modele().GenererFiche(intervention));

        Assert.Contains("eINC0000101", labels);
        Assert.DoesNotContain("eINC0000102", labels);
    }

    [Fact]
    public void Une_valeur_absente_ne_laisse_ni_code_barres_ni_ligne_vide()
    {
        var intervention = Intervention();
        intervention.MaterielAInstaller = null;

        var fiche = Modele().GenererFiche(intervention);

        Assert.Equal(3, NombreDeCodes(fiche));
        Assert.DoesNotContain("À installer", fiche, StringComparison.Ordinal);
    }

    [Fact]
    public void Le_corps_du_courriel_ne_porte_pas_de_code_barres()
    {
        var intervention = Intervention();

        Assert.Equal(0, NombreDeCodes(Modele().GenererCorpsHtml(intervention)));
        Assert.Equal(0, NombreDeCodes(Modele().GenererCorpsTexte(intervention)));
    }

    private static int NombreDeCodes(string rendu) =>
        rendu.Split("<svg", StringSplitOptions.None).Length - 1;

    private static string LabelsAccessibles(string html) =>
        string.Join(
            "\n",
            html.Split("aria-label=\"", StringSplitOptions.None)
                .Skip(1)
                .Select(morceau => morceau.Split('"')[0]));

    /// <summary>
    /// Rend le SVG en niveaux de gris, à <paramref name="pixelsParModule"/> pixels par module, puis
    /// le fait lire par le décodeur Code 128 de ZXing.
    /// </summary>
    private static string? Decoder(string svg, int pixelsParModule = 3)
    {
        var rectangles = Largeurs(svg);
        Assert.NotEmpty(rectangles);

        var viewBox = svg.Split("viewBox=\"0 0 ", StringSplitOptions.None)[1].Split(' ')[0];
        var largeurMm = double.Parse(viewBox, System.Globalization.CultureInfo.InvariantCulture);
        var pixelsParMm = pixelsParModule / CodeBarres.LargeurModuleMm;
        var largeur = (int)Math.Round(largeurMm * pixelsParMm);
        const int hauteur = 40;

        var pixels = new byte[largeur * hauteur];
        Array.Fill(pixels, (byte)255);

        foreach (var (x, l) in BarresAvecPosition(svg))
        {
            var debut = (int)Math.Round(x * pixelsParMm);
            var fin = (int)Math.Round((x + l) * pixelsParMm);

            for (var ligne = 0; ligne < hauteur; ligne++)
            {
                for (var colonne = debut; colonne < fin; colonne++)
                {
                    pixels[(ligne * largeur) + colonne] = 0;
                }
            }
        }

        var source = new ZXing.RGBLuminanceSource(pixels, largeur, hauteur, ZXing.RGBLuminanceSource.BitmapFormat.Gray8);
        var lecteur = new ZXing.BarcodeReaderGeneric
        {
            Options = new ZXing.Common.DecodingOptions
            {
                PossibleFormats = [ZXing.BarcodeFormat.CODE_128],
                TryHarder = true,
            },
        };

        return lecteur.Decode(source)?.Text;
    }

    /// <summary>Position et largeur, en millimètres, de chaque barre noire du tracé.</summary>
    private static IEnumerable<(double X, double Largeur)> BarresAvecPosition(string svg)
    {
        foreach (var morceau in svg.Split("<rect", StringSplitOptions.None).Skip(2))
        {
            double Attribut(string nom) => double.Parse(
                morceau.Split($" {nom}=\"", StringSplitOptions.None)[1].Split('"')[0],
                System.Globalization.CultureInfo.InvariantCulture);

            yield return (Attribut("x"), Attribut("width"));
        }
    }

    /// <summary>Largeurs des barres noires, dans l'ordre du tracé.</summary>
    private static List<double> Largeurs(string svg) =>
        svg.Split("<rect", StringSplitOptions.None)
            .Skip(1)
            .Where(rectangle => rectangle.Contains("#000000", StringComparison.Ordinal))
            .Select(rectangle => double.Parse(
                rectangle.Split("width=\"", StringSplitOptions.None)[1].Split('"')[0],
                CultureInfo.InvariantCulture))
            .ToList();
}
