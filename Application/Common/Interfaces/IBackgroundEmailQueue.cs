namespace Application.Common.Interfaces;

public interface IBackgroundEmailQueue
{
    void Enqueue (Func<CancellationToken, Task> func);
    Task<Func<CancellationToken, Task>> DequeueAsync(CancellationToken cancellationToken);
}