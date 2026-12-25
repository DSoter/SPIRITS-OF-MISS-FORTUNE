using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;

// Panel with every attack of the number that is pointed at in the attack bar
public class AttackBarDetails : MonoBehaviour
{
    [SerializeField] private AttackBar bar;
    [SerializeField] private AttackBarCell cellPrefab;
    [SerializeField] private Transform cellContainer;
    [SerializeField] private CanvasGroup panel;
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI capacity;
    [SerializeField, Min(0f)] private float fadeDuration = 0.1f;

    private readonly List<AttackBarCell> cells = new();
    private CharacterAbilityManager abilityManager;

    private void Awake()
    {
        abilityManager = GameManager.Instance.characterAbilityManager;
        panel.alpha = 0f;
    }

    private void OnEnable()
    {
        bar.SlotHoverChanged += UpdateVisibility;
    }

    private void OnDisable()
    {
        bar.SlotHoverChanged -= UpdateVisibility;
    }

    private void UpdateVisibility(AttackBarSlot slot)
    {
        bool isVisible = slot.IsHovered && slot.Attacks.Count > 0;

        if (isVisible) Show(slot);

        panel.DOKill();
        panel.DOFade(isVisible ? 1f : 0f, fadeDuration).SetUpdate(true).SetLink(gameObject);
    }

    private void Show(AttackBarSlot slot)
    {
        title.text = $"Turn {slot.Face}";
        capacity.text = $"{slot.Attacks.Count}/{abilityManager.MaxAttacksPerFace}";

        List<IGrouping<string, DamageAbility>> attacks = slot.Attacks.GroupBy(attack => attack.AbilityName).ToList();

        while (cells.Count < attacks.Count)
            cells.Add(Instantiate(cellPrefab, cellContainer));

        for (int i = 0; i < cells.Count; i++)
        {
            bool isUsed = i < attacks.Count;
            cells[i].gameObject.SetActive(isUsed);

            if (isUsed) cells[i].Show(attacks[i].First(), attacks[i].Count());
        }
    }
}