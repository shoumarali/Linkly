using Domain.Entities;

namespace Domain.Repositories;

public interface IOtpRequestTokenRepo
{
    Task<OtpRequestToken?> GetTokenAsync(string token);
    Task AddTokenAsync(OtpRequestToken token);
    Task UpdateTokenAsync(OtpRequestToken token);
    Task SaveChangesAsync(CancellationToken cancellationToken);
    Task DeleteExpiredOrUsedAsync();
}