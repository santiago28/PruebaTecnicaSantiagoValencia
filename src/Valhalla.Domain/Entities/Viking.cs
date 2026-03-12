using Valhalla.Domain.Enums;

namespace Valhalla.Domain.Entities;

public class Viking
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int BattlesWon { get; private set; }
    public WeaponType FavoriteWeapon { get; private set; }
    public HonorLevel HonorLevel { get; private set; }
    public GloriousDeath GloriousDeath { get; private set; }
    public int ValhallaPoints { get; private set; }
    public WarriorClass WarriorClass { get; private set; }
    public bool IsReadyForValhalla { get; private set; }

    private Viking() { }

    public static Viking Create(
        string name,
        int battlesWon,
        WeaponType favoriteWeapon,
        HonorLevel honorLevel,
        GloriousDeath gloriousDeath)
    {
        var viking = new Viking
        {
            Id = Guid.NewGuid(),
            Name = name,
            BattlesWon = battlesWon,
            FavoriteWeapon = favoriteWeapon,
            HonorLevel = honorLevel,
            GloriousDeath = gloriousDeath
        };

        viking.RecalculateClassification();
        return viking;
    }

    public void Update(
        string name,
        int battlesWon,
        WeaponType favoriteWeapon,
        HonorLevel honorLevel,
        GloriousDeath gloriousDeath)
    {
        Name = name;
        BattlesWon = battlesWon;
        FavoriteWeapon = favoriteWeapon;
        HonorLevel = honorLevel;
        GloriousDeath = gloriousDeath;

        RecalculateClassification();
    }

    private void RecalculateClassification()
    {
        ValhallaPoints = CalculateValhallaPoints();
        WarriorClass = DetermineWarriorClass();
        IsReadyForValhalla = ValhallaPoints >= 100;
    }

    private int CalculateValhallaPoints()
    {
        int points = 0;

        points += BattlesWon * 5;

        points += HonorLevel switch
        {
            HonorLevel.Low => 10,
            HonorLevel.Medium => 25,
            HonorLevel.High => 50,
            _ => 0
        };

        points += GloriousDeath switch
        {
            GloriousDeath.OpenFieldBattle => 20,
            GloriousDeath.OneOnOneDuel => 15,
            GloriousDeath.ProtectingVillage => 30,
            _ => 0
        };

        points += FavoriteWeapon switch
        {
            WeaponType.Hammer => 10,
            WeaponType.Axe => 8,
            WeaponType.Sword => 7,
            WeaponType.Spear => 6,
            WeaponType.Shield => 5,
            _ => 0
        };

        return points;
    }

    private WarriorClass DetermineWarriorClass()
    {
        if (HonorLevel == HonorLevel.High && BattlesWon >= 10)
            return WarriorClass.OdinWarrior;

        if (GloriousDeath == GloriousDeath.ProtectingVillage || GloriousDeath == GloriousDeath.OneOnOneDuel)
            return WarriorClass.FreyjaWarrior;

        return WarriorClass.ThorWarrior;
    }
}
