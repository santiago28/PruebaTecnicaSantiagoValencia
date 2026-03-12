using Valhalla.Application.DTOs;
using Valhalla.Application.Interfaces;
using Valhalla.Domain.Entities;

namespace Valhalla.Application.UseCases.Vikings;

public class CreateVikingUseCase(IVikingRepository repository)
{
    public async Task<VikingDto> ExecuteAsync(CreateVikingRequest request)
    {
        var viking = Viking.Create(
            request.Name,
            request.BattlesWon,
            request.FavoriteWeapon,
            request.HonorLevel,
            request.GloriousDeath);

        var created = await repository.CreateAsync(viking);
        return VikingDto.FromEntity(created);
    }
}
