namespace RDVMaker.Core.ServiceNow;

/// <summary>
/// La seule porte des scripts injectés vers <c>g_form</c> hors de <c>getValue</c> et <c>setValue</c> : chaque méthode propre à l'interface
/// classique y est essayée, puis remplacée par une lecture du DOM quand elle manque.
/// </summary>
public static class AccesFormulaire
{
    /// <summary>Le message que donne un script quand <c>g_form</c> n'offre pas même <c>getValue</c>.</summary>
    public const string MessageIndisponible = "API de formulaire indisponible";

    /// <summary>
    /// Le JavaScript qui déclare <c>__rdvForm</c> : <c>disponible</c>, <c>existe(champ)</c>, <c>estReference(champ)</c>, <c>affiche(champ)</c>,
    /// <c>controle(champ)</c> et <c>elementFormulaire()</c>.
    /// </summary>
    public const string Fonctions = """
        const __rdvForm = (() => {
          const f = typeof g_form !== 'undefined' ? g_form : null;
          const disponible = !!f && typeof f.getValue === 'function';
          const methode = (nom, ...args) => { try { return f && typeof f[nom] === 'function' ? f[nom](...args) : undefined; } catch (e) { return undefined; } };
          const table = () => methode('getTableName') || '';
          const controle = c => methode('getControl', c) || document.getElementById(table() + '.' + c);
          const boite = c => methode('getDisplayBox', c) || document.getElementById('sys_display.' + table() + '.' + c);
          const existe = c => {
            if (!disponible) { return false; }
            const present = methode('hasField', c);
            return present === undefined ? !!controle(c) : !!present;
          };
          const estReference = c => {
            const element = methode('getGlideUIElement', c);
            return element ? element.type === 'reference' : !!document.getElementById('sys_display.' + table() + '.' + c);
          };
          const affiche = c => {
            const b = boite(c);
            if (b && b.value) { return b.value; }
            const el = controle(c);
            if (el && el.options && el.selectedIndex >= 0) { return el.options[el.selectedIndex].text; }
            return (disponible && methode('getValue', c)) || '';
          };
          const elementFormulaire = () => methode('getFormElement') || document.getElementById(table() + '.do') || null;
          return { disponible, existe, estReference, affiche, controle, elementFormulaire };
        })();
        """;
}
