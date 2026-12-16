using TMPro;
using UnityEngine;

// Put on the Win, Lose and LevelComplete panels. Fills in the title and the statistics when shown.
public class UIResult : MonoBehaviour
{
    public TMP_Text titleText, statsText;
    public string titleFormat = "LEVEL {0} COMPLETE!";     // {0} = level number

    void OnEnable()
    {
        if (titleText != null) titleText.text = string.Format(titleFormat, UIBridge.Level);
        int t = (int)UIBridge.Elapsed;
        statsText.text = "Customers served:  " + UIBridge.Served + " / " + UIBridge.WinAt
                       + "\nCoins earned:  $" + UIBridge.Coins
                       + "\nZombies defeated:  " + UIBridge.Kills
                       + "\nTime:  " + (t / 60) + ":" + (t % 60).ToString("00");
    }
}
