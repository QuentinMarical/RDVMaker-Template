using RDVMaker.App;
using RDVMaker.Core.Import;

namespace RDVMaker.App;

public sealed partial class FenetrePrincipale
{
    private readonly HashSet<string> _departementsIgnores = new(StringComparer.OrdinalIgnoreCase);

    private void AppliquerLesAlias(ResultatImport resultat)
    {
        var intervention = resultat.Intervention!;

        if (!string.IsNullOrWhiteSpace(intervention.ServiceContact)
            && _listes.Alias.AliasDe(intervention.ServiceContact.Trim()) is { } aliasDuContact)
        {
            intervention.ServiceContact = aliasDuContact;
        }

        var departement = resultat.Champs["_departementUtilisateur"];

        if (departement is null
            || !string.Equals(intervention.Service?.Trim(), departement, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (_listes.Alias.AliasDe(departement) is { } alias)
        {
            intervention.Service = alias;
            return;
        }

        if (!_departementsIgnores.Add(departement))
        {
            return;
        }

        using var dialogue = new FrmAliasService(departement, string.Empty, depuisLeFormulaire: true);

        if (dialogue.ShowDialog(this) == DialogResult.OK && dialogue.Choix == ChoixAlias.Enregistrer
            && _listes.Alias.Definir(departement, dialogue.Alias))
        {
            _listes.Alias.Enregistrer();
            _departementsIgnores.Remove(departement);
            intervention.Service = dialogue.Alias;
        }
    }
}
