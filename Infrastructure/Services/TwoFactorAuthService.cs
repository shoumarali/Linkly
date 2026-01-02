using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Infrastructure.Data;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

public class TwoFactorAuthService(
    UserManager<ApplicationUser> userManager,
    IHttpContextAccessor httpContextAccessor,
    IUserOtpRepo userOtpRepo,
    ApplicationDbContext context) : ITwoFactorAuthService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IUserOtpRepo _userOtpRepo = userOtpRepo;
    private readonly ApplicationDbContext _context = context;

    public async Task Enable2FaAsync(string password)
    {
        var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            throw new AuthenticationException("Authentication required");
        
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            throw new AuthenticationException("Invalid session. Please log in again");
        
        if (user.TwoFactorEnabled)
            throw new BusinessRuleException("Two-factor authentication is already enabled");
        
        var validPass = await _userManager.CheckPasswordAsync(user, password);
        if (!validPass)
            throw new InvalidCredentialsException("Current password is incorrect");
        
        var result = await _userManager.SetTwoFactorEnabledAsync(user, true);
        if (!result.Succeeded)
            throw new BusinessRuleException($"Failed to enable 2FA: {string.Join(", ", result.Errors.Select(e => e.Description))}");
    }

    public async Task<string> Verify2FaCodeAsync(string code, OtpPurpose purpose)
    {
        var hashedCode = HashOtpSha256(code);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        var userOtp = await _userOtpRepo.ExistsAsync(hashedCode);
        
        if (userOtp == null || userOtp.IsUsed || userOtp.ExpiresAtUtc <= DateTime.UtcNow || userOtp.Purpose != purpose.ToString())
            throw new TokenException("Invalid or expired OTP");

        userOtp.IsUsed = true;
        await _userOtpRepo.MarkAsUsedAsync(userOtp);
        await transaction.CommitAsync();

        var user = await _userManager.FindByIdAsync(userOtp.UserId)
                   ?? throw new AuthenticationException("User account not found");

        return user.Id;
    }

    public async Task<bool> Is2FaEnabledAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            throw new NotFoundException("User not found");
        
        return await _userManager.GetTwoFactorEnabledAsync(user);
    }

    public async Task<string> GenerateAndStoreDisable2FaOtp()
    {
        var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            throw new AuthenticationException("Authentication required");
        
        return await GenerateAndStoreOtp(userId, OtpPurpose.Disable2Fa);
    }

    public async Task Disable2FaAsync(string code)
    {
        var loginUserId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (loginUserId == null)
            throw new AuthenticationException("Authentication required");
        
        var user = await _userManager.FindByIdAsync(loginUserId);
        if (user == null)
            throw new AuthenticationException("Invalid session. Please log in again");
        
        await Verify2FaCodeAsync(code, OtpPurpose.Disable2Fa);
        
        user.TwoFactorEnabled = false;
        var result = await _userManager.UpdateAsync(user);
        
        if (!result.Succeeded)
            throw new BusinessRuleException($"Failed to disable 2FA: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        
    }

    public async Task<string> GenerateAndStoreOtp(string userId, OtpPurpose purpose)
    {
        for (var attempt = 0; attempt < 10; attempt++) 
        {
            var otp = Generate6DigitsOtp();
            var hashedOtp = HashOtpSha256(otp);

            var existingOtp = await _userOtpRepo.ExistsAsync(hashedOtp);
            
            var isOtpAvailable = existingOtp == null || 
                                existingOtp.IsUsed || 
                                existingOtp.ExpiresAtUtc <= DateTime.UtcNow || 
                                existingOtp.Purpose != purpose.ToString();

            if (isOtpAvailable)
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    if (existingOtp != null)
                        await _userOtpRepo.DeleteOtp(hashedOtp);

                    var newOtp = new UserOtp
                    {
                        OtpHash = hashedOtp,
                        CreatedAtUtc = DateTime.UtcNow,
                        ExpiresAtUtc = DateTime.UtcNow.AddMinutes(10),
                        UserId = userId,
                        IsUsed = false,
                        Purpose = purpose.ToString()
                    };

                    await _userOtpRepo.AddAsync(newOtp);
                    await transaction.CommitAsync();
                    return otp;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new BusinessRuleException($"Failed to generate OTP: {ex.Message}");
                }
            }
        }

        throw new BusinessRuleException("Unable to generate a unique OTP after several attempts");
    }

    private static string Generate6DigitsOtp()
    {
        using var rng = RandomNumberGenerator.Create();
        var randomBytes = new byte[4];
        rng.GetBytes(randomBytes);
        var randomNumber = BitConverter.ToInt32(randomBytes, 0) & 0x7FFFFFFF;
        return (randomNumber % 1000000).ToString("D6");
    }

    private static string HashOtpSha256(string otp)
    {
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(otp));
        return Convert.ToBase64String(hashBytes);
    }
}