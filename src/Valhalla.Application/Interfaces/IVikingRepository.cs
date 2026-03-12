using Valhalla.Domain.Entities;

namespace Valhalla.Application.Interfaces;

public interface IVikingRepository
{
    Task<IEnumerable<Viking>> GetAllAsync();
    Task<Viking?> GetByIdAsync(Guid id);
    Task<Viking> CreateAsync(Viking viking);
    Task<Viking?> UpdateAsync(Viking viking);
    Task<bool> DeleteAsync(Guid id);
}
