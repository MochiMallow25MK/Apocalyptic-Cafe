using UnityEngine;

// SANDBOX ONLY: press 1-7 to preview each screen. Untick or delete before the final build.
public class UITester : MonoBehaviour
{
    public UIManager ui;

    void Update()
    {
        if (UIKeys.Digit(1)) ui.Show(UIManager.View.MainMenu);
        if (UIKeys.Digit(2)) ui.Show(UIManager.View.Pause);
        if (UIKeys.Digit(3)) ui.Show(UIManager.View.Win);
        if (UIKeys.Digit(4)) ui.Show(UIManager.View.Lose);
        if (UIKeys.Digit(5)) ui.Show(UIManager.View.LevelComplete);
        if (UIKeys.Digit(6)) ui.Show(UIManager.View.Shop);
        if (UIKeys.Digit(7)) ui.Show(UIManager.View.Hud);
    }
}
