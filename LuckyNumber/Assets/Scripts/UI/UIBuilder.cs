using UnityEngine;

// Para las interfaces que se crean por código
public static class UIBuilder
{
    // Ocupa la parte del padre que dicen las anclas, de (0, 0) abajo a la izquierda a (1, 1) arriba a la derecha
    public static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
    {
        RectTransform rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.gameObject.layer = parent.gameObject.layer;
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }
}
