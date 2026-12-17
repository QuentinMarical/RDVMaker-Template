using RDVMaker.Core.Validation;
using Xunit;

namespace RDVMaker.Tests;

public class ListeParticipantsTests
{
    private static readonly string Ligne = Environment.NewLine;

    [Fact]
    public void Une_adresse_est_trouvee_quels_que_soient_la_casse_et_le_separateur() =>
        Assert.True(ListeParticipants.Contient("a@exemple.fr; B@Exemple.fr", "b@exemple.fr"));

    [Fact]
    public void Une_adresse_vide_n_est_jamais_trouvee() =>
        Assert.False(ListeParticipants.Contient("a@exemple.fr", " "));

    [Fact]
    public void Ajouter_ne_duplique_pas() =>
        Assert.Equal("a@exemple.fr", ListeParticipants.Basculer("a@exemple.fr", "A@exemple.fr", presente: true).ToLowerInvariant());

    [Fact]
    public void Retirer_garde_les_autres_adresses() =>
        Assert.Equal("a@exemple.fr" + Ligne + "c@exemple.fr", ListeParticipants.Basculer("a@exemple.fr; b@exemple.fr; c@exemple.fr", "b@exemple.fr", presente: false));

    [Fact]
    public void Changer_de_technicien_remplace_ses_adresses_sans_toucher_aux_autres()
    {
        var liste = ListeParticipants.Remplacer("saisie@exemple.fr" + Ligne + "ancien@exemple.fr", ["ancien@exemple.fr"], ["nouveau@exemple.fr", null]);

        Assert.Equal("saisie@exemple.fr" + Ligne + "nouveau@exemple.fr", liste);
    }
}
