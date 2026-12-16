using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The in-game HUD: reputation bar, coins, bag, order menu, tips, hints, toasts, floating labels.
public class UIHud : MonoBehaviour
{
    [Header("Status card")]
    public Image repFill;
    public TMP_Text repText, coinsText, servedText, bagText, levelText;

    [Header("Order menu and messages")]
    public TMP_Text orderMenuText, hintText, tipText, toastText;
    public GameObject hintBox, tipBox, toastBox;

    [Header("Floating labels (customers, plants, counter)")]
    public RectTransform labelRoot;
    public TMP_Text labelPrefab;

    static readonly Color Red = new Color(0.78f, 0.33f, 0.24f), Green = new Color(0.5f, 0.76f, 0.41f);
    float shownRep, toastTimer, menuTimer;
    List<LabelData> data = new List<LabelData>();
    List<TMP_Text> pool = new List<TMP_Text>();

    void OnEnable()
    {
        shownRep = UIBridge.Reputation;
        toastTimer = 0f;
        menuTimer = 0f;
        UIBridge.SubscribeToast(ShowToast);
    }

    void OnDisable() { UIBridge.UnsubscribeToast(ShowToast); }

    void ShowToast(string msg)
    {
        toastText.text = msg;
        toastTimer = 2.5f;
        toastBox.transform.localScale = Vector3.one * 1.15f;      // little "pop"
    }

    void Update()
    {
        // reputation bar slides smoothly and fades red -> green
        float rep = UIBridge.Reputation;
        shownRep = Mathf.Lerp(shownRep, rep, 8f * Time.unscaledDeltaTime);
        repFill.fillAmount = shownRep / 100f;
        repFill.color = Color.Lerp(Red, Green, shownRep / 100f);
        repText.text = "REPUTATION  " + rep + " / 100";

        coinsText.text = "$ " + UIBridge.Coins;
        servedText.text = "Served  " + UIBridge.Served + " / " + UIBridge.WinAt;
        bagText.text = "Beans " + UIBridge.Beans + "/" + UIBridge.Carry + "     Fruit " + UIBridge.Fruits + "/" + UIBridge.Carry;
        int t = (int)UIBridge.Elapsed;
        levelText.text = "Level " + UIBridge.Level + "     " + (t / 60) + ":" + (t % 60).ToString("00");

        if ((menuTimer -= Time.unscaledDeltaTime) <= 0f) { menuTimer = 1f; orderMenuText.text = UIBridge.OrderMenu(); }

        string hint = UIBridge.Hint, tip = UIBridge.Tip;
        hintBox.SetActive(hint != ""); hintText.text = hint;
        tipBox.SetActive(tip != ""); tipText.text = tip;

        toastTimer -= Time.unscaledDeltaTime;
        toastBox.SetActive(toastTimer > 0f);
        toastBox.transform.localScale = Vector3.Lerp(toastBox.transform.localScale, Vector3.one, 12f * Time.unscaledDeltaTime);

        UpdateLabels();
    }

    void UpdateLabels()
    {
        UIBridge.GetLabels(data);
        Camera cam = Camera.main;
        while (pool.Count < data.Count) pool.Add(Instantiate(labelPrefab, labelRoot));
        for (int i = 0; i < pool.Count; i++)
        {
            bool on = i < data.Count && cam != null;
            if (on)
            {
                Vector3 sp = cam.WorldToScreenPoint(data[i].pos);
                on = sp.z > 0f;
                if (on)
                {
                    pool[i].rectTransform.position = sp;
                    pool[i].text = "<mark=#000000AA>  " + data[i].text + "  </mark>";
                    pool[i].color = data[i].color;
                }
            }
            pool[i].gameObject.SetActive(on);
        }
    }
}
