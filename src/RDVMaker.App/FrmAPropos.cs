using System.Diagnostics;
using System.Reflection;

namespace RDVMaker.App;

/// <summary>Fenêtre « À propos » : version et attributions des composants libres.</summary>
public sealed class FrmAPropos : FormeApplication
{
    public FrmAPropos()
    {
        var version = VersionAffichee();

        AutoScaleMode = AutoScaleMode.None;
        BackColor = Theme.FondSection;
        ClientSize = new Size(470, 270);
        Font = Theme.PoliceBase;
        ForeColor = Theme.Texte;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "À propos";

        var disposition = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Padding = new Padding(20, 18, 20, 12),
            RowCount = 9,
        };

        disposition.Controls.Add(Titre($"RDVMaker {version}"));
        disposition.Controls.Add(Texte("Générateur d'invitations Outlook d'intervention"));
        disposition.Controls.Add(Texte("Créé par Quentin Marical"));
        disposition.Controls.Add(Espace());
        disposition.Controls.Add(Titre("Logiciels libres utilisés"));
        disposition.Controls.Add(Lien("ZXing.Net — codes-barres (Michael Jahn) — Apache 2.0", "https://github.com/micjahn/ZXing.Net/"));
        disposition.Controls.Add(Lien("WebView2 — navigateur intégré (Microsoft) — BSD", "https://aka.ms/webview"));
        disposition.Controls.Add(Lien(".NET et Windows Forms (Microsoft, .NET Foundation) — MIT", "https://github.com/dotnet/runtime"));

        var fermer = new Button
        {
            Anchor = AnchorStyles.Right,
            Size = new Size(110, 32),
            Text = "Fermer",
        };
        fermer.Click += (_, _) => Close();
        Theme.StyliserBoutonSecondaire(fermer);

        var licences = new Button
        {
            Anchor = AnchorStyles.Right,
            Size = new Size(130, 32),
            Text = "&Licences…",
        };
        licences.Click += (_, _) =>
        {
            using var fenetre = new FrmLicences();
            fenetre.ShowDialog(this);
        };
        Theme.StyliserBoutonSecondaire(licences);

        var pied = new Panel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(0, 8, 20, 8) };
        pied.Controls.Add(licences);
        pied.Controls.Add(fermer);
        fermer.Location = new Point(pied.Width - fermer.Width - 20, 8);
        licences.Location = new Point(fermer.Left - licences.Width - 8, 8);

        Controls.Add(disposition);
        Controls.Add(pied);

        AcceptButton = fermer;
        CancelButton = fermer;
    }

    /// <summary>Version telle que le technicien doit la lire, suffixe compris.</summary>
    private static string VersionAffichee()
    {
        var assemblage = typeof(FrmAPropos).Assembly;

        var informationnelle = assemblage
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        if (!string.IsNullOrWhiteSpace(informationnelle))
        {
            return informationnelle.Split('+')[0];
        }

        return assemblage.GetName().Version?.ToString(3) ?? "1.0.0";
    }

    private static Label Titre(string texte) => new()
    {
        AutoSize = true,
        Font = Theme.PoliceTitreSection,
        ForeColor = Theme.Accent,
        Margin = new Padding(0, 0, 0, 2),
        Text = texte,
    };

    private static Label Texte(string texte) => new()
    {
        AutoSize = true,
        ForeColor = Theme.Texte,
        Margin = new Padding(0, 0, 0, 2),
        Text = texte,
    };

    private static Label Espace() => new() { AutoSize = false, Height = 12, Width = 1 };

    /// <summary>Lien cliquable ouvert par le navigateur ou le client de messagerie du poste.</summary>
    private static LinkLabel Lien(string texte, string cible)
    {
        var lien = new LinkLabel
        {
            AutoSize = true,
            LinkColor = Theme.Accent,
            Margin = new Padding(0, 0, 0, 2),
            Text = texte,
        };

        lien.LinkClicked += (_, _) =>
        {
            try
            {
                Process.Start(new ProcessStartInfo(cible) { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
            {
            }
        };

        return lien;
    }
}
