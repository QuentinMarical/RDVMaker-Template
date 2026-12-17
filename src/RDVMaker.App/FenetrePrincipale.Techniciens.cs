using RDVMaker.Core.Referentiels;

namespace RDVMaker.App;

public sealed partial class FenetrePrincipale
{
    private void ExporterLesTechniciens()
    {
        using var dialogue = new SaveFileDialog { Filter = "Liste de techniciens RDVMaker (*.json)|*.json", FileName = "techniciens-rdvmaker.json", OverwritePrompt = true };

        if (dialogue.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        Annoncer(_listes.Techniciens.Exporter(dialogue.FileName)
            ? $"{_listes.Techniciens.Techniciens.Count} technicien(s) exporté(s) vers {dialogue.FileName}."
            : "La liste des techniciens n'a pas pu être exportée.");
    }

    private void ImporterDesTechniciens()
    {
        using var dialogue = new OpenFileDialog { Filter = "Liste de techniciens RDVMaker (*.json)|*.json|Tous les fichiers (*.*)|*.*" };

        if (dialogue.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var ajoutes = _listes.Techniciens.Importer(dialogue.FileName);

        if (ajoutes < 0)
        {
            Annoncer("Ce fichier n'est pas une liste de techniciens RDVMaker exploitable.");
            return;
        }

        _listes.Techniciens.Enregistrer();
        _rendezVous.RafraichirTechniciens();
        _vueListes.Rafraichir();
        Annoncer($"Liste importée : {ajoutes} technicien(s) ajouté(s), {_listes.Techniciens.Techniciens.Count} au total.");
    }

    private async Task LireUnTechnicienDansServiceNow()
    {
        if (_navigateur is null)
        {
            Annoncer("Ouvrez d'abord une fiche ServiceNow, puis choisissez l'agent dans « Affecté à ».");
            return;
        }

        var lue = await _navigateur.LireLAffectation();

        if (lue is null)
        {
            Annoncer("Aucun agent dans « Affecté à » : choisissez-le dans la fiche (sans l'enregistrer), puis relancez la lecture.");
            return;
        }

        var techniciens = _listes.Techniciens;
        var existant = techniciens.Trouver($"{lue.NomNormalise} {lue.PrenomNormalise}");
        var propose = (existant?.Copie() ?? new Technicien()).Completer(lue);

        using var dialogue = new FrmTechnicien(existant, propose);

        if (dialogue.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var retenu = dialogue.Resultat;

        if (!(existant is null ? techniciens.Ajouter(retenu) : techniciens.Modifier(existant.Affichage, retenu)))
        {
            Annoncer($"« {retenu.Affichage} » existe déjà dans la liste des techniciens : enregistrement refusé.");
            return;
        }

        _rendezVous.RafraichirTechniciens();
        _vueListes.Rafraichir();
        Annoncer(techniciens.Enregistrer()
            ? $"Technicien « {retenu.Affichage} » {(existant is null ? "ajouté" : "mis à jour")} d'après ServiceNow."
            : $"Technicien « {retenu.Affichage} » retenu pour cette session seulement : la liste n'a pas pu être écrite.");
    }
}
