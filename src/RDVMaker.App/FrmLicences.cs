namespace RDVMaker.App;

/// <summary>Les licences des logiciels libres que l'exécutable embarque.</summary>
public sealed class FrmLicences : FormeApplication
{
    private const string Ressource = "RDVMaker.Ressources.licences-tierces.txt";

    public FrmLicences()
    {
        Text = "Licences des logiciels libres";
        BackColor = Theme.FondSection;
        ForeColor = Theme.Texte;
        Font = Theme.PoliceBase;
        ClientSize = new Size(760, 560);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimumSize = new Size(480, 320);
        MaximizeBox = true;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        var texte = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Font = Theme.PoliceApercu,
            Text = Lire().Replace("\r\n", "\n").Replace("\n", Environment.NewLine),
            TabStop = true,
        };

        var fermer = new Button { Text = "Fermer", Size = new Size(110, 32), Anchor = AnchorStyles.Right | AnchorStyles.Bottom, DialogResult = DialogResult.OK };
        Theme.StyliserBoutonSecondaire(fermer);

        var pied = new Panel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(12) };
        pied.Controls.Add(fermer);
        pied.Resize += (_, _) => fermer.Location = new Point(pied.Width - fermer.Width - 12, 8);
        fermer.Location = new Point(pied.Width - fermer.Width - 12, 8);

        var cadre = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 12, 12, 0) };
        cadre.Controls.Add(texte);

        Controls.Add(cadre);
        Controls.Add(pied);
        AcceptButton = fermer;
        CancelButton = fermer;

        Shown += (_, _) => texte.Select(0, 0);
    }

    private static string Lire()
    {
        using var flux = typeof(FrmLicences).Assembly.GetManifestResourceStream(Ressource);

        if (flux is null)
        {
            return "Le fichier des licences n'a pas été trouvé dans l'exécutable.";
        }

        using var lecteur = new StreamReader(flux, System.Text.Encoding.UTF8);
        return lecteur.ReadToEnd();
    }
}
