namespace Valhalla.BlazorWasm.Models;

public class VikingDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int BattlesWon { get; set; }
    public int FavoriteWeapon { get; set; }
    public string FavoriteWeaponName { get; set; } = string.Empty;
    public int HonorLevel { get; set; }
    public string HonorLevelName { get; set; } = string.Empty;
    public int GloriousDeath { get; set; }
    public string GloriousDeathName { get; set; } = string.Empty;
    public int ValhallaPoints { get; set; }
    public int WarriorClass { get; set; }
    public string WarriorClassName { get; set; } = string.Empty;
    public bool IsReadyForValhalla { get; set; }
    public string ValhallaMessage { get; set; } = string.Empty;
}
