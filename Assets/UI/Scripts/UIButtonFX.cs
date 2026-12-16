using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Hover "grow" effect for every button. Also fires an event Person 5 can use for click sounds.
[RequireComponent(typeof(Button))]
public class UIButtonFX : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public static System.Action OnAnyClick;     // Person 5: UIButtonFX.OnAnyClick += PlayClickSound;
    public float hoverScale = 1.08f;
    Vector3 target = Vector3.one;

    void OnDisable() { target = Vector3.one; transform.localScale = Vector3.one; }
    void Update() { transform.localScale = Vector3.Lerp(transform.localScale, target, 15f * Time.unscaledDeltaTime); }

    public void OnPointerEnter(PointerEventData e) { target = Vector3.one * hoverScale; }
    public void OnPointerExit(PointerEventData e) { target = Vector3.one; }
    public void OnPointerClick(PointerEventData e) { if (OnAnyClick != null) OnAnyClick(); }
}
