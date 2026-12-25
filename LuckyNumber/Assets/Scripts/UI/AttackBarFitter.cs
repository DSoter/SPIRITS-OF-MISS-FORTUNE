using UnityEngine;

// Scales an attack bar so that it fits inside this rect, centered and resting on its bottom edge
public class AttackBarFitter : MonoBehaviour
{
    [SerializeField] private AttackBar bar;

    public void Fit()
    {
        Rect available = ((RectTransform)transform).rect;
        Rect content = bar.UnfoldedArea;
        float scale = Mathf.Min(available.width / content.width, available.height / content.height);

        bar.transform.localScale = Vector3.one * scale;
        bar.transform.localPosition = new Vector2(
            available.center.x - content.center.x * scale,
            available.yMin - content.yMin * scale);
    }
}
