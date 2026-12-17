using System.Text.Json;

namespace RDVMaker.Core.ServiceNow;

/// <summary>Les scripts que le navigateur intégré lance dans la page pour appeler l'API de ServiceNow avec la session ouverte.</summary>
public static class ScriptsApi
{
    /// <summary>Le délai d'un appel, en millisecondes : un peu moins que l'attente de la réponse côté application.</summary>
    public const int DelaiAppel = 18_000;

    /// <summary>
    /// Le script qui appelle l'API avec la session et le jeton de la page, et dépose l'enveloppe
    /// <c>{statut, corps, total, reessayer, erreur}</c> dans une variable de la page.
    /// </summary>
    /// <param name="variable">La variable de <c>window</c> où le script dépose son enveloppe.</param>
    /// <param name="methode">GET, ou une méthode d'écriture.</param>
    /// <param name="chemin">Le chemin absolu, <c>/api/now/table/…</c>.</param>
    /// <param name="corps">Le corps JSON d'une écriture, sinon <c>null</c>.</param>
    /// <param name="delai">Le délai au-delà duquel l'appel est abandonné, en millisecondes.</param>
    public static string Appeler(string variable, string methode, string chemin, string? corps, int delai = DelaiAppel) => $$"""
        window[{{JsonSerializer.Serialize(variable)}}] = undefined;
        (async () => {
          const nom = {{JsonSerializer.Serialize(variable)}};
          const controleur = new AbortController();
          const minuteur = setTimeout(() => controleur.abort(), {{delai}});
          try {
            const jeton = window.g_ck || '';
            if ({{JsonSerializer.Serialize(methode != "GET")}} && !jeton) { window[nom] = JSON.stringify({ statut: 0, corps: 'sans-jeton', erreur: 'sans-jeton' }); return; }
            const options = { method: {{JsonSerializer.Serialize(methode)}}, credentials: 'same-origin', signal: controleur.signal, headers: { 'Accept': 'application/json', 'Content-Type': 'application/json', 'X-UserToken': jeton } };
            const envoye = {{JsonSerializer.Serialize(corps)}};
            if (envoye) options.body = envoye;
            const r = await fetch({{JsonSerializer.Serialize(chemin)}}, options);
            window[nom] = JSON.stringify({ statut: r.status, corps: await r.text(), total: r.headers.get('X-Total-Count'), reessayer: r.headers.get('Retry-After') });
          } catch (e) {
            const delai = e && e.name === 'AbortError';
            window[nom] = JSON.stringify({ statut: 0, corps: delai ? 'delai' : 'erreur : ' + e, erreur: delai ? 'delai' : String(e) });
          } finally { clearTimeout(minuteur); }
        })();
        """;
}
