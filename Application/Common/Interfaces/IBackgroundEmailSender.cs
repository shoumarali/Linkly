namespace Application.Common.Interfaces;

public interface IBackgroundEmailSender
{
    public void SendEmailFireAndForget(string to, string subject, string htmlMessage);

    public string EmailConfirmationLinkHtml(string userName, string token);
    
    public string EmailResetPasswordTokenHtml(string userName, string email, string token);

    string EmailOtpVerificationHtml(string userName, string email, string otp);
}