using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Reports whether the pointer is over this UI element or any of its children
public class HoverTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public event Action HoverChanged;
    public bool IsHovered { get; private set; }

    public void OnPointerEnter(PointerEventData eventData) => SetHovered(true);
    public void OnPointerExit(PointerEventData eventData) => SetHovered(false);

    private void OnDisable() => SetHovered(false);

    private void SetHovered(bool hovered)
    {
        if (IsHovered == hovered) return;

        IsHovered = hovered;
        HoverChanged?.Invoke();
    }
}
