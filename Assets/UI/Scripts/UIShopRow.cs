using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One upgrade row: name, description, level, cost and a Buy button.
public class UIShopRow : MonoBehaviour
{
    public int index;                  // 0 = Faster Plants, 1 = Bigger Bag, 2 = Stronger Gun
    public TMP_Text nameText, descText, levelText, costText;
    public Button buyButton;

    public void Refresh()
    {
        UpgradeInfo u = UIBridge.Upgrades[index];
        nameText.text = u.name;
        descText.text = u.description;
        levelText.text = "Lv " + u.level + " / " + u.maxLevel;
        costText.text = u.level >= u.maxLevel ? "MAX" : "$" + u.Cost;
        buyButton.interactable = UIBridge.CanBuy(index);
    }

    public void OnBuy()                // set as the Buy button's On Click
    {
        if (UIBridge.Buy(index)) GetComponentInParent<UIShop>().Refresh();
    }
}
