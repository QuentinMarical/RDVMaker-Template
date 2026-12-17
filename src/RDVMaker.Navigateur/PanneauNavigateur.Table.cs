using System.Runtime.InteropServices;
using System.Text.Json;
using RDVMaker.Core.ServiceNow;

namespace RDVMaker.Navigateur;

/// <summary>Le transport unique vers l'API de ServiceNow : un appel lancé dans la page, avec sa session et son jeton, et son enveloppe relue.</summary>
public sealed partial class PanneauNavigateur
{
    /// <summary>Le dernier appel qui n'a pas abouti, pour dire au technicien pourquoi ; <c>null</c> après un succès.</summary>
    public ReponseTable? DernierEchec { get; private set; }

    /// <summary>Lit l'API de table avec la session de la page.</summary>
    /// <param name="requete">La lecture, colonnes et volume bornés.</param>
    /// <returns>La réponse, jamais <c>null</c> : son motif dit pourquoi elle a échoué.</returns>
    public Task<ReponseTable> AppelerTable(RequeteTable requete) => AppelerApi("__rdvTable", "GET", requete.Chemin(), null);

    /// <summary>Lit toutes les pages d'une liste avec la session de la page.</summary>
    /// <param name="requete">La première page.</param>
    /// <param name="plafond">Le nombre maximal d'enregistrements lus.</param>
    /// <returns>Ce qui a été lu ; une page en échec garde ce qui précède et renseigne <see cref="DernierEchec"/>.</returns>
    public async Task<ResultatPagine> LireTout(RequeteTable requete, int plafond = LecturePaginee.PlafondParDefaut)
    {
        var resultat = await LecturePaginee.Tout(requete, AppelerTable, plafond);

        if (resultat.Tronquee)
        {
            RDVMaker.Core.Infrastructure.Journal.Info($"API : GET /api/now/table/{requete.Table} : lecture arrêtée à {plafond} enregistrements.");
        }

        return resultat;
    }

    /// <summary>Lance un appel dans la page et lit sa réponse.</summary>
    /// <param name="variable">La variable de <c>window</c> où le script dépose son enveloppe.</param>
    /// <param name="methode">GET ou PATCH.</param>
    /// <param name="chemin">Le chemin absolu.</param>
    /// <param name="corps">Le corps d'une écriture, sinon <c>null</c>.</param>
    private async Task<ReponseTable> AppelerApi(string variable, string methode, string chemin, string? corps)
    {
        var reponse = ReponseTable.Lire(await Enveloppe(variable, methode, chemin, corps));

        DernierEchec = reponse.Reussie ? null : reponse;

        if (!reponse.Reussie)
        {
            RDVMaker.Core.Infrastructure.Journal.Info($"API : {methode} {CheminSansRequete(chemin)} : {reponse.Motif} (HTTP {reponse.Statut}).");
        }

        return reponse;
    }

    /// <summary>L'enveloppe brute <c>{ statut, corps, total, reessayer, erreur }</c>, ou <c>null</c> quand rien n'est arrivé à temps.</summary>
    private async Task<string?> Enveloppe(string variable, string methode, string chemin, string? corps)
    {
        if (!_pret || _navigateur.CoreWebView2 is null)
        {
            return JsonSerializer.Serialize(new { statut = 0, erreur = "navigateur non démarré" });
        }

        try
        {
            _ = await ExecuterScript(ScriptsApi.Appeler(variable, methode, chemin, corps));

            for (var essai = 0; essai < LecturesDeLaReponse; essai++)
            {
                await Task.Delay(100);

                var reponse = Deserialiser(await ExecuterScript($"window[{JsonSerializer.Serialize(variable)}] ?? ''"));

                if (!string.IsNullOrEmpty(reponse))
                {
                    return reponse;
                }
            }

            return null;
        }
        catch (Exception ex) when (ex is InvalidOperationException or COMException or ObjectDisposedException)
        {
            return JsonSerializer.Serialize(new { statut = 0, erreur = ex.Message });
        }
    }

    private static string CheminSansRequete(string chemin) => chemin.Split('?')[0];

    /// <summary>
    /// Les fonctions communes aux scripts de page : <c>__rdvLire</c> lit l'API de table en asynchrone, avec la session et le jeton de la
    /// page, un délai et les en-têtes du transport, et rend <c>result</c> ou <c>null</c> ; <c>__rdvEchapper</c> double les <c>^</c>.
    /// </summary>
    private const string FonctionsDePage = """
        const __rdvLire = async (url) => {
          const controleur = new AbortController();
          const minuteur = setTimeout(() => controleur.abort(), 15000);
          try {
            const jeton = window.g_ck || (window.top && window.top.g_ck) || '';
            const r = await fetch(url, { credentials: 'same-origin', signal: controleur.signal, headers: { 'Accept': 'application/json', 'X-UserToken': jeton } });
            if (!r.ok) { return null; }
            const j = await r.json();
            return j && j.result !== undefined ? j.result : null;
          } catch (e) { return null; } finally { clearTimeout(minuteur); }
        };
        const __rdvEchapper = v => String(v ?? '').replace(/\^/g, '^^');
        """ + "\n" + RDVMaker.Core.ServiceNow.AccesFormulaire.Fonctions;

    /// <summary>
    /// Exécute un script asynchrone dans la page puis dans chaque cadre, et rend le premier résultat accepté. Le script est une
    /// expression <c>(async () => { … })()</c> qui rend une chaîne ; il dispose de <see cref="FonctionsDePage"/>. Le résultat est déposé
    /// dans la page puis relu : <c>ExecuteScriptAsync</c> n'attend pas une promesse.
    /// </summary>
    private async Task<string?> PremierResultatAsynchrone(string script, Func<string?, bool> accepte)
    {
        var enveloppe = "window.__rdvPremier = undefined; (async () => { " + FonctionsDePage
                        + " try { const v = await (" + script.Trim() + "); window.__rdvPremier = JSON.stringify({ v: v === undefined ? null : v }); }"
                        + " catch (e) { window.__rdvPremier = JSON.stringify({ v: null }); } })();";

        var contextes = new List<Func<string, Task<string>>> { s => _navigateur.CoreWebView2!.ExecuteScriptAsync(s) };
        contextes.AddRange(_cadres.ToArray().Select(c => (Func<string, Task<string>>)(s => c.ExecuteScriptAsync(s))));

        foreach (var executer in contextes)
        {
            try
            {
                _ = await executer(enveloppe);

                for (var essai = 0; essai < LecturesDeLaReponse; essai++)
                {
                    await Task.Delay(100);

                    if (Deserialiser(await executer("window.__rdvPremier ?? ''")) is { Length: > 0 } brut)
                    {
                        using var document = JsonDocument.Parse(brut);
                        var valeur = document.RootElement.GetProperty("v");
                        var resultat = valeur.ValueKind switch
                        {
                            JsonValueKind.String => valeur.GetString(),
                            JsonValueKind.Null => null,
                            _ => valeur.GetRawText(),
                        };

                        if (accepte(resultat))
                        {
                            return resultat;
                        }

                        break;
                    }
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException or COMException or ObjectDisposedException or JsonException or KeyNotFoundException)
            {
            }
        }

        return null;
    }
}
