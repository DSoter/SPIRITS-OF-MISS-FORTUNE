using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Glosario del menú de pausa. Crea su interfaz por código: a la izquierda la lista y a la derecha el detalle
public class GlossaryPanel : MonoBehaviour
{
    [SerializeField] private GlossaryData data;
    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private Sprite frame;

    private static readonly string[] Tabs = { "Attacks", "Enemies", "Charms", "Curses" };
    private const string Unknown = "???";

    private static readonly Color Background = new Color(0.066f, 0.019f, 0.109f, 1f);
    private static readonly Color Empty = new Color(1f, 1f, 1f, 0.08f);
    private static readonly Color Self = new Color(0.9f, 0.9f, 0.9f, 1f);
    private static readonly Color PlayerAttack = new Color(0.2f, 0.4f, 0.9f, 1f);
    private static readonly Color EnemyAttack = new Color(0.8f, 0.18f, 0.22f, 1f);
    private static readonly Color Gold = new Color(1f, 0.82f, 0.35f, 1f);

    private RectTransform list;
    private RectTransform detail;
    private TMP_Text tabLabel;
    private readonly List<Image> entries = new List<Image>();

    private int tab;
    private int selected;
    private int attackIndex;    // Ataque del enemigo que se está viendo

    public event Action Closed;

    private void Awake()
    {
        RectTransform root = (RectTransform)transform;

        CreateButton(root, "Back", new Vector2(0.02f, 0.88f), new Vector2(0.15f, 0.97f), () => Closed?.Invoke());
        CreateButton(root, "<", new Vector2(0.31f, 0.88f), new Vector2(0.37f, 0.97f), () => ChangeTab(-1));
        tabLabel = CreateText(root, "", 32, new Vector2(0.37f, 0.87f), new Vector2(0.63f, 0.98f));
        CreateButton(root, ">", new Vector2(0.63f, 0.88f), new Vector2(0.69f, 0.97f), () => ChangeTab(1));

        list = CreateRect("List", root, new Vector2(0.03f, 0.03f), new Vector2(0.31f, 0.84f));

        RectTransform box = CreateRect("Detail", root, new Vector2(0.34f, 0.03f), new Vector2(0.97f, 0.84f));
        Image border = box.gameObject.AddComponent<Image>();
        border.sprite = frame;
        border.type = Image.Type.Sliced;
        border.pixelsPerUnitMultiplier = 2.4f;
        detail = CreateRect("Content", box, Vector2.zero, Vector2.one);

        ShowTab();
    }

    private void ChangeTab(int step)
    {
        tab = (tab + step + Tabs.Length) % Tabs.Length;
        selected = 0;
        attackIndex = 0;
        ShowTab();
    }

    private void ShowTab()
    {
        tabLabel.text = Tabs[tab];
        Clear(list);
        entries.Clear();

        // Lo que aún no se ha encontrado no dice ni el nombre
        string[] names = tab switch
        {
            0 => data.attacks.Select(attack => Discovery.HasAttack(attack) ? attack.abilityName : Unknown).ToArray(),
            1 => data.enemies.Select(enemy => Discovery.HasEnemy(enemy) ? ReadableName(enemy.name) : Unknown).ToArray(),
            3 => data.curses.Select(curse => Discovery.HasCharm(curse) ? curse.Name : Unknown).ToArray(),
            _ => data.charms.Select(charm => Discovery.HasCharm(charm) ? charm.Name : Unknown).ToArray()
        };

        // De arriba a abajo, repartiendo el alto para que quepan todos
        float height = 1f / Mathf.Max(names.Length, 8);
        for (int i = 0; i < names.Length; i++)
        {
            int index = i;
            Button button = CreateButton(list, names[i], new Vector2(0, 1 - height * (i + 1)), new Vector2(1, 1 - height * i), () =>
            {
                selected = index;
                attackIndex = 0;
                ShowDetail();
            });
            entries.Add((Image)button.targetGraphic);
        }

        ShowDetail();
    }

    private void ShowDetail()
    {
        Clear(detail);
        for (int i = 0; i < entries.Count; i++)
        {
            entries[i].GetComponentInChildren<TMP_Text>().color = i == selected ? Gold : Color.white;
        }

        if (entries.Count == 0) { return; }

        switch (tab)
        {
            case 0:
                if (Discovery.HasAttack(data.attacks[selected])) { ShowAttack(data.attacks[selected]); }
                else { ShowUnknown("Not found yet"); }
                break;
            case 1:
                if (Discovery.HasEnemy(data.enemies[selected])) { ShowEnemy(data.enemies[selected]); }
                else { ShowUnknown("Not defeated yet"); }
                break;
            case 3:
                if (Discovery.HasCharm(data.curses[selected])) { ShowCurse(data.curses[selected]); }
                else { ShowUnknown("Not suffered yet"); }
                break;
            default:
                if (Discovery.HasCharm(data.charms[selected])) { ShowCharm(data.charms[selected]); }
                else { ShowUnknown("Not found yet"); }
                break;
        }
    }

    private void ShowUnknown(string reason)
    {
        CreateText(detail, Unknown, 64, new Vector2(0.1f, 0.45f), new Vector2(0.9f, 0.75f));
        CreateText(detail, reason, 22, new Vector2(0.1f, 0.3f), new Vector2(0.9f, 0.42f));
    }

    private void ShowCurse(CurseData curse)
    {
        ShowCharm(curse);
        CreateText(detail, $"Every {curse.Turns} turns", 20, new Vector2(0.08f, 0.02f), new Vector2(0.92f, 0.09f)).color = Gold;
    }

    private void ShowCharm(AmuletData charm)
    {
        CreateText(detail, charm.Name, 28, new Vector2(0.05f, 0.82f), new Vector2(0.95f, 0.95f));
        CreateImage(detail, charm.Icon, Color.white, new Vector2(0.3f, 0.44f), new Vector2(0.7f, 0.8f));
        CreateText(detail, charm.Description, 20, new Vector2(0.08f, 0.1f), new Vector2(0.92f, 0.4f));
    }

    private void ShowAttack(BaseDamageAbility attack)
    {
        CreateText(detail, attack.abilityName, 24, new Vector2(0.03f, 0.74f), new Vector2(0.4f, 0.95f));
        CreateImage(detail, attack.Icon, Color.white, new Vector2(0.08f, 0.42f), new Vector2(0.35f, 0.72f));
        CreateText(detail, $"Damage {attack.baseDamage}", 24, new Vector2(0.03f, 0.28f), new Vector2(0.4f, 0.4f));

        GlossaryAttack shape = GlossaryAttack.FromTiles(attack.abilityName, attack.tilesAffected);
        DrawGrid(shape, 1, PlayerAttack);
    }

    private void ShowEnemy(Enemy enemy)
    {
        SpriteRenderer body = enemy.GetComponentInChildren<SpriteRenderer>();
        CreateText(detail, ReadableName(enemy.name), 24, new Vector2(0.03f, 0.84f), new Vector2(0.4f, 0.96f));
        CreateImage(detail, body.sprite, body.color, new Vector2(0.08f, 0.52f), new Vector2(0.35f, 0.82f));
        CreateText(detail, $"HP {enemy.MaxHealth}", 20, new Vector2(0.03f, 0.40f), new Vector2(0.4f, 0.50f));

        List<GlossaryAttack> attacks = enemy.GlossaryAttacks().ToList();
        if (attacks.Count == 0) { return; }

        attackIndex = (attackIndex + attacks.Count) % attacks.Count;
        GlossaryAttack attack = attacks[attackIndex];

        CreateText(detail, attack.Name, 20, new Vector2(0.03f, 0.26f), new Vector2(0.4f, 0.38f));
        CreateText(detail, $"Damage {string.Join("/", attack.Cells.Select(c => c.damage).Distinct().OrderBy(d => d))}", 18,
            new Vector2(0.03f, 0.18f), new Vector2(0.4f, 0.26f));

        if (attacks.Count > 1)
        {
            CreateButton(detail, "<", new Vector2(0.05f, 0.05f), new Vector2(0.14f, 0.16f), () => ChangeAttack(-1));
            CreateText(detail, $"{attackIndex + 1}/{attacks.Count}", 20, new Vector2(0.14f, 0.05f), new Vector2(0.29f, 0.16f));
            CreateButton(detail, ">", new Vector2(0.29f, 0.05f), new Vector2(0.38f, 0.16f), () => ChangeAttack(1));
        }

        DrawGrid(attack, enemy.Size, EnemyAttack);
    }

    private void ChangeAttack(int step)
    {
        attackIndex += step;
        ShowDetail();
    }

    // Quien ataca en blanco y las casillas golpeadas con su daño
    private void DrawGrid(GlossaryAttack attack, int size, Color color)
    {
        RectTransform area = CreateRect("Grid", detail, new Vector2(0.43f, 0.12f), new Vector2(0.96f, 0.94f));

        Dictionary<Vector2Int, int> damages = new Dictionary<Vector2Int, int>();
        foreach (var (cell, damage) in attack.Cells) { damages[cell] = damages.GetValueOrDefault(cell) + damage; }

        int bodySize = attack.CenteredOnPlayer ? 1 : size;
        HashSet<Vector2Int> self = new HashSet<Vector2Int>();
        for (int x = 0; x < bodySize; x++)
        {
            for (int y = 0; y < bodySize; y++) { self.Add(new Vector2Int(x, y)); }
        }

        Vector2Int min = damages.Keys.Concat(self).Aggregate(Vector2Int.Min);
        Vector2Int max = damages.Keys.Concat(self).Aggregate(Vector2Int.Max);
        min -= Vector2Int.one;
        max += Vector2Int.one;
        Vector2Int count = max - min + Vector2Int.one;

        float tile = Mathf.Min(area.rect.width / count.x, area.rect.height / count.y, 34f);

        for (int x = min.x; x <= max.x; x++)
        {
            for (int y = min.y; y <= max.y; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                bool hit = damages.TryGetValue(cell, out int damage);

                RectTransform square = CreateRect("Tile", area, Vector2.one * 0.5f, Vector2.one * 0.5f);
                square.sizeDelta = Vector2.one * (tile - 2f);
                square.anchoredPosition = (cell - (Vector2)(min + max) * 0.5f) * tile;
                square.gameObject.AddComponent<Image>().color = hit ? color : self.Contains(cell) ? Self : Empty;

                if (hit) { CreateText(square, damage.ToString(), tile * 0.6f, Vector2.zero, Vector2.one); }
            }
        }

        string who = attack.CenteredOnPlayer ? "White: you" : tab == 0 ? "White: you, facing up" : "White: enemy, facing up";
        CreateText(detail, who, 16, new Vector2(0.43f, 0.02f), new Vector2(0.96f, 0.10f));
    }

    private static string ReadableName(string name) => Regex.Replace(name, "(?<=[a-z])(?=[A-Z])", " ");

    private static void Clear(Transform parent)
    {
        foreach (Transform child in parent)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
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

    private TMP_Text CreateText(Transform parent, string text, float size, Vector2 anchorMin, Vector2 anchorMax)
    {
        TextMeshProUGUI label = CreateRect("Text", parent, anchorMin, anchorMax).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.text = text;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        // Los nombres largos se encogen en vez de salirse
        label.enableAutoSizing = true;
        label.fontSizeMin = 10;
        label.fontSizeMax = size;
        return label;
    }

    private void CreateImage(Transform parent, Sprite sprite, Color color, Vector2 anchorMin, Vector2 anchorMax)
    {
        Image image = CreateRect("Image", parent, anchorMin, anchorMax).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    private Button CreateButton(Transform parent, string text, Vector2 anchorMin, Vector2 anchorMax, UnityAction onClick)
    {
        RectTransform rect = CreateRect(text, parent, anchorMin, anchorMax);
        rect.offsetMin = new Vector2(0, 2);
        rect.offsetMax = new Vector2(0, -2);

        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = rect.gameObject.AddComponent<Image>();
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(1, 1, 1, 0.08f);
        colors.selectedColor = new Color(1, 1, 1, 0.08f);
        colors.highlightedColor = new Color(1, 1, 1, 0.25f);
        colors.pressedColor = new Color(1, 1, 1, 0.4f);
        button.colors = colors;
        button.onClick.AddListener(onClick);

        CreateText(rect, text, 22, Vector2.zero, Vector2.one);
        return button;
    }
}
