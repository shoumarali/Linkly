using Application.Common.Interfaces;
using Microsoft.Extensions.Hosting;

namespace Infrastructure.Services;

public class EmailWorker(IBackgroundEmailQueue queue) : BackgroundService
{
    private readonly IBackgroundEmailQueue  _queue = queue;
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var workItem = await _queue.DequeueAsync(stoppingToken);
                await workItem(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                break;
            }
        }
    }
}