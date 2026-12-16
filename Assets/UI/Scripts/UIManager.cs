using UnityEngine;

// Shows ONE screen at a time and holds every button function.
public class UIManager : MonoBehaviour
{
    public enum View { None, Hud, MainMenu, Pause, Win, Lose, LevelComplete, Shop }

    [Header("Panels (drag from the Hierarchy; leave empty if not in this scene)")]
    public GameObject hud, mainMenu, pause, win, lose, levelComplete, shop;

    [Header("Behaviour")]
    public View startView = View.Hud;
    public bool watchGame = true;            // show win/lose screens automatically
    public string gameplayScene = "UI_Sandbox";
    public string menuScene = "MainMenu";

    View current, before;

    void Awake() { UIBridge.SetCanvasHud(true); }       // turns the old OnGUI HUD off
    void OnDestroy() { UIBridge.SetCanvasHud(false); }
    void Start() { UIBridge.SetPaused(false); Show(startView); }

    public void Show(View v)
    {
        if (v == View.Shop && current != View.Shop) before = current;
        current = v;
        Set(hud, v == View.Hud || v == View.Pause);
        Set(mainMenu, v == View.MainMenu);
        Set(pause, v == View.Pause);
        Set(win, v == View.Win);
        Set(lose, v == View.Lose);
        Set(levelComplete, v == View.LevelComplete);
        Set(shop, v == View.Shop);
    }

    void Set(GameObject g, bool on) { if (g != null) g.SetActive(on); }

    void Update()
    {
        if (!watchGame || !UIBridge.InGame) return;

        if (UIKeys.Pause && !UIBridge.Over)
        {
            if (current == View.Hud) Pause();
            else if (current == View.Pause) Resume();
        }

        if (UIBridge.Over && (current == View.Hud || current == View.Pause))
            Show(UIBridge.Won ? (UIBridge.HasNextLevel ? View.LevelComplete : View.Win) : View.Lose);
    }

    // ---- functions for the buttons (set in each Button's On Click list) ----
    public void Pause() { UIBridge.SetPaused(true); Show(View.Pause); }
    public void Resume() { UIBridge.SetPaused(false); Show(View.Hud); }
    public void OnPlay() { UIBridge.ResetRun(); UIBridge.LoadScene(gameplayScene); }
    public void OnRestart() { UIBridge.Restart(); }
    public void OnNextLevel() { UIBridge.NextLevel(); }
    public void OnMainMenu() { UIBridge.LoadScene(menuScene); }
    public void OnQuit() { UIBridge.Quit(); }
    public void OnOpenShop() { Show(View.Shop); }
    public void OnCloseShop() { Show(before == View.None || before == View.Shop ? View.Hud : before); }
}
