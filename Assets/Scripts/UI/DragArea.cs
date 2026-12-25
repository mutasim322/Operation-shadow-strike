using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// Draggable area: reports finger movement (camera look).
public class DragArea : MonoBehaviour, IDragHandler
{
    public Action<Vector2> Dragged;
    public void OnDrag(PointerEventData e) => Dragged?.Invoke(e.delta);
}
