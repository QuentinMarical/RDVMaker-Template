using System.Runtime.InteropServices;

namespace RDVMaker.App.Controles;

/// <summary>Sélecteur de date qui se dessine lui-même en thème sombre.</summary>
public sealed class DateTimePickerSombre : DateTimePicker
{
    private const int WmPaint = 0x000F;
    private const int WmPrint = 0x0317;
    private const int WmPrintClient = 0x0318;
    private const int LargeurBouton = 20;
    private const int Coche = 13;

    [DllImport("user32.dll")]
    private static extern bool ValidateRect(IntPtr fenetre, IntPtr zone);

    protected override void WndProc(ref Message m)
    {
        if (m.Msg is WmPrint or WmPrintClient && Theme.EstSombre && IsHandleCreated)
        {
            using var impression = Graphics.FromHdc(m.WParam);
            Peindre(impression);
            m.Result = IntPtr.Zero;
            return;
        }

        if (m.Msg == WmPaint && Theme.EstSombre && IsHandleCreated)
        {
            using var ecran = CreateGraphics();
            Peindre(ecran);
            ValidateRect(Handle, IntPtr.Zero);
            m.Result = IntPtr.Zero;
            return;
        }

        base.WndProc(ref m);
    }

    private void Peindre(Graphics g)
    {
        var zone = new Rectangle(0, 0, Width, Height);
        var actif = Enabled;
        var texte = actif ? Theme.Texte : Theme.TexteSecondaire;

        using (var fond = new SolidBrush(Theme.FondChamp))
        {
            g.FillRectangle(fond, zone);
        }

        using (var bordure = new Pen(Theme.Bordure))
        {
            g.DrawRectangle(bordure, 0, 0, Width - 1, Height - 1);
        }

        var gauche = 4;

        if (ShowCheckBox)
        {
            var carre = new Rectangle(gauche, (Height - Coche) / 2, Coche, Coche);

            using (var contour = new Pen(texte))
            {
                g.DrawRectangle(contour, carre);
            }

            if (Checked)
            {
                using var trait = new Pen(texte, 2);
                g.DrawLines(trait, [new Point(carre.X + 3, carre.Y + 6), new Point(carre.X + 5, carre.Y + 9), new Point(carre.X + 10, carre.Y + 3)]);
            }

            gauche += Coche + 6;
        }

        var zoneTexte = new Rectangle(gauche, 0, Width - gauche - LargeurBouton, Height);
        TextRenderer.DrawText(
            g,
            Text,
            Font,
            zoneTexte,
            texte,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);

        var centre = new Point(Width - (LargeurBouton / 2) - 2, Height / 2);

        using var pinceau = new SolidBrush(texte);
        g.FillPolygon(
            pinceau,
            [new Point(centre.X - 4, centre.Y - 2), new Point(centre.X + 4, centre.Y - 2), new Point(centre.X, centre.Y + 3)]);
    }
}
