using Hotel.Domain.Interfaces;

namespace Hotel.Infrastructure.EfCore;

/// <summary>
/// Синхронизирует связанные операции внутри экземпляра API.
/// Ограничения PostgreSQL и внешние ключи остаются основной защитой данных.
/// </summary>
public sealed class RelationshipLock : IRelationshipLock
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    /// <inheritdoc />
    public async Task<IDisposable> AcquireAsync()
    {
        await _semaphore.WaitAsync();
        return new Releaser(_semaphore);
    }

    private sealed class Releaser(SemaphoreSlim semaphore) : IDisposable
    {
        private SemaphoreSlim? _semaphore = semaphore;

        public void Dispose()
        {
            Interlocked.Exchange(ref _semaphore, null)?.Release();
        }
    }
}
