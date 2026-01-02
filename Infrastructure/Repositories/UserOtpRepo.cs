using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserOtpRepo(
    IApplicationDbContext context
    ) : IUserOtpRepo
{
    private readonly IApplicationDbContext _context = context;
    
    public async Task AddAsync(UserOtp otp)
    {
        await _context.UsersOtp.AddAsync(otp);
        await _context.SaveChangesAsync(CancellationToken.None);
    }

    public async Task<UserOtp?> GetActiveOtpByUserIdAsync(string userId)
    {
        var otp = await _context.UsersOtp.FirstOrDefaultAsync( q => 
            q.UserId == userId && 
            q.IsUsed == false && 
            q.ExpiresAtUtc  > DateTime.UtcNow);

        return otp;
    }

    public async Task MarkAsUsedAsync(UserOtp otp)
    {
        otp.IsUsed = true;
        _context.UsersOtp.Update(otp);
        await _context.SaveChangesAsync(CancellationToken.None);
    }

    public async Task DeleteExpiredOrUsedAsync()
    {
        var expiredOtp = await _context.UsersOtp
            .Where(q => q.IsUsed == true || q.ExpiresAtUtc <= DateTime.UtcNow)
            .ToListAsync();
        
        _context.UsersOtp.RemoveRange(expiredOtp);
        await _context.SaveChangesAsync(CancellationToken.None);
    }

    public async Task<UserOtp?> ExistsAsync(string otpHash)
    {
        return await _context.UsersOtp
            .FirstOrDefaultAsync(q => q.OtpHash == otpHash);
    }

    public async Task DeleteOtp(string hashedOtp)
    {
        var otp = await _context.UsersOtp.FirstAsync(q => q.OtpHash == hashedOtp);
        _context.UsersOtp.Remove(otp);
        await _context.SaveChangesAsync(CancellationToken.None);
    }
}