using RDVMaker.Navigateur.Controles;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using RDVMaker.Core.Import;
using RDVMaker.Core.Referentiels;

namespace RDVMaker.Navigateur;

/// <summary>Ce que le navigateur est en train de faire pour le formulaire.</summary>
internal enum DemandeNavigateur
{
    /// <summary>Navigation libre : rien n'est lu ni écrit tant que le coordinateur ne le demande pas.</summary>
    Aucune,

    /// <summary>Lire la fiche dès qu'elle s'affiche, pour remplir le formulaire.</summary>
    Import,

}

/// <summary>La fiche lue, prête à passer par le chemin d'import habituel.</summary>
/// <param name="Capture">Le document, habillé d'un en-tête de capture.</param>
/// <param name="Lecture">Le volume lu, à joindre au rapport quand l'import ne reconnaît rien.</param>
public sealed class CaptureNavigateurEventArgs(string capture, string? lecture) : EventArgs
{
    public string Capture { get; } = capture;

    public string? Lecture { get; } = lecture;
}

/// <summary>
/// Navigateur embarqué, fixé à droite de la prise de rendez-vous : le coordinateur ouvre sa fiche
/// ici, et l'import lit le document directement, sans passer par le presse-papiers.
/// </summary>
public sealed partial class PanneauNavigateur : UserControl
{
    private readonly CatalogueExtraction _catalogue;
    private readonly CatalogueComptes _comptes;
    private readonly WebView2 _navigateur = new() { Dock = DockStyle.Fill };
    private readonly Label _lblEtat = new();
    private readonly BarreDeChargement _progression = new();
    private readonly BoutonIcone _btnInstances = new();
    private readonly Panel _voile = new();
    private readonly Func<string, Color?> _couleurDeCompte;

    /// <summary>L'application quitte elle-même la page : la question « Quitter le site ? » de la page n'a pas lieu d'être posée.</summary>
    private bool _departVolontaire;

    /// <summary>
    /// Dernière fiche lue, que les données soient encore là ou non : c'est elle qui empêche l'import automatique de rejouer la même fiche.
    /// </summary>
    private (string? SysId, string? Numero)? _identiteTraitee;


    /// <summary>Nombre de lectures tentées avant de renoncer, et délai qui les sépare.</summary>
    private const int TentativesLecture = 24;

    private const int MillisecondesEntreTentatives = 500;

    private readonly TextBox _txtAdresse = new();
    private readonly BoutonIcone _btnRetour = new();
    private readonly BoutonIcone _btnAvance = new();

    /// <summary>
    /// Cadres vivants de la page, tenus à jour par le moteur. C'est là que vit la fiche sur
    /// l'interface Next Experience, hors d'atteinte du JavaScript de la page.
    /// </summary>
    private readonly List<CoreWebView2Frame> _cadres = new();

    private bool _pret;

    private bool _demarrageEnCours;

    /// <summary>Adresse à ouvrir dès que le moteur est prêt, quand la demande est arrivée avant lui.</summary>
    private string? _adresseEnAttente;

    private DemandeNavigateur _demande = DemandeNavigateur.Aucune;

    /// <summary>Une lecture est en cours.</summary>
    private bool _lectureEnCours;

    private readonly IReadOnlyList<string> _domainesAuthentificationWindows;

    public PanneauNavigateur(
        CatalogueExtraction catalogue,
        CatalogueComptes comptes,
        IReadOnlyList<string> domainesAuthentificationWindows,
        Func<string, Color?> couleurDeCompte)
    {
        _catalogue = catalogue;
        _comptes = comptes;
        _couleurDeCompte = couleurDeCompte;
        _domainesAuthentificationWindows = domainesAuthentificationWindows;

        BackColor = ThemeNavigateur.FondSection;
        Font = ThemeNavigateur.PoliceBase;

        ConstruireBarre();
        Controls.Add(_navigateur);
        Controls.Add(BarreOutils());
        Controls.Add(BarreAdresse());
        ConstruireLeVoile();
        Controls.Add(_voile);
        _voile.BringToFront();
        AfficherLeVoile(true);
    }

    /// <summary>La fiche lue est prête : le formulaire peut l'importer par le chemin habituel.</summary>
    public event EventHandler<CaptureNavigateurEventArgs>? CapturePrete;

    /// <summary>Le coordinateur a choisi l'instance à ouvrir : compte et hôte.</summary>
    public event EventHandler<(string Compte, string Hote)>? InstanceChoisie;


    /// <summary>Le compte de l'instance affichée, déduit de son hôte, ou <c>null</c> hors d'une instance connue.</summary>
    public string? CompteAffiche => _catalogue.Instance(EnTeteCfHtml.Hote(DerniereAdresse))?.Compte;

    /// <summary>
    /// Le document de la dernière fiche lue, prêt à passer par le chemin d'import habituel, et
    /// <c>null</c> tant que rien n'a été importé pour la demande en cours.
    /// </summary>
    public string? CaptureRetenue { get; private set; }

    /// <summary>Adresse de la page affichée, pour rouvrir au même endroit.</summary>
    public string? DerniereAdresse { get; private set; }

    /// <summary>Volume réellement lu, à joindre au rapport quand l'import ne reconnaît rien.</summary>
    public string? DerniereLecture { get; private set; }

    /// <summary>Ouvre la fiche indiquée et l'importe dès qu'elle s'affiche.</summary>
    /// <param name="adresse">La fiche à ouvrir, ou <c>null</c> pour lire celle qui est déjà affichée.</param>
    public async Task DemanderImport(string? adresse)
    {
        Demander(DemandeNavigateur.Import);
        await Ouvrir(adresse);
    }

    private void Demander(DemandeNavigateur demande)
    {
        _demande = demande;
        CaptureRetenue = null;
        DerniereLecture = null;
        _lblEtat.Text = demande == DemandeNavigateur.Import ? "Importation en cours…" : "Ouverture de la fiche…";
    }

    /// <summary>Navigue vers l'adresse, en démarrant le moteur au premier usage.</summary>
    private async Task Ouvrir(string? adresse)
    {
        _adresseEnAttente = adresse;
        AfficherLeVoile(false);

        if (!_pret)
        {
            await Demarrer();
            return;
        }

        if (adresse is not null
            && !string.Equals(_navigateur.CoreWebView2.Source, adresse, StringComparison.OrdinalIgnoreCase))
        {
            _navigateur.CoreWebView2.Navigate(adresse);
            return;
        }

        Reevaluer();
    }

    private static int Compter(string contenu, string motif)
    {
        var total = 0;
        var index = 0;

        while ((index = contenu.IndexOf(motif, index, StringComparison.Ordinal)) >= 0)
        {
            total++;
            index += motif.Length;
        }

        return total;
    }

    private void ConstruireBarre()
    {
        _lblEtat.AutoSize = false;
        _lblEtat.Dock = DockStyle.Fill;
        _lblEtat.ForeColor = ThemeNavigateur.TexteSecondaire;
        _lblEtat.Padding = this.Px(new Padding(10, 0, 10, 0));
        _lblEtat.TextAlign = ContentAlignment.MiddleLeft;
        _lblEtat.Text = "Choisissez une instance ServiceNow.";

        _progression.Dock = DockStyle.Top;
    }

    /// <summary>Montre ou retire la barre « Importation en cours ». Le texte d'état la précède et s'efface avec elle.</summary>
    private void AfficherLaProgression(bool enCours)
    {
        _progression.Actif = enCours;
    }

    /// <summary>Barre d'adresse.</summary>
    private Panel BarreAdresse()
    {
        var barre = new Panel
        {
            BackColor = ThemeNavigateur.FondSection,
            Dock = DockStyle.Top,
            Height = this.Px(44),
            Padding = this.Px(new Padding(8, 7, 8, 5)),
        };

        var info = new ToolTip();

        _btnRetour.Dock = DockStyle.Left;
        _btnRetour.Enabled = false;
        _btnRetour.Glyphe = "";
        _btnRetour.Repli = "◀";
        _btnRetour.Click += (_, _) =>
        {
            if (_navigateur.CoreWebView2?.CanGoBack == true)
            {
                _navigateur.CoreWebView2.GoBack();
            }
        };
        info.SetToolTip(_btnRetour, "Page précédente");

        _btnAvance.Dock = DockStyle.Left;
        _btnAvance.Enabled = false;
        _btnAvance.Glyphe = "";
        _btnAvance.Repli = "▶";
        _btnAvance.Click += (_, _) =>
        {
            if (_navigateur.CoreWebView2?.CanGoForward == true)
            {
                _navigateur.CoreWebView2.GoForward();
            }
        };
        info.SetToolTip(_btnAvance, "Page suivante");

        _txtAdresse.Font = ThemeNavigateur.PoliceBase;
        _txtAdresse.ForeColor = ThemeNavigateur.Texte;
        _txtAdresse.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.SuppressKeyPress = true;
            await Naviguer(_txtAdresse.Text);
        };

        var champ = new ChampArrondi(_txtAdresse) { Dock = DockStyle.Fill, Margin = this.Px(new Padding(6, 0, 6, 0)) };

        _btnInstances.Dock = DockStyle.Right;
        _btnInstances.Glyphe = "";
        _btnInstances.Repli = "⌂";
        _btnInstances.Click += (_, _) => AfficherLeVoile(true);
        info.SetToolTip(_btnInstances, "Choisir l'instance ServiceNow");

        barre.Controls.Add(champ);
        barre.Controls.Add(_btnInstances);
        barre.Controls.Add(_btnAvance);
        barre.Controls.Add(_btnRetour);

        return barre;
    }

    /// <summary>Va à l'adresse saisie, en la complétant si elle est écrite sans protocole.</summary>
    private async Task Naviguer(string? adresse)
    {
        if (string.IsNullOrWhiteSpace(adresse))
        {
            return;
        }

        var saisie = adresse.Trim();

        if (!saisie.Contains("://", StringComparison.Ordinal))
        {
            saisie = "https://" + saisie;
        }

        if (Uri.TryCreate(saisie, UriKind.Absolute, out var uri)
            && uri.Scheme is "http" or "https")
        {
            await Ouvrir(uri.ToString());
        }
    }

    private Panel BarreOutils()
    {
        var barre = new Panel
        {
            BackColor = ThemeNavigateur.FondSection,
            Dock = DockStyle.Bottom,
            Height = this.Px(42),
            Padding = Padding.Empty,
        };

        barre.Controls.Add(_lblEtat);
        barre.Controls.Add(_progression);

        return barre;
    }

    private async Task Demarrer()
    {
        if (_pret || _demarrageEnCours)
        {
            return;
        }

        _demarrageEnCours = true;

        try
        {
            await DemarrerLeMoteur();
        }
        catch (Exception ex) when (ex is WebView2RuntimeNotFoundException or InvalidOperationException
                                       or DllNotFoundException or COMException)
        {
            _lblEtat.Text = "Le navigateur intégré n'est pas disponible sur ce poste : "
                            + "utilisez Fichier ▸ Importer le presse-papiers.";
        }
        finally
        {
            _demarrageEnCours = false;
        }
    }

    private async Task DemarrerLeMoteur()
    {
        CoreWebView2EnvironmentOptions? options = null;
        if (_domainesAuthentificationWindows.Count > 0)
        {
            options = new CoreWebView2EnvironmentOptions
            {
                AllowSingleSignOnUsingOSPrimaryAccount = true,
                AdditionalBrowserArguments = ArgumentsAuthentification(),
            };
        }

        var environnement = await CoreWebView2Environment.CreateAsync(
            browserExecutableFolder: null,
            userDataFolder: CheminsApplicationNavigateur.DossierSession,
            options: options);

        await _navigateur.EnsureCoreWebView2Async(environnement);

        var coeur = _navigateur.CoreWebView2;

        coeur.Settings.AreDevToolsEnabled = false;
        coeur.Settings.IsStatusBarEnabled = false;

        coeur.Settings.IsPasswordAutosaveEnabled = true;
        coeur.Settings.IsGeneralAutofillEnabled = true;

        coeur.FrameCreated += (_, e) =>
        {
            var cadre = e.Frame;
            _cadres.Add(cadre);
            cadre.Destroyed += (_, _) => _cadres.Remove(cadre);
        };

        coeur.ScriptDialogOpening += (_, e) =>
        {
            if (_departVolontaire && e.Kind == CoreWebView2ScriptDialogKind.Beforeunload)
            {
                e.Accept();
            }
        };
        coeur.NavigationCompleted += (_, _) => _departVolontaire = false;

        coeur.NavigationCompleted += (_, e) =>
        {
            var hote = Uri.TryCreate(coeur.Source, UriKind.Absolute, out var adresse) ? adresse.Host : "?";

            if (e.IsSuccess)
            {
                RDVMaker.Core.Infrastructure.Journal.Info($"Navigateur : {hote} chargé.");
            }
            else
            {
                RDVMaker.Core.Infrastructure.Journal.Avertir($"Navigateur : échec de chargement de {hote} ({e.WebErrorStatus}).");
            }
        };
        coeur.ProcessFailed += (_, e) =>
            RDVMaker.Core.Infrastructure.Journal.Erreur($"Navigateur : processus {e.ProcessFailedKind} arrêté ({e.Reason}, code {e.ExitCode}).");

        coeur.NavigationCompleted += (_, _) => Reevaluer();
        coeur.HistoryChanged += (_, _) => Reevaluer();

        _pret = true;

        coeur.Navigate(_adresseEnAttente ?? DerniereAdresse ?? PremiereInstance());
    }

    /// <summary>
    /// Réglages passés au moteur du navigateur pour qu'il négocie l'authentification avec le compte
    /// Windows déjà ouvert, au lieu de réclamer des identifiants.
    /// </summary>
    private string ArgumentsAuthentification()
    {
        var domaines = _domainesAuthentificationWindows
            .Where(d => !string.IsNullOrWhiteSpace(d))
            .Distinct()
            .ToList();

        if (domaines.Count == 0)
        {
            return string.Empty;
        }

        var allowlist = string.Join(",", domaines);
        return $"--auth-server-allowlist={allowlist} --auth-negotiate-delegate-allowlist={allowlist}";
    }

    /// <summary>Accueil de la première instance connue, faute d'adresse mémorisée.</summary>
    private string PremiereInstance()
    {
        var hote = _catalogue.Instances.FirstOrDefault()?.Hote;

        return hote is null ? "about:blank" : $"https://{hote}/";
    }

    /// <summary>Décide, à chaque changement de page, s'il y a une fiche à importer.</summary>
    private async void Reevaluer()
    {
        if (!_pret || _navigateur.CoreWebView2 is null)
        {
            return;
        }

        DerniereAdresse = _navigateur.CoreWebView2.Source;
        _btnRetour.Enabled = _navigateur.CoreWebView2.CanGoBack;
        _btnAvance.Enabled = _navigateur.CoreWebView2.CanGoForward;

        if (!_txtAdresse.Focused)
        {
            _txtAdresse.Text = DerniereAdresse;
        }

        var table = DetecteurFiche.TableAffichee(DerniereAdresse);
        var instanceConnue = _catalogue.Instance(EnTeteCfHtml.Hote(DerniereAdresse)) is not null;

        if (_demande == DemandeNavigateur.Aucune)
        {
            if (table is not null && instanceConnue && !_lectureEnCours
                && DetecteurFiche.Identite(DerniereAdresse) is { } identite
                && (_identiteTraitee is not { } vue || !DetecteurFiche.MemeFiche(vue, identite)))
            {
                Demander(DemandeNavigateur.Import);
                await Importer();
                return;
            }

            _lblEtat.Text = table is not null && instanceConnue
                ? "Fiche importée dans le formulaire."
                : "Ouvrez la fiche à importer.";
            return;
        }

        if (CaptureRetenue is not null)
        {
            return;
        }

        if (table is not null && instanceConnue)
        {
            await Importer();
            return;
        }

        _lblEtat.Text = instanceConnue || table is null
            ? "Ouvrez la fiche à importer."
            : "Cette instance n'est pas dans le catalogue d'extraction.";
    }

    /// <summary>Rend le document du haut <b>et</b> celui de chaque cadre accessible.</summary>
    private const string ScriptDocumentComplet = """
        (() => {
          const morceaux = [];
          const vus = new Set();

          const visiter = (racine, profondeur) => {
            if (!racine || profondeur > 8 || vus.has(racine)) { return; }
            vus.add(racine);

            try {
              morceaux.push(racine.documentElement ? racine.documentElement.outerHTML : racine.innerHTML);
            } catch (e) {
              return;
            }

            let elements;
            try { elements = racine.querySelectorAll('*'); } catch (e) { return; }

            for (const element of elements) {
              // La racine d'ombre d'abord : c'est elle qui contient le cadre, et non l'inverse.
              if (element.shadowRoot) { visiter(element.shadowRoot, profondeur + 1); }

              if (element.tagName === 'IFRAME' || element.tagName === 'FRAME') {
                try { visiter(element.contentDocument, profondeur + 1); } catch (e) { }
              }
            }
          };

          visiter(document, 0);
          return morceaux.join('\n');
        })()
        """;

    /// <summary>Réunit le document principal et celui de chaque cadre.</summary>
    private async Task<string> LireTousLesDocuments()
    {
        var morceaux = new List<string>();

        if (Deserialiser(await _navigateur.CoreWebView2!.ExecuteScriptAsync(ScriptDocumentComplet))
            is { Length: > 0 } principal)
        {
            morceaux.Add(principal);
        }

        foreach (var cadre in _cadres.ToArray())
        {
            try
            {
                var contenu = Deserialiser(
                    await cadre.ExecuteScriptAsync("document.documentElement.outerHTML"));

                if (contenu is { Length: > 0 })
                {
                    morceaux.Add(contenu);
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException or COMException or JsonException)
            {
            }
        }

        return string.Join("\n", morceaux);
    }

    /// <summary>Lit la fiche affichée dès qu'elle est vraiment là, puis lance le compte à rebours.</summary>
    private async Task Importer()
    {
        if (_navigateur.CoreWebView2 is null || _lectureEnCours)
        {
            return;
        }

        _lectureEnCours = true;
        AfficherLaProgression(true);

        try
        {
            string? derniere = null;

            for (var tentative = 1; tentative <= TentativesLecture; tentative++)
            {
                var dom = await LireTousLesDocuments();

                if (IsDisposed || _navigateur.CoreWebView2 is null)
                {
                    return;
                }

                if (!string.IsNullOrWhiteSpace(dom))
                {
                    derniere = dom;

                    if (Reconnue(dom))
                    {
                        Retenir(await AjouterLeProfilUtilisateur(await AttendreLaStabilite(dom)));
                        return;
                    }
                }

                _lblEtat.Text = "Importation en cours…";

                await Task.Delay(MillisecondesEntreTentatives);

                if (IsDisposed)
                {
                    return;
                }
            }

            if (derniere is null)
            {
                _lblEtat.Text = "La page n'a rien rendu de lisible.";
                return;
            }

            Retenir(derniere);
        }
        catch (Exception ex) when (ex is InvalidOperationException or COMException or JsonException)
        {
            _lblEtat.Text = $"Lecture impossible : {ex.Message}";
        }
        finally
        {
            _lectureEnCours = false;
            AfficherLaProgression(false);
        }
    }

    /// <summary>Laisse la fiche finir de se charger après qu'elle a été reconnue.</summary>
    private async Task<string> AttendreLaStabilite(string dom)
    {
        var precedent = dom.Length;
        var stables = 0;

        for (var essai = 1;
             essai <= TentativesStabilite && stables < LecturesStablesRequises;
             essai++)
        {
            _lblEtat.Text = "Importation en cours…";

            await Task.Delay(MillisecondesEntreTentatives);

            if (IsDisposed || _navigateur.CoreWebView2 is null)
            {
                return dom;
            }

            var relu = await LireTousLesDocuments();

            if (string.IsNullOrWhiteSpace(relu))
            {
                continue;
            }

            stables = relu.Length == precedent ? stables + 1 : 0;
            precedent = relu.Length;

            dom = relu;
        }

        return dom;
    }

    /// <summary>
    /// Lit le département, le téléphone et le courriel de l'utilisateur de la fiche par l'API de la page, avec la session déjà
    /// ouverte. L'utilisateur est celui du premier champ de référence connu : bénéficiaire d'une demande, demandeur d'une demande
    /// ou appelant d'un incident.
    /// </summary>
    private const string ScriptProfilUtilisateur = """
        (async () => {
          try {
            const champ = document.getElementById('sc_task.request_item.request.requested_for')
              || document.getElementById('sc_task.request.requested_for')
              || document.getElementById('incident.caller_id');
            const jeton = window.g_ck || (window.top && window.top.g_ck);
            if (!champ || !/^[0-9a-f]{32}$/.test(champ.value || '') || !jeton) { return null; }
            const r = await __rdvLire('/api/now/table/sys_user/' + champ.value + '?sysparm_display_value=all&sysparm_exclude_reference_link=true'
              + '&sysparm_fields=department,phone,mobile_phone,email');
            if (!r) { return null; }
            const valeur = k => (r[k] && r[k].display_value) ? String(r[k].display_value).trim() : '';
            const numero = s => s.replace(/\D/g, '').length >= 6;
            const tel = (numero(valeur('phone')) ? valeur('phone') : '') || (numero(valeur('mobile_phone')) ? valeur('mobile_phone') : '');
            return JSON.stringify([valeur('department'), tel, valeur('email')]);
          } catch (e) { return null; }
        })()
        """;

    /// <summary>
    /// Ajoute à la capture la fiche de l'utilisateur, sous les identifiants qu'elle porterait si on l'ouvrait : le catalogue la lit
    /// comme n'importe quel champ de formulaire (<c>sys_user.department</c>, <c>sys_user.tel_contact</c>, <c>sys_user.email</c>).
    /// </summary>
    private async Task<string> AjouterLeProfilUtilisateur(string dom)
    {
        try
        {
            var json = await PremierResultatAsynchrone(ScriptProfilUtilisateur, r => r is { Length: > 0 });

            if (json is null || JsonSerializer.Deserialize<string[]>(json) is not { Length: >= 3 } profil)
            {
                return dom;
            }

            return dom + "\n<div id=\"profil_utilisateur\">"
                   + $"<input id=\"sys_display.sys_user.department\" value=\"{System.Net.WebUtility.HtmlEncode(profil[0])}\">"
                   + $"<input id=\"sys_display.sys_user.tel_contact\" value=\"{System.Net.WebUtility.HtmlEncode(profil[1])}\">"
                   + $"<input id=\"sys_readonly.sys_user.email\" value=\"{System.Net.WebUtility.HtmlEncode(profil[2])}\">"
                   + "</div>";
        }
        catch (Exception ex) when (ex is InvalidOperationException or COMException or JsonException)
        {
            return dom;
        }
    }

    /// <summary>
    /// Lit l'agent désigné par le champ « Affecté à » de la fiche, par l'API de la page et avec la
    /// session déjà ouverte.
    /// </summary>
    private const string ScriptAffectation = """
        (async () => {
          try {
            const champ = [...document.querySelectorAll('input[type="hidden"]')]
              .find(i => /^[a-z_]+\.assigned_to$/.test(i.id || '') && /^[0-9a-f]{32}$/.test(i.value || ''));
            if (!champ) { return null; }
            const aff = document.getElementById('sys_display.' + champ.id);
            const r = { id: champ.value, affiche: aff ? aff.value || '' : '', prenom: '', nom: '', courriel: '', utilisateur: '' };
            const jeton = window.g_ck || (window.top && window.top.g_ck);
            if (jeton) {
              const u = await __rdvLire('/api/now/table/sys_user/' + champ.value + '?sysparm_fields=first_name,last_name,user_name,email');
              if (u) {
                r.prenom = u.first_name || ''; r.nom = u.last_name || ''; r.courriel = u.email || ''; r.utilisateur = u.user_name || '';
              }
            }
            return JSON.stringify(r);
          } catch (e) { return null; }
        })()
        """;

    /// <summary>
    /// L'agent actuellement choisi dans « Affecté à » de la fiche affichée, ou <c>null</c> quand la
    /// page n'a pas ce champ ou qu'il est vide.
    /// </summary>
    public async Task<AffectationLue?> LireLAffectation()
    {
        if (!_pret || _navigateur.CoreWebView2 is null)
        {
            return null;
        }

        try
        {
            var json = await PremierResultatAsynchrone(ScriptAffectation, r => r is { Length: > 0 });

            if (json is null)
            {
                return null;
            }

            using var doc = JsonDocument.Parse(json);
            string Lire(string cle) => doc.RootElement.TryGetProperty(cle, out var v) ? v.GetString() ?? string.Empty : string.Empty;

            var depuisTexte = AffectationLue.DepuisAffichage(Lire("affiche"));
            var nom = Lire("nom").Length > 0 ? Lire("nom") : depuisTexte?.Nom ?? string.Empty;
            var prenom = Lire("prenom").Length > 0 ? Lire("prenom") : depuisTexte?.Prenom ?? string.Empty;
            var matricule = depuisTexte?.Matricule ?? (Lire("utilisateur").Length > 0 ? Lire("utilisateur") : null);

            return nom.Length == 0
                ? null
                : new AffectationLue(nom, prenom, matricule, Lire("courriel").Length > 0 ? Lire("courriel") : null);
        }
        catch (Exception ex) when (ex is InvalidOperationException or COMException or JsonException)
        {
            return null;
        }
    }

    private const int TentativesStabilite = 20;

    private const int LecturesStablesRequises = 2;

    /// <summary>Un modèle du catalogue reconnaît-il ce document ?</summary>
    private bool Reconnue(string dom)
    {
        var contenu = EnTeteCfHtml.Depouiller(
            DetecteurFiche.EnvelopperCommeCapture(dom, _navigateur.CoreWebView2!.Source));

        return new DetecteurWorkflow(_catalogue)
            .Detecter(contenu, DocumentHtml.Analyser(contenu.Html), new RapportImport()) is not null;
    }

    private void Retenir(string dom)
    {
        DerniereLecture = $"{dom.Length:N0} caractères lus"
                          + $", {Compter(dom, "id=\"")} éléments identifiés";

        CaptureRetenue = DetecteurFiche.EnvelopperCommeCapture(dom, _navigateur.CoreWebView2!.Source);
        _identiteTraitee = DetecteurFiche.Identite(_navigateur.CoreWebView2.Source);

        _demande = DemandeNavigateur.Aucune;
        _lblEtat.Text = "Fiche importée dans le formulaire.";
        CapturePrete?.Invoke(this, new CaptureNavigateurEventArgs(CaptureRetenue, DerniereLecture));
    }

    /// <summary>Le script rend du JSON : une chaîne entre guillemets, échappements compris.</summary>
    private static string? Deserialiser(string? json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "null")
        {
            return null;
        }

        return JsonSerializer.Deserialize<string>(json);
    }
}

/// <summary>Emplacement de la session du navigateur embarqué.</summary>
internal static class CheminsApplicationNavigateur
{
    internal static string DossierSession { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RDVMaker",
        "WebView2");
}
