using Application.Common.Interfaces;

namespace Infrastructure.Services;

public class BackgroundEmailSender (
    IBackgroundEmailQueue queue,
    IEmailService emailService
    ) : IBackgroundEmailSender
{
    private readonly IBackgroundEmailQueue _queue = queue;
    private readonly IEmailService _emailService = emailService;
    
    public void SendEmailFireAndForget(string to, string subject, string htmlMessage)
    {
        _queue.Enqueue(async token =>
        {
            try
            {
                await _emailService.SendEmailAsync(to, subject, htmlMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send email to {to}: {ex.Message}");
            }
        });
    }

    public string EmailConfirmationLinkHtml(string userName, string token)
    {
        return $"""
                    <h2>Welcome to Our App!</h2>
                    <p>Hi {userName},</p>
                    <p>Your account has been successfully created.</p>
                    <p>Please confirm your email by clicking the link below:</p>
                    <p>
                        <a href='{token}'>Confirm Email</a>
                    </p>
                """;
    }

    public string EmailResetPasswordTokenHtml(string userName, string email, string token)
    {
        return $$"""
                   <h1>Reset Your Password</h1>
                   <p>Hi <strong>{{userName}}</strong>,</p>
                   <p>We received a request to reset your password. Use the following details to reset your password via our API:</p>

                   <p><strong>Email:</strong> {{email}}</p>
                   <p><strong>Password Reset Token:</strong> {{token}}</p>

                   <p>Send a <strong>PATCH</strong> request to:</p>
                   <p>https://yourapi.com/api/auth/reset-password</p>

                   <p>Request body:</p>
                   <pre>{
                   "email": "{{email}}",
                   "token": "{{token}}",
                   "newPassword": "YourNewPassword123!",
                   "confirmPassword": "YourNewPassword123!"
                 }</pre>
                 
                   <p>This token is valid for 1 hour. If you did not request a password reset, ignore this email.</p>
                   
                   <p>Thanks,<br>Linkly</p>
                 """;
    }
    
    public string EmailOtpVerificationHtml(string userName, string email, string otp)
    {
        return $$"""
                   <h1>Your One-Time Password (OTP)</h1>
                   <p>Hi <strong>{{userName}}</strong>,</p>
                   <p>We received a request to verify your identity. Use the following One-Time Password (OTP) to complete your verification process:</p>

                   <p><strong>Email:</strong> {{email}}</p>
                   <p><strong>OTP:</strong> <code style="font-size: 1.5em; color: #2d89ef;">{{otp}}</code></p>

                   <p>Send a <strong>POST</strong> request to:</p>
                   <p>https://yourapi.com/api/auth/verify-otp</p>

                   <p>Request body:</p>
                   <pre>{
                   "email": "{{email}}",
                   "otp": "{{otp}}"
                 }</pre>

                   <p>This OTP is valid for <strong>10 minutes</strong>. Please do not share it with anyone.</p>

                   <p>If you did not request this, you can safely ignore this email.</p>

                   <p>Thanks,<br>Linkly</p>
                 """;
    }


}