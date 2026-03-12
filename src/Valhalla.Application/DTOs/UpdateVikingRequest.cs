using System.ComponentModel.DataAnnotations;
using Valhalla.Domain.Enums;

namespace Valhalla.Application.DTOs;

public class UpdateVikingRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Range(0, 10000, ErrorMessage = "El número de batallas debe estar entre 0 y 10000.")]
    public int BattlesWon { get; set; }

    [Required(ErrorMessage = "El arma favorita es obligatoria.")]
    [EnumDataType(typeof(WeaponType), ErrorMessage = "Tipo de arma no válido.")]
    public WeaponType FavoriteWeapon { get; set; }

    [Required(ErrorMessage = "El nivel de honor es obligatorio.")]
    [EnumDataType(typeof(HonorLevel), ErrorMessage = "Nivel de honor no válido.")]
    public HonorLevel HonorLevel { get; set; }

    [Required(ErrorMessage = "La causa de muerte gloriosa es obligatoria.")]
    [EnumDataType(typeof(GloriousDeath), ErrorMessage = "Causa de muerte no válida.")]
    public GloriousDeath GloriousDeath { get; set; }
}
