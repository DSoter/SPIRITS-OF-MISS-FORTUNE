using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Column of the attack bar with every attack assigned to one number
public class AttackBarSlot : MonoBehaviour
{
    [SerializeField] private AttackBarCell cellPrefab;
    [SerializeField] private Transform cellContainer;
    [SerializeField] private Image emptyFrame;
    [SerializeField] private TextMeshProUGUI number;

    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color currentColor = Color.yellow;
    [SerializeField] private Color emptyColor = Color.gray;

    private readonly List<AttackBarCell> cells = new();
    private bool isCurrent;

    public int Face { get; private set; }

    public void Initialize(int face)
    {
        Face = face;
        number.text = $"{face}";
    }

    public void ShowAttacks(IEnumerable<DamageAbility> attacks)
    {
        foreach (AttackBarCell cell in cells)
            Destroy(cell.gameObject);

        cells.Clear();

        foreach (var copies in attacks.GroupBy(attack => attack.AbilityName))
        {
            AttackBarCell cell = Instantiate(cellPrefab, cellContainer);
            cell.Initialize(copies.First(), copies.Count());
            cells.Add(cell);
        }

        emptyFrame.gameObject.SetActive(cells.Count == 0);
        UpdateColors();
    }

    public void SetCurrent(bool current)
    {
        isCurrent = current;
        UpdateColors();
    }

    private void UpdateColors()
    {
        Color idleColor = cells.Count > 0 ? normalColor : emptyColor;
        Color color = isCurrent ? currentColor : idleColor;

        number.color = color;
        emptyFrame.color = color;

        foreach (AttackBarCell cell in cells)
            cell.SetFrameColor(color);
    }
}
