using Valhalla.Application.DTOs;
using Valhalla.Application.Interfaces;

namespace Valhalla.Application.UseCases.Vikings;

public class UpdateVikingUseCase(IVikingRepository repository)
{
    public async Task<VikingDto?> ExecuteAsync(Guid id, UpdateVikingRequest request)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null)
            return null;

        existing.Update(
            request.Name,
            request.BattlesWon,
            request.FavoriteWeapon,
            request.HonorLevel,
            request.GloriousDeath);

        var updated = await repository.UpdateAsync(existing);
        return updated is null ? null : VikingDto.FromEntity(updated);
    }
}
