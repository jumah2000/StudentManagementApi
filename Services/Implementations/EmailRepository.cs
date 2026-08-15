using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using StudentManagementAPI.Helper;
using StudentManagementAPI.Model;
using StudentManagementAPI.Services.Interfaces;

namespace StudentManagementAPI.Services.Implementations;

public class EmailRepository : IEmailRepository
{
    private readonly SmtpSettings _smtpMail;
    private readonly ILogger<EmailRepository> _logger;

    public EmailRepository(IOptions<SmtpSettings> smtpMail, ILogger<EmailRepository> logger)
    {
        _logger = logger;
        _smtpMail = smtpMail.Value;
    }

    // ──────────────────────────────────────────────────────────────────────────
    //  Core sending infrastructure
    // ──────────────────────────────────────────────────────────────────────────

    private async Task SendMimeMessageAsync(MimeMessage message)
    {
        _logger.LogInformation("Sending Email to {To} (Subject: {Subject})", message.To, message.Subject);

        using var client = new SmtpClient();

        try
        {
            _logger.LogInformation("Connecting to SMTP server {Server}:{Port}", _smtpMail.Server, _smtpMail.Port);
            await client.ConnectAsync(_smtpMail.Server, _smtpMail.Port, false);

            _logger.LogInformation("Connected. Authenticating...");
            await client.AuthenticateAsync(_smtpMail.Username, _smtpMail.Password);

            _logger.LogInformation("Authenticated. Sending...");
            await client.SendAsync(message);
            _logger.LogInformation("Email sent to {To} successfully", message.To);

            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while sending email to {To}", message.To);
        }
    }

    private MimeMessage BuildMessage(string toEmail, string toName, string subject, string htmlBody)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_smtpMail.SenderName, _smtpMail.SenderEmail));
        message.To.Add(new MailboxAddress(toName, toEmail));
        message.Subject = subject;

        message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();
        return message;
    }

    // ──────────────────────────────────────────────────────────────────────────
    //  1. OTP Verification
    // ──────────────────────────────────────────────────────────────────────────

    public async Task SendOtp(string email, string studentName, string otpCode, int expiryMinutes = 5)
    {
        var html = EmailTemplateUtility.GetOtpEmailBody(studentName, otpCode, expiryMinutes);
        var message = BuildMessage(email, studentName, "Your OTP Verification Code", html);
        await SendMimeMessageAsync(message);
    }

    // ──────────────────────────────────────────────────────────────────────────
    //  2. Resend OTP
    // ──────────────────────────────────────────────────────────────────────────

    public async Task SendResendOtp(string email, string studentName, string otpCode, int expiryMinutes = 5)
    {
        var html = EmailTemplateUtility.GetResendOtpEmailBody(studentName, otpCode, expiryMinutes);
        var message = BuildMessage(email, studentName, "Your New OTP Code", html);
        await SendMimeMessageAsync(message);
    }

    // ──────────────────────────────────────────────────────────────────────────
    //  3. Welcome
    // ──────────────────────────────────────────────────────────────────────────

    public async Task SendWelcome(string email, string studentName, string otpCode, int expiryMinutes = 5, string? loginUrl = null)
    {
        var html = EmailTemplateUtility.GetWelcomeEmailBody(studentName, otpCode, expiryMinutes, loginUrl);
        var message = BuildMessage(email, studentName, "Welcome to Student Management Portal — Verify Your Email", html);
        await SendMimeMessageAsync(message);
    }

    // ──────────────────────────────────────────────────────────────────────────
    //  4. Password Reset
    // ──────────────────────────────────────────────────────────────────────────

    public async Task SendPasswordReset(string email, string studentName, string resetLink, int expiryMinutes = 15)
    {
        var html = EmailTemplateUtility.GetPasswordResetEmailBody(studentName, resetLink, expiryMinutes);
        var message = BuildMessage(email, studentName, "Reset Your Password", html);
        await SendMimeMessageAsync(message);
    }

    // ──────────────────────────────────────────────────────────────────────────
    //  5. Account Deactivation
    // ──────────────────────────────────────────────────────────────────────────

    public async Task SendAccountDeactivation(
        string email,
        string studentName,
        string? reason = null,
        string? supportEmail = null)
    {
        var html = EmailTemplateUtility.GetAccountDeactivationEmailBody(studentName, reason, supportEmail);
        var message = BuildMessage(email, studentName, "Your Account Has Been Deactivated", html);
        await SendMimeMessageAsync(message);
    }
}