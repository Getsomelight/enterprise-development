using Hotel.Domain.Interfaces;

namespace Hotel.Infrastructure.InMemory;

/// <summary>Синхронизирует изменения связанных коллекций в памяти.</summary>
public sealed class RelationshipLock : IRelationshipLock, IDisposable
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    /// <inheritdoc />
    public async Task<IDisposable> AcquireAsync()
    {
        await _semaphore.WaitAsync();
        return new Releaser(() => _semaphore.Release());
    }

    /// <inheritdoc />
    public void Dispose() => _semaphore.Dispose();

    private sealed class Releaser(Action release) : IDisposable
    {
        private Action? _release = release;

        public void Dispose()
        {
            Interlocked.Exchange(ref _release, null)?.Invoke();
        }
    }
}
