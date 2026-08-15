namespace StudentManagementAPI.Services.Interfaces;

public interface IEmailRepository
{
    Task SendOtp(string email, string studentName, string otpCode, int expiryMinutes = 5);
    Task SendResendOtp(string email, string studentName, string otpCode, int expiryMinutes = 5);
    Task SendWelcome(string email, string studentName, string otpCode, int expiryMinutes = 5, string? loginUrl = null);
    Task SendPasswordReset(string email, string studentName, string resetLink, int expiryMinutes = 15);
    Task SendAccountDeactivation(string email, string studentName, string? reason = null, string? supportEmail = null);
}