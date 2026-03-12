using System.ComponentModel.DataAnnotations;

namespace Valhalla.BlazorWasm.Models;

public class VikingFormModel
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Range(0, 10000, ErrorMessage = "El número de batallas debe estar entre 0 y 10000.")]
    public int BattlesWon { get; set; }

    [Range(1, 5, ErrorMessage = "Selecciona un arma válida.")]
    public int FavoriteWeapon { get; set; } = 1;

    [Range(1, 3, ErrorMessage = "Selecciona un nivel de honor válido.")]
    public int HonorLevel { get; set; } = 1;

    [Range(1, 3, ErrorMessage = "Selecciona una causa de muerte válida.")]
    public int GloriousDeath { get; set; } = 1;
}
