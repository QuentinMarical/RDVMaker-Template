using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using RDVMaker.Core.ServiceNow;

namespace RDVMaker.Navigateur;

/// <summary>La session ServiceNow de la page : où vit le jeton, et comment lancer un script là où il est.</summary>
public sealed partial class PanneauNavigateur
{
    private const int LecturesDeLaReponse = (ScriptsApi.DelaiAppel / 100) + 20;

    /// <summary>Le cadre où vit le jeton de session : la page elle-même, ou le cadre de la fiche quand l'interface l'enferme.</summary>
    private CoreWebView2Frame? _cadreDuJeton;

    private async Task<string> ExecuterScript(string script) =>
        _cadreDuJeton is { } cadre
            ? await cadre.ExecuteScriptAsync(script)
            : await _navigateur.CoreWebView2!.ExecuteScriptAsync(script);

    /// <summary>
    /// Cherche le jeton de session — <c>g_ck</c> — dans la page, puis dans ses cadres : sur l'interface Next Experience, la page
    /// d'accueil n'en porte pas, et c'est le cadre de la fiche classique qui le définit. Le cadre trouvé sert ensuite aux appels de l'API.
    /// </summary>
    private async Task<bool> JetonPresent()
    {
        _cadreDuJeton = null;

        if (await _navigateur.CoreWebView2!.ExecuteScriptAsync("!!window.g_ck") == "true")
        {
            return true;
        }

        foreach (var cadre in _cadres.ToArray())
        {
            try
            {
                if (await cadre.ExecuteScriptAsync("!!window.g_ck") == "true")
                {
                    _cadreDuJeton = cadre;

                    return true;
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException or COMException or ObjectDisposedException)
            {
            }
        }

        return false;
    }
}
