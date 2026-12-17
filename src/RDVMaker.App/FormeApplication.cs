using RDVMaker.App.Controles;
using System.Runtime.InteropServices;

namespace RDVMaker.App;

/// <summary>Socle de toutes les fenêtres : elles portent l'icône de l'exécutable.</summary>
public class FormeApplication : Form
{
    private const int MessageDefinirIcone = 0x0080;
    private const int IconePetite = 0;
    private const int IconeGrande = 1;

    private static Icon? _petite;
    private static Icon? _grande;
    private static bool _chargee;

    public FormeApplication()
    {
        AutoScaleMode = AutoScaleMode.None;


        Charger();

        if (_grande is not null)
        {
            Icon = _grande;
        }
    }

    private bool _echelleAppliquee;

    /// <summary>
    /// Vrai quand la fenêtre pose ses cotes en pixels à 96 DPI et laisse <see cref="Echelle"/> les
    /// agrandir à sa première ouverture.
    /// </summary>
    protected virtual bool EchelleAutomatique => true;

    protected override void OnLoad(EventArgs e)
    {
        if (EchelleAutomatique && !_echelleAppliquee)
        {
            _echelleAppliquee = true;
            Echelle.Appliquer(this);

            if (StartPosition == FormStartPosition.CenterParent && Owner is not null)
            {
                Location = new Point(
                    Owner.Left + ((Owner.Width - Width) / 2),
                    Owner.Top + ((Owner.Height - Height) / 2));
            }
        }

        ChampsArrondis.Appliquer(this);

        base.OnLoad(e);
    }

    /// <summary>
    /// La petite icône de la barre de titre en 16 px, la grande en 32 : <see cref="Form.Icon"/> n'en fournit qu'une, que Windows
    /// étire ou réduit pour l'autre, et la barre de titre en sortait floue.
    /// </summary>
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        if (_petite is not null)
        {
            SendMessage(Handle, MessageDefinirIcone, IconePetite, _petite.Handle);
        }

        if (_grande is not null)
        {
            SendMessage(Handle, MessageDefinirIcone, IconeGrande, _grande.Handle);
        }
    }

    private static void Charger()
    {
        if (_chargee)
        {
            return;
        }

        _chargee = true;

        try
        {
            var chemin = Environment.ProcessPath;

            if (string.IsNullOrEmpty(chemin))
            {
                return;
            }

            _petite = Icon.ExtractIcon(chemin, 0, SystemInformation.SmallIconSize.Width);
            _grande = Icon.ExtractIcon(chemin, 0, SystemInformation.IconSize.Width);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or IOException or PlatformNotSupportedException)
        {
        }
    }

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr fenetre, int message, int taille, IntPtr icone);
}
