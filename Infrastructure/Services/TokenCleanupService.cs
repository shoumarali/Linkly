using Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure.Services;

public class TokenCleanupService(
    IServiceProvider serviceProvider
    ) : BackgroundService
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;
    private readonly TimeSpan _initialDelay = TimeSpan.FromSeconds(30);
    private readonly TimeSpan _cleanupInterval = TimeSpan.FromHours(1);
    
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(_initialDelay, stoppingToken);
        
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _serviceProvider.CreateScope();
            
            var refreshTokenRepo = scope.ServiceProvider.GetRequiredService<IRefreshTokenRepo>();
            var userOtpRepo = scope.ServiceProvider.GetRequiredService<IUserOtpRepo>();
            var otpRequestTokenRepo = scope.ServiceProvider.GetRequiredService<IOtpRequestTokenRepo>();
            
            try
            {
                await refreshTokenRepo.DeleteExpiredOrUsedAsync();
                await otpRequestTokenRepo.DeleteExpiredOrUsedAsync();
                await userOtpRepo.DeleteExpiredOrUsedAsync();
            }
            catch (Exception)
            {
                break;
            }

            await Task.Delay(_cleanupInterval, stoppingToken);
        }
    }
}