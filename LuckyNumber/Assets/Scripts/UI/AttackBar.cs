using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Bar that unfolds while its hover areas are pointed at and shows the attacks of each number
public class AttackBar : MonoBehaviour
{
    [SerializeField] private AttackBarSlot slotPrefab;
    [SerializeField] private RectTransform window;       // Masked area whose width unfolds
    [SerializeField] private RectTransform content;      // Parent of the slots
    [SerializeField] private HoverTrigger[] hoverAreas;
    [SerializeField, Min(0f)] private float unfoldDuration = 0.2f;

    private readonly List<AttackBarSlot> slots = new();

    private CharacterAbilityManager abilityManager;
    private LuckyNumberManager numberManager;

    private void OnEnable()
    {
        abilityManager = GameManager.Instance.characterAbilityManager;
        numberManager = GameManager.Instance.luckyNumberManager;

        abilityManager.AttacksModified += ShowAttacks;
        numberManager.ActualFaceChanged += HighlightFace;

        foreach (HoverTrigger area in hoverAreas)
            area.HoverChanged += UpdateVisibility;
    }

    private void OnDisable()
    {
        abilityManager.AttacksModified -= ShowAttacks;
        numberManager.ActualFaceChanged -= HighlightFace;

        foreach (HoverTrigger area in hoverAreas)
            area.HoverChanged -= UpdateVisibility;
    }

    private void Start()
    {
        for (int face = 1; face <= abilityManager.GetNumberOfFaces(); face++)
        {
            AttackBarSlot slot = Instantiate(slotPrefab, content);
            slot.Initialize(face);
            slots.Add(slot);
        }

        ShowAttacks();
        HighlightFace(numberManager.ActualFace);
    }

    private void ShowAttacks()
    {
        foreach (AttackBarSlot slot in slots)
            slot.ShowAttacks(abilityManager.GetAttacksForFace(slot.Face));
    }

    private void HighlightFace(int face)
    {
        foreach (AttackBarSlot slot in slots)
            slot.SetCurrent(slot.Face == face);
    }

    private void UpdateVisibility()
    {
        bool isOpen = System.Array.Exists(hoverAreas, area => area.IsHovered);
        float width = isOpen ? LayoutUtility.GetPreferredWidth(content) : 0f;

        window.DOKill();
        window.DOSizeDelta(new Vector2(width, window.sizeDelta.y), unfoldDuration)
            .SetUpdate(true)            // The altar and the shop stop the time scale
            .SetLink(gameObject);
    }
}
