namespace Infrastructure.Options;

public class MailingServiceConfiguration
{
    public bool MailEnable { get; set; }
    public string MailHost { get; set; }
    public ushort MailPort { get; set; }
    public string MailAddress { get; set; }
    public string MailUser { get; set; }
    public string MailPassword { get; set; }
}