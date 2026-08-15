namespace StudentManagementAPI.Model;

public class SmtpSettings
{
    public string Server { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public string SenderName { get; set; } = "Simple Banking API Support";
    public string SenderEmail { get; set; } = "adsdesigntech@gmail.com";
    public string Username { get; set; } = "adsdesigntech@gmail.com";
    public string Password { get; set; } = string.Empty;
    public bool UseSsl { get; set; } = false;
    public bool IsFake { get; set; } = false;
}