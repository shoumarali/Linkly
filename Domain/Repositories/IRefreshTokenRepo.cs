using Domain.Entities;

namespace Domain.Repositories;

public interface IRefreshTokenRepo
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<List<RefreshToken>> GetByUserIdAsync(string userId);
    Task AddAsync(RefreshToken refreshToken);
    Task UpdateAsync(RefreshToken refreshToken);
    Task DeleteAsync(RefreshToken refreshToken);
    Task InvalidateAllByUserIdAsync(string userId);
    Task DeleteAllByUserIdAsync(string userId);
    Task DeleteExpiredOrUsedAsync();
}