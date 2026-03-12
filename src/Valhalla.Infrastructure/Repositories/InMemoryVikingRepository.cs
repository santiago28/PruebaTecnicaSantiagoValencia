using Valhalla.Application.Interfaces;
using Valhalla.Domain.Entities;

namespace Valhalla.Infrastructure.Repositories;

public class InMemoryVikingRepository : IVikingRepository
{
    private readonly Dictionary<Guid, Viking> _store = new();
    private readonly Lock _lock = new();

    public Task<IEnumerable<Viking>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult<IEnumerable<Viking>>(_store.Values.ToList());
        }
    }

    public Task<Viking?> GetByIdAsync(Guid id)
    {
        lock (_lock)
        {
            _store.TryGetValue(id, out var viking);
            return Task.FromResult(viking);
        }
    }

    public Task<Viking> CreateAsync(Viking viking)
    {
        lock (_lock)
        {
            _store[viking.Id] = viking;
            return Task.FromResult(viking);
        }
    }

    public Task<Viking?> UpdateAsync(Viking viking)
    {
        lock (_lock)
        {
            if (!_store.ContainsKey(viking.Id))
                return Task.FromResult<Viking?>(null);

            _store[viking.Id] = viking;
            return Task.FromResult<Viking?>(viking);
        }
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        lock (_lock)
        {
            return Task.FromResult(_store.Remove(id));
        }
    }
}
