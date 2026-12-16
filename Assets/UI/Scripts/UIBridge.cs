using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public struct LabelData { public Vector3 pos; public string text; public Color color; }

public class UpgradeInfo
{
    public string name, description;
    public int level, maxLevel, baseCost;
    public int Cost { get { return baseCost * (level + 1); } }
}

// THE ONLY UI SCRIPT THAT TOUCHES OTHER PEOPLE'S CODE.
// Every other UI script asks UIBridge. If a teammate renames something,
// only this file needs fixing. Sections marked STUB are temporary until
// Person 1 (scenes/state) and Person 3 (levels/shop) finish their parts.
public static class UIBridge
{
    static readonly Color Green = new Color(0.5f, 0.76f, 0.41f);

    // ---------- READ GAME DATA ----------
    public static bool InGame { get { return Game.I != null; } }
    public static int Reputation { get { return InGame ? Game.I.rep : 0; } }
    public static int Coins { get { return InGame ? Game.I.coins : 0; } }
    public static int Served { get { return InGame ? Game.I.served : 0; } }
    public static int WinAt { get { return InGame ? Game.I.winAt : 0; } }
    public static int Beans { get { return InGame ? Game.I.beans : 0; } }
    public static int Fruits { get { return InGame ? Game.I.fruits : 0; } }
    public static int Carry { get { return InGame ? Game.I.carry : 0; } }
    public static int Kills { get { return InGame ? Game.I.kills : 0; } }
    public static bool Over { get { return InGame && Game.I.over; } }
    public static bool Won { get { return InGame && Game.I.won; } }
    public static string Hint { get { return InGame ? Game.I.hint : ""; } }

    public static string Tip
    {
        get
        {
            if (!InGame) return "";
            Game g = Game.I;
            if (!g.didHarvest) return "Walk to a plant and press E to harvest";
            if (!g.didServe) return "Take ingredients to the COUNTER and press E";
            if (Zombie.All.Count > 0 && g.kills == 0) return "Zombies! Face them and hold SPACE to shoot";
            return "";
        }
    }

    static float frozen = -1f;
    public static float Elapsed       // time stops counting when the level ends
    {
        get
        {
            if (!Over) { frozen = -1f; return Time.timeSinceLevelLoad; }
            if (frozen < 0f) frozen = Time.timeSinceLevelLoad;
            return frozen;
        }
    }

    public static string OrderMenu()
    {
        string s = "";
        for (int i = 0; i < Game.Names.Length; i++)
        {
            string need = "";
            if (Game.NeedBean[i] > 0) need += Game.NeedBean[i] + " bean";
            if (Game.NeedFruit[i] > 0) need += (need == "" ? "" : " + ") + Game.NeedFruit[i] + " fruit";
            s += "<b>" + Game.Names[i] + "</b>   <color=#B9AB9B>" + need + "</color>   <color=#FFE066>$" + Game.Price[i] + "</color>\n";
        }
        return s.TrimEnd('\n');
    }

    // text that floats above plants, the counter and waiting customers
    public static void GetLabels(List<LabelData> list)
    {
        list.Clear();
        foreach (Station s in Station.All)
            list.Add(new LabelData { pos = s.transform.position + Vector3.up * 2f, text = s.Label, color = Color.white });
        foreach (Customer c in Customer.All)
        {
            if (!c.waiting) continue;
            bool can = InGame && Game.I.CanServe(c.order);
            list.Add(new LabelData { pos = c.transform.position + Vector3.up * 2.4f, text = Game.Names[c.order] + "  " + Mathf.CeilToInt(c.patience) + "s", color = can ? Green : Color.white });
        }
    }

    // ---------- HOOKS INTO Game.cs (the small shared patch) ----------
    public static void SetCanvasHud(bool on) { Game.canvasHud = on; }
    public static void SubscribeToast(System.Action<string> a) { Game.OnToast += a; }
    public static void UnsubscribeToast(System.Action<string> a) { Game.OnToast -= a; }

    // ---------- STUB: pause + scenes (Person 1 replaces these) ----------
    public static bool Paused { get; private set; }
    public static void SetPaused(bool p) { Paused = p; Time.timeScale = p ? 0f : 1f; }
    public static void LoadScene(string sceneName) { SetPaused(false); SceneManager.LoadScene(sceneName); }
    public static void Restart() { LoadScene(SceneManager.GetActiveScene().name); }

    public static void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // ---------- STUB: levels (Person 3 replaces these) ----------
    public static int Level = 1;
    public static int MaxLevel = 3;
    public static bool HasNextLevel { get { return Level < MaxLevel; } }
    public static void NextLevel() { Level++; Restart(); }

    public static void ResetRun()
    {
        Level = 1;
        foreach (UpgradeInfo u in Upgrades) u.level = 0;
    }

    // ---------- STUB: upgrade shop (Person 3 replaces these) ----------
    public static UpgradeInfo[] Upgrades =
    {
        new UpgradeInfo { name = "Faster Plants", description = "Crops regrow quicker", maxLevel = 3, baseCost = 15 },
        new UpgradeInfo { name = "Bigger Bag", description = "Carry more ingredients", maxLevel = 3, baseCost = 20 },
        new UpgradeInfo { name = "Stronger Gun", description = "Shoot faster, kill faster", maxLevel = 3, baseCost = 25 }
    };

    public static bool CanBuy(int i) { UpgradeInfo u = Upgrades[i]; return u.level < u.maxLevel && Coins >= u.Cost; }

    public static bool Buy(int i)
    {
        if (!CanBuy(i)) return false;
        Game.I.coins -= Upgrades[i].Cost;
        Upgrades[i].level++;
        return true;
    }
}
