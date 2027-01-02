using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Panel de la sala de pruebas para poner y quitar amuletos y maldiciones mientras se juega.
// Se crea por código encima del HUD y saca la lista del glosario, así que los nuevos aparecen solos
public class TestAmuletPanel : MonoBehaviour
{
    private class Row
    {
        public AmuletData data;
        public TMP_Text title;
        public TMP_Text info;
    }

    private static readonly Color Background = new Color(0.066f, 0.019f, 0.109f, 0.95f);
    private static readonly Color Charm = new Color(1f, 0.82f, 0.35f, 1f);
    private static readonly Color Curse = new Color(0.984f, 0.35f, 0.969f, 1f);
    private static readonly Color Missing = new Color(0.65f, 0.65f, 0.65f, 1f);

    private TMP_FontAsset font;
    private readonly List<Row> rows = new List<Row>();

    private static AmuletManager Amulets => GameManager.Instance.amuletManager;
    private static Amulet Find(AmuletData data) => Amulets.GetAmulets().FirstOrDefault(amulet => amulet.Data == data);

    // actions son los botones de abajo; su texto se lee cada frame, porque puede cambiar
    public static TestAmuletPanel Create(Transform canvas, GlossaryData glossary, TMP_FontAsset font, params (Func<string> text, Action action)[] actions)
    {
        RectTransform root = UIBuilder.CreateRect("TestAmuletPanel", canvas, new Vector2(0.66f, 0.03f), new Vector2(0.99f, 0.97f));
        root.gameObject.AddComponent<Image>().color = Background;    // También evita que los clics lleguen al juego

        TestAmuletPanel panel = root.gameObject.AddComponent<TestAmuletPanel>();
        panel.font = font;
        panel.Build(glossary.charms.Concat(glossary.curses).ToList(), actions);
        return panel;
    }

    private readonly List<(TMP_Text label, Func<string> text)> buttonTexts = new List<(TMP_Text, Func<string>)>();

    private void Build(List<AmuletData> amulets, (Func<string> text, Action action)[] actions)
    {
        const float bottom = 0.15f;    // Por debajo van los botones
        float height = (0.98f - bottom) / amulets.Count;

        for (int i = 0; i < amulets.Count; i++)
        {
            AmuletData data = amulets[i];
            float top = 0.98f - height * i;
            RectTransform box = UIBuilder.CreateRect(data.name, transform, new Vector2(0.02f, top - height), new Vector2(0.98f, top));

            Image icon = UIBuilder.CreateRect("Icon", box, new Vector2(0f, 0.1f), new Vector2(0.14f, 0.9f)).gameObject.AddComponent<Image>();
            icon.sprite = data.Icon;
            icon.preserveAspect = true;
            icon.raycastTarget = false;

            rows.Add(new Row
            {
                data = data,
                title = CreateText(box, 32, TextAlignmentOptions.Left, new Vector2(0.16f, 0.56f), new Vector2(0.76f, 0.95f)),
                info = CreateText(box, 22, TextAlignmentOptions.TopLeft, new Vector2(0.16f, 0.05f), new Vector2(0.76f, 0.56f))
            });
            CreateButton(box, () => "-", new Vector2(0.78f, 0.2f), new Vector2(0.88f, 0.8f), () => Remove(data));
            CreateButton(box, () => "+", new Vector2(0.9f, 0.2f), new Vector2(1f, 0.8f), () => Add(data));
        }

        // Dos por fila
        int lines = (actions.Length + 1) / 2;
        for (int i = 0; i < actions.Length; i++)
        {
            float x = i % 2 == 0 ? 0.02f : 0.51f;
            float top = bottom - 0.01f - i / 2 * (bottom - 0.02f) / lines;
            CreateButton(transform, actions[i].text, new Vector2(x, top - (bottom - 0.02f) / lines + 0.005f), new Vector2(x + 0.47f, top), actions[i].action);
        }
    }

    private void Update()
    {
        foreach (Row row in rows)
        {
            Amulet amulet = Find(row.data);
            bool isCurse = row.data is CurseData;

            row.title.text = amulet != null && !isCurse ? $"{row.data.Name} x{amulet.Stacks}" : row.data.Name;
            row.title.color = amulet == null ? Missing : isCurse ? Curse : Charm;
            // Los que se llevan puestos dicen cómo van; los demás, qué hacen
            row.info.text = amulet != null ? amulet.Info : row.data.Description.Split('\n')[0];
        }
        foreach (var (label, text) in buttonTexts) { label.text = text(); }
    }

    private static void Add(AmuletData data)
    {
        if (data is CurseData && Find(data) != null) { return; }    // Las maldiciones no se acumulan
        Amulets.AddAmulet(data);
    }

    private static void Remove(AmuletData data)
    {
        if (Find(data) != null) { Amulets.RemoveAmulet(data); }
    }

    // De uno en uno, para que cada amuleto deshaga lo que dio
    public static void RemoveAll()
    {
        foreach (Amulet amulet in Amulets.GetAmulets())
        {
            for (int i = amulet.Stacks; i > 0; i--) { Amulets.RemoveAmulet(amulet.Data); }
        }
    }

    private TMP_Text CreateText(Transform parent, float size, TextAlignmentOptions alignment, Vector2 anchorMin, Vector2 anchorMax)
    {
        TextMeshProUGUI label = UIBuilder.CreateRect("Text", parent, anchorMin, anchorMax).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.alignment = alignment;
        label.raycastTarget = false;
        label.enableAutoSizing = true;
        label.fontSizeMin = 12;
        label.fontSizeMax = size;
        return label;
    }

    private void CreateButton(Transform parent, Func<string> text, Vector2 anchorMin, Vector2 anchorMax, Action action)
    {
        RectTransform rect = UIBuilder.CreateRect("Button", parent, anchorMin, anchorMax);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0.15f);

        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() =>
        {
            action();
            EventSystem.current.SetSelectedGameObject(null);    // Si no, el espacio lo volvería a pulsar al atacar
        });
        buttonTexts.Add((CreateText(rect, 26, TextAlignmentOptions.Center, Vector2.zero, Vector2.one), text));
    }
}
