using System;
using System.Collections.Generic;
using UnityEngine;

// Row of slots with the damage map of each number. The slots unfold from the position of this object
public class AttackBar : MonoBehaviour
{
    public event Action<AttackBarSlot> SlotHoverChanged;

    [SerializeField] private AttackBarSlot slotPrefab;
    [SerializeField] private bool highlightsCurrentFace = true;
    [SerializeField] private AttackBarMotion motion;

    private readonly List<AttackBarSlot> slots = new();

    private CharacterAbilityManager abilityManager;
    private LuckyNumberManager numberManager;
    private bool isOpen;

    // Area, relative to this object, that the unfolded bar takes up
    public Rect UnfoldedArea => new(
        motion.Start,
        slotPrefab.Bottom,
        slots.Count * motion.Spacing,
        slotPrefab.Top - slotPrefab.Bottom);

    private void Awake()
    {
        abilityManager = GameManager.Instance.characterAbilityManager;
        numberManager = GameManager.Instance.luckyNumberManager;

        for (int face = 1; face <= abilityManager.GetNumberOfFaces(); face++)
        {
            AttackBarSlot slot = Instantiate(slotPrefab, transform);
            slot.transform.SetAsFirstSibling();             // Each slot comes out from behind the previous one
            slot.Initialize(face, motion);
            slot.HoverChanged += OnSlotHoverChanged;
            slots.Add(slot);
        }
    }

    private void OnEnable()
    {
        abilityManager.AttacksModified += ShowAttacks;
        numberManager.ActualFaceChanged += HighlightFace;

        ShowAttacks();
        HighlightFace(numberManager.ActualFace);
    }

    private void OnDisable()
    {
        abilityManager.AttacksModified -= ShowAttacks;
        numberManager.ActualFaceChanged -= HighlightFace;
    }

    public void Unfold()
    {
        if (isOpen) return;

        isOpen = true;
        slots.ForEach(slot => slot.Unfold());
    }

    public void Fold()
    {
        if (!isOpen) return;

        isOpen = false;
        slots.ForEach(slot => slot.Fold());
    }

    // Shows, highlighted, the result of adding the attack to the number
    public void ShowPreview(BaseDamageAbility ability, int face)
    {
        ClearPreview();
        slots.Find(slot => slot.Face == face).ShowPreview(ability);
    }

    public void ClearPreview()
    {
        slots.ForEach(slot => slot.ClearPreview());
    }

    private void ShowAttacks()
    {
        slots.ForEach(slot => slot.ShowAttacks(abilityManager.GetAttacksForFace(slot.Face)));
    }

    private void HighlightFace(int face)
    {
        if (!highlightsCurrentFace) return;

        slots.ForEach(slot => slot.SetCurrent(slot.Face == face));
    }

    private void OnSlotHoverChanged(AttackBarSlot slot) => SlotHoverChanged?.Invoke(slot);
}