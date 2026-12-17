using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Tracks persistent run progression, level transitions, retry checkpoints,
/// and upgrade shop levels across the 3 level scenes.
/// </summary>
public static class GameProgress
{
    public const int MaxLevel = 3;
    public const int MaxUpgradeLevel = 3;

    public static readonly string[] LevelScenes = { "ApocalypticCafe", "Level2", "Level3" };
    public static readonly int[] UpgradeBaseCosts = { 15, 20, 25 };

    static readonly float[] PlantGrowMultipliers = { 1.0f, 0.75f, 0.55f, 0.40f };
    static readonly float[] FireRateMultipliers = { 1.0f, 0.80f, 0.63f, 0.48f };
    static readonly int[] BulletDamages = { 1, 2, 2, 3 };

    static readonly int[] upgradeLevels = new int[3];
    static readonly int[] checkpointUpgrades = new int[3];
    static int checkpointCoins;
    static bool hasActiveRun;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void InitStatics()
    {
        CurrentLevel = 1;
        Coins = 0;
        OpenMainMenuOnLoad = false;
        checkpointCoins = 0;
        hasActiveRun = false;
        System.Array.Clear(upgradeLevels, 0, upgradeLevels.Length);
        System.Array.Clear(checkpointUpgrades, 0, checkpointUpgrades.Length);
    }

    public static int CurrentLevel { get; private set; } = 1;
    public static int Coins { get; set; }
    public static bool OpenMainMenuOnLoad { get; set; }

    public static bool HasNextLevel { get { return CurrentLevel < MaxLevel; } }
    public static int PlantLevel { get { return upgradeLevels[0]; } }
    public static int BagLevel { get { return upgradeLevels[1]; } }
    public static int WeaponLevel { get { return upgradeLevels[2]; } }
    public static int BagBonus { get { return BagLevel * 2; } }

    public static float GetPlantGrowMultiplier(int level)
    {
        return PlantGrowMultipliers[Mathf.Clamp(level, 0, MaxUpgradeLevel)];
    }

    public static float GetFireRateMultiplier(int level)
    {
        return FireRateMultipliers[Mathf.Clamp(level, 0, MaxUpgradeLevel)];
    }

    public static int GetBulletDamage(int level)
    {
        return BulletDamages[Mathf.Clamp(level, 0, MaxUpgradeLevel)];
    }

    public static int GetUpgradeLevel(int index)
    {
        if (index < 0 || index >= upgradeLevels.Length) return 0;
        return upgradeLevels[index];
    }

    public static int GetUpgradeCost(int index)
    {
        if (index < 0 || index >= UpgradeBaseCosts.Length) return 0;
        return UpgradeBaseCosts[index] * (upgradeLevels[index] + 1);
    }

    public static bool CanBuy(int index)
    {
        if (index < 0 || index >= upgradeLevels.Length) return false;
        return upgradeLevels[index] < MaxUpgradeLevel && Coins >= GetUpgradeCost(index);
    }

    public static bool Buy(int index)
    {
        if (!CanBuy(index)) return false;
        Coins -= GetUpgradeCost(index);
        upgradeLevels[index]++;
        if (Game.I != null) Game.I.coins = Coins;
        ApplyAllUpgrades();
        return true;
    }

    public static void AddCoins(int amount)
    {
        Coins = Mathf.Max(0, Coins + amount);
        if (Game.I != null) Game.I.coins = Coins;
    }

    public static void ApplyAllUpgrades()
    {
        if (Game.I != null) Game.I.ApplyUpgrades();
        if (Player.I != null) Player.I.ApplyUpgrade(WeaponLevel);
        foreach (Station s in Station.All) s.ApplyUpgrade(PlantLevel);
    }

    public static string SceneForLevel(int level)
    {
        return LevelScenes[Mathf.Clamp(level, 1, MaxLevel) - 1];
    }

    public static void ResetRunState()
    {
        CurrentLevel = 1;
        Coins = 0;
        System.Array.Clear(upgradeLevels, 0, upgradeLevels.Length);
        SaveCheckpoint();
        hasActiveRun = true;
    }

    public static void StartNewRun(bool openMainMenu = false)
    {
        ResetRunState();
        OpenMainMenuOnLoad = openMainMenu;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneForLevel(1));
    }

    public static void NextLevel()
    {
        if (!HasNextLevel) return;
        CurrentLevel++;
        SaveCheckpoint();
        hasActiveRun = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneForLevel(CurrentLevel));
    }

    public static void RetryLevel()
    {
        RestoreCheckpoint();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Syncs level state when a scene is launched directly in the Editor or boots fresh.
    /// </summary>
    public static void OnSceneAwake(int sceneLevel)
    {
        int clamped = Mathf.Clamp(sceneLevel, 1, MaxLevel);
        if (!hasActiveRun)
        {
            CurrentLevel = clamped;
            Coins = 0;
            System.Array.Clear(upgradeLevels, 0, upgradeLevels.Length);
            SaveCheckpoint();
            hasActiveRun = true;
        }
        else if (CurrentLevel != clamped)
        {
            CurrentLevel = clamped;
            SaveCheckpoint();
        }
    }

    static void SaveCheckpoint()
    {
        checkpointCoins = Coins;
        for (int i = 0; i < upgradeLevels.Length; i++) checkpointUpgrades[i] = upgradeLevels[i];
    }

    static void RestoreCheckpoint()
    {
        if (!hasActiveRun) return;
        Coins = checkpointCoins;
        for (int i = 0; i < upgradeLevels.Length; i++) upgradeLevels[i] = checkpointUpgrades[i];
    }
}
