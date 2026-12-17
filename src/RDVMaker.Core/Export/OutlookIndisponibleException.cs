namespace RDVMaker.Core.Export;

/// <summary>
/// Levée quand Outlook classique n'est pas pilotable sur le poste : « nouvel Outlook », Outlook Web
/// ou absence d'installation.
/// </summary>
public sealed class OutlookIndisponibleException : Exception
{
    public OutlookIndisponibleException(string message)
        : base(message)
    {
    }

    public OutlookIndisponibleException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
