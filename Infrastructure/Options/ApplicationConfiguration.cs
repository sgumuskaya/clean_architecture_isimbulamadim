namespace Infrastructure.Options;

public class ApplicationConfiguration
{
    public string PublicUrl { get; set; }
    public string BackendUrl { get; set; }
    public string FrontendValidationRoute { get; set; }
    public string DownloadAccordRoute { get; set; }
    public object FrontendResetPasswordRoute { get; set; }
    public string FrontendUnsubscribeNewsletterRoute { get; set; }
    public ushort NotificationServiceTimeBetweenRunsInSeconds { get; set; }
    public ushort NotificationServiceNumberOfEmailsPerRun { get; set; }
    public double AvailableSpotsPercentageFirstYear { get; set; }
}
