using UnityEngine;
using UnityEngine.SceneManagement;

public class Game : MonoBehaviour
{
    public static Game I;
    public static bool canvasHud;
    public static System.Action<string> OnToast;
    [Header("Level Config")]
    public int levelNumber = 1;
    public string levelTitle = "Day 1 - Opening Shift";
    public int rep = 50, winAt = 10, carry = 3;
    [HideInInspector] public int coins, served, kills, beans, fruits;
    [HideInInspector] public bool over, won, didHarvest, didServe;
    [HideInInspector] public string hint = "";
    int baseCarry;
    bool shopOpen;
    string toast = "";
    float toastT, time;
    int fs;
    GUIStyle mid, btn;

    public static readonly string[] Names = { "Coffee", "Fruit Juice", "Fruit Latte" };
    public static readonly int[] NeedBean = { 1, 0, 1 }, NeedFruit = { 0, 1, 1 }, Price = { 4, 4, 9 };
    static readonly string[] UpgradeNames = { "Faster Plants", "Bigger Bag", "Stronger Gun" };
    static readonly string[] UpgradeDescs = { "Crops regrow faster", "Carry +2 beans & fruit", "Shoot faster & more dmg" };

    void Awake()
    {
        I = this;
        baseCarry = carry;
        GameProgress.OnSceneAwake(levelNumber);
        coins = GameProgress.Coins;
        ApplyUpgrades();
    }

    void Start()
    {
        if (levelNumber > 1) { didHarvest = true; didServe = true; }
        string title = string.IsNullOrEmpty(levelTitle) ? "Day " + levelNumber : levelTitle;
        Say(title + "  -  Serve " + winAt + " customers!");
    }

    public void ApplyUpgrades() { carry = baseCarry + GameProgress.BagBonus; }
    public void Say(string m) { toast = m; toastT = 2.5f; if (OnToast != null) OnToast(m); }
    public void Rep(int d, string m = null) { rep = Mathf.Clamp(rep + d, 0, 100); if (m != null) Say(m); }
    public bool CanServe(int o) { return beans >= NeedBean[o] && fruits >= NeedFruit[o]; }
    public void Serve(int o) { beans -= NeedBean[o]; fruits -= NeedFruit[o]; served++; Rep(10); GameProgress.AddCoins(Price[o]); }

    public bool Take(bool coffee)
    {
        if (coffee) { if (beans >= carry) return false; beans++; }
        else { if (fruits >= carry) return false; fruits++; }
        return true;
    }

    void Update()
    {
        toastT -= Time.deltaTime;
        if (Keys.Shop && (!over || won)) ToggleShop();
        if (shopOpen)
        {
            if (Keys.Num1) TryBuy(0);
            if (Keys.Num2) TryBuy(1);
            if (Keys.Num3) TryBuy(2);
            return;
        }
        if (Keys.Next && over && won && GameProgress.HasNextLevel) { GameProgress.NextLevel(); return; }
        if (Keys.Restart)
        {
            if (over && won && !GameProgress.HasNextLevel) GameProgress.StartNewRun(false);
            else GameProgress.RetryLevel();
            return;
        }
        if (over) return;
        time += Time.deltaTime;
        if (rep <= 0 || served >= winAt) { over = true; won = rep > 0; }
    }

    void ToggleShop()
    {
        shopOpen = !shopOpen;
        if (!over) Time.timeScale = shopOpen ? 0f : 1f;
    }

    void TryBuy(int i)
    {
        if (GameProgress.Buy(i)) Say("Upgraded " + UpgradeNames[i] + "!");
        else Say(GameProgress.GetUpgradeLevel(i) >= GameProgress.MaxUpgradeLevel ? "Already maxed!" : "Not enough coins!");
    }

    void Tag(Vector3 world, string text)
    {
        Vector3 p = Camera.main.WorldToScreenPoint(world);
        if (p.z > 0) GUI.Label(new Rect(p.x - fs * 6, Screen.height - p.y - fs, fs * 12, fs * 2), text, mid);
    }

    void Msg(string text, float y)
    {
        if (text == "") return;
        Rect r = new Rect(Screen.width / 2f - fs * 15, y, fs * 30, fs * 1.8f);
        GUI.Box(r, ""); GUI.Label(r, text, mid);
    }

    void OnGUI()
    {
        if (canvasHud) return;
        bool interactive = over || shopOpen;
        if (!interactive && Event.current.type != EventType.Repaint) return;
        fs = Mathf.Max(14, Screen.height / 36);
        if (mid == null) mid = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        if (btn == null) btn = new GUIStyle(GUI.skin.button);
        mid.fontSize = fs; GUI.skin.label.fontSize = fs; btn.fontSize = fs;

        // status panel (top-left) + reputation bar
        GUI.Box(new Rect(10, 10, fs * 17, fs * 7.4f), "");
        GUI.Label(new Rect(20, 14, fs * 16, fs * 1.6f), "REPUTATION " + rep + "/100");
        GUI.color = Color.Lerp(Color.red, Color.green, rep / 100f);
        GUI.DrawTexture(new Rect(20, 14 + fs * 1.6f, fs * 16 * rep / 100f, fs * 0.5f), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(20, 14 + fs * 2.3f, fs * 16, fs * 5), "Day " + levelNumber + "   Coins $" + coins + "   Served " + served + "/" + winAt + "\nBeans " + beans + "/" + carry + "   Fruit " + fruits + "/" + carry + "\nTime " + (int)time + "s   Zombies killed " + kills);

        // order menu (top-right)
        GUI.Box(new Rect(Screen.width - fs * 17 - 10, 10, fs * 17, fs * 6), "");
        GUI.Label(new Rect(Screen.width - fs * 17, 14, fs * 16, fs * 5.6f), "ORDER MENU\nCoffee: 1 bean ($4)\nFruit Juice: 1 fruit ($4)\nFruit Latte: bean + fruit ($9)");

        // floating labels
        foreach (Station s in Station.All) Tag(s.transform.position + Vector3.up * 2f, s.Label);
        foreach (Customer c in Customer.All)
        {
            if (!c.waiting) continue;
            GUI.color = CanServe(c.order) ? Color.green : Color.white;
            Tag(c.transform.position + Vector3.up * 2.4f, Names[c.order] + "  " + Mathf.CeilToInt(c.patience) + "s");
            GUI.color = Color.white;
        }

        // messages
        string tip = !didHarvest ? "Walk to a plot and press E to harvest"
                   : !didServe ? "Take ingredients to the COUNTER and press E"
                   : (Zombie.All.Count > 0 && kills == 0) ? "Zombies! Face them and hold SPACE to shoot" : "";
        Msg(tip, Screen.height - fs * 6f);
        Msg(hint, Screen.height - fs * 3.8f);
        Msg(toastT > 0 ? toast : "", fs * 8f);
        GUI.Label(new Rect(10, Screen.height - fs * 2, Screen.width, fs * 2), "WASD move    E interact    SPACE shoot    B shop    R restart");

        if (shopOpen)
        {
            DrawShopOverlay();
            return;
        }

        if (over)
        {
            GUI.color = new Color(0, 0, 0, 0.7f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            mid.fontSize = fs * 2;
            string title = !won ? "REPUTATION RUINED"
                         : GameProgress.HasNextLevel ? "DAY " + levelNumber + " COMPLETE!"
                         : "THE CAFE SURVIVED!";
            GUI.Label(new Rect(0, Screen.height * 0.28f, Screen.width, fs * 3), title, mid);
            mid.fontSize = fs;
            GUI.Label(new Rect(0, Screen.height * 0.28f + fs * 3, Screen.width, fs * 2.2f),
                "Served " + served + "/" + winAt + "   Coins $" + coins + "   Zombies killed " + kills, mid);

            float bw = fs * 13f, bh = fs * 2.2f, cx = Screen.width * 0.5f - bw * 0.5f, y = Screen.height * 0.28f + fs * 6f;
            if (won && GameProgress.HasNextLevel)
            {
                if (GUI.Button(new Rect(cx, y, bw, bh), "[N] Next Day", btn)) GameProgress.NextLevel();
                y += bh + fs * 0.6f;
                if (GUI.Button(new Rect(cx, y, bw, bh), "[B] Upgrade Shop", btn)) ToggleShop();
                y += bh + fs * 0.6f;
                if (GUI.Button(new Rect(cx, y, bw, bh), "[R] Replay Day", btn)) GameProgress.RetryLevel();
            }
            else if (won)
            {
                if (GUI.Button(new Rect(cx, y, bw, bh), "[R] Play Again", btn)) GameProgress.StartNewRun(false);
            }
            else
            {
                if (GUI.Button(new Rect(cx, y, bw, bh), "[R] Try Again", btn)) GameProgress.RetryLevel();
            }
        }
    }

    void DrawShopOverlay()
    {
        GUI.color = new Color(0, 0, 0, 0.78f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float w = fs * 34f, h = fs * 19f;
        float x = (Screen.width - w) * 0.5f, y = (Screen.height - h) * 0.5f;
        GUI.Box(new Rect(x, y, w, h), "");

        mid.fontSize = Mathf.RoundToInt(fs * 1.6f);
        GUI.Label(new Rect(x, y + fs * 0.6f, w, fs * 2.2f), "UPGRADE SHOP   (Coins: $" + coins + ")", mid);
        mid.fontSize = fs;

        for (int i = 0; i < 3; i++)
        {
            float ry = y + fs * 3.4f + i * fs * 4.2f;
            int lv = GameProgress.GetUpgradeLevel(i);
            bool maxed = lv >= GameProgress.MaxUpgradeLevel;
            string costStr = maxed ? "MAX" : "$" + GameProgress.GetUpgradeCost(i);
            GUI.Box(new Rect(x + fs, ry, w - fs * 2f, fs * 3.6f), "");
            GUI.Label(new Rect(x + fs * 1.6f, ry + fs * 0.3f, w - fs * 11f, fs * 3f),
                "[" + (i + 1) + "] " + UpgradeNames[i] + "  (Lv " + lv + "/" + GameProgress.MaxUpgradeLevel + ")\n" + UpgradeDescs[i]);

            bool prevEnabled = GUI.enabled;
            GUI.enabled = GameProgress.CanBuy(i);
            if (GUI.Button(new Rect(x + w - fs * 8.5f, ry + fs * 0.6f, fs * 6.8f, fs * 2.4f), maxed ? "MAX" : "Buy " + costStr, btn))
                TryBuy(i);
            GUI.enabled = prevEnabled;
        }

        if (GUI.Button(new Rect(x + (w - fs * 12f) * 0.5f, y + h - fs * 2.8f, fs * 12f, fs * 2.1f), "[B] Back", btn))
            ToggleShop();
    }
}
