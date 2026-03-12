using Valhalla.Application.DTOs;
using Valhalla.Application.Interfaces;

namespace Valhalla.Application.UseCases.Vikings;

public class GetVikingByIdUseCase(IVikingRepository repository)
{
    public async Task<VikingDto?> ExecuteAsync(Guid id)
    {
        var viking = await repository.GetByIdAsync(id);
        return viking is null ? null : VikingDto.FromEntity(viking);
    }
}
