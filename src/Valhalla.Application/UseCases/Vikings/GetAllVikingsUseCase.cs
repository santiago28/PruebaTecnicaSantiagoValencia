using Valhalla.Application.DTOs;
using Valhalla.Application.Interfaces;

namespace Valhalla.Application.UseCases.Vikings;

public class GetAllVikingsUseCase(IVikingRepository repository)
{
    public async Task<IEnumerable<VikingDto>> ExecuteAsync()
    {
        var vikings = await repository.GetAllAsync();
        return vikings.Select(VikingDto.FromEntity);
    }
}
