namespace StudentManagementAPI.Helper;

/// <summary>
/// Provides static methods that generate HTML email bodies for various notification types.
/// The email service (EmailRepository) is responsible for constructing and sending the MimeMessage;
/// this utility is purely concerned with producing the HTML content.
/// </summary>
public static class EmailTemplateUtility
{
    // ──────────────────────────────────────────────────────────────────────────
    //  Shared layout helpers
    // ──────────────────────────────────────────────────────────────────────────

    private static string BaseStyles => @"
        <style>
            * { box-sizing: border-box; margin: 0; padding: 0; }
            body {
                font-family: 'Segoe UI', Arial, sans-serif;
                background-color: #f4f6f9;
                color: #333333;
                line-height: 1.7;
                padding: 40px 20px;
            }
            .wrapper {
                max-width: 600px;
                margin: 0 auto;
                background-color: #ffffff;
                border-radius: 12px;
                overflow: hidden;
                box-shadow: 0 4px 24px rgba(0,0,0,0.08);
            }
            .header {
                background: linear-gradient(135deg, #1a73e8, #0d47a1);
                padding: 36px 40px 30px;
                text-align: center;
            }
            .header h1 {
                color: #ffffff;
                font-size: 22px;
                font-weight: 700;
                letter-spacing: 0.5px;
            }
            .header p {
                color: rgba(255,255,255,0.80);
                font-size: 14px;
                margin-top: 4px;
            }
            .body {
                padding: 36px 40px;
            }
            .greeting {
                font-size: 16px;
                margin-bottom: 16px;
            }
            .message {
                font-size: 15px;
                color: #555;
                margin-bottom: 24px;
            }
            .highlight-box {
                background-color: #f0f4ff;
                border: 1.5px dashed #1a73e8;
                border-radius: 8px;
                padding: 20px 24px;
                text-align: center;
                margin: 24px 0;
            }
            .highlight-box .code {
                font-size: 36px;
                font-weight: 700;
                color: #1a73e8;
                letter-spacing: 8px;
                display: block;
            }
            .highlight-box .label {
                font-size: 12px;
                color: #888;
                margin-top: 6px;
                display: block;
                text-transform: uppercase;
                letter-spacing: 1px;
            }
            .cta-button {
                display: inline-block;
                background-color: #1a73e8;
                color: #ffffff !important;
                text-decoration: none;
                padding: 14px 32px;
                border-radius: 6px;
                font-size: 15px;
                font-weight: 600;
                margin: 20px 0;
            }
            .info-list {
                list-style: none;
                padding: 0;
                margin: 16px 0;
            }
            .info-list li {
                padding: 8px 0;
                border-bottom: 1px solid #f0f0f0;
                font-size: 14px;
                color: #555;
            }
            .info-list li:last-child { border-bottom: none; }
            .info-list li strong { color: #333; }
            .alert-warning {
                background-color: #fff8e1;
                border-left: 4px solid #f9a825;
                border-radius: 4px;
                padding: 14px 18px;
                font-size: 13px;
                color: #5f4c00;
                margin: 20px 0;
            }
            .alert-danger {
                background-color: #fdecea;
                border-left: 4px solid #e53935;
                border-radius: 4px;
                padding: 14px 18px;
                font-size: 13px;
                color: #7f1f1f;
                margin: 20px 0;
            }
            .divider {
                border: none;
                border-top: 1px solid #eeeeee;
                margin: 28px 0;
            }
            .footer {
                background-color: #f9fafc;
                border-top: 1px solid #eeeeee;
                padding: 24px 40px;
                text-align: center;
                font-size: 12px;
                color: #aaa;
            }
            .footer a { color: #1a73e8; text-decoration: none; }
        </style>";

    private static string Wrap(string subject, string innerContent, string preheader = "") =>
        $@"<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""UTF-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <title>{subject}</title>
    {BaseStyles}
</head>
<body>
    {(string.IsNullOrWhiteSpace(preheader) ? "" : $@"<span style=""display:none;font-size:1px;color:#f4f6f9;max-height:0;overflow:hidden"">{preheader}</span>")}
    <div class=""wrapper"">
        {innerContent}
        <div class=""footer"">
            <p>This is an automated message — please do not reply to this email.</p>
            <p style=""margin-top:6px"">&copy; {DateTime.Now.Year} Student Management API. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";

    // ──────────────────────────────────────────────────────────────────────────
    //  1. OTP Verification
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>Returns an HTML email body for OTP verification.</summary>
    /// <param name="studentName">Full name of the student.</param>
    /// <param name="otpCode">The 6-digit (or similar) OTP code.</param>
    /// <param name="expiryMinutes">How many minutes the OTP is valid for (default 5).</param>
    public static string GetOtpEmailBody(string studentName, string otpCode, int expiryMinutes = 5)
    {
        var inner = $@"
            <div class=""header"">
                <h1>Email Verification</h1>
                <p>Student Management Portal</p>
            </div>
            <div class=""body"">
                <p class=""greeting"">Hi <strong>{studentName}</strong>,</p>
                <p class=""message"">
                    Thank you for registering. Use the One-Time Password below to verify your email address
                    and activate your account.
                </p>
                <div class=""highlight-box"">
                    <span class=""code"">{otpCode}</span>
                    <span class=""label"">One-Time Password</span>
                </div>
                <p class=""message"">
                    This OTP expires in <strong>{expiryMinutes} minutes</strong>. 
                    Do not share it with anyone.
                </p>
                <div class=""alert-warning"">
                    &#9888;&#65039; <strong>Security Notice:</strong> If you did not create an account, please ignore this email.
                    No action is required.
                </div>
            </div>";

        return Wrap("Your OTP Verification Code", inner, $"Your OTP is {otpCode}. Valid for {expiryMinutes} minutes.");
    }

    // ──────────────────────────────────────────────────────────────────────────
    //  2. Resend OTP
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>Returns an HTML email body for a resent OTP request.</summary>
    /// <param name="studentName">Full name of the student.</param>
    /// <param name="otpCode">The newly generated OTP code.</param>
    /// <param name="expiryMinutes">How many minutes the new OTP is valid for (default 5).</param>
    public static string GetResendOtpEmailBody(string studentName, string otpCode, int expiryMinutes = 5)
    {
        var inner = $@"
            <div class=""header"">
                <h1>New OTP Requested</h1>
                <p>Student Management Portal</p>
            </div>
            <div class=""body"">
                <p class=""greeting"">Hi <strong>{studentName}</strong>,</p>
                <p class=""message"">
                    You requested a new OTP. Your previous code has been invalidated. 
                    Please use the code below to complete your verification.
                </p>
                <div class=""highlight-box"">
                    <span class=""code"">{otpCode}</span>
                    <span class=""label"">New One-Time Password</span>
                </div>
                <p class=""message"">
                    This OTP expires in <strong>{expiryMinutes} minutes</strong>.
                </p>
                <div class=""alert-warning"">
                    &#9888;&#65039; <strong>Security Notice:</strong> If you did not request a new OTP, 
                    please secure your account immediately.
                </div>
            </div>";

        return Wrap("Your New OTP Code", inner, $"New OTP: {otpCode}. Valid for {expiryMinutes} minutes.");
    }

    // ──────────────────────────────────────────────────────────────────────────
    //  3. Welcome Email
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Returns an HTML email body that welcomes the student and includes an OTP to verify their email address.
    /// </summary>
    /// <param name="studentName">Full name of the student.</param>
    /// <param name="otpCode">The OTP code the student must enter to verify their account.</param>
    /// <param name="expiryMinutes">How many minutes the OTP is valid for (default 5).</param>
    /// <param name="loginUrl">Optional URL linking to the login page, shown after verification steps.</param>
    public static string GetWelcomeEmailBody(string studentName, string otpCode, int expiryMinutes = 5, string? loginUrl = null)
    {
        var ctaHtml = loginUrl is not null
            ? $@"<p style=""text-align:center""><a class=""cta-button"" href=""{loginUrl}"">Go to Login</a></p>"
            : string.Empty;

        var inner = $@"
            <div class=""header"">
                <h1>Welcome Aboard &#127881;</h1>
                <p>Student Management Portal</p>
            </div>
            <div class=""body"">
                <p class=""greeting"">Hi <strong>{studentName}</strong>,</p>
                <p class=""message"">
                    Thank you for joining the Student Management Portal! To activate your account,
                    please verify your email address using the One-Time Password below.
                </p>
                <div class=""highlight-box"">
                    <span class=""code"">{otpCode}</span>
                    <span class=""label"">Email Verification OTP</span>
                </div>
                <p class=""message"">
                    This OTP expires in <strong>{expiryMinutes} minutes</strong>. Do not share it with anyone.
                </p>
                <div class=""alert-warning"">
                    &#9888;&#65039; <strong>Security Notice:</strong> If you did not create this account, please ignore this email — no action is required.
                </div>
                <hr class=""divider"" />
                <p class=""message"" style=""font-size:14px;"">
                    Once verified, here is what you can do:
                </p>
                <ul class=""info-list"">
                    <li>&#128218; &nbsp;<strong>Access courses</strong> — browse and enroll in available classes.</li>
                    <li>&#128272; &nbsp;<strong>Stay secure</strong> — never share your login credentials.</li>
                    <li>&#128203; &nbsp;<strong>Track progress</strong> — monitor your academic records anytime.</li>
                </ul>
                {ctaHtml}
            </div>";

        return Wrap("Welcome to Student Management Portal — Verify Your Email", inner, $"Welcome {studentName}! Enter OTP {otpCode} to verify your account.");
    }

    // ──────────────────────────────────────────────────────────────────────────
    //  4. Password Reset
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>Returns an HTML email body containing a password-reset link.</summary>
    /// <param name="studentName">Full name of the student.</param>
    /// <param name="resetLink">The password-reset URL (deep-link with token).</param>
    /// <param name="expiryMinutes">How many minutes the reset link is valid for (default 15).</param>
    public static string GetPasswordResetEmailBody(string studentName, string resetLink, int expiryMinutes = 15)
    {
        var inner = $@"
            <div class=""header"">
                <h1>Password Reset Request</h1>
                <p>Student Management Portal</p>
            </div>
            <div class=""body"">
                <p class=""greeting"">Hi <strong>{studentName}</strong>,</p>
                <p class=""message"">
                    We received a request to reset the password for your account.
                    Click the button below to choose a new password.
                </p>
                <p style=""text-align:center"">
                    <a class=""cta-button"" href=""{resetLink}"">Reset My Password</a>
                </p>
                <p class=""message"" style=""font-size:13px;"">
                    This link is valid for <strong>{expiryMinutes} minutes</strong> and can only be used once.
                    If the button does not work, copy and paste the link below into your browser:
                </p>
                <p style=""word-break:break-all;font-size:12px;color:#888;background:#f4f6f9;padding:10px;border-radius:4px;"">
                    {resetLink}
                </p>
                <div class=""alert-danger"">
                    &#128274; <strong>Didn't request this?</strong> If you did not ask to reset your password, 
                    you can safely ignore this email. Your password will not change.
                </div>
            </div>";

        return Wrap("Reset Your Password", inner, "Password reset link inside — expires soon.");
    }

    // ──────────────────────────────────────────────────────────────────────────
    //  5. Account Deactivation / Suspension Notice
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>Returns an HTML email body notifying a student their account has been deactivated.</summary>
    /// <param name="studentName">Full name of the student.</param>
    /// <param name="reason">Optional reason for deactivation shown to the student.</param>
    /// <param name="supportEmail">Optional support email address for appeals.</param>
    public static string GetAccountDeactivationEmailBody(
        string studentName,
        string? reason = null,
        string? supportEmail = null)
    {
        var reasonHtml = reason is not null
            ? $@"<p class=""message""><strong>Reason:</strong> {reason}</p>"
            : string.Empty;

        var supportHtml = supportEmail is not null
            ? $@"<p class=""message"">
                    If you believe this is a mistake or wish to appeal, please contact us at 
                    <a href=""mailto:{supportEmail}"" style=""color:#1a73e8"">{supportEmail}</a>.
                 </p>"
            : @"<p class=""message"">If you believe this is a mistake, please contact our support team.</p>";

        var inner = $@"
            <div class=""header"" style=""background:linear-gradient(135deg,#b71c1c,#7f0000);"">
                <h1>Account Deactivated</h1>
                <p>Student Management Portal</p>
            </div>
            <div class=""body"">
                <p class=""greeting"">Hi <strong>{studentName}</strong>,</p>
                <p class=""message"">
                    We are writing to let you know that your account on the Student Management Portal 
                    has been <strong>deactivated</strong>.
                </p>
                {reasonHtml}
                <div class=""alert-danger"">
                    &#9940; You will no longer be able to log in until this matter is resolved.
                </div>
                <hr class=""divider"" />
                {supportHtml}
            </div>";

        return Wrap("Your Account Has Been Deactivated", inner, "Important notice about your Student Management Portal account.");
    }
}