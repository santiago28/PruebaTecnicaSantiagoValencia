using Valhalla.Application.Interfaces;

namespace Valhalla.Application.UseCases.Vikings;

public class DeleteVikingUseCase(IVikingRepository repository)
{
    public async Task<bool> ExecuteAsync(Guid id)
    {
        return await repository.DeleteAsync(id);
    }
}
