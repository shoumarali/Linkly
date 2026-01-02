using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class OtpRequestTokenRepo (
    IApplicationDbContext context
    ): IOtpRequestTokenRepo
{
    
    private readonly IApplicationDbContext _context = context;

    public async Task<OtpRequestToken?> GetTokenAsync(string token)
    {
        return await _context.OtpRequestTokens.FirstOrDefaultAsync(q => q.Token == token);
    }

    public async Task AddTokenAsync(OtpRequestToken token)
    {
        await _context.OtpRequestTokens.AddAsync(token);
        
    }

    public async Task UpdateTokenAsync(OtpRequestToken token)
    {
        _context.OtpRequestTokens.Update(token);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
    
    public async Task DeleteExpiredOrUsedAsync()
    {
        var expiredOtpTokens = await _context.OtpRequestTokens
            .Where(q => q.ResendCount == q.MaxResends || q.ExpiresAtUtc <= DateTime.UtcNow)
            .ToListAsync();
    
        _context.OtpRequestTokens.RemoveRange(expiredOtpTokens);
        await _context.SaveChangesAsync(CancellationToken.None);
    }

}