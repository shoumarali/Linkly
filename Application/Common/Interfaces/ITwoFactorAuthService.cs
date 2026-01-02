
using Domain.Enums;

namespace Application.Common.Interfaces;

public interface ITwoFactorAuthService
{
    public Task Enable2FaAsync(string password);
    public Task<string> Verify2FaCodeAsync(string code, OtpPurpose purpose);
    public Task<bool> Is2FaEnabledAsync(string userId);
    Task<string> GenerateAndStoreOtp(string userId, OtpPurpose purpose);
    Task<string> GenerateAndStoreDisable2FaOtp();
    Task Disable2FaAsync(string code);
}