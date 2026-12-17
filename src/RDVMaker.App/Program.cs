using System.Globalization;
using RDVMaker.Core.Export;
using RDVMaker.Core.Parametres;
using RDVMaker.App.Interface;

namespace RDVMaker.App;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        var culture = CultureInfo.GetCultureInfo("fr-FR");
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;

        RDVMaker.Core.Infrastructure.Journal.Demarrer();
        RDVMaker.Core.Infrastructure.Journal.Info("Démarrage de RDVMaker.");
        InstallerGardeFous();
        ApplicationConfiguration.Initialize();

        var parametres = ParametresUtilisateur.Charger();
        var sombre = string.Equals(parametres.Apparence, "Sombre", StringComparison.OrdinalIgnoreCase);
        Jetons.Fluent = parametres.MateriauxWindows;
        Jetons.Definir(sombre);
        RDVMaker.App.Theme.Definir(sombre);
        Jetons.AlignerLeNavigateur();
        Application.SetColorMode(sombre ? SystemColorMode.Dark : SystemColorMode.Classic);

        var fiche = args.FirstOrDefault(a => a.EndsWith(FicheIntervention.Extension, StringComparison.OrdinalIgnoreCase) && File.Exists(a));
        Application.Run(new FenetrePrincipale(fiche));
        RDVMaker.Core.Infrastructure.Journal.Info("Arrêt normal.");
    }

    /// <summary>Rattrape les exceptions qui, sans cela, fermeraient la fenêtre sans un mot ni une trace.</summary>
    private static void InstallerGardeFous()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Signaler(e.Exception, fatale: false);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Signaler(e.ExceptionObject as Exception, fatale: true);
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            RDVMaker.Core.Infrastructure.Journal.Erreur("Tâche en échec dont personne n'a lu l'exception.", e.Exception);
            e.SetObserved();
        };
    }

    /// <summary>Consigne l'incident dans le journal et dit à l'utilisateur ce qu'il en est, sans trace de pile.</summary>
    private static void Signaler(Exception? exception, bool fatale)
    {
        RDVMaker.Core.Infrastructure.Journal.Erreur(fatale ? "Erreur fatale non rattrapée." : "Erreur non rattrapée dans l'interface.", exception);

        try
        {
            MessageBox.Show(
                (fatale ? "RDVMaker doit se fermer à la suite d'une erreur inattendue." : "Une erreur inattendue s'est produite. La saisie en cours est conservée.")
                + Environment.NewLine + Environment.NewLine + (exception?.Message ?? "cause inconnue")
                + Environment.NewLine + Environment.NewLine + "Le détail est dans le journal de RDVMaker.",
                fatale ? "Erreur fatale" : "Erreur",
                MessageBoxButtons.OK,
                fatale ? MessageBoxIcon.Error : MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception or System.Runtime.InteropServices.ExternalException)
        {
        }
    }
}
