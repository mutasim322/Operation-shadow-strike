using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Action<bool> Changed;
    public void OnPointerDown(PointerEventData e) => Changed?.Invoke(true);
    public void OnPointerUp(PointerEventData e) => Changed?.Invoke(false);
    void OnDisable() => Changed?.Invoke(false);
}
