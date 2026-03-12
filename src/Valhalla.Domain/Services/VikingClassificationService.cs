using Valhalla.Domain.Enums;

namespace Valhalla.Domain.Services;

public static class VikingClassificationService
{
    private const int ValhallaThreshold = 100;

    public static string GetWarriorClassName(WarriorClass warriorClass) => warriorClass switch
    {
        WarriorClass.ThorWarrior => "Guerrero de Thor",
        WarriorClass.FreyjaWarrior => "Guerrero de Freyja",
        WarriorClass.OdinWarrior => "Guerrero de Odín",
        _ => "Desconocido"
    };

    public static string GetValhallaMessage(bool isReadyForValhalla) =>
        isReadyForValhalla
            ? "¡Listo para el banquete en Valhalla!"
            : "Aún necesitas más gloria para entrar al Valhalla.";

    public static string GetHonorLevelName(HonorLevel honorLevel) => honorLevel switch
    {
        HonorLevel.Low => "Bajo",
        HonorLevel.Medium => "Medio",
        HonorLevel.High => "Alto",
        _ => "Desconocido"
    };

    public static string GetWeaponName(WeaponType weaponType) => weaponType switch
    {
        WeaponType.Axe => "Hacha",
        WeaponType.Sword => "Espada",
        WeaponType.Hammer => "Martillo",
        WeaponType.Spear => "Lanza",
        WeaponType.Shield => "Escudo",
        _ => "Desconocido"
    };

    public static string GetGloriousDeathName(GloriousDeath gloriousDeath) => gloriousDeath switch
    {
        GloriousDeath.OpenFieldBattle => "Batalla en campo abierto",
        GloriousDeath.OneOnOneDuel => "Duelo uno contra uno",
        GloriousDeath.ProtectingVillage => "Protegiendo su aldea",
        _ => "Desconocido"
    };
}
