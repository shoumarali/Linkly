using Application.Common.Interfaces;
using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class RefreshTokenRepo(IApplicationDbContext context) : IRefreshTokenRepo
{
    
    private readonly IApplicationDbContext _context = context;
    
    public async Task<RefreshToken?> GetByTokenAsync(string token)
    {
        
        var model = await _context.RefreshTokens
            .FirstOrDefaultAsync(q => q.Token == token);
        return model;
    }

    public async Task<List<RefreshToken>> GetByUserIdAsync(string userId)
    {
       var tokens = await _context.RefreshTokens.Where(q => q.UserId == userId).ToListAsync();
       return tokens;
    }

    public async Task AddAsync(RefreshToken refreshToken)
    {
        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync(CancellationToken.None);
    }

    public async Task UpdateAsync(RefreshToken refreshToken)
    {
        _context.RefreshTokens.Update(refreshToken);
        await _context.SaveChangesAsync(CancellationToken.None);
    }

    public Task DeleteAsync(RefreshToken refreshToken)
    {
        _context.RefreshTokens.Remove(refreshToken);
        return _context.SaveChangesAsync(CancellationToken.None);
    }

    public async Task InvalidateAllByUserIdAsync(string userId)
    {
        var tokens = await _context.RefreshTokens.Where(q => q.UserId == userId).ToListAsync();

        foreach ( var token in tokens)
        {
            token.Invalidated = true;
            token.RevokedAtUtc = DateTime.UtcNow;
        }
        
        await _context.SaveChangesAsync(CancellationToken.None);
    }

    public async Task DeleteAllByUserIdAsync(string userId)
    {
        var tokens = await _context.RefreshTokens.Where(q => q.UserId == userId).ToListAsync();
        foreach (var token in tokens)
        {
            _context.RefreshTokens.Remove(token);
        }
        await _context.SaveChangesAsync(CancellationToken.None);
    }
    
    public async Task DeleteExpiredOrUsedAsync()
    {
        var expiredRefreshTokens = await _context.RefreshTokens
            .Where(q => q.Invalidated || q.ExpiryDate <= DateTime.UtcNow )
            .ToListAsync();
        
        _context.RefreshTokens.RemoveRange(expiredRefreshTokens);
        await _context.SaveChangesAsync(CancellationToken.None);
    }
}