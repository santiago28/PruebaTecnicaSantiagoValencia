using Microsoft.AspNetCore.Mvc;
using Valhalla.Application.DTOs;
using Valhalla.Application.UseCases.Vikings;

namespace Valhalla.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class VikingsController(
    GetAllVikingsUseCase getAllUseCase,
    GetVikingByIdUseCase getByIdUseCase,
    CreateVikingUseCase createUseCase,
    UpdateVikingUseCase updateUseCase,
    DeleteVikingUseCase deleteUseCase) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<VikingDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var vikings = await getAllUseCase.ExecuteAsync();
        return Ok(vikings);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(VikingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var viking = await getByIdUseCase.ExecuteAsync(id);
        return viking is null ? NotFound(new { message = $"Vikingo con ID {id} no encontrado." }) : Ok(viking);
    }

    [HttpPost]
    [ProducesResponseType(typeof(VikingDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateVikingRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await createUseCase.ExecuteAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(VikingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateVikingRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await updateUseCase.ExecuteAsync(id, request);
        return updated is null ? NotFound(new { message = $"Vikingo con ID {id} no encontrado." }) : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await deleteUseCase.ExecuteAsync(id);
        return deleted ? NoContent() : NotFound(new { message = $"Vikingo con ID {id} no encontrado." });
    }
}
