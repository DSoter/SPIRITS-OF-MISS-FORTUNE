using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Cartel que dice qué maldición ha caído al llegar a un piso. Se crea por código encima del HUD
public class CurseNotice : MonoBehaviour
{
    private const float FadeSeconds = 0.5f;
    private static readonly Color Purple = new Color(0.984f, 0f, 0.969f, 1f);

    private CanvasGroup group;

    public static CurseNotice Create(Transform canvas, CurseData curse, TMP_FontAsset font, Sprite frame)
    {
        RectTransform box = CreateRect("CurseNotice", canvas, new Vector2(0.28f, 0.66f), new Vector2(0.72f, 0.9f));
        CurseNotice notice = box.gameObject.AddComponent<CurseNotice>();
        notice.group = box.gameObject.AddComponent<CanvasGroup>();
        notice.group.blocksRaycasts = false;    // Los clics siguen llegando al juego
        notice.group.interactable = false;

        Image border = box.gameObject.AddComponent<Image>();
        border.sprite = frame;
        border.type = Image.Type.Sliced;

        Image icon = CreateRect("Icon", box, new Vector2(0.04f, 0.15f), new Vector2(0.26f, 0.85f)).gameObject.AddComponent<Image>();
        icon.sprite = curse.Icon;
        icon.preserveAspect = true;

        CreateText(box, $"Cursed: {curse.Name}", 48, Purple, font, new Vector2(0.28f, 0.58f), new Vector2(0.96f, 0.88f));
        CreateText(box, $"Every {curse.Turns} turns. {curse.Description}", 30, Color.white, font, new Vector2(0.28f, 0.12f), new Vector2(0.96f, 0.58f));
        return notice;
    }

    public void FadeOut() => StartCoroutine(FadeAndDestroy());

    private IEnumerator FadeAndDestroy()
    {
        for (float time = 0f; time < FadeSeconds; time += Time.deltaTime)
        {
            group.alpha = 1f - time / FadeSeconds;
            yield return null;
        }
        Destroy(gameObject);
    }

    private static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax)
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

    private static void CreateText(Transform parent, string text, float size, Color color, TMP_FontAsset font, Vector2 anchorMin, Vector2 anchorMax)
    {
        TextMeshProUGUI label = CreateRect("Text", parent, anchorMin, anchorMax).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.text = text;
        label.color = color;
        label.alignment = TextAlignmentOptions.Left;
        label.enableAutoSizing = true;
        label.fontSizeMin = 14;
        label.fontSizeMax = size;
    }
}
