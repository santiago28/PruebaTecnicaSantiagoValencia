using Valhalla.Domain.Entities;
using Valhalla.Domain.Enums;
using Valhalla.Domain.Services;

namespace Valhalla.Application.DTOs;

public class VikingDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int BattlesWon { get; set; }
    public WeaponType FavoriteWeapon { get; set; }
    public string FavoriteWeaponName { get; set; } = string.Empty;
    public HonorLevel HonorLevel { get; set; }
    public string HonorLevelName { get; set; } = string.Empty;
    public GloriousDeath GloriousDeath { get; set; }
    public string GloriousDeathName { get; set; } = string.Empty;
    public int ValhallaPoints { get; set; }
    public WarriorClass WarriorClass { get; set; }
    public string WarriorClassName { get; set; } = string.Empty;
    public bool IsReadyForValhalla { get; set; }
    public string ValhallaMessage { get; set; } = string.Empty;

    public static VikingDto FromEntity(Viking viking) => new()
    {
        Id = viking.Id,
        Name = viking.Name,
        BattlesWon = viking.BattlesWon,
        FavoriteWeapon = viking.FavoriteWeapon,
        FavoriteWeaponName = VikingClassificationService.GetWeaponName(viking.FavoriteWeapon),
        HonorLevel = viking.HonorLevel,
        HonorLevelName = VikingClassificationService.GetHonorLevelName(viking.HonorLevel),
        GloriousDeath = viking.GloriousDeath,
        GloriousDeathName = VikingClassificationService.GetGloriousDeathName(viking.GloriousDeath),
        ValhallaPoints = viking.ValhallaPoints,
        WarriorClass = viking.WarriorClass,
        WarriorClassName = VikingClassificationService.GetWarriorClassName(viking.WarriorClass),
        IsReadyForValhalla = viking.IsReadyForValhalla,
        ValhallaMessage = VikingClassificationService.GetValhallaMessage(viking.IsReadyForValhalla)
    };
}
