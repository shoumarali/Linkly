using Domain.Entities;

namespace Domain.Repositories;

public interface IUserOtpRepo
{
    Task AddAsync(UserOtp otp);
    Task<UserOtp?> GetActiveOtpByUserIdAsync(string userId);
    Task MarkAsUsedAsync(UserOtp otp);
    Task DeleteExpiredOrUsedAsync();
    Task<UserOtp?> ExistsAsync(string otpHash);
    Task DeleteOtp(string hashedOtp);
}