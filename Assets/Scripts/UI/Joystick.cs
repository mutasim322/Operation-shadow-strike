using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform Knob;
    public Vector2 Value { get; private set; }

    public void OnPointerDown(PointerEventData e) => OnDrag(e);

    public void OnDrag(PointerEventData e)
    {
        var rt = (RectTransform)transform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, null, out var p);
        Value = Vector2.ClampMagnitude((p - rt.rect.center) / (rt.rect.width * 0.4f), 1);
        Knob.anchoredPosition = Value * rt.rect.width * 0.4f;
    }

    public void OnPointerUp(PointerEventData e) => Release();
    void OnDisable() => Release();

    void Release()
    {
        Value = Vector2.zero;
        if (Knob) Knob.anchoredPosition = Vector2.zero;
    }
}
