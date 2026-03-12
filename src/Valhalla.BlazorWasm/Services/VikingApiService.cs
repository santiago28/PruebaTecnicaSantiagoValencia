using System.Net.Http.Json;
using System.Text.Json;
using Valhalla.BlazorWasm.Models;

namespace Valhalla.BlazorWasm.Services;

public class VikingApiService(HttpClient httpClient)
{
    private const string BaseRoute = "api/vikings";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<(IEnumerable<VikingDto>? Data, string? Error)> GetAllAsync()
    {
        try
        {
            var result = await httpClient.GetFromJsonAsync<IEnumerable<VikingDto>>(BaseRoute, JsonOptions);
            return (result ?? [], null);
        }
        catch (HttpRequestException ex)
        {
            return (null, $"Error de red al obtener vikingos: {ex.Message}");
        }
        catch (Exception ex)
        {
            return (null, $"Error inesperado: {ex.Message}");
        }
    }

    public async Task<(VikingDto? Data, string? Error)> GetByIdAsync(Guid id)
    {
        try
        {
            var result = await httpClient.GetFromJsonAsync<VikingDto>($"{BaseRoute}/{id}", JsonOptions);
            return (result, null);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return (null, "Vikingo no encontrado.");
        }
        catch (HttpRequestException ex)
        {
            return (null, $"Error de red: {ex.Message}");
        }
        catch (Exception ex)
        {
            return (null, $"Error inesperado: {ex.Message}");
        }
    }

    public async Task<(VikingDto? Data, string? Error)> CreateAsync(VikingFormModel model)
    {
        try
        {
            var response = await httpClient.PostAsJsonAsync(BaseRoute, model, JsonOptions);

            if (response.IsSuccessStatusCode)
            {
                var created = await response.Content.ReadFromJsonAsync<VikingDto>(JsonOptions);
                return (created, null);
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return (null, $"Error al crear vikingo: {response.ReasonPhrase}. {errorContent}");
        }
        catch (HttpRequestException ex)
        {
            return (null, $"Error de red al crear vikingo: {ex.Message}");
        }
        catch (Exception ex)
        {
            return (null, $"Error inesperado: {ex.Message}");
        }
    }

    public async Task<(VikingDto? Data, string? Error)> UpdateAsync(Guid id, VikingFormModel model)
    {
        try
        {
            var response = await httpClient.PutAsJsonAsync($"{BaseRoute}/{id}", model, JsonOptions);

            if (response.IsSuccessStatusCode)
            {
                var updated = await response.Content.ReadFromJsonAsync<VikingDto>(JsonOptions);
                return (updated, null);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return (null, "Vikingo no encontrado.");

            var errorContent = await response.Content.ReadAsStringAsync();
            return (null, $"Error al actualizar vikingo: {response.ReasonPhrase}. {errorContent}");
        }
        catch (HttpRequestException ex)
        {
            return (null, $"Error de red al actualizar vikingo: {ex.Message}");
        }
        catch (Exception ex)
        {
            return (null, $"Error inesperado: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(Guid id)
    {
        try
        {
            var response = await httpClient.DeleteAsync($"{BaseRoute}/{id}");

            if (response.IsSuccessStatusCode)
                return (true, null);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return (false, "Vikingo no encontrado.");

            return (false, $"Error al eliminar vikingo: {response.ReasonPhrase}");
        }
        catch (HttpRequestException ex)
        {
            return (false, $"Error de red al eliminar vikingo: {ex.Message}");
        }
        catch (Exception ex)
        {
            return (false, $"Error inesperado: {ex.Message}");
        }
    }
}
