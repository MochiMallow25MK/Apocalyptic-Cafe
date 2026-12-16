using TMPro;
using UnityEngine;

// The upgrade shop screen: shows coins and refreshes the three rows.
public class UIShop : MonoBehaviour
{
    public TMP_Text coinsText;
    public UIShopRow[] rows;

    void OnEnable() { Refresh(); }

    public void Refresh()
    {
        coinsText.text = "Your coins:  $" + UIBridge.Coins;
        foreach (UIShopRow r in rows) r.Refresh();
    }
}
