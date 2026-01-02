using System.Threading.Channels;
using Application.Common.Interfaces;

namespace Infrastructure.Services;

public class BackgroundEmailQueue : IBackgroundEmailQueue
{
    private readonly Channel<Func<CancellationToken, Task>> _queue;

    public BackgroundEmailQueue(int capacity = 100)
    {
        var options = new BoundedChannelOptions(capacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
        };
        _queue = Channel.CreateBounded<Func<CancellationToken, Task>>(options);
    }
    
    public void Enqueue(Func<CancellationToken, Task> func)
    {
        if (!_queue.Writer.TryWrite(func))
        {
            throw new InvalidOperationException("Queue is full");
        }
    }

    public async Task<Func<CancellationToken, Task>> DequeueAsync(CancellationToken cancellationToken)
    {
        return await _queue.Reader.ReadAsync(cancellationToken);
    }
}