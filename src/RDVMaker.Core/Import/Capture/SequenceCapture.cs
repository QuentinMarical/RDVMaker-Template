namespace RDVMaker.Core.Import;

/// <summary>Issue d'une tentative de capture.</summary>
public enum EtatCapture
{
    Ok,

    /// <summary>Aucun processus du navigateur n'a de fenêtre principale.</summary>
    NavigateurAbsent,

    /// <summary>
    /// La fenêtre n'a pas pris le premier plan. Windows refuse le vol de focus à un processus
    /// qui ne l'a pas déjà, et il le refuse en silence.
    /// </summary>
    FocusRefuse,

    /// <summary>Un autre processus détenait le presse-papiers.</summary>
    PressePapiersIndisponible,

    /// <summary>La sentinelle n'a jamais été remplacée : le Ctrl+C n'a rien produit.</summary>
    AucuneCopie,
}

/// <summary>Ce qu'une capture a ramené.</summary>
public sealed record ResultatCapture(EtatCapture Etat, string? Html, string? Texte, string Message);

/// <summary>Fenêtres du poste. Implémentée côté application, où vit le P/Invoke.</summary>
public interface IPilotageFenetre
{
    /// <summary>Fenêtres principales des processus portant ce nom. Jamais de poignée nulle.</summary>
    IReadOnlyList<nint> FenetresPrincipales(string nomProcessus);

    /// <summary>Restaure puis met au premier plan. Le retour ne fait pas foi, voir la remarque.</summary>
    bool Activer(nint fenetre);

    nint FenetreActive();
}

/// <summary>Presse-papiers du poste.</summary>
public interface IPressePapiers
{
    string? LireTexte();

    string? LireHtml();

    bool EcrireTexte(string texte);

    bool Vider();
}

/// <summary>Synthèse de frappe.</summary>
public interface IClavier
{
    void Envoyer(string touches);
}

/// <summary>
/// Enchaînement « mettre le navigateur au premier plan, tout sélectionner, copier, relire ».
/// </summary>
public sealed class SequenceCapture
{
    private readonly IPilotageFenetre _fenetres;
    private readonly IPressePapiers _pressePapiers;
    private readonly IClavier _clavier;

    public SequenceCapture(IPilotageFenetre fenetres, IPressePapiers pressePapiers, IClavier clavier)
    {
        _fenetres = fenetres;
        _pressePapiers = pressePapiers;
        _clavier = clavier;
    }

    internal Action<TimeSpan> Patienter { get; set; } = Thread.Sleep;

    /// <summary>
    /// Marqueur écrit avant la copie. C'est lui qui permet de savoir que le Ctrl+C a produit
    /// quelque chose, plutôt que de faire confiance à un délai fixe.
    /// </summary>
    internal Func<string> Sentinelle { get; set; } = () => $"RDVMAKER-CAPTURE-{Guid.NewGuid():N}";

    internal TimeSpan DelaiApresFocus { get; set; } = TimeSpan.FromMilliseconds(400);

    internal TimeSpan DelaiEntreTouches { get; set; } = TimeSpan.FromMilliseconds(150);

    internal TimeSpan PasDeScrutation { get; set; } = TimeSpan.FromMilliseconds(100);

    /// <summary>Une fiche ServiceNow pèse près d'un mégaoctet : la copie n'est pas instantanée.</summary>
    internal TimeSpan AttenteMaximaleCopie { get; set; } = TimeSpan.FromSeconds(3);

    /// <param name="processus">Noms à essayer dans l'ordre : « msedge », puis les replis.</param>
    public ResultatCapture Capturer(IReadOnlyList<string> processus)
    {
        ArgumentNullException.ThrowIfNull(processus);

        var fenetre = PremiereFenetre(processus);

        if (fenetre == 0)
        {
            return Echec(
                EtatCapture.NavigateurAbsent,
                "Le navigateur n'est pas ouvert. Ouvrez la fiche ServiceNow, ou utilisez "
                + "Fichier ▸ Importer le presse-papiers après avoir fait Ctrl+A puis Ctrl+C.");
        }

        var anterieur = _pressePapiers.LireTexte();

        _fenetres.Activer(fenetre);
        Patienter(DelaiApresFocus);

        if (_fenetres.FenetreActive() != fenetre)
        {
            Restaurer(anterieur);

            return Echec(
                EtatCapture.FocusRefuse,
                "Le navigateur n'a pas pris le premier plan. Cliquez dans la fiche, "
                + "faites Ctrl+A puis Ctrl+C, et utilisez Fichier ▸ Importer le presse-papiers.");
        }

        var sentinelle = Sentinelle();

        if (!_pressePapiers.EcrireTexte(sentinelle))
        {
            return Echec(
                EtatCapture.PressePapiersIndisponible,
                "Le presse-papiers est occupé par une autre application. Réessayez dans un instant.");
        }

        _clavier.Envoyer("^a");
        Patienter(DelaiEntreTouches);
        _clavier.Envoyer("^c");

        if (!AttendreLaCopie(sentinelle))
        {
            Restaurer(anterieur);

            return Echec(
                EtatCapture.AucuneCopie,
                "Le navigateur n'a rien copié. La fiche a-t-elle bien le focus ? "
                + "Sur l'interface classique, cliquez d'abord dans le formulaire lui-même.");
        }

        var html = _pressePapiers.LireHtml();
        var texte = _pressePapiers.LireTexte();

        Restaurer(anterieur);

        return new ResultatCapture(EtatCapture.Ok, html, texte, "Fiche capturée.");
    }

    private nint PremiereFenetre(IReadOnlyList<string> processus) =>
        processus
            .Where(nom => !string.IsNullOrWhiteSpace(nom))
            .SelectMany(nom => _fenetres.FenetresPrincipales(nom))
            .FirstOrDefault(fenetre => fenetre != 0);

    /// <summary>Scrute jusqu'à ce que le presse-papiers cesse de porter la sentinelle.</summary>
    private bool AttendreLaCopie(string sentinelle)
    {
        var restant = AttenteMaximaleCopie;

        while (restant > TimeSpan.Zero)
        {
            Patienter(PasDeScrutation);
            restant -= PasDeScrutation;

            var actuel = _pressePapiers.LireTexte();

            if (!string.IsNullOrEmpty(actuel)
                && !string.Equals(actuel, sentinelle, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Repose ce que le presse-papiers portait avant la capture.</summary>
    private void Restaurer(string? anterieur)
    {
        if (string.IsNullOrEmpty(anterieur))
        {
            _pressePapiers.Vider();
            return;
        }

        _pressePapiers.EcrireTexte(anterieur);
    }

    private static ResultatCapture Echec(EtatCapture etat, string message) =>
        new(etat, null, null, message);
}
